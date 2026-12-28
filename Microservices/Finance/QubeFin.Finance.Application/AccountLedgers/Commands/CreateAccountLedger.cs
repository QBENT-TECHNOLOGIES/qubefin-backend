using FluentResults;
using FluentValidation;
using MediatR;
using QubeFin.Core.Results;
using QubeFin.Finance.Application.AccountLedgers.Models;
using QubeFin.Finance.Persistence.Repositories;
using QubeFin.Persistence;
using QubeFin.Persistence.Models.Finance;

namespace QubeFin.Finance.Application.AccountLedgers.Commands;

#region --- COMMAND ---
public record CreateAccountLedgerCommand(
    AccountLedgerRequest Request,
    Guid UserId
) : IRequest<Result<string>>;
#endregion

#region --- VALIDATION ---
public class CreateAccountLedgerCommandValidator : AbstractValidator<CreateAccountLedgerCommand>
{
    public CreateAccountLedgerCommandValidator()
    {
        RuleFor(x => x.Request.Description)
            .NotEmpty().WithMessage("Ledger description is required.")
            .MaximumLength(150).WithMessage("Ledger description cannot exceed 150 characters.");

        RuleFor(x => x.Request.Alias)
            .NotEmpty().WithMessage("Alias is required.")
            .MaximumLength(50).WithMessage("Alias cannot exceed 50 characters.");

        RuleFor(x => x.Request.Code)
            .NotEmpty().WithMessage("Ledger Code Is Required")
            .MaximumLength(50).WithMessage("Code cannot exceed 50 characters.")
            .When(x => !string.IsNullOrWhiteSpace(x.Request.Code));

        RuleFor(x => x.Request.AccGroupId)
            .NotEmpty().WithMessage("Account Group is required.");

    }
}
#endregion

#region --- HANDLER ---
internal sealed class CreateAccountLedgerCommandHandler(
    IAccountLedgerRepository repository,
    IUnitOfWork unitOfWork)
    : IRequestHandler<CreateAccountLedgerCommand, Result<string>>
{
    public async Task<Result<string>> Handle(
        CreateAccountLedgerCommand command,
        CancellationToken cancellationToken)
    {
        var req = command.Request;
        var description = req.Description.Trim();
        var alias = req.Alias.Trim().ToUpperInvariant();

        var groupCode = await repository.GetAccountGroupCodeAsync(req.AccGroupId, cancellationToken);
        if (groupCode is null)
        {
            return Result.Fail("Selected Account Group does not exist.");
        }

        if (await repository.ExistsByDescriptionAsync(description, null, cancellationToken))
        {
            return Result.Fail($"Account Ledger '{description}' already exists.");
        }

        if (await repository.ExistsByAliasAsync(alias, null, cancellationToken))
        {
            return Result.Fail($"Alias '{alias}' already exists.");
        }

        var nextSequence = await repository.GetNextCodeSequenceAsync(cancellationToken);
        
        if (await repository.ExistsByCodeAsync(req.Code, null, cancellationToken))
        {
            return Result.Fail($"Ledger Code '{req.Code}' already exists.");
        }

        var ledger = AccountLedger.Create(
            nextSequence,
            req.Code,
            description,
            alias,
            req.AccGroupId,
            req.OpeningBalance,
            req.OpeningDate,
             req.IsSystemDefined,
            command.UserId);

        await repository.AddAsync(ledger, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Ok($"Account Ledger '{ledger.Description}' created successfully.");
    }
}
#endregion
