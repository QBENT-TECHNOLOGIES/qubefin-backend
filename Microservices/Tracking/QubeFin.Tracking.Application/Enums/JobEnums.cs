using System.Text.Json.Serialization;

namespace QubeFin.Tracking.Application.Enums;

// Values match the web models (features/tracking/models/job.ts) and are sent as plain strings.

public enum TaskType
{
    GroupVisit,
    MemberVisit,
    OdFollowUp,
    LeadSourcing,
    Survey,
    // A visit to an employee's home (target kind Employee)
    EmployeeVisit
}

public enum JobStatus
{
    Assigned,
    InProgress,
    Completed,
    Delayed,
    Cancelled
}

public enum JobTaskStatus
{
    Pending,
    Completed,
    Cancelled,
    Transferred,
    Rejected
}

public enum TaskOrigin
{
    Assigned,
    SelfAdded
}

public enum TaskTargetKind
{
    Member,
    OdMember,
    GroupCentre,
    Branch,
    Custom,
    // An employee's home (Tbl_Employee.PresentLocation)
    Employee
}

public enum TaskPriority
{
    VeryHigh,
    High,
    Medium,
    Low
}

public enum JobHistoryAction
{
    Created,
    Transferred,
    TasksTransferredOut,
    TasksTransferredIn,
    TasksAdded,
    TaskSelfAdded,
    TaskCompleted,
    TaskCancelled,
    TaskRejected,
    DateExtended,
    BecameDelayed,
    Completed,
    Cancelled
}

// Job search: Self = jobs given to me (I am the assignee); Assigned = jobs I created for someone else
public enum JobType
{
    Self,
    Assigned
}

// OD follow-up outcome. PartialPaid = some money received, not the full due: saved with IsEMIReceived = false and the amount.
public enum PaymentStatus
{
    Paid,
    PartialPaid,
    NotPaid
}

// The payment status shown back for a completed OD follow-up: full payment (IsEMIReceived), else partial when an amount was
// received, else not paid
public static class PaymentStatuses
{
    public static PaymentStatus Of(bool isEmiReceived, decimal? receivedAmount) =>
        isEmiReceived ? PaymentStatus.Paid
        : receivedAmount is > 0 ? PaymentStatus.PartialPaid
        : PaymentStatus.NotPaid;
}

// Days past due, both ends included (utils/dpd.ts)
public enum DpdRange
{
    Days1To30,
    Days31To60,
    Days61To90,
    Over90
}

public enum SortDirection
{
    [JsonStringEnumMemberName("asc")] Asc,
    [JsonStringEnumMemberName("desc")] Desc
}
