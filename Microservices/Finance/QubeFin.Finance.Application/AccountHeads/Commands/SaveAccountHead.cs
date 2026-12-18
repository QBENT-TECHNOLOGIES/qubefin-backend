using FluentResults;
using FluentValidation;
using MediatR;
using QubeFin.Core.Results;
using QubeFin.Finance.Application.AccountHeads.Models;
using QubeFin.Finance.Persistence.Repositories;
using QubeFin.Persistence;
using QubeFin.Persistence.Entities;

namespace QubeFin.Finance.Application.AccountHeads.Commands;

#region --- COMMAND ---
public record SaveAccountHeadCommand(AccountHeadRequest Request, Guid UserId) : IRequest<Result<string>>;
#endregion

#region --- VALIDATION ---
public class SaveAccountHeadCommandValidator : AbstractValidator<SaveAccountHeadCommand>
{
    public SaveAccountHeadCommandValidator()
    {
        RuleFor(v => v.Request.Name).NotEmpty().MaximumLength(50).WithMessage("Name is required (max 50 characters).");
    }
}
#endregion

#region --- HANDLER ---
internal sealed class SaveAccountHeadCommandHandler(IAccountHeadRepository repository, IUnitOfWork unitOfWork)
    : IRequestHandler<SaveAccountHeadCommand, Result<string>>
{
    public async Task<Result<string>> Handle(SaveAccountHeadCommand command, CancellationToken cancellationToken)
    {
        var model = command.Request;
        var name = model.Name.Trim();
        var isUpdate = model.Id.HasValue && model.Id.Value != Guid.Empty;

        if (await repository.NameExistsAsync(name, isUpdate ? model.Id : null, cancellationToken))
            return Result.Fail<string>(new ValidationError("Account head name already exists."));

        if (isUpdate)
        {
            var entity = await repository.GetForUpdateAsync(model.Id!.Value, cancellationToken);
            if (entity is null)
                return Result.Fail<string>(new RecordNotFoundError("Account head not found."));

            if (entity.IsSystemDefined)
                return Result.Fail<string>(new ValidationError("System defined account head cannot be modified."));

            entity.Name = name;
            entity.LastModifiedBy = command.UserId;
            entity.LastModifiedOn = DateTime.Now;
        }
        else
        {
            await repository.AddAsync(new TblAccountHead
            {
                Id = Guid.NewGuid(),
                Name = name,
                IsSystemDefined = false,
                CreatedBy = command.UserId,
                CreatedOn = DateTime.Now
            }, cancellationToken);
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Ok(isUpdate ? "Account head updated successfully." : "Account head created successfully.");
    }
}
#endregion
