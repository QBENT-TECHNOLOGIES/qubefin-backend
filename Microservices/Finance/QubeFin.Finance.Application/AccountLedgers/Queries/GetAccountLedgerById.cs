using FluentResults;
using MediatR;
using QubeFin.Finance.Persistence.Repositories;
using QubeFin.Persistence.Models.Finance;

namespace QubeFin.Finance.Application.AccountLedgers.Queries
{
    public record GetAccountLedgerByIdQuery(Guid Id) : IRequest<Result<AccountLedger>>;

    internal sealed class GetAccountLedgerByIdQueryHandler(IAccountLedgerRepository repository)
        : IRequestHandler<GetAccountLedgerByIdQuery, Result<AccountLedger>>
    {
        public async Task<Result<AccountLedger>> Handle(GetAccountLedgerByIdQuery request, CancellationToken cancellationToken)
        {
            var ledger = await repository.GetByIdAsync(request.Id);
            return ledger is null
                ? Result.Fail<AccountLedger>("Account ledger not found.")
                : Result.Ok(ledger);
        }
    }
}
