using FluentResults;
using FluentValidation;
using MediatR;
using QubeFin.Hrms.Application.Employees.Services;
using QubeFin.Hrms.Persistence.Repositories;

namespace QubeFin.Hrms.Application.Employees.Queries;

#region --- QUERY ---
public record GetEmployeeHierarchyQuery(Guid EmployeeId) : IRequest<Result<EmployeeHierarchyResponse?>>;
#endregion

#region --- VALIDATOR ---
public class GetEmployeeHierarchyQueryValidator : AbstractValidator<GetEmployeeHierarchyQuery>
{
    public GetEmployeeHierarchyQueryValidator()
    {
        RuleFor(v => v.EmployeeId).NotEmpty().WithMessage("Employee Id is required.");
    }
}
#endregion

#region --- RESPONSE ---
// Null when the employee has no current designation
public record EmployeeHierarchyResponse(Guid EmployeeId, EmployeeHierarchyNode Root, List<EmployeeHierarchyDepartment> Departments);
// Members: one normally, several when a unit without an Incharge has more than one head (BM + ABM, two DMs ...).
// VacantUnit: set, with no members, when nobody heads that unit or department. Department: heading of a HOD's card ("HOD | HR")
// and of the member-less card of the field department when the MD is its HOD ("Operation Department").
public record EmployeeHierarchyNode(List<EmployeeHierarchyMember> Members, List<EmployeeHierarchyNode> Children, string? VacantUnit, string? Department);
public record EmployeeHierarchyMember(Guid Id, string? Code, string Name, string? OrganizationUnit, string? Designation);
// The employee's own team grouped by department. Employees leaves out the Hod; Name is null for employees without a department.
public record EmployeeHierarchyDepartment(string? Name, EmployeeHierarchyMember? Hod, List<EmployeeHierarchyMember> Employees);
#endregion

#region --- HANDLER ---
internal sealed class GetEmployeeHierarchyQueryHandler(IEmployeeRepository employeeRepository) : IRequestHandler<GetEmployeeHierarchyQuery, Result<EmployeeHierarchyResponse?>>
{
    public async Task<Result<EmployeeHierarchyResponse?>> Handle(GetEmployeeHierarchyQuery request, CancellationToken cancellationToken)
    {
        var source = await employeeRepository.GetHierarchySourceAsync(cancellationToken);
        return Result.Ok(EmployeeHierarchyBuilder.Build(source, request.EmployeeId));
    }
}
#endregion
