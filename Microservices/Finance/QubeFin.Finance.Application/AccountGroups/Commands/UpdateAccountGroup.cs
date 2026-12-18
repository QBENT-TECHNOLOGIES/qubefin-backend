using FluentResults;
using FluentValidation;
using MediatR;
using QubeFin.Core.Results;
using QubeFin.Finance.Application.AccountGroups.Models;
using QubeFin.Finance.Persistence.Repositories;
using QubeFin.Persistence;
using QubeFin.Persistence.Models.Finance;

namespace QubeFin.Finance.Application.AccountGroups.Commands;

#region --- COMMAND ---
public record UpdateAccountGroupCommand(AccountGroupRequest Request, Guid UserId) : IRequest<Result<string>>;
#endregion

#region --- VALIDATION ---
public class UpdateAccountGroupCommandValidator : AbstractValidator<UpdateAccountGroupCommand>
{
    public UpdateAccountGroupCommandValidator()
    {
        RuleFor(v => v.Request).NotNull().WithMessage("Account group request is required.");
        RuleFor(v => v.Request.Id).NotEmpty().WithMessage("Account group id is required.");
        RuleFor(v => v.Request.Name).NotEmpty().MaximumLength(50).WithMessage("Name is required (max 50 characters).");
        RuleFor(v => v.Request.Code).NotEmpty().MaximumLength(10).WithMessage("Code is required (max 10 characters).");
        RuleFor(v => v.Request.AccHeadId).NotEmpty().WithMessage("Account head is required.");
    }
}
#endregion

#region --- HANDLER ---
internal sealed class UpdateAccountGroupCommandHandler(IAccountGroupRepository repository, IUnitOfWork unitOfWork)
    : IRequestHandler<UpdateAccountGroupCommand, Result<string>>
{
    public async Task<Result<string>> Handle(UpdateAccountGroupCommand request, CancellationToken cancellationToken)
    {
        var model = request.Request;

        var existing = await repository.GetDomainByIdAsync(model.Id, cancellationToken);
        if (existing is null)
            return Result.Fail<string>(new RecordNotFoundError("Account group not found."));

        if (existing.IsSystemDefined)
            return Result.Fail<string>(new ValidationError("System defined account group cannot be modified."));

        if (!await repository.AccountHeadExistsAsync(model.AccHeadId, cancellationToken))
            return Result.Fail<string>(new ValidationError("Account head not found."));

        if (model.ParentId == model.Id)
            return Result.Fail<string>(new ValidationError("Account group cannot be its own parent."));

        if (model.ParentId is not null && !await repository.ExistsAsync(model.ParentId.Value, cancellationToken))
            return Result.Fail<string>(new ValidationError("Parent account group not found."));

        if (await repository.CodeExistsAsync(model.Code, model.Id, cancellationToken))
            return Result.Fail<string>(new ValidationError("Account group code already exists."));

        var accountGroup = AccountGroup.ForUpdate(model.Id, model.Name, model.Code, model.AccHeadId, model.ParentId, request.UserId);

        await repository.UpdateAsync(accountGroup, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Ok("Account group updated successfully.");
    }
}
#endregion
