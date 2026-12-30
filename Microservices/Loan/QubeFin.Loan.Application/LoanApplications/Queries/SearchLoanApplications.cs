using FluentResults;
using FluentValidation;
using MediatR;
using QubeFin.Loan.Application.LoanApplications.Models;
using QubeFin.Loan.Persistence.Repositories;

namespace QubeFin.Loan.Application.LoanApplications.Queries;

#region --- QUERY ---
public record SearchLoanApplicationsQuery(Guid UserId, Guid EmployeeId, LoanApplicationSearchRequest Request)
    : IRequest<Result<LoanApplicationSearchResponse>>;
#endregion

#region --- VALIDATION ---
public class SearchLoanApplicationsQueryValidator : AbstractValidator<SearchLoanApplicationsQuery>
{
    private static readonly string[] Statuses = ["Pending", "Submitted", "Disbursed", "Rejected"];

    public SearchLoanApplicationsQueryValidator()
    {
        RuleFor(v => v.Request.Status).Must(s => Statuses.Contains(s)).WithMessage("Status should be Pending, Submitted, Disbursed or Rejected.");
        RuleFor(v => v.Request.PageIndex).GreaterThanOrEqualTo(0).WithMessage("Page index should be >= 0.");
        RuleFor(v => v.Request.PageSize).InclusiveBetween(1, 100).WithMessage("Page size should be between 1 and 100.");
        RuleFor(v => v.Request.SearchText).MaximumLength(100).WithMessage("Search text should be at most 100 characters.");
    }
}
#endregion

#region --- HANDLER ---
internal sealed class SearchLoanApplicationsQueryHandler(ILoanApplicationRepository repository)
    : IRequestHandler<SearchLoanApplicationsQuery, Result<LoanApplicationSearchResponse>>
{
    public async Task<Result<LoanApplicationSearchResponse>> Handle(SearchLoanApplicationsQuery query, CancellationToken cancellationToken)
    {
        var request = query.Request;
        var rows = await repository.SearchAsync(query.UserId, query.EmployeeId, request.Status, request.OrganizationUnitId,
            request.SearchText?.Trim(), request.SortOn, request.SortDirection, request.PageIndex, request.PageSize, cancellationToken);

        var results = rows.Select(r => new LoanApplicationListItem(r.ApplicationId, r.ApplicationNo, r.ApplicationDate, r.MemberId, r.MemberName,
            r.CoApplicantName, r.OrganizationUnitId, r.BranchName, r.GroupName, r.GroupCode, r.ProductName, r.Amount, r.Status, r.StageNo, r.StageCount,
            r.StageName, r.CanAct)).ToList();

        return Result.Ok(new LoanApplicationSearchResponse(results, rows.Count > 0 ? rows[0].TotalRecords : 0));
    }
}
#endregion
