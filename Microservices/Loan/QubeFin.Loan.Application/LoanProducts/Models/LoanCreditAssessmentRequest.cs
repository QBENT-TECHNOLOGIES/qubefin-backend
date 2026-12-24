namespace QubeFin.Loan.Application.LoanProducts.Models;

public class LoanCreditAssessmentRequest
{
    public List<AssessmentParameterRequest> AssessmentParameters { get; set; } = [];
    public List<ScoreParameterRequest> ScoreParameters { get; set; } = [];
    public decimal? MaxOutstandingLimit { get; set; }
    public List<CeilingBandRequest> CeilingBands { get; set; } = [];
}

public class AssessmentParameterRequest
{
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Requirement { get; set; } = string.Empty;
}

public class ScoreParameterRequest
{
    public int GroupNo { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string InputType { get; set; } = string.Empty;
    public List<ScoreBandRequest> Bands { get; set; } = [];
}

public class ScoreBandRequest
{
    public string Label { get; set; } = string.Empty;
    public decimal? MinValue { get; set; }
    public decimal? MaxValue { get; set; }
    public int Points { get; set; }
}

public class CeilingBandRequest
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
