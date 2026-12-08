using FluentResults;
using FluentValidation;
using MediatR;
using QubeFin.Tracking.Persistence.Repositories;

namespace QubeFin.Tracking.Application.GeoTags.Points;

#region --- QUERY ---
// B5c POST geo-tags/points/select: the selectable places (Available + Warned, whatever Availability says) matching the
// filter, optionally inside the visible bounds (Select in view) or a drawn polygon (Draw area), up to Limit.
public record SelectGeoTagPointsQuery(Guid UserId, GeoTagPointSelectRequest Request) : IRequest<Result<GeoTagPointSelectResponse>>;
#endregion

#region --- VALIDATOR ---
public class SelectGeoTagPointsQueryValidator : AbstractValidator<SelectGeoTagPointsQuery>
{
    public SelectGeoTagPointsQueryValidator()
    {
        RuleFor(v => v.UserId).NotEmpty().WithMessage("User Id is required.");
        RuleFor(v => v.Request).SetValidator(new GeoTagPointFilterValidator());
        RuleFor(v => v.Request)
            .Must(r => r.Bounds is null || r.Polygon is null).WithMessage("Send either bounds or polygon, not both.");
        RuleFor(v => v.Request.Bounds)
            .Must(GeoTagPointRules.ValidBounds).WithMessage(GeoTagPointRules.BoundsMessage)
            .When(v => v.Request.Bounds is not null);
        RuleFor(v => v.Request.Polygon)
            .Must(p => p!.Count is >= 3 and <= 200).WithMessage("A polygon needs 3 to 200 points.")
            .Must(p => p!.All(x => x.Lat is >= -90 and <= 90 && x.Lng is >= -180 and <= 180)).WithMessage("The polygon has a point outside the map.")
            .When(v => v.Request.Polygon is not null);
        RuleFor(v => v.Request.Limit).InclusiveBetween(1, 2000).WithMessage("Limit must be between 1 and 2000.");
    }
}
#endregion

#region --- HANDLER ---
internal sealed class SelectGeoTagPointsQueryHandler(ITrackingScopeRepository scopeRepository, IGeoTagRepository geoTagRepository)
    : IRequestHandler<SelectGeoTagPointsQuery, Result<GeoTagPointSelectResponse>>
{
    public async Task<Result<GeoTagPointSelectResponse>> Handle(SelectGeoTagPointsQuery query, CancellationToken cancellationToken)
    {
        var request = query.Request;
        var viewer = await scopeRepository.GetViewerAsync(query.UserId, cancellationToken);
        if (GeoTagPointRules.CheckScope(viewer, request.OrganizationUnitId!.Value) is { } denied) return denied;

        // A drawn shape is first narrowed to its bounding box, then tested point by point
        var box = request.Bounds;
        string? polygonWkt = null;
        if (request.Polygon is { Count: >= 3 } polygon)
        {
            box = new GeoBounds(polygon.Min(p => p.Lat), polygon.Min(p => p.Lng), polygon.Max(p => p.Lat), polygon.Max(p => p.Lng));
            polygonWkt = GeoTagPointRules.PolygonWkt(polygon);
        }

        var setting = await scopeRepository.GetTrackingSettingAsync(cancellationToken);
        var result = await geoTagRepository.QueryPointsAsync(GeoTagPointRules.QueryOf("Select", request) with
        {
            South = box?.South,
            West = box?.West,
            North = box?.North,
            East = box?.East,
            PolygonWkt = polygonWkt,
            Limit = request.Limit
        }, cancellationToken);

        var radius = setting?.TaskLocationMatchInMeters;
        var items = result.Rows.Select(r => new GeoTagSelectItem(
            r.Id,
            GeoTagPointRules.KindOf(r),
            r.Id,
            r.Name ?? string.Empty,
            r.Code,
            GeoTagPointRules.LocationOf(r)!,   // Map / Select: only tagged places
            radius,
            GeoTagPointRules.AvailabilityOf(r))).ToList();

        return Result.Ok(new GeoTagPointSelectResponse(items, result.TotalRecords, result.Truncated));
    }
}
#endregion
