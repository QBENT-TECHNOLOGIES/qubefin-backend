using MediatR;
using Microsoft.EntityFrameworkCore;
using QubeFin.Loan.Application.LoanProducts.Models;
using QubeFin.Persistence;

namespace QubeFin.Loan.Application.LoanProducts.Queries;

#region --- QUERY ---
public record GetAllLoanTypesQuery() : IRequest<IReadOnlyList<LoanTypeResponse>>;
#endregion

#region --- HANDLER ---
internal sealed class GetAllLoanTypesQueryHandler(QubeFinDataContext context)
    : IRequestHandler<GetAllLoanTypesQuery, IReadOnlyList<LoanTypeResponse>>
{
    public async Task<IReadOnlyList<LoanTypeResponse>> Handle(
        GetAllLoanTypesQuery request,
        CancellationToken cancellationToken)
    {
        return await context.TblLoanTypes
            .AsNoTracking()
            .Where(lt => lt.IsActive)
            .OrderBy(lt => lt.Name)
            .Select(lt => new LoanTypeResponse
            {
                Id = lt.Id,
                Name = lt.Name,
            })
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);
    }
}
#endregion