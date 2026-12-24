using FluentResults;
using FluentValidation;
using MediatR;
using QubeFin.Core.Results;
using QubeFin.Loan.Application.LoanProducts.Models;
using QubeFin.Loan.Persistence.Repositories;
using QubeFin.Persistence;

namespace QubeFin.Loan.Application.LoanProducts.Commands;

#region --- COMMAND ---
public record SaveLoanCreditAssessmentCommand(Guid LoanProductId, LoanCreditAssessmentRequest Request, Guid UserId)
    : IRequest<Result<string>>;
#endregion

#region --- VALIDATION ---
public class SaveLoanCreditAssessmentCommandValidator : AbstractValidator<SaveLoanCreditAssessmentCommand>
{
    public SaveLoanCreditAssessmentCommandValidator()
    {
        RuleFor(x => x.LoanProductId).NotEmpty().WithMessage("Loan Product Id is required.");
        RuleFor(x => x.Request).NotNull().WithMessage("Request body is required.");

        When(x => x.Request is not null, () =>
        {
            RuleFor(x => x.Request.AssessmentParameters)
                .NotEmpty().WithMessage("At least one assessment parameter is required.")
                .Must(list => AreUnique(list.Select(p => p.Code)))
                .WithMessage("Assessment parameter codes must be unique.");
            RuleForEach(x => x.Request.AssessmentParameters).SetValidator(new AssessmentParameterRequestValidator());

            RuleFor(x => x.Request.ScoreParameters)
                .NotEmpty().WithMessage("At least one score parameter is required.")
                .Must(list => AreUnique(list.Select(p => p.Code)))
                .WithMessage("Score parameter codes must be unique.");
            RuleForEach(x => x.Request.ScoreParameters).SetValidator(new ScoreParameterRequestValidator());

            RuleFor(x => x.Request.MaxOutstandingLimit)
                .GreaterThanOrEqualTo(0).WithMessage("Maximum outstanding loans cannot be negative.")
                .PrecisionScale(18, 2, false).WithMessage("Maximum outstanding loans can have at most 16 digits and 2 decimals.")
                .When(x => x.Request.MaxOutstandingLimit.HasValue);

            RuleFor(x => x.Request.CeilingBands)
                .NotEmpty().WithMessage("At least one risk grade is required.")
                .Must(list => AreUnique(list.Select(c => c.RiskGrade)))
                .WithMessage("Risk grades must be unique.")
                .Must(HaveSeparateScoreRanges)
                .WithMessage("Score ranges of the risk grades cannot overlap.");
            RuleForEach(x => x.Request.CeilingBands).SetValidator(new CeilingBandRequestValidator());
        });
    }

    internal static bool AreUnique(IEnumerable<string> values)
    {
        var list = values.Select(v => (v ?? string.Empty).Trim().ToUpperInvariant()).ToList();
        return list.Distinct().Count() == list.Count;
    }

    private static bool HaveSeparateScoreRanges(List<CeilingBandRequest> bands)
    {
        var ranges = bands.Select(b => (Min: b.MinScore ?? 0, Max: b.MaxScore)).OrderBy(r => r.Min).ToList();
        for (var i = 1; i < ranges.Count; i++)
        {
            if (ranges[i].Min <= ranges[i - 1].Max)
            {
                return false;
            }
        }

        return true;
    }
}

public class AssessmentParameterRequestValidator : AbstractValidator<AssessmentParameterRequest>
{
    public AssessmentParameterRequestValidator()
    {
        RuleFor(x => x.Code)
            .NotEmpty().WithMessage("Assessment parameter code is required.")
            .MaximumLength(50).WithMessage("Assessment parameter code cannot exceed 50 characters.")
            .Matches("^[A-Z0-9_]+$").WithMessage("Assessment parameter code can only have capital letters, digits and underscores.");

        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Assessment parameter name is required.")
            .MaximumLength(100).WithMessage("Assessment parameter name cannot exceed 100 characters.");

        RuleFor(x => x.Requirement)
            .Must(r => r is "R" or "O" or "N")
            .WithMessage("Requirement must be R (Required), O (Optional) or N (Not required).");
    }
}

public class ScoreParameterRequestValidator : AbstractValidator<ScoreParameterRequest>
{
    private const int MaxAnswers = 5;

    public ScoreParameterRequestValidator()
    {
        RuleFor(x => x.GroupNo).InclusiveBetween(1, 9).WithMessage("Score group number must be between 1 and 9.");

        RuleFor(x => x.Code)
            .NotEmpty().WithMessage("Score parameter code is required.")
            .MaximumLength(50).WithMessage("Score parameter code cannot exceed 50 characters.")
            .Matches("^[A-Z0-9_]+$").WithMessage("Score parameter code can only have capital letters, digits and underscores.");

        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Score parameter name is required.")
            .MaximumLength(150).WithMessage("Score parameter name cannot exceed 150 characters.");

        RuleFor(x => x.InputType)
            .Must(t => t is "Number" or "Option")
            .WithMessage("Input type must be Number or Option.");

        RuleFor(x => x.Bands)
            .NotEmpty().WithMessage("Each score parameter needs at least one answer.")
            .Must(bands => bands.Count <= MaxAnswers).WithMessage($"A score parameter can have at most {MaxAnswers} answers.")
            .Must(bands => SaveLoanCreditAssessmentCommandValidator.AreUnique(bands.Select(b => b.Label)))
            .WithMessage("Answers of a score parameter must be different.");

        RuleForEach(x => x.Bands).SetValidator(new ScoreBandRequestValidator());

        RuleFor(x => x.Bands)
            .Must(bands => bands.All(b => b.MinValue.HasValue || b.MaxValue.HasValue))
            .WithMessage("Each answer of a Number parameter needs a lowest or a highest value.")
            .When(x => x.InputType == "Number");

        RuleFor(x => x.Bands)
            .Must(bands => bands.All(b => !b.MinValue.HasValue && !b.MaxValue.HasValue))
            .WithMessage("Answers of an Option parameter cannot have a value range.")
            .When(x => x.InputType == "Option");
    }
}

public class ScoreBandRequestValidator : AbstractValidator<ScoreBandRequest>
{
    public ScoreBandRequestValidator()
    {
        RuleFor(x => x.Label)
            .NotEmpty().WithMessage("Answer label is required.")
            .MaximumLength(100).WithMessage("Answer label cannot exceed 100 characters.");

        RuleFor(x => x.Points).InclusiveBetween(0, 100).WithMessage("Points must be between 0 and 100.");

        RuleFor(x => x)
            .Must(x => x.MinValue <= x.MaxValue)
            .When(x => x.MinValue.HasValue && x.MaxValue.HasValue)
            .WithMessage("The lowest value of an answer cannot be above its highest value.");
    }
}

public class CeilingBandRequestValidator : AbstractValidator<CeilingBandRequest>
{
    public CeilingBandRequestValidator()
    {
        RuleFor(x => x.RiskGrade)
            .NotEmpty().WithMessage("Risk grade is required.")
            .MaximumLength(5).WithMessage("Risk grade cannot exceed 5 characters.")
            .Matches("^[A-Z]+$").WithMessage("Risk grade can only have capital letters.");

        RuleFor(x => x.Description)
            .NotEmpty().WithMessage("Risk grade description is required.")
            .MaximumLength(50).WithMessage("Risk grade description cannot exceed 50 characters.");

        RuleFor(x => x.Recommendation)
            .NotEmpty().WithMessage("Decision is required.")
            .MaximumLength(50).WithMessage("Decision cannot exceed 50 characters.");

        RuleFor(x => x.MinScore).InclusiveBetween(0, 100).When(x => x.MinScore.HasValue)
            .WithMessage("Lowest score must be between 0 and 100.");
        RuleFor(x => x.MaxScore).InclusiveBetween(0, 100).WithMessage("Highest score must be between 0 and 100.");
        RuleFor(x => x.MaxScore).GreaterThanOrEqualTo(x => x.MinScore!.Value).When(x => x.MinScore.HasValue)
            .WithMessage("Highest score cannot be below the lowest score.");

        RuleFor(x => x.MinEquifaxScore).InclusiveBetween(0, 1000).When(x => x.MinEquifaxScore.HasValue)
            .WithMessage("Lowest Equifax score must be between 0 and 1000.");
        RuleFor(x => x.MaxEquifaxScore).InclusiveBetween(0, 1000).When(x => x.MaxEquifaxScore.HasValue)
            .WithMessage("Highest Equifax score must be between 0 and 1000.");
        RuleFor(x => x.MaxEquifaxScore).GreaterThanOrEqualTo(x => x.MinEquifaxScore!.Value)
            .When(x => x.MinEquifaxScore.HasValue && x.MaxEquifaxScore.HasValue)
            .WithMessage("Highest Equifax score cannot be below the lowest Equifax score.");

        RuleFor(x => x.IncomePercent)
            .InclusiveBetween(0, 100).WithMessage("Percent of income must be between 0 and 100.")
            .PrecisionScale(5, 2, false).WithMessage("Percent of income can have at most 2 decimals.")
            .When(x => x.IncomePercent.HasValue);

        RuleFor(x => x.MaxLoanCeiling)
            .GreaterThanOrEqualTo(0).WithMessage("Loan ceiling cannot be negative.")
            .PrecisionScale(18, 2, false).WithMessage("Loan ceiling can have at most 16 digits and 2 decimals.")
            .When(x => x.MaxLoanCeiling.HasValue);

        RuleFor(x => x)
            .Must(x => x.IncomePercent.HasValue == x.MaxLoanCeiling.HasValue)
            .WithMessage("Percent of income and loan ceiling must both be given, or both be left empty for a grade that gets no loan.");
    }
}
#endregion

#region --- HANDLER ---
internal sealed class SaveLoanCreditAssessmentCommandHandler(
    ILoanCreditAssessmentRepository loanCreditAssessmentRepository,
    IUnitOfWork unitOfWork)
    : IRequestHandler<SaveLoanCreditAssessmentCommand, Result<string>>
{
    public async Task<Result<string>> Handle(SaveLoanCreditAssessmentCommand command, CancellationToken cancellationToken)
    {
        var data = LoanCreditAssessmentMapper.ToData(command.Request);

        var saved = await loanCreditAssessmentRepository.SetAsync(command.LoanProductId, data, command.UserId, cancellationToken);
        if (!saved)
        {
            return new RecordNotFoundError("Loan product not found for the given Id.");
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Ok("Loan product credit assessment saved successfully.");
    }
}
#endregion
