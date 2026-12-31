using FluentResults;
using FluentValidation;
using MediatR;
using QubeFin.Core.Results;
using QubeFin.Global.Application.Members.Aadhaar;
using QubeFin.Global.Application.Sourcing.Models;
using QubeFin.Global.Persistence.Repositories;

namespace QubeFin.Global.Application.Sourcing.Queries;

#region --- QUERY ---
// The members of the logged-in employee's designation, narrowed to one group when GroupId is given, for the Business Sourcing member list.
public record GetSourcingMembersQuery(Guid EmployeeId, Guid? GroupId, string? Status, string? SearchText, int PageIndex, int PageSize) : IRequest<Result<SourcingMembersResponse>>;
#endregion

#region --- VALIDATION ---
public class GetSourcingMembersQueryValidator : AbstractValidator<GetSourcingMembersQuery>
{
    public GetSourcingMembersQueryValidator()
    {
        RuleFor(v => v.EmployeeId).NotEmpty().WithMessage("Employee Id is required.");
        RuleFor(v => v.GroupId).Must(g => g is null || g != Guid.Empty).WithMessage("Group Id is not valid.");
        RuleFor(v => v.Status).Must(f => string.IsNullOrWhiteSpace(f) || new[] { "All", "Borrower", "Pending" }.Contains(f, StringComparer.OrdinalIgnoreCase))
            .WithMessage("Status must be All, Borrower or Pending.");
        RuleFor(v => v.PageIndex).GreaterThanOrEqualTo(0).WithMessage("Page index cannot be negative.");
        RuleFor(v => v.PageSize).InclusiveBetween(0, 200).WithMessage("Page size must be between 0 and 200 (0 returns all).");
    }
}
#endregion

#region --- HANDLER ---
internal sealed class GetSourcingMembersQueryHandler(ISourcingRepository repository)
    : IRequestHandler<GetSourcingMembersQuery, Result<SourcingMembersResponse>>
{
    public async Task<Result<SourcingMembersResponse>> Handle(GetSourcingMembersQuery request, CancellationToken cancellationToken)
    {
        SourcingGroupRow? group = null;
        if (request.GroupId is { } groupId)
        {
            group = await repository.GetGroupAsync(groupId, cancellationToken);
            if (group is null) return new RecordNotFoundError("Group not found.");
        }

        var (members, total) = await repository.SearchGroupMembersAsync(request.EmployeeId, request.GroupId, request.Status, request.SearchText, request.PageIndex, request.PageSize, cancellationToken);
        var counts = await repository.GetCountsAsync(request.EmployeeId, request.GroupId, cancellationToken);
        return Result.Ok(new SourcingMembersResponse(
            members.Select(m => new SourcingMemberItem(m.Id, m.Code, m.FullName, m.IsBorrower ? "Borrower" : "Pending",
                AadhaarText.MaskForView(m.AadharNo), MaskMobile(m.MobileNo))).ToList(),
            total,
            new SourcingMemberCountsInfo(counts.All, counts.Borrower, counts.Pending),
            group is null ? null : new SourcingGroupInfo(group.Id, group.Name, group.Code, group.BranchName, group.TotalMembers, group.ActiveBorrowers, group.PendingMembers)));
    }

    // 9876543210 -> 98XXX XX210 (the full number never leaves the server)
    private static string MaskMobile(string? mobile)
    {
        var digits = new string((mobile ?? string.Empty).Where(char.IsDigit).ToArray());
        return digits.Length < 6 ? digits : $"{digits[..2]}{new string('X', digits.Length - 5)[..Math.Min(3, digits.Length - 5)]} {new string('X', Math.Max(0, digits.Length - 8))}{digits[^3..]}";
    }
}
#endregion
