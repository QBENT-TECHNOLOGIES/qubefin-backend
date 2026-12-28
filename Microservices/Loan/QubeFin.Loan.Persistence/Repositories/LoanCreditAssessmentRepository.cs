using Microsoft.EntityFrameworkCore;
using QubeFin.Persistence;
using QubeFin.Persistence.Entities;

namespace QubeFin.Loan.Persistence.Repositories;

#region --- READ RECORDS ---
public record AssessmentParameterRow(string Code, string Name, string Requirement, int SortOrder);

public record ScoreBandRow(string Label, decimal? MinValue, decimal? MaxValue, int Points);

public record ScoreParameterRow(
    int GroupNo,
    string Code,
    string Name,
    string InputType,
    int SortOrder,
    IReadOnlyList<ScoreBandRow> Bands);

public record CeilingBandRow(
    string RiskGrade,
    string Description,
    int MinScore,
    int MaxScore,
    int MinEquifaxScore,
    int? MaxEquifaxScore,
    string Recommendation,
    decimal? IncomePercent,
    decimal? MaxOutstandingLimit,
    decimal? MaxLoanCeiling,
    int SortOrder);

public record LoanCreditAssessmentData(
    IReadOnlyList<AssessmentParameterRow> AssessmentParameters,
    IReadOnlyList<ScoreParameterRow> ScoreParameters,
    IReadOnlyList<CeilingBandRow> CeilingBands);

public record LoanCreditAssessmentRow(Guid ProductId, string ProductName, LoanCreditAssessmentData Data);
#endregion

public interface ILoanCreditAssessmentRepository
{
    #region --- QUERIES ---
    Task<LoanCreditAssessmentRow?> GetAsync(Guid loanProductId, CancellationToken cancellationToken = default);
    #endregion

    #region --- COMMANDS ---
    Task<bool> SetAsync(Guid loanProductId, LoanCreditAssessmentData data, Guid userId, CancellationToken cancellationToken = default);
    #endregion
}

public class LoanCreditAssessmentRepository(QubeFinDataContext context) : ILoanCreditAssessmentRepository
{
    #region --- QUERIES ---
    public async Task<LoanCreditAssessmentRow?> GetAsync(Guid loanProductId, CancellationToken cancellationToken = default)
    {
        var product = await context.TblLoanProducts
            .AsNoTracking()
            .Where(p => p.Id == loanProductId)
            .Select(p => new { p.Id, p.Name })
            .FirstOrDefaultAsync(cancellationToken);

        if (product is null)
        {
            return null;
        }

        var assessmentParameters = await context.TblLoanProductAssessmentParameters
            .AsNoTracking()
            .Where(p => p.LoanProductId == loanProductId)
            .OrderBy(p => p.SortOrder)
            .Select(p => new AssessmentParameterRow(p.ParameterCode, p.ParameterName, p.Requirement, p.SortOrder))
            .ToListAsync(cancellationToken);

        var scoreParameters = await context.TblLoanProductScoreParameters
            .AsNoTracking()
            .Where(p => p.LoanProductId == loanProductId)
            .OrderBy(p => p.SortOrder)
            .Select(p => new ScoreParameterRow(
                p.GroupNo,
                p.ParameterCode,
                p.ParameterName,
                p.InputType,
                p.SortOrder,
                p.TblLoanProductScoreBands
                    .OrderBy(b => b.SortOrder)
                    .Select(b => new ScoreBandRow(b.Label, b.MinValue, b.MaxValue, b.Points))
                    .ToList()))
            .ToListAsync(cancellationToken);

        var ceilingBands = await context.TblLoanProductCeilingBands
            .AsNoTracking()
            .Where(c => c.LoanProductId == loanProductId)
            .OrderBy(c => c.SortOrder)
            .Select(c => new CeilingBandRow(
                c.RiskGrade,
                c.GradeDescription,
                c.MinScore,
                c.MaxScore,
                c.MinEquifaxScore,
                c.MaxEquifaxScore,
                c.Recommendation,
                c.IncomePercent,
                c.MaxOutstandingLimit,
                c.MaxLoanCeiling,
                c.SortOrder))
            .ToListAsync(cancellationToken);

        return new LoanCreditAssessmentRow(
            product.Id,
            product.Name,
            new LoanCreditAssessmentData(assessmentParameters, scoreParameters, ceilingBands));
    }
    #endregion

    #region --- COMMANDS ---
    public async Task<bool> SetAsync(Guid loanProductId, LoanCreditAssessmentData data, Guid userId, CancellationToken cancellationToken = default)
    {
        var productExists = await context.TblLoanProducts
            .AsNoTracking()
            .AnyAsync(p => p.Id == loanProductId, cancellationToken);

        if (!productExists)
        {
            return false;
        }

        var now = DateTime.Now;

        await SetAssessmentParametersAsync(loanProductId, data.AssessmentParameters, userId, now, cancellationToken);
        await SetScoreParametersAsync(loanProductId, data.ScoreParameters, userId, now, cancellationToken);
        await SetCeilingBandsAsync(loanProductId, data.CeilingBands, userId, now, cancellationToken);

        return true;
    }

    private async Task SetAssessmentParametersAsync(
        Guid loanProductId,
        IReadOnlyList<AssessmentParameterRow> rows,
        Guid userId,
        DateTime now,
        CancellationToken cancellationToken)
    {
        var existing = await context.TblLoanProductAssessmentParameters
            .Where(p => p.LoanProductId == loanProductId)
            .ToListAsync(cancellationToken);

        var incomingCodes = rows.Select(r => r.Code).ToHashSet(StringComparer.OrdinalIgnoreCase);
        context.TblLoanProductAssessmentParameters.RemoveRange(existing.Where(p => !incomingCodes.Contains(p.ParameterCode)));

        foreach (var row in rows)
        {
            var parameter = existing.FirstOrDefault(p => string.Equals(p.ParameterCode, row.Code, StringComparison.OrdinalIgnoreCase));
            if (parameter is null)
            {
                await context.TblLoanProductAssessmentParameters.AddAsync(new TblLoanProductAssessmentParameter
                {
                    Id = Guid.NewGuid(),
                    LoanProductId = loanProductId,
                    ParameterCode = row.Code,
                    ParameterName = row.Name,
                    Requirement = row.Requirement,
                    SortOrder = row.SortOrder,
                    CreatedBy = userId,
                    CreatedOn = now,
                }, cancellationToken);
                continue;
            }

            parameter.ParameterName = row.Name;
            parameter.Requirement = row.Requirement;
            parameter.SortOrder = row.SortOrder;
            parameter.LastModifiedBy = userId;
            parameter.LastModifiedOn = now;
        }
    }

    private async Task SetScoreParametersAsync(
        Guid loanProductId,
        IReadOnlyList<ScoreParameterRow> rows,
        Guid userId,
        DateTime now,
        CancellationToken cancellationToken)
    {
        var existing = await context.TblLoanProductScoreParameters
            .Include(p => p.TblLoanProductScoreBands)
            .Where(p => p.LoanProductId == loanProductId)
            .ToListAsync(cancellationToken);

        var incomingCodes = rows.Select(r => r.Code).ToHashSet(StringComparer.OrdinalIgnoreCase);
        var removed = existing.Where(p => !incomingCodes.Contains(p.ParameterCode)).ToList();
        context.TblLoanProductScoreBands.RemoveRange(removed.SelectMany(p => p.TblLoanProductScoreBands));
        context.TblLoanProductScoreParameters.RemoveRange(removed);

        foreach (var row in rows)
        {
            var parameter = existing.FirstOrDefault(p => string.Equals(p.ParameterCode, row.Code, StringComparison.OrdinalIgnoreCase));
            if (parameter is null)
            {
                parameter = new TblLoanProductScoreParameter
                {
                    Id = Guid.NewGuid(),
                    LoanProductId = loanProductId,
                    ParameterCode = row.Code,
                    CreatedBy = userId,
                    CreatedOn = now,
                };
                await context.TblLoanProductScoreParameters.AddAsync(parameter, cancellationToken);
            }
            else
            {
                parameter.LastModifiedBy = userId;
                parameter.LastModifiedOn = now;
                context.TblLoanProductScoreBands.RemoveRange(parameter.TblLoanProductScoreBands);
            }

            parameter.GroupNo = row.GroupNo;
            parameter.ParameterName = row.Name;
            parameter.InputType = row.InputType;
            parameter.SortOrder = row.SortOrder;

            await context.TblLoanProductScoreBands.AddRangeAsync(
                row.Bands.Select((band, index) => new TblLoanProductScoreBand
                {
                    Id = Guid.NewGuid(),
                    ScoreParameterId = parameter.Id,
                    Label = band.Label,
                    MinValue = band.MinValue,
                    MaxValue = band.MaxValue,
                    Points = band.Points,
                    SortOrder = index + 1,
                }),
                cancellationToken);
        }
    }

    private async Task SetCeilingBandsAsync(
        Guid loanProductId,
        IReadOnlyList<CeilingBandRow> rows,
        Guid userId,
        DateTime now,
        CancellationToken cancellationToken)
    {
        var existing = await context.TblLoanProductCeilingBands
            .Where(c => c.LoanProductId == loanProductId)
            .ToListAsync(cancellationToken);

        var incomingGrades = rows.Select(r => r.RiskGrade).ToHashSet(StringComparer.OrdinalIgnoreCase);
        context.TblLoanProductCeilingBands.RemoveRange(existing.Where(c => !incomingGrades.Contains(c.RiskGrade)));

        foreach (var row in rows)
        {
            var band = existing.FirstOrDefault(c => string.Equals(c.RiskGrade, row.RiskGrade, StringComparison.OrdinalIgnoreCase));
            if (band is null)
            {
                band = new TblLoanProductCeilingBand
                {
                    Id = Guid.NewGuid(),
                    LoanProductId = loanProductId,
                    RiskGrade = row.RiskGrade,
                    CreatedBy = userId,
                    CreatedOn = now,
                };
                await context.TblLoanProductCeilingBands.AddAsync(band, cancellationToken);
            }
            else
            {
                band.LastModifiedBy = userId;
                band.LastModifiedOn = now;
            }

            band.GradeDescription = row.Description;
            band.MinScore = row.MinScore;
            band.MaxScore = row.MaxScore;
            band.MinEquifaxScore = row.MinEquifaxScore;
            band.MaxEquifaxScore = row.MaxEquifaxScore;
            band.Recommendation = row.Recommendation;
            band.IncomePercent = row.IncomePercent;
            band.MaxOutstandingLimit = row.MaxOutstandingLimit;
            band.MaxLoanCeiling = row.MaxLoanCeiling;
            band.SortOrder = row.SortOrder;
        }
    }
    #endregion
}
