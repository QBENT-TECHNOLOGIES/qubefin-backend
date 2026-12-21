using FluentResults;
using MediatR;
using QubeFin.Loan.Persistence.Repositories;
using QubeFin.Persistence.Models.Loan;

namespace QubeFin.Loan.Application.LoanProducts.Queries
{
    public record GetAllLoanProductQuery() : IRequest<Result<IEnumerable<LoanProduct>>>;

    internal sealed class GetAllLoanProductQueryHandler(ILoanProductRepository loanProductRepository) :
        IRequestHandler<GetAllLoanProductQuery, Result<IEnumerable<LoanProduct>>>
    {
        public async Task<Result<IEnumerable<LoanProduct>>> Handle(GetAllLoanProductQuery request, CancellationToken cancellationToken)
        {
            var loanProducts = await loanProductRepository.GetAllAsync();
            return Result.Ok(loanProducts);
        }
    }
}
