namespace QubeFin.Persistence.Models.Hrms;

// Everything needed to work out who reports to whom
public record EmployeeHierarchySource(
    List<EmployeePosition> Positions,
    List<HierarchyDepartment> Departments,
    List<HierarchyUnit> Units);

// Current seat of an active employee
public record EmployeePosition(
    Guid EmployeeId,
    string? Code,
    string Name,
    Guid? CompanyId,
    Guid? DepartmentId,
    Guid OrganizationUnitId,
    string OrganizationUnit,
    string Designation,
    string Post,
    bool IsIncharge,
    DateTime EffectiveFrom);

public record HierarchyDepartment(Guid Id, string Name, Guid? HodEmployeeId);

public record HierarchyUnit(Guid Id, Guid? ParentId, string Name);
