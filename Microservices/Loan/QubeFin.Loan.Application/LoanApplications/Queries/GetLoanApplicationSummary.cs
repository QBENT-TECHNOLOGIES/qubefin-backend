using FluentResults;
using FluentValidation;
using MediatR;
using QubeFin.Loan.Application.LoanApplications.Models;
using QubeFin.Loan.Persistence.Repositories;

namespace QubeFin.Loan.Application.LoanApplications.Queries;

#region --- QUERY ---
public record GetLoanApplicationSummaryQuery(Guid UserId, Guid EmployeeId, Guid? OrganizationUnitId)
    : IRequest<Result<LoanApplicationSummaryResponse>>;
#endregion

#region --- VALIDATION ---
public class GetLoanApplicationSummaryQueryValidator : AbstractValidator<GetLoanApplicationSummaryQuery>
{
    public GetLoanApplicationSummaryQueryValidator()
    {
        RuleFor(v => v.UserId).NotEmpty().WithMessage("User Id is required.");
    }
}
#endregion

#region --- HANDLER ---
internal sealed class GetLoanApplicationSummaryQueryHandler(ILoanApplicationRepository repository)
    : IRequestHandler<GetLoanApplicationSummaryQuery, Result<LoanApplicationSummaryResponse>>
{
    public async Task<Result<LoanApplicationSummaryResponse>> Handle(GetLoanApplicationSummaryQuery query, CancellationToken cancellationToken)
    {
        var today = DateOnly.FromDateTime(DateTime.Now);
        var fromDate = new DateOnly(today.Year, today.Month, 1);
        var row = await repository.GetSummaryAsync(query.UserId, query.EmployeeId, query.OrganizationUnitId,
            fromDate, fromDate.AddMonths(1).AddDays(-1), cancellationToken);

        return Result.Ok(row is null
            ? new LoanApplicationSummaryResponse(0, 0, 0, 0, 0, 0, 0, 0, 0)
            : new LoanApplicationSummaryResponse(row.TotalApplications, row.TotalAmount, row.InProcessCount, row.SanctionedCount,
                row.ClosedCount, row.PendingCount, row.SubmittedCount, row.DisbursedCount, row.RejectedCount));
    }
}
#endregion
