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
public record SaveLoanSubPurposeCommand(
    SaveLoanSubPurposeRequest Request,
    Guid UserId
) : IRequest<Result<string>>;
#endregion

#region --- VALIDATION ---
public class SaveLoanSubPurposeCommandValidator : AbstractValidator<SaveLoanSubPurposeCommand>
{
    public SaveLoanSubPurposeCommandValidator()
    {
        RuleFor(x => x.Request.PurposeId)
            .NotEmpty().WithMessage("Purpose is required.");

        RuleFor(x => x.Request.Description)
            .NotEmpty().WithMessage("Sub Purpose name is required.")
            .MaximumLength(200).WithMessage("Sub Purpose name cannot exceed 200 characters.");
    }
}
#endregion

#region --- HANDLER ---
internal sealed class SaveLoanSubPurposeCommandHandler(
    ILoanPurposeRepository loanPurposeRepository,
    IUnitOfWork unitOfWork)
    : IRequestHandler<SaveLoanSubPurposeCommand, Result<string>>
{
    public async Task<Result<string>> Handle(
        SaveLoanSubPurposeCommand command,
        CancellationToken cancellationToken)
    {
        var req = command.Request;
        var description = req.Description.Trim();
        var isUpdate = req.Id.HasValue && req.Id.Value != Guid.Empty;
        var exceptId = isUpdate ? req.Id : null;

        if (!await loanPurposeRepository.PurposeExistsAsync(req.PurposeId, cancellationToken))
        {
            return new ValidationError("Selected Loan Purpose does not exist.");
        }

        if (await loanPurposeRepository.SubPurposeDescriptionExistsAsync(req.PurposeId, description, exceptId, cancellationToken))
        {
            return new ValidationError($"Sub Purpose '{description}' already exists under this purpose.");
        }

        if (isUpdate)
        {
            var existing = await loanPurposeRepository.GetSubPurposeForUpdateAsync(req.Id!.Value, cancellationToken);
            if (existing is null)
            {
                return new ValidationError("Sub Purpose does not exist with the given id.");
            }

            existing.PurposeId = req.PurposeId;
            existing.Description = description;
            existing.IsActive = req.IsActive;
            existing.LastModifiedBy = command.UserId;
            existing.LastModifiedOn = DateTime.UtcNow;

            await unitOfWork.SaveChangesAsync(cancellationToken);

            return Result.Ok($"Sub Purpose '{existing.Description}' updated successfully.");
        }

        var entity = new TblLoanSubPurpose
        {
            Id = Guid.NewGuid(),
            PurposeId = req.PurposeId,
            Description = description,
            IsActive = req.IsActive,
            CreatedBy = command.UserId,
            CreatedOn = DateTime.UtcNow
        };

        await loanPurposeRepository.AddSubPurposeAsync(entity, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Ok($"Sub Purpose '{entity.Description}' saved successfully.");
    }
}
#endregion
