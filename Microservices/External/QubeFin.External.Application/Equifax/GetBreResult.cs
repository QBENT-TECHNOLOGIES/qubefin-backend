using FluentResults;
using FluentValidation;
using MediatR;
using QubeFin.Core.Results;
using QubeFin.External.Persistence.Repositories;
using QubeFin.Persistence.Models.Loan;

namespace QubeFin.External.Application.Equifax;

#region QUERY

// The BRE result of the member's latest loan requirement, calculated by [Loan].[USP_GetBreResult] from the product's rules.
public record GetBreResultQuery(Guid MemberId) : IRequest<Result<BreResult>>;

#endregion

#region VALIDATION

public class GetBreResultQueryValidator : AbstractValidator<GetBreResultQuery>
{
    public GetBreResultQueryValidator()
    {
        RuleFor(x => x.MemberId).NotEmpty().WithMessage("Member is required.");
    }
}

#endregion

#region HANDLER

internal sealed class GetBreResultQueryHandler(ICreditBureauRepository repository) : IRequestHandler<GetBreResultQuery, Result<BreResult>>
{
    public async Task<Result<BreResult>> Handle(GetBreResultQuery query, CancellationToken cancellationToken)
    {
        try
        {
            var result = await repository.GetBreResultAsync(query.MemberId, cancellationToken);
            return result is null ? new RecordNotFoundError("BRE result not found for this member") : result;
        }
        catch (System.Data.Common.DbException ex) when (ex.Message.Contains("Loan requirement not found"))
        {
            return new RecordNotFoundError("Loan requirement not found for the member.");
        }
    }
}

#endregion
