using MediatR;
using Microsoft.EntityFrameworkCore;
using QubeFin.Global.Application.Groups.Models;
using QubeFin.Persistence;
using QubeFin.Persistence.Models;

namespace QubeFin.Global.Application.Groups.Queries;

public record GetUserWiseGroupsBySearchQuery(Guid EmployeeId, SearchParam SearchParam)
    : IRequest<GroupSearchResponse>;

internal sealed class GetUserWiseGroupsBySearchQueryHandler(QubeFinDataContext context)
    : IRequestHandler<GetUserWiseGroupsBySearchQuery, GroupSearchResponse>
{
    public async Task<GroupSearchResponse> Handle(GetUserWiseGroupsBySearchQuery request, CancellationToken cancellationToken)
    {
        var param = request.SearchParam;

        var officer = await context.TblEmployeeDesignations.AsNoTracking()
            .Where(ed => ed.EmployeeId == request.EmployeeId && ed.EffectiveTo == null)
            .Select(ed => new { ed.DesignationId, ed.Employee.FullName, ed.Employee.Code })
            .FirstOrDefaultAsync(cancellationToken);

        if (officer is null)
            return new GroupSearchResponse();

        var query = context.TblGroups.AsNoTracking()
            .Where(g => g.DesignationId == officer.DesignationId);

        var text = param.SearchText?.Trim();
        if (!string.IsNullOrEmpty(text))
            query = query.Where(g => g.Name.Contains(text) || g.Code!.Contains(text));

        var total = await query.CountAsync(cancellationToken);

        var desc = string.Equals(param.SortDirection, "desc", StringComparison.OrdinalIgnoreCase);
        var sorted = param.SortOn?.ToLower() switch
        {
            "name" => desc ? query.OrderByDescending(g => g.Name) : query.OrderBy(g => g.Name),
            "code" => desc ? query.OrderByDescending(g => g.Code) : query.OrderBy(g => g.Code),
            "formationdate" => desc ? query.OrderByDescending(g => g.FormationDate) : query.OrderBy(g => g.FormationDate),
            _ => query.OrderByDescending(g => g.CreatedOn)
        };

        var pageSize = param.PageSize <= 0 ? 10 : Math.Min(param.PageSize, 100);

        var items = await sorted
            .ThenBy(g => g.Id)
            .Skip(Math.Max(param.PageIndex, 0) * pageSize)
            .Take(pageSize)
            .Select(g => new GroupListItem
            {
                Id = g.Id,
                Code = g.Code ?? "",
                Name = g.Name,
                BranchName = context.TblOrganizationUnits
                    .Where(o => o.CodeVal == g.BranchCode && o.OrganizationUnitType.Name == "Branch")
                    .Select(o => o.Name)
                    .FirstOrDefault(),
                AreaName = context.TblAdministrativeUnits
                    .Where(a => a.Id == g.AdministrativeUnitId)
                    .Select(a => a.Name)
                    .FirstOrDefault(),
                CreditOfficerName = officer.FullName,
                CreditOfficerCode = officer.Code,
                CollectionDay = (int?)g.CollectionDay ?? 0,
                CollectionTime = (TimeOnly?)g.CollectionTime ?? default,
                FormationDate = (DateOnly?)g.FormationDate ?? default,
                Status = g.CurrentStatus ?? ""
            })
            .ToListAsync(cancellationToken);

        foreach (var item in items)
        {
            item.CollectionDayName = GroupDays.NameOf(item.CollectionDay);
            item.Status = item.Status.Trim();
        }

        return new GroupSearchResponse { Results = items, TotalRecords = total };
    }
}