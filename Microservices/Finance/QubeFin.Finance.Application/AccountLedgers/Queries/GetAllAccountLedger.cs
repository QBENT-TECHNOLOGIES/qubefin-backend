using FluentResults;
using MediatR;
using QubeFin.Finance.Persistence.Repositories;
using QubeFin.Persistence.Models.Finance;

namespace QubeFin.Finance.Application.AccountLedgers.Queries
{
    /// <summary>Account ledgers ordered by code sequence. All filters are optional; with none, every ledger is returned.</summary>
    /// <param name="SearchText">Matches description, code or alias.</param>
    /// <param name="AccGroupId">Only the ledgers of this account group.</param>
    /// <param name="Limit">Maximum number of rows (for searchable dropdowns).</param>
    public record GetAllAccountLedgerQuery(string? SearchText = null, Guid? AccGroupId = null, int? Limit = null)
        : IRequest<Result<IEnumerable<AccountLedger>>>;

    internal sealed class GetAllAccountLedgerQueryHandler(IAccountLedgerRepository repository)
        : IRequestHandler<GetAllAccountLedgerQuery, Result<IEnumerable<AccountLedger>>>
    {
        public async Task<Result<IEnumerable<AccountLedger>>> Handle(GetAllAccountLedgerQuery request, CancellationToken cancellationToken)
        {
            var ledgers = await repository.GetAllAsync(request.SearchText, request.AccGroupId, request.Limit, cancellationToken);
            return Result.Ok(ledgers);
        }
    }
}
