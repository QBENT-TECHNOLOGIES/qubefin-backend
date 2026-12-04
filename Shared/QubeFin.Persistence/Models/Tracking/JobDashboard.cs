namespace QubeFin.Persistence.Models.Tracking;

public record DashboardCount(int Total, int Completed, int Pending);

public record DashboardTaskCountsRow(
    DashboardCount Member,
    DashboardCount Group,
    DashboardCount OverdueVisit,
    DashboardCount Employee);

public record DashboardPendingTaskRow(
    JobTaskRow Task,
    Guid JobId,
    string JobCode,
    string JobTitle,
    string? JobDescription,
    DateOnly JobStartDate,
    DateOnly? JobEndDate);

public record DashboardPendingTaskPage(List<DashboardPendingTaskRow> Tasks, int TotalRecords);
