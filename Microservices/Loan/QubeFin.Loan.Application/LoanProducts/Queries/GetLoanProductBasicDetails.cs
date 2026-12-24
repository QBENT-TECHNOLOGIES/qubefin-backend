using FluentResults;
using MediatR;
using Microsoft.EntityFrameworkCore;
using QubeFin.Core.Results;
using QubeFin.Loan.Application.LoanProducts.Models;
using QubeFin.Persistence;

namespace QubeFin.Loan.Application.LoanProducts.Queries;

#region --- QUERY ---
public record GetLoanProductBasicDetailsQuery(Guid Id)
    : IRequest<Result<LoanProductBasicResponse>>;
#endregion

#region --- HANDLER ---
internal sealed class GetLoanProductBasicDetailsQueryHandler(QubeFinDataContext context)
    : IRequestHandler<GetLoanProductBasicDetailsQuery, Result<LoanProductBasicResponse>>
{
    public async Task<Result<LoanProductBasicResponse>> Handle(
        GetLoanProductBasicDetailsQuery request,
        CancellationToken cancellationToken)
    {
        var product = await context.TblLoanProducts
            .AsNoTracking()
            .Where(p => p.Id == request.Id)
            .Select(p => new
            {
                p.Id,
                p.Name,
                p.Alias,
                p.ProductCode,
                p.LoanTypeId,
                p.RepaymentFrequency,
                p.HolidayAdjustmentType,
                p.IsActive
            })
            .FirstOrDefaultAsync(cancellationToken);

        if (product is null)
        {
            return new ValidationError("Loan Product does not exist with the given id.");
        }

        var orgUnitIds = await context.TblLoanProductBranches
            .AsNoTracking()
            .Where(b => b.LoanProductId == request.Id)
            .Select(b => b.OrganizationUnitId)
            .ToListAsync(cancellationToken);

        return Result.Ok(new LoanProductBasicResponse(
            product.Id,
            product.Name,
            product.Alias,
            product.ProductCode,
            product.LoanTypeId,
            product.RepaymentFrequency,
            product.HolidayAdjustmentType,
            product.IsActive,
            orgUnitIds
        ));
    }
}
#endregion