using FluentResults;
using MediatR;
using QubeFin.Loan.Application.LoanApplications.Models;
using QubeFin.Loan.Persistence.Repositories;

namespace QubeFin.Loan.Application.LoanApplications.Queries;

#region --- QUERY ---
// The active products of one loan type (category) for the product dropdown.
public record GetLoanProductsByTypeQuery(Guid LoanTypeId) : IRequest<Result<List<LoanProductOption>>>;

// The active sub purposes of one loan purpose for the sub purpose dropdown.
public record GetLoanSubPurposesQuery(Guid PurposeId) : IRequest<Result<List<LoanSubPurposeOption>>>;
#endregion

#region --- HANDLER ---
internal sealed class GetLoanProductsByTypeQueryHandler(ILoanProductRepository repository)
    : IRequestHandler<GetLoanProductsByTypeQuery, Result<List<LoanProductOption>>>
{
    public async Task<Result<List<LoanProductOption>>> Handle(GetLoanProductsByTypeQuery request, CancellationToken cancellationToken)
    {
        var products = await repository.GetAllAsync();
        return Result.Ok(products
            .Where(p => p.LoanTypeId == request.LoanTypeId && p.IsActive)
            .OrderBy(p => p.Name)
            .Select(p => new LoanProductOption(p.Id, p.Name, p.ProductCode))
            .ToList());
    }
}

internal sealed class GetLoanSubPurposesQueryHandler(ILoanPurposeRepository repository)
    : IRequestHandler<GetLoanSubPurposesQuery, Result<List<LoanSubPurposeOption>>>
{
    public async Task<Result<List<LoanSubPurposeOption>>> Handle(GetLoanSubPurposesQuery request, CancellationToken cancellationToken)
    {
        var (rows, _) = await repository.SearchSubPurposesAsync(request.PurposeId, null, true, 0, 500, cancellationToken);
        return Result.Ok(rows.OrderBy(r => r.Description).Select(r => new LoanSubPurposeOption(r.Id, r.Description)).ToList());
    }
}
#endregion
