using QubeFin.Persistence.Models;

namespace QubeFin.Loan.Application.LoanApplications.Models;

public class LoanApplicationSearchRequest : SearchParam
{
    public string Status { get; set; } = "Pending";
    public Guid? OrganizationUnitId { get; set; }
}

public record LoanApplicationListItem(
    Guid ApplicationId,
    string ApplicationNo,
    DateOnly ApplicationDate,
    Guid MemberId,
    string MemberName,
    string? CoApplicantName,
    Guid OrganizationUnitId,
    string? BranchName,
    string? GroupName,
    string? GroupCode,
    string ProductName,
    decimal Amount,
    string Status,
    int StageNo,
    int StageCount,
    string? StageName,
    bool CanAct);

public record LoanApplicationSearchResponse(IReadOnlyList<LoanApplicationListItem> Results, int TotalRecords);

public record LoanApplicationSummaryResponse(
    int TotalApplications,
    decimal TotalAmount,
    int InProcessCount,
    int SanctionedCount,
    int ClosedCount,
    int PendingCount,
    int SubmittedCount,
    int DisbursedCount,
    int RejectedCount);
