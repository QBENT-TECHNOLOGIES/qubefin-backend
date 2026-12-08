using FluentResults;
using FluentValidation;
using MediatR;
using QubeFin.Tracking.Persistence.Repositories;

namespace QubeFin.Tracking.Application.GeoTags.Points;

#region --- QUERY ---
// B5a POST geo-tags/points/search: one page of the picker's list, plus the facet counts when IncludeSummary
public record SearchGeoTagPointsQuery(Guid UserId, GeoTagPointSearchRequest Request) : IRequest<Result<GeoTagPointSearchResponse>>;
#endregion

#region --- VALIDATOR ---
public class SearchGeoTagPointsQueryValidator : AbstractValidator<SearchGeoTagPointsQuery>
{
    private static readonly string[] SortFields = ["default", "name", "refCode", "dpd", "overdueAmount"];

    public SearchGeoTagPointsQueryValidator()
    {
        RuleFor(v => v.UserId).NotEmpty().WithMessage("User Id is required.");
        RuleFor(v => v.Request).SetValidator(new GeoTagPointFilterValidator());
        RuleFor(v => v.Request.PageIndex).GreaterThanOrEqualTo(0).WithMessage("Page index cannot be negative.");
        RuleFor(v => v.Request.PageSize).InclusiveBetween(1, 100).WithMessage("Page size must be between 1 and 100.");
        RuleFor(v => v.Request.SortOn)
            .Must(s => string.IsNullOrEmpty(s) || SortFields.Contains(s, StringComparer.OrdinalIgnoreCase))
            .WithMessage("Sort on must be default, name, refCode, dpd or overdueAmount.");
    }
}
#endregion

#region --- HANDLER ---
internal sealed class SearchGeoTagPointsQueryHandler(ITrackingScopeRepository scopeRepository, IGeoTagRepository geoTagRepository)
    : IRequestHandler<SearchGeoTagPointsQuery, Result<GeoTagPointSearchResponse>>
{
    public async Task<Result<GeoTagPointSearchResponse>> Handle(SearchGeoTagPointsQuery query, CancellationToken cancellationToken)
    {
        var request = query.Request;
        var viewer = await scopeRepository.GetViewerAsync(query.UserId, cancellationToken);
        if (GeoTagPointRules.CheckScope(viewer, request.OrganizationUnitId!.Value) is { } denied) return denied;

        var setting = await scopeRepository.GetTrackingSettingAsync(cancellationToken);
        var result = await geoTagRepository.QueryPointsAsync(GeoTagPointRules.QueryOf("List", request) with
        {
            SortOn = string.IsNullOrEmpty(request.SortOn) ? "default" : request.SortOn,
            SortDescending = request.SortDirection == Enums.SortDirection.Desc,
            PageIndex = request.PageIndex,
            PageSize = request.PageSize,
            IncludeSummary = request.IncludeSummary,
            Tagging = request.Tagging.ToString()
        }, cancellationToken);

        var radius = setting?.TaskLocationMatchInMeters;
        var items = result.Rows.Select(r => new GeoTagPointItem(
            r.Id,
            GeoTagPointRules.KindOf(r),
            r.Id,
            r.Name ?? string.Empty,
            r.Code,
            r.LoanNo,
            request.OrganizationUnitId!.Value,
            r.Address,
            GeoTagPointRules.LocationOf(r),
            radius,
            r.Verified,
            r.CreditOfficerId,
            r.CreditOfficerName,
            r.CreditOfficerCode,
            r.GroupId,
            r.GroupName,
            r.Dpd,
            r.OverdueAmount,
            GeoTagPointRules.AvailabilityOf(r))).ToList();

        var summary = request.IncludeSummary ? GeoTagPointRules.FromJson<GeoTagPointSummary>(result.SummaryJson) : null;
        return Result.Ok(new GeoTagPointSearchResponse(items, result.TotalRecords, summary));
    }
}
#endregion
