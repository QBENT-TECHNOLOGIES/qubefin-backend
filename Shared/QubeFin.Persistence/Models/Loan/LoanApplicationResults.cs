namespace QubeFin.Persistence.Models.Loan;

// One row of [Loan].[USP_SearchLoanApplications].
public class LoanApplicationSearchResult
{
    public Guid ApplicationId { get; set; }
    public string ApplicationNo { get; set; } = null!;
    public DateOnly ApplicationDate { get; set; }
    public Guid MemberId { get; set; }
    public string MemberName { get; set; } = null!;
    public string? CoApplicantName { get; set; }
    public Guid OrganizationUnitId { get; set; }
    public string? BranchName { get; set; }
    public string? GroupName { get; set; }
    public string? GroupCode { get; set; }
    public string ProductName { get; set; } = null!;
    public decimal Amount { get; set; }
    public string Status { get; set; } = null!;
    public int StageNo { get; set; }
    public int StageCount { get; set; }
    public string? StageName { get; set; }
    public bool CanAct { get; set; }
    public int TotalRecords { get; set; }
}

// The single row of [Loan].[USP_GetLoanApplicationSummary].
public class LoanApplicationSummaryResult
{
    public int TotalApplications { get; set; }
    public decimal TotalAmount { get; set; }
    public int InProcessCount { get; set; }
    public int SanctionedCount { get; set; }
    public int ClosedCount { get; set; }
    public int PendingCount { get; set; }
    public int SubmittedCount { get; set; }
    public int DisbursedCount { get; set; }
    public int RejectedCount { get; set; }
}
