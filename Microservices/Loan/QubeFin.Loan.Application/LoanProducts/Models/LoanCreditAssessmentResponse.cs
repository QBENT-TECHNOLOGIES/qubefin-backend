namespace QubeFin.Loan.Application.LoanProducts.Models;

public class LoanCreditAssessmentResponse
{
    public Guid LoanProductId { get; set; }
    public string LoanProductName { get; set; } = string.Empty;
    public bool IsDefault { get; set; }
    public List<AssessmentParameterResponse> AssessmentParameters { get; set; } = [];
    public List<ScoreGroupResponse> ScoreGroups { get; set; } = [];
    public decimal? MaxOutstandingLimit { get; set; }
    public List<CeilingBandResponse> CeilingBands { get; set; } = [];
}

public class AssessmentParameterResponse
{
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Requirement { get; set; } = string.Empty;
}

public class ScoreGroupResponse
{
    public int GroupNo { get; set; }
    public string Title { get; set; } = string.Empty;
    public List<ScoreParameterResponse> Parameters { get; set; } = [];
}

public class ScoreParameterResponse
{
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string InputType { get; set; } = string.Empty;
    public List<ScoreBandResponse> Bands { get; set; } = [];
}

public class ScoreBandResponse
{
    public string Label { get; set; } = string.Empty;
    public decimal? MinValue { get; set; }
    public decimal? MaxValue { get; set; }
    public int Points { get; set; }
}

public class CeilingBandResponse
{
    public string RiskGrade { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int? MinScore { get; set; }
    public int MaxScore { get; set; }
    public int? MinEquifaxScore { get; set; }
    public int? MaxEquifaxScore { get; set; }
    public string Recommendation { get; set; } = string.Empty;
    public decimal? IncomePercent { get; set; }
    public decimal? MaxLoanCeiling { get; set; }
}
