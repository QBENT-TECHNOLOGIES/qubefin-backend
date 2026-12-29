using FluentResults;
using FluentValidation;
using MediatR;
using QubeFin.Core.Results;
using QubeFin.External.Persistence.Repositories;
using QubeFin.Persistence.Models.External;

namespace QubeFin.External.Application.Equifax;

#region QUERY

// The member's latest stored credit check.
public record GetCreditCheckQuery(Guid MemberId) : IRequest<Result<CreditCheckResult>>;

#endregion

#region VALIDATION

public class GetCreditCheckQueryValidator : AbstractValidator<GetCreditCheckQuery>
{
    public GetCreditCheckQueryValidator()
    {
        RuleFor(x => x.MemberId).NotEmpty().WithMessage("Member is required.");
    }
}

#endregion

#region HANDLER

internal sealed class GetCreditCheckQueryHandler(ICreditBureauRepository repository) : IRequestHandler<GetCreditCheckQuery, Result<CreditCheckResult>>
{
    public async Task<Result<CreditCheckResult>> Handle(GetCreditCheckQuery query, CancellationToken cancellationToken)
    {
        var report = await repository.GetLatestReportAsync(query.MemberId, cancellationToken);
        return report is null ? new RecordNotFoundError("No credit check found for this member") : report;
    }
}

#endregion
