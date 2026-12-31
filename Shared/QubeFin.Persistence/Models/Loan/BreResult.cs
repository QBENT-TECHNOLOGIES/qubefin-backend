namespace QubeFin.Persistence.Models.Loan;

// The 3 result sets of [Loan].[USP_GetBreResult]: summary, rules and the Part K score.
public class BreResult
{
    public Guid MemberId { get; set; }
    public Guid LoanApplicationId { get; set; }
    public Guid LoanProductId { get; set; }
    public string LoanProductName { get; set; } = string.Empty;
    public string Decision { get; set; } = string.Empty;
    public string? ReferenceNo { get; set; }
    public DateTime ComputedOn { get; set; }
    public int? Score { get; set; }
    public int? MaxScore { get; set; }
    public bool ScorePending { get; set; }
    public int? EquifaxScore { get; set; }
    public string? RiskGrade { get; set; }
    public string? GradeDescription { get; set; }
    public string? Recommendation { get; set; }
    public decimal? IncomePercent { get; set; }
    public decimal? MaxOutstandingLimit { get; set; }
    public decimal? MaxLoanCeiling { get; set; }
    public decimal? RequestedAmount { get; set; }
    public decimal? EligibleAmount { get; set; }
    public decimal? RecommendedAmount { get; set; }
    public int HardStopCount { get; set; }
    public int ReferCount { get; set; }
    public int HoldCount { get; set; }
    public int PendingCount { get; set; }
    public int PassedCount { get; set; }
    public int WarningCount { get; set; }
    public int FailedCount { get; set; }
    public List<BreRule> Rules { get; set; } = [];
    public List<BreScoreItem> ScoreDetails { get; set; } = [];
}

public class BreRule
{
    public string RuleCode { get; set; } = string.Empty;
    public string RuleName { get; set; } = string.Empty;
    public string? Condition { get; set; }
    public string? ActualValue { get; set; }
    public string Result { get; set; } = string.Empty;   // PASS, FAIL, PENDING, NA
    public string Action { get; set; } = string.Empty;   // Hard Stop, Reject/Refer, Hold
}

public class BreScoreItem
{
    public int GroupNo { get; set; }
    public string ParameterCode { get; set; } = string.Empty;
    public string ParameterName { get; set; } = string.Empty;
    public string? Answer { get; set; }
    public string? BandLabel { get; set; }
    public int? Points { get; set; }
    public int? MaxPoints { get; set; }
    public string Status { get; set; } = string.Empty;   // SCORED, PENDING, NO MATCHING BAND
}
