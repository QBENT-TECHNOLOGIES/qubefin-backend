using FluentResults;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using QubeFin.Core.Results;
using QubeFin.Global.Application.Groups.Models;
using QubeFin.Persistence;

namespace QubeFin.Global.Application.Groups.Queries;

#region --- QUERY ---
// Search null: every member of the group (GET groups/{id}/members, Group Master's members tab).
// Search sent: one page (POST groups/{id}/members/search).
public record GetGroupMembersQuery(Guid GroupId, Guid EmployeeId, GroupMemberSearchParam? Search = null)
    : IRequest<Result<GroupMembersResponse>>;
#endregion

#region --- RESPONSE ---
public class GroupMemberItem
{
    public Guid Id { get; set; }
    public string? Code { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string? GuardianName { get; set; }
    public string MobileNo { get; set; } = string.Empty;
    public string? MaritalStatus { get; set; }
    // "XXXX XXXX 1234": the full number never leaves the server
    public string? MaskedAadhaarNo { get; set; }
    // True once the signed Member Application Form is uploaded (the Member page opens for the rest of the data).
    public bool SignedFormUploaded { get; set; }
}

public class GroupMembersResponse
{
    // The requested page (all members when no search was sent)
    public List<GroupMemberItem> Members { get; set; } = new();
    // Members matching the search, across all pages
    public int TotalRecords { get; set; }
    // Only the Credit Officer who owns the group adds members and handles the application form.
    public bool CanManage { get; set; }
}
#endregion

#region --- VALIDATOR ---
public class GetGroupMembersQueryValidator : AbstractValidator<GetGroupMembersQuery>
{
    public GetGroupMembersQueryValidator()
    {
        RuleFor(v => v.GroupId).NotEmpty().WithMessage("Group Id is required.");
        When(v => v.Search != null, () =>
        {
            RuleFor(v => v.Search!.PageIndex).GreaterThanOrEqualTo(0).WithMessage("Page Index must be 0 or more.");
            RuleFor(v => v.Search!.PageSize).InclusiveBetween(1, 100).WithMessage("Page Size must be between 1 and 100.");
            RuleFor(v => v.Search!.SearchText).MaximumLength(100).WithMessage("Search text can be at most 100 characters.");
        });
    }
}
#endregion

#region --- HANDLER ---
internal sealed class GetGroupMembersQueryHandler(QubeFinDataContext context) : IRequestHandler<GetGroupMembersQuery, Result<GroupMembersResponse>>
{
    public async Task<Result<GroupMembersResponse>> Handle(GetGroupMembersQuery request, CancellationToken cancellationToken)
    {
        var group = await context.TblGroups.AsNoTracking()
            .Where(g => g.Id == request.GroupId)
            .Select(g => new { g.Id, g.DesignationId })
            .FirstOrDefaultAsync(cancellationToken);
        if (group is null)
            return new RecordNotFoundError("Group not found.");

        var search = request.Search;
        var query = context.TblMembers.AsNoTracking().Where(m => m.GroupId == request.GroupId);

        var text = (search?.SearchText ?? string.Empty).Trim();
        if (text.Length > 0)
        {
            // Aadhaar: only the last 4 digits are searchable, the same digits the response shows
            var lastFour = text.Length == 4 && text.All(char.IsDigit);
            query = query.Where(m => m.FullName.Contains(text)
                || (m.Code != null && m.Code.Contains(text))
                || m.MobileNo.Contains(text)
                || (lastFour && m.AadharNo.EndsWith(text)));
        }

        var total = await query.CountAsync(cancellationToken);

        var desc = string.Equals(search?.SortDirection, "desc", StringComparison.OrdinalIgnoreCase);
        query = (search?.SortOn ?? string.Empty).ToLower() switch
        {
            "name" or "fullname" => desc ? query.OrderByDescending(m => m.FullName) : query.OrderBy(m => m.FullName),
            "code" => desc ? query.OrderByDescending(m => m.Code) : query.OrderBy(m => m.Code),
            _ => desc ? query.OrderByDescending(m => m.CreatedOn).ThenBy(m => m.FullName) : query.OrderBy(m => m.CreatedOn).ThenBy(m => m.FullName)
        };
        if (search is not null)
            query = query.Skip(search.PageIndex * search.PageSize).Take(search.PageSize);

        var formName = Members.MemberApplicationForm.KycDocumentName;
        var rows = await query
            .Select(m => new
            {
                Item = new GroupMemberItem
                {
                    Id = m.Id,
                    Code = m.Code,
                    FullName = m.FullName,
                    GuardianName = m.GuardianName,
                    MobileNo = m.MobileNo,
                    MaritalStatus = m.MaritalStatus,
                    SignedFormUploaded = context.TblMemberDocuments.Any(d => d.MemberId == m.Id
                        && d.KycDocument.Name == formName && d.FontSideFileSequence != null && d.FontSideFileSequence != "")
                },
                m.AadharNo
            })
            .ToListAsync(cancellationToken);

        // Masked after the read, so only the last 4 digits are kept in the response
        var members = rows.Select(r =>
        {
            r.Item.MaskedAadhaarNo = MaskAadhaar(r.AadharNo);
            return r.Item;
        }).ToList();

        var canManage = group.DesignationId != null && await context.TblEmployeeDesignations.AsNoTracking()
            .AnyAsync(ed => ed.EmployeeId == request.EmployeeId && ed.EffectiveTo == null && ed.DesignationId == group.DesignationId, cancellationToken);

        return Result.Ok(new GroupMembersResponse { Members = members, TotalRecords = total, CanManage = canManage });
    }

    private static string? MaskAadhaar(string? aadhaarNo)
    {
        var digits = Members.Aadhaar.AadhaarText.Digits(aadhaarNo);
        return digits.Length >= 4 ? Members.Aadhaar.AadhaarText.Mask(digits) : null;
    }
}
#endregion
