using FluentResults;
using FluentValidation;
using MediatR;
using QubeFin.Core.Results;
using QubeFin.Loan.Application.LoanPurpose.Models;
using QubeFin.Loan.Persistence.Repositories;
using QubeFin.Persistence;
using QubeFin.Persistence.Entities;

namespace QubeFin.Loan.Application.LoanPurpose.Commands;

#region --- COMMAND ---
public record SaveLoanPurposeCommand(
    SaveLoanPurposeRequest Request,
    Guid UserId
) : IRequest<Result<string>>;
#endregion

#region --- VALIDATION ---
public class SaveLoanPurposeCommandValidator : AbstractValidator<SaveLoanPurposeCommand>
{
    public SaveLoanPurposeCommandValidator()
    {
        RuleFor(x => x.Request.Description)
            .NotEmpty().WithMessage("Purpose name is required.")
            .MaximumLength(200).WithMessage("Purpose name cannot exceed 200 characters.");
    }
}
#endregion

#region --- HANDLER ---
internal sealed class SaveLoanPurposeCommandHandler(
    ILoanPurposeRepository loanPurposeRepository,
    IUnitOfWork unitOfWork)
    : IRequestHandler<SaveLoanPurposeCommand, Result<string>>
{
    public async Task<Result<string>> Handle(
        SaveLoanPurposeCommand command,
        CancellationToken cancellationToken)
    {
        var req = command.Request;
        var description = req.Description.Trim();
        var isUpdate = req.Id.HasValue && req.Id.Value != Guid.Empty;
        var exceptId = isUpdate ? req.Id : null;

        if (await loanPurposeRepository.PurposeDescriptionExistsAsync(description, exceptId, cancellationToken))
        {
            return new ValidationError($"Loan Purpose '{description}' already exists.");
        }

        if (isUpdate)
        {
            var existing = await loanPurposeRepository.GetPurposeForUpdateAsync(req.Id!.Value, cancellationToken);
            if (existing is null)
            {
                return new ValidationError("Loan Purpose does not exist with the given id.");
            }

            existing.Description = description;
            existing.IsActive = req.IsActive;
            existing.LastModifiedBy = command.UserId;
            existing.LastModifiedOn = DateTime.UtcNow;

            await unitOfWork.SaveChangesAsync(cancellationToken);

            return Result.Ok($"Loan Purpose '{existing.Description}' updated successfully.");
        }

        var entity = new TblLoanPurpose
        {
            Id = Guid.NewGuid(),
            Description = description,
            IsActive = req.IsActive,
            CreatedBy = command.UserId,
            CreatedOn = DateTime.UtcNow
        };

        await loanPurposeRepository.AddPurposeAsync(entity, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Ok($"Loan Purpose '{entity.Description}' saved successfully.");
    }
}
#endregion
