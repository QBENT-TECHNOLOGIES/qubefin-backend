using FluentResults;
using FluentValidation;
using MediatR;
using QubeFin.Core.Results;
using QubeFin.Loan.Application.LoanProducts.Models;
using QubeFin.Loan.Persistence.Repositories;
using QubeFin.Persistence;

namespace QubeFin.Loan.Application.LoanProducts.Commands;

#region --- COMMAND ---
public record SaveLoanLedgerMappingCommand(Guid LoanProductId, LoanLedgerMappingModel Request, Guid UserId)
    : IRequest<Result<string>>;
#endregion

#region --- VALIDATION ---
public class SaveLoanLedgerMappingCommandValidator : AbstractValidator<SaveLoanLedgerMappingCommand>
{
    public SaveLoanLedgerMappingCommandValidator()
    {
        RuleFor(x => x.LoanProductId).NotEmpty().WithMessage("Loan Product Id is required.");

        RuleFor(x => x.Request.PrincipalGlAccount.LedgerId)
            .NotNull().NotEqual(Guid.Empty).WithMessage("Principal ledger is required.");

        RuleFor(x => x.Request.InterestGlAccount.LedgerId)
            .NotNull().NotEqual(Guid.Empty).WithMessage("Interest ledger is required.");
    }
}
#endregion

#region --- HANDLER ---
internal sealed class SaveLoanLedgerMappingCommandHandler(
    ILoanProductRepository loanProductRepository,
    IUnitOfWork unitOfWork)
    : IRequestHandler<SaveLoanLedgerMappingCommand, Result<string>>
{
    public async Task<Result<string>> Handle(SaveLoanLedgerMappingCommand command, CancellationToken cancellationToken)
    {
        var m = command.Request;

        // An empty id means "not mapped" for the optional ledgers.
        static Guid? Id(LedgerSelectionModel s) => s.LedgerId is { } id && id != Guid.Empty ? id : null;

        var ids = new LoanLedgerIds(
            Id(m.PrincipalGlAccount), Id(m.InterestGlAccount), Id(m.ProcessingFeesGlAccount),
            Id(m.DocumentationGlAccount), Id(m.InsuranceGlAccount), Id(m.SgstGlAccount),
            Id(m.CgstGlAccount), Id(m.IgstGlAccount), Id(m.LoanWriteOffGlAccount),
            Id(m.LoanRecoveryGlAccount), Id(m.RoundoffGlAccount));

        var selected = ids.All().Distinct().ToList();
        var found = await loanProductRepository.GetLedgersAsync(selected, cancellationToken);
        if (found.Count != selected.Count)
        {
            return new ValidationError("One or more selected ledgers do not exist.");
        }

        var saved = await loanProductRepository.SetLedgerMappingAsync(command.LoanProductId, ids, command.UserId, cancellationToken);
        if (!saved)
        {
            return new RecordNotFoundError("Loan product not found for the given Id.");
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Ok("Loan product ledger mapping saved successfully.");
    }
}
#endregion
