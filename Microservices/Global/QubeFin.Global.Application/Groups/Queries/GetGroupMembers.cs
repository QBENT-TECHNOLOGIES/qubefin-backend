using FluentResults;
using MediatR;
using Microsoft.EntityFrameworkCore;
using QubeFin.Core.Results;
using QubeFin.Persistence;

namespace QubeFin.Global.Application.Groups.Queries;

#region --- QUERY ---
public record GetGroupMembersQuery(Guid GroupId, Guid EmployeeId) : IRequest<Result<GroupMembersResponse>>;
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
    // True once the signed Member Application Form is uploaded (the Member page opens for the rest of the data).
    public bool SignedFormUploaded { get; set; }
}

public class GroupMembersResponse
{
    public List<GroupMemberItem> Members { get; set; } = new();
    // Only the Credit Officer who owns the group adds members and handles the application form.
    public bool CanManage { get; set; }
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

        var formName = Members.MemberApplicationForm.KycDocumentName;
        var members = await context.TblMembers.AsNoTracking()
            .Where(m => m.GroupId == request.GroupId)
            .OrderBy(m => m.CreatedOn).ThenBy(m => m.FullName)
            .Select(m => new GroupMemberItem
            {
                Id = m.Id,
                Code = m.Code,
                FullName = m.FullName,
                GuardianName = m.GuardianName,
                MobileNo = m.MobileNo,
                MaritalStatus = m.MaritalStatus,
                SignedFormUploaded = context.TblMemberDocuments.Any(d => d.MemberId == m.Id
                    && d.KycDocument.Name == formName && d.FontSideFileSequence != null && d.FontSideFileSequence != "")
            })
            .ToListAsync(cancellationToken);

        var canManage = group.DesignationId != null && await context.TblEmployeeDesignations.AsNoTracking()
            .AnyAsync(ed => ed.EmployeeId == request.EmployeeId && ed.EffectiveTo == null && ed.DesignationId == group.DesignationId, cancellationToken);

        return Result.Ok(new GroupMembersResponse { Members = members, CanManage = canManage });
    }
}
#endregion
