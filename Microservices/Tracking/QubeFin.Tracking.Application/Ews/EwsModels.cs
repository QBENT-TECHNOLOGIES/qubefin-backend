using QubeFin.Persistence.Models.Tracking;
using QubeFin.Tracking.Application.Enums;

namespace QubeFin.Tracking.Application.Ews;

// The EWS part of Complete Task (multipart/form-data fields Ews.KeyIndicatorId, Ews.RecommendationId, Ews.FollowUpFrequency,
// Ews.EscalationRequired, Ews.BorrowerCondition).
// Required for an OD follow-up (OdFollowUp) only; every other task type ignores it.
// Amount recovered, next follow-up (PTP) date, comments, photo and location are the task's own fields
// (AmountCollected, PtpDate, Remarks, Photo, Latitude, Longitude). The visit date is the completion time.
// The automatic values (group, borrower, loan, status, previous follow-up, employee) and the score are worked out by the server.
public class EwsRequest
{
    public Guid? KeyIndicatorId { get; set; }
    public Guid? RecommendationId { get; set; }
    public FollowUpFrequency? FollowUpFrequency { get; set; }
    public bool? EscalationRequired { get; set; }
    public BorrowerCondition? BorrowerCondition { get; set; }
}

// Score: key indicators only (null for recommendations); the EWS score is the chosen key indicator's score
public record EwsOptionResponse(Guid Id, string Name, int? Score = null);

public record EwsRiskCategoryResponse(string Name, List<EwsOptionResponse> KeyIndicators);

public record EwsLookupsResponse(
    List<EwsRiskCategoryResponse> RiskCategories,
    List<EwsOptionResponse> Recommendations,
    List<string> FollowUpFrequencies,
    List<string> BorrowerConditions);

public record EwsBorrowerResponse(
    string? GroupName,
    string? GroupCode,
    Guid? BorrowerId,
    string? BorrowerName,
    string? BorrowerCode,
    Guid? LoanId,
    string? LoanNo,
    DateOnly? DateOfDisbursement,
    decimal? LoanAmount,
    decimal? LoanOutstanding,
    decimal? OverdueAmount,
    int DpdDays,
    string BorrowerStatus,
    DateOnly? PreviousFollowUpDate);

// The person completing the task: the responsible officer
public record EwsEmployeeResponse(Guid? Id, string? Code, string? Name, string? Designation);

public record EwsSavedResponse(
    string RiskCategory,
    Guid KeyIndicatorId,
    string KeyIndicator,
    Guid? RecommendationId,
    string? Recommendation,
    string? FollowUpFrequency,
    bool? EscalationRequired,
    string? BorrowerCondition,
    string? BorrowerStatus,
    int? DpdDays,
    decimal? LoanOutstanding,
    decimal? OverdueAmount,
    DateOnly? PreviousFollowUpDate,
    int? Score,
    DateOnly? VisitDate,
    decimal? AmountRecovered,
    DateOnly? NextFollowUpDate,
    string? Comments,
    string? PhotoUrl,
    EwsEmployeeResponse ResponsibleOfficer);

// Saved is null until the task is completed
public record EwsTaskInfoResponse(
    Guid JobId,
    Guid TaskId,
    string TaskNo,
    string Status,
    string? TargetName,
    GeoPoint? TargetLocation,
    EwsBorrowerResponse Borrower,
    EwsEmployeeResponse Employee,
    EwsSavedResponse? Saved);
