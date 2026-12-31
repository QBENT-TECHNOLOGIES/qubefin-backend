namespace QubeFin.Persistence.Models.External;

// One row of [Global].[USP_GetCreditCheck]: the member's latest stored credit check.
public class CreditCheckResult
{
    public Guid Id { get; set; }
    public string? ConsumerFullName { get; set; }
    public int? CreditScore { get; set; }
    public string? CreditScoreVersion { get; set; }
    public int? MicrofinanceScore { get; set; }
    public int? NoOfActiveAccounts { get; set; }
    public int? NoOfPastDueAccounts { get; set; }
    public decimal? TotalOutstandingBalanceAmount { get; set; }
    public decimal? TotalMonthlyInstallmentAmount { get; set; }
    public string? ReportOrderNumber { get; set; }
    public string? ReportPdfFileName { get; set; }
    public DateTime CreatedOn { get; set; }
}
