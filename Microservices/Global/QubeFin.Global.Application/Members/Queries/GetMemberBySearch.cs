using MediatR;
using QubeFin.Global.Application.Members.Models;
using QubeFin.Global.Persistence.Repositories;

namespace QubeFin.Global.Application.Members.Queries;

#region --- QUERY ---
public record GetMembersBySearchQuery(MemberSearchParam SearchParam, Guid UserId, Guid EmployeeId) : IRequest<GetMembersBySearchResponse>;
#endregion

#region --- RESPONSE ---
public record GetMembersBySearchResponse(IReadOnlyList<MemberSearchResult> Members, int TotalRecords);
#endregion

#region --- HANDLER ---
// The page comes from [Global].[USP_SearchMembers]: it filters by the user's scope, searches, sorts and pages in the database.
internal sealed class GetMembersBySearchQueryHandler(IMemberRepository memberRepository, IListScopeRepository listScopeRepository)
    : IRequestHandler<GetMembersBySearchQuery, GetMembersBySearchResponse>
{
    public async Task<GetMembersBySearchResponse> Handle(GetMembersBySearchQuery request, CancellationToken cancellationToken)
    {
        var param = request.SearchParam;
        var pageSize = param.PageSize > 0 ? param.PageSize : 10;

        // Head Office / super admin sees every member; others the members of their branches and of the groups of their own designations.
        var scope = await listScopeRepository.GetAsync(request.UserId, request.EmployeeId, cancellationToken);
        var branchCode = param.BranchCode is > 0 ? param.BranchCode : null;
        var groupId = param.GroupId is not null && param.GroupId != Guid.Empty ? param.GroupId : null;

        var rows = await memberRepository.SearchAsync(scope, branchCode, groupId, param.SearchText?.Trim(), param.SortOn, param.SortDirection,
            param.PageIndex, pageSize, cancellationToken);

        var members = rows.Select(r => new MemberSearchResult
        {
            Id = r.Id,
            BranchCode = r.BranchCode,
            Code = r.Code,
            FullName = r.FullName,
            GuardianName = r.GuardianName,
            DateOfBirth = r.DateOfBirth,
            Gender = r.Gender,
            MobileNo = r.MobileNo,
            IsMobileVerified = r.IsMobileVerified,
            CreatedOn = r.CreatedOn,
            BranchName = r.BranchName,
            CreditOfficerName = r.CreditOfficerName,
            CreditOfficerCode = r.CreditOfficerCode
        }).ToList();

        return new GetMembersBySearchResponse(members, rows.Count > 0 ? rows[0].TotalRecords : 0);
    }
}
#endregion
