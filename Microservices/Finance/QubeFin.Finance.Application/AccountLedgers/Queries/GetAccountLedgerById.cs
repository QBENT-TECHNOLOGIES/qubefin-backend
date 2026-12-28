using FluentResults;
using MediatR;
using QubeFin.Core.Results;
using QubeFin.Finance.Persistence.Repositories;

namespace QubeFin.Finance.Application.AccountLedgers.Queries;

#region --- QUERY ---
public record GetAccountLedgerByIdQuery(Guid Id) : IRequest<Result<AccountLedgerRow>>;
#endregion

#region --- HANDLER ---
internal sealed class GetAccountLedgerByIdQueryHandler(IAccountLedgerRepository repository)
    : IRequestHandler<GetAccountLedgerByIdQuery, Result<AccountLedgerRow>>
{
    public async Task<Result<AccountLedgerRow>> Handle(
        GetAccountLedgerByIdQuery request,
        CancellationToken cancellationToken)
    {
        var ledger = await repository.GetDetailByIdAsync(request.Id, cancellationToken);
        return ledger is null
            ? new ValidationError("Account ledger not found.")
            : Result.Ok(ledger);
    }
}
#endregion
