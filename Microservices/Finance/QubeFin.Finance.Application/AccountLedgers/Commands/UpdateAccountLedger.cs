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
public record UpdateAccountLedgerCommand(
    Guid Id,
    AccountLedgerRequest Request,
    Guid UserId
) : IRequest<Result<string>>;
#endregion

#region --- VALIDATION ---
public class UpdateAccountLedgerCommandValidator : AbstractValidator<UpdateAccountLedgerCommand>
{
    public UpdateAccountLedgerCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty().WithMessage("Account Ledger Id is required.");

        RuleFor(x => x.Request.Description)
            .NotEmpty().WithMessage("Ledger description is required.")
            .MaximumLength(150).WithMessage("Ledger description cannot exceed 150 characters.");

        RuleFor(x => x.Request.Alias)
            .NotEmpty().WithMessage("Alias is required.")
            .MaximumLength(50).WithMessage("Alias cannot exceed 50 characters.");

        RuleFor(x => x.Request.Code)
            .MaximumLength(50).WithMessage("Code cannot exceed 50 characters.")
            .When(x => !string.IsNullOrWhiteSpace(x.Request.Code));

        RuleFor(x => x.Request.AccGroupId)
            .NotEmpty().WithMessage("Account Group is required.");

    }
}
#endregion

#region --- HANDLER ---
internal sealed class UpdateAccountLedgerCommandHandler(
    IAccountLedgerRepository repository,
    IUnitOfWork unitOfWork)
    : IRequestHandler<UpdateAccountLedgerCommand, Result<string>>
{
    public async Task<Result<string>> Handle(
        UpdateAccountLedgerCommand command,
        CancellationToken cancellationToken)
    {
        var req = command.Request;

        var existing = await repository.GetByIdAsync(command.Id, cancellationToken);
        if (existing is null)
        {
            return Result.Fail("Account Ledger does not exist with the given id.");
        }

        var groupCode = await repository.GetAccountGroupCodeAsync(req.AccGroupId, cancellationToken);
        if (groupCode is null)
        {
            return Result.Fail("Selected Account Group does not exist.");
        }

        var description = req.Description.Trim();
        var alias = req.Alias.Trim().ToUpperInvariant();
        var code = string.IsNullOrWhiteSpace(req.Code)
            ? existing.Code
            : req.Code.Trim().ToUpperInvariant();

        if (await repository.ExistsByDescriptionAsync(description, command.Id, cancellationToken))
        {
            return Result.Fail($"Account Ledger '{description}' already exists.");
        }

        if (await repository.ExistsByAliasAsync(alias, command.Id, cancellationToken))
        {
            return Result.Fail($"Alias '{alias}' already exists.");
        }

        if (await repository.ExistsByCodeAsync(code, command.Id, cancellationToken))
        {
            return Result.Fail($"Ledger Code '{code}' already exists.");
        }

        var updated = AccountLedger.ForUpdate(
            command.Id,
            code,
            description,
            alias,
            req.AccGroupId,
            req.OpeningBalance,
            req.OpeningDate,
            req.IsSystemDefined,
            command.UserId);

        await repository.UpdateAsync(updated, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Ok($"Account Ledger '{updated.Description}' updated successfully.");

    }
}
#endregion
