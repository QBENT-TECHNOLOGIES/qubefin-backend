using FluentResults;
using FluentValidation;
using MediatR;
using QubeFin.Global.Application.Groups.Models;
using QubeFin.Global.Persistence.Repositories;

namespace QubeFin.Global.Application.Groups.Queries;

#region --- QUERY ---
public record SearchGroupsQuery(string? SearchText, string? Status, string? SortOn, string? SortDirection, int PageIndex, int PageSize, Guid UserId, Guid EmployeeId)
    : IRequest<Result<GroupSearchResponse>>;
#endregion

#region --- VALIDATOR ---
public class SearchGroupsQueryValidator : AbstractValidator<SearchGroupsQuery>
{
    public SearchGroupsQueryValidator()
    {
        RuleFor(v => v.PageIndex).GreaterThanOrEqualTo(0);
        RuleFor(v => v.PageSize).InclusiveBetween(1, 100);
    }
}
#endregion

#region --- HANDLER ---
// The page comes from [Global].[USP_SearchGroups]: it filters by the user's scope, searches, sorts and pages in the database.
internal sealed class SearchGroupsQueryHandler(
    IListScopeRepository listScopeRepository,
    IGroupRepository groupRepository) : IRequestHandler<SearchGroupsQuery, Result<GroupSearchResponse>>
{
    public async Task<Result<GroupSearchResponse>> Handle(SearchGroupsQuery request, CancellationToken cancellationToken)
    {
        // Head Office / super admin sees every group; others the groups of their branches and of their own designations.
        var scope = await listScopeRepository.GetAsync(request.UserId, request.EmployeeId, cancellationToken);
        var rows = await groupRepository.SearchAsync(scope, request.SearchText?.Trim(), request.Status?.Trim(), request.SortOn, request.SortDirection,
            request.PageIndex, request.PageSize, cancellationToken);

        return Result.Ok(new GroupSearchResponse
        {
            TotalRecords = rows.Count > 0 ? rows[0].TotalRecords : 0,
            Results = rows.Select(r => new GroupListItem
            {
                Id = r.Id,
                Code = r.Code,
                Name = r.Name,
                BranchName = r.BranchName,
                AreaName = r.AreaName,
                CreditOfficerName = r.CreditOfficerName,
                CreditOfficerCode = r.CreditOfficerCode,
                CollectionDay = r.CollectionDay,
                CollectionDayName = GroupDays.NameOf(r.CollectionDay),
                CollectionTime = r.CollectionTime,
                FormationDate = r.FormationDate,
                Status = r.CurrentStatus
            }).ToList()
        });
    }
}
#endregion
