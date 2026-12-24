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
public record CreateAccountGroupCommand(AccountGroupRequest Request, Guid UserId) : IRequest<Result<string>>;
#endregion

#region --- VALIDATION ---
public class CreateAccountGroupCommandValidator : AbstractValidator<CreateAccountGroupCommand>
{
    public CreateAccountGroupCommandValidator()
    {
        RuleFor(v => v.Request).NotNull().WithMessage("Account group request is required.");
        RuleFor(v => v.Request.Name).NotEmpty().MaximumLength(50).WithMessage("Name is required (max 50 characters).");
        RuleFor(v => v.Request.Code).NotEmpty().MaximumLength(10).WithMessage("Code is required (max 10 characters).");
        RuleFor(v => v.Request.AccHeadId).NotEmpty().WithMessage("Account head is required.");
    }
}
#endregion

#region --- HANDLER ---
internal sealed class CreateAccountGroupCommandHandler(IAccountGroupRepository repository, IUnitOfWork unitOfWork)
    : IRequestHandler<CreateAccountGroupCommand, Result<string>>
{
    public async Task<Result<string>> Handle(CreateAccountGroupCommand request, CancellationToken cancellationToken)
    {
        var model = request.Request;

        if (!await repository.AccountHeadExistsAsync(model.AccHeadId, cancellationToken))
            return Result.Fail<string>(new ValidationError("Account head not found."));

        if (model.ParentId is not null && !await repository.ExistsAsync(model.ParentId.Value, cancellationToken))
            return Result.Fail<string>(new ValidationError("Parent account group not found."));

        if (await repository.CodeExistsAsync(model.Code, null, cancellationToken))
            return Result.Fail<string>(new ValidationError("Account group code already exists."));

        var codeSequence = await repository.GetNextCodeSequenceAsync(cancellationToken);
        var accountGroup = AccountGroup.Create(
            model.Name, codeSequence, model.Code, model.AccHeadId, model.ParentId, request.UserId, model.IsSystemDefined);

        await repository.AddAsync(accountGroup, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Ok("Account group created successfully.");
    }
}
#endregion
