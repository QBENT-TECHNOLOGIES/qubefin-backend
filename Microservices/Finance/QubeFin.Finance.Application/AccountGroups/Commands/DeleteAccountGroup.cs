using FluentResults;
using MediatR;
using QubeFin.Core.Results;
using QubeFin.Finance.Persistence.Repositories;
using QubeFin.Persistence;

namespace QubeFin.Finance.Application.AccountGroups.Commands;

#region --- COMMAND ---
public record DeleteAccountGroupCommand(Guid Id) : IRequest<Result<string>>;
#endregion

#region --- HANDLER ---
internal sealed class DeleteAccountGroupCommandHandler(IAccountGroupRepository repository, IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteAccountGroupCommand, Result<string>>
{
    public async Task<Result<string>> Handle(DeleteAccountGroupCommand request, CancellationToken cancellationToken)
    {
        var existing = await repository.GetDomainByIdAsync(request.Id, cancellationToken);
        if (existing is null)
            return Result.Fail<string>(new RecordNotFoundError("Account group not found."));

        if (existing.IsSystemDefined)
            return Result.Fail<string>(new ValidationError("System defined account group cannot be deleted."));

        if (await repository.IsInUseAsync(request.Id, cancellationToken))
            return Result.Fail<string>(new ValidationError("Account group has child groups or ledgers and cannot be deleted."));

        await repository.DeleteAsync(request.Id, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Ok("Account group deleted successfully.");
    }
}
#endregion
