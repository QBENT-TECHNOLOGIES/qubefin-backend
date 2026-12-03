namespace QubeFin.Persistence.Models.Tracking;

// What Tracking.USP_SearchTaskEmployees is asked for. ScopeUnitIds null = every employee (an Admin).
// IsLocationTagged: true = location and photo saved, false = not yet, null = all.
public record TaskEmployeeQuery(
    IReadOnlyList<Guid>? ScopeUnitIds,
    string? SearchText,
    bool? IsLocationTagged,
    int PageIndex,
    int PageSize);

public record TaskEmployeeQueryResult(List<TaskEmployeeRowResult> Rows, int TotalRecords);

// One employee of Tracking.USP_SearchTaskEmployees
public class TaskEmployeeRowResult
{
    public Guid Id { get; set; }
    public string? Code { get; set; }
    public string? EmployeeName { get; set; }
    public string? Designation { get; set; }
    public string? Company { get; set; }
    public string? OrganizationUnit { get; set; }
    public string? MobileNo { get; set; }
    public string? PresentAddress { get; set; }
    // Home location and its photo are both saved
    public bool IsLocationAvailable { get; set; }
}
