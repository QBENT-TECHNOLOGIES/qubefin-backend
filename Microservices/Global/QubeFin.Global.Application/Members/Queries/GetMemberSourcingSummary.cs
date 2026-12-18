using MediatR;
using Microsoft.EntityFrameworkCore;
using QubeFin.Global.Persistence.Repositories;
using QubeFin.Persistence;

namespace QubeFin.Global.Application.Members.Queries;

#region --- QUERY ---
public record GetMemberSourcingSummaryQuery(Guid UserId, Guid EmployeeId) : IRequest<MemberSourcingSummaryResponse>;
#endregion

#region --- RESPONSE ---
// The Individual card of Business Sourcing: the members the user can see, and how many of them have a disbursed,
// non-cancelled loan (an "active borrower"; a closed loan is not told apart).
public record MemberSourcingSummaryResponse(int Members, int ActiveBorrowers);
#endregion

#region --- HANDLER ---
internal sealed class GetMemberSourcingSummaryQueryHandler(QubeFinDataContext context, IListScopeRepository listScopeRepository)
    : IRequestHandler<GetMemberSourcingSummaryQuery, MemberSourcingSummaryResponse>
{
    public async Task<MemberSourcingSummaryResponse> Handle(GetMemberSourcingSummaryQuery request, CancellationToken cancellationToken)
    {
        // Same scope as the member search: Head Office / super admin sees all, others their branches and own groups.
        var scope = await listScopeRepository.GetAsync(request.UserId, request.EmployeeId, cancellationToken);
        var members = context.TblMembers.AsNoTracking().AsQueryable();
        if (!scope.SeesAll)
        {
            var codes = scope.BranchCodes.Select(c => (int?)c).ToList();
            var ownIds = scope.OwnDesignationIds;
            members = members.Where(m => codes.Contains(m.BranchCode)
                || (m.Group != null && m.Group.DesignationId != null && ownIds.Contains(m.Group.DesignationId.Value)));
        }

        var total = await members.CountAsync(cancellationToken);
        var borrowers = await context.TblLoanApplications.AsNoTracking()
            .Where(l => l.IsDisbursed && !l.IsCancelled && members.Any(m => m.Id == l.BorrowerId))
            .Select(l => l.BorrowerId)
            .Distinct()
            .CountAsync(cancellationToken);

        return new MemberSourcingSummaryResponse(total, borrowers);
    }
}
#endregion
