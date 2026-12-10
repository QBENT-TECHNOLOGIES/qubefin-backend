namespace QubeFin.Persistence.Models.Tracking;

// Tracking.USP_GetEwsMasters: one Key Indicator (with its Risk Category) or Recommendation
public class EwsMasterResult
{
    public Guid Id { get; set; }
    public string ItemType { get; set; } = null!;
    public string? RiskCategory { get; set; }
    public string Name { get; set; } = null!;
    public int? Score { get; set; }
}

// Tracking.USP_GetEwsTaskInfo: the automatic EWS values of an OD follow-up task. Loan columns are null when no open loan is found.
public class EwsTaskInfoResult
{
    public Guid TaskId { get; set; }
    public Guid JobId { get; set; }
    public string TaskNo { get; set; } = null!;
    public string TaskType { get; set; } = null!;
    public string TaskStatus { get; set; } = null!;
    public string? TargetName { get; set; }
    public double? TargetLatitude { get; set; }
    public double? TargetLongitude { get; set; }
    public Guid BranchId { get; set; }
    public Guid AssigneeId { get; set; }
    public string? GroupName { get; set; }
    public string? GroupCode { get; set; }
    public string? BorrowerName { get; set; }
    public Guid? BorrowerId { get; set; }
    public string? BorrowerCode { get; set; }
    public Guid? LoanId { get; set; }
    public string? LoanNo { get; set; }
    public DateOnly? DisbursementDate { get; set; }
    public decimal? LoanAmount { get; set; }
    public decimal? LoanOutstanding { get; set; }
    public decimal? OverdueAmount { get; set; }
    public int DpdDays { get; set; }
    public string BorrowerStatus { get; set; } = null!;
    public DateOnly? PreviousFollowUpDate { get; set; }
    public Guid? EmployeeId { get; set; }
    public string? EmployeeCode { get; set; }
    public string? EmployeeName { get; set; }
    public string? Designation { get; set; }
}

// Tracking.USP_GetEwsTaskResult: the EWS saved with a completed task. The responsible officer is who completed the task.
public class EwsSavedResult
{
    public Guid TaskId { get; set; }
    public string TaskNo { get; set; } = null!;
    public string RiskCategory { get; set; } = null!;
    public Guid KeyIndicatorId { get; set; }
    public string KeyIndicator { get; set; } = null!;
    public Guid? RecommendationId { get; set; }
    public string? Recommendation { get; set; }
    public string? FollowUpFrequency { get; set; }
    public bool? EscalationRequired { get; set; }
    public string? BorrowerCondition { get; set; }
    public Guid? LoanId { get; set; }
    public string? LoanNo { get; set; }
    public string? BorrowerStatus { get; set; }
    public int? DpdDays { get; set; }
    public decimal? LoanOutstanding { get; set; }
    public decimal? OverdueAmount { get; set; }
    public DateOnly? PreviousFollowUpDate { get; set; }
    public int? StatusScore { get; set; }
    public int? IndicatorScore { get; set; }
    public int? Score { get; set; }
    public DateOnly? VisitDate { get; set; }
    public decimal? AmountRecovered { get; set; }
    public DateOnly? NextFollowUpDate { get; set; }
    public string? Comments { get; set; }
    public string? PhotoUrl { get; set; }
    public Guid? ResponsibleOfficerId { get; set; }
    public string? ResponsibleOfficerCode { get; set; }
    public string? ResponsibleOfficerName { get; set; }
    public string? ResponsibleOfficerDesignation { get; set; }
}
