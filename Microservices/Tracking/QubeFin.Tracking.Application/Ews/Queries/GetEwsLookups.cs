using FluentResults;
using FluentValidation;
using MediatR;
using QubeFin.Core.Results;
using QubeFin.Tracking.Application.Enums;
using QubeFin.Tracking.Persistence.Repositories;

namespace QubeFin.Tracking.Application.Ews.Queries;

#region --- QUERY ---
public record GetEwsLookupsQuery(Guid UserId) : IRequest<Result<EwsLookupsResponse>>;
#endregion

#region --- VALIDATOR ---
public class GetEwsLookupsQueryValidator : AbstractValidator<GetEwsLookupsQuery>
{
    public GetEwsLookupsQueryValidator()
    {
        RuleFor(v => v.UserId).NotEmpty().WithMessage("User Id is required.");
    }
}
#endregion

#region --- HANDLER ---
// The EWS dropdowns in one call: Risk Categories each with their Key Indicators (the dependent dropdown), Recommendations,
// Follow-up Frequency and Borrower's Condition. Escalation Required is Yes / No (true / false).
internal sealed class GetEwsLookupsQueryHandler(
    ITrackingScopeRepository scopeRepository,
    IEwsRepository ewsRepository) : IRequestHandler<GetEwsLookupsQuery, Result<EwsLookupsResponse>>
{
    public async Task<Result<EwsLookupsResponse>> Handle(GetEwsLookupsQuery query, CancellationToken cancellationToken)
    {
        var viewer = await scopeRepository.GetViewerAsync(query.UserId, cancellationToken);
        if (viewer is null) return new ForbiddenError("You do not have access to Tracking.");

        var masters = await ewsRepository.GetMastersAsync(cancellationToken);

        // Key Indicators grouped by Risk Category, in the order the procedure returns them
        var categories = masters
            .Where(m => m.ItemType == "KeyIndicator")
            .GroupBy(m => m.RiskCategory ?? string.Empty)
            .Select(g => new EwsRiskCategoryResponse(g.Key, g.Select(m => new EwsOptionResponse(m.Id, m.Name, m.Score)).ToList()))
            .ToList();
        var recommendations = masters
            .Where(m => m.ItemType == "Recommendation")
            .Select(m => new EwsOptionResponse(m.Id, m.Name))
            .ToList();

        return Result.Ok(new EwsLookupsResponse(
            categories,
            recommendations,
            Enum.GetNames<FollowUpFrequency>().ToList(),
            Enum.GetNames<BorrowerCondition>().ToList()));
    }
}
#endregion
