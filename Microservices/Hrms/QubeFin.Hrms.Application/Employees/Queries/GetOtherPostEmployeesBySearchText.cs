using FluentResults;
using MediatR;
using Microsoft.EntityFrameworkCore;
using QubeFin.Persistence;
using QubeFin.Persistence.Entities;

namespace QubeFin.Hrms.Application.Employees.Queries;

#region --- QUERY ---
public record GetOtherDesignationEmployeesBySearchTextQuery(
    string SearchText,
    Guid EmployeeId) : IRequest<Result<List<GetOtherDesignationEmployeesBySearchTextResponse>>>;
#endregion

#region --- RESPONSE ---
public record GetOtherDesignationEmployeesBySearchTextResponse(
    Guid Id,
    string? EmployeeName,
    string EmployeeCode,
    Guid UserId,
    string? Designation);
#endregion

#region --- HANDLER ---
internal sealed class GetOtherDesignationEmployeesBySearchTextQueryHandler(QubeFinDataContext context)
    : IRequestHandler<GetOtherDesignationEmployeesBySearchTextQuery, Result<List<GetOtherDesignationEmployeesBySearchTextResponse>>>
{
    public async Task<Result<List<GetOtherDesignationEmployeesBySearchTextResponse>>> Handle(
        GetOtherDesignationEmployeesBySearchTextQuery request,
        CancellationToken cancellationToken)
    {
        var currentPostName = await context.TblEmployees
            .Where(e => e.Id == request.EmployeeId)
            .SelectMany(e => e.TblEmployeeDesignations)
            .OrderByDescending(ed => ed.EffectiveTo == null)
            .ThenByDescending(ed => ed.EffectiveFrom)
            .Select(ed => ed.Designation != null && ed.Designation.Post != null
                ? ed.Designation.Post.Name
                : null)
            .FirstOrDefaultAsync(cancellationToken);

        var query = context.TblEmployees
            .Include(m => m.TblUsers)
            .Include(m => m.TblEmployeeDesignations)
                .ThenInclude(e => e.Designation)
            .Where(m => m.IsActive
                && (m.FullName.StartsWith(request.SearchText) || m.Code.Contains(request.SearchText)));

        if (!string.IsNullOrEmpty(currentPostName))
        {
            query = query.Where(m => !m.TblEmployeeDesignations
                .OrderByDescending(ed => ed.EffectiveTo == null)
                .ThenByDescending(ed => ed.EffectiveFrom)
                .Take(1)
                .Any(ed => ed.Designation != null
                    && ed.Designation.Post != null
                    && ed.Designation.Post.Name == currentPostName));
        }

        var employeeEntities = await query
            .OrderBy(m => m.FirstName)
            .ToListAsync(cancellationToken);

        var searchResult = employeeEntities
            .Select(m => new GetOtherDesignationEmployeesBySearchTextResponse(
                m.Id,
                $"{m.FullName}({m.Code})",
                m.Code,
                m.TblUsers.FirstOrDefault()?.Id ?? Guid.Empty,
                GetCurrentDesignationName(m)))
            .ToList();

        return Result.Ok(searchResult);
    }

    private static string? GetCurrentDesignationName(TblEmployee employee)
    {
        var currentDesignation = employee.TblEmployeeDesignations
            .OrderByDescending(ed => ed.EffectiveTo == null)
            .ThenByDescending(ed => ed.EffectiveFrom)
            .FirstOrDefault();

        return currentDesignation?.Designation?.Name;
    }
}
#endregion