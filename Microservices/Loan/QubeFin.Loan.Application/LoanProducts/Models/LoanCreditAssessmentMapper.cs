using QubeFin.Loan.Persistence.Repositories;

namespace QubeFin.Loan.Application.LoanProducts.Models;

public static class LoanCreditAssessmentMapper
{
    private static readonly Dictionary<int, string> GroupTitles = new()
    {
        [1] = "Income and expenditure assessment",
        [2] = "Credit history and indebtedness assessment",
        [3] = "Well-being assessment",
    };

    public static LoanCreditAssessmentResponse ToResponse(
        Guid productId, string productName, LoanCreditAssessmentData data, bool isDefault) => new()
    {
        LoanProductId = productId,
        LoanProductName = productName,
        IsDefault = isDefault,
        AssessmentParameters = data.AssessmentParameters
            .OrderBy(p => p.SortOrder)
            .Select(p => new AssessmentParameterResponse { Code = p.Code, Name = p.Name, Requirement = p.Requirement })
            .ToList(),
        ScoreGroups = data.ScoreParameters
            .GroupBy(p => p.GroupNo)
            .OrderBy(g => g.Key)
            .Select(g => new ScoreGroupResponse
            {
                GroupNo = g.Key,
                Title = GroupTitles.GetValueOrDefault(g.Key, $"Group {g.Key}"),
                Parameters = g.OrderBy(p => p.SortOrder)
                    .Select(p => new ScoreParameterResponse
                    {
                        Code = p.Code,
                        Name = p.Name,
                        InputType = p.InputType,
                        Bands = p.Bands
                            .Select(b => new ScoreBandResponse
                            {
                                Label = b.Label,
                                MinValue = b.MinValue,
                                MaxValue = b.MaxValue,
                                Points = b.Points,
                            })
                            .ToList(),
                    })
                    .ToList(),
            })
            .ToList(),
        MaxOutstandingLimit = data.CeilingBands.Select(c => c.MaxOutstandingLimit).FirstOrDefault(v => v.HasValue),
        CeilingBands = data.CeilingBands
            .OrderBy(c => c.SortOrder)
            .Select(c => new CeilingBandResponse
            {
                RiskGrade = c.RiskGrade,
                Description = c.Description,
                MinScore = NullIfZero(c.MinScore),
                MaxScore = c.MaxScore,
                MinEquifaxScore = NullIfZero(c.MinEquifaxScore),
                MaxEquifaxScore = c.MaxEquifaxScore,
                Recommendation = c.Recommendation,
                IncomePercent = c.IncomePercent,
                MaxLoanCeiling = c.MaxLoanCeiling,
            })
            .ToList(),
    };

    public static LoanCreditAssessmentData ToData(LoanCreditAssessmentRequest request)
    {
        var parameters = request.AssessmentParameters
            .Select((p, i) => new AssessmentParameterRow(p.Code.Trim(), p.Name.Trim(), p.Requirement, i + 1))
            .ToList();

        var scores = request.ScoreParameters
            .OrderBy(p => p.GroupNo)
            .Select((p, i) => new ScoreParameterRow(
                p.GroupNo, p.Code.Trim(), p.Name.Trim(), p.InputType, i + 1,
                p.Bands.Select(b => new ScoreBandRow(b.Label.Trim(), b.MinValue, b.MaxValue, b.Points)).ToList()))
            .ToList();

        var ceilings = request.CeilingBands
            .Select((c, i) => new CeilingBandRow(
                c.RiskGrade.Trim(), c.Description.Trim(), c.MinScore ?? 0, c.MaxScore,
                c.MinEquifaxScore ?? 0, c.MaxEquifaxScore, c.Recommendation.Trim(), c.IncomePercent,
                request.MaxOutstandingLimit, c.MaxLoanCeiling, i + 1))
            .ToList();

        return new LoanCreditAssessmentData(parameters, scores, ceilings);
    }

    private static int? NullIfZero(int value) => value == 0 ? null : value;
}
