using FluentResults;
using FluentValidation;
using MediatR;
using QubeFin.Tracking.Persistence.Repositories;

namespace QubeFin.Tracking.Application.GeoTags.Points;

#region --- QUERY ---
// B5b POST geo-tags/points/map: what to draw for the visible part of the map. Pins when TotalInBounds <= MaxPoints or
// zoom >= 17 (Truncated when more matched), otherwise clusters on a grid of 90 / 2^zoom degrees, keyed zoom:row:col.
public record GetGeoTagPointMapQuery(Guid UserId, GeoTagPointMapRequest Request) : IRequest<Result<GeoTagPointMapResponse>>;
#endregion

#region --- VALIDATOR ---
public class GetGeoTagPointMapQueryValidator : AbstractValidator<GetGeoTagPointMapQuery>
{
    public GetGeoTagPointMapQueryValidator()
    {
        RuleFor(v => v.UserId).NotEmpty().WithMessage("User Id is required.");
        RuleFor(v => v.Request).SetValidator(new GeoTagPointFilterValidator());
        RuleFor(v => v.Request.Bounds).Must(GeoTagPointRules.ValidBounds).WithMessage(GeoTagPointRules.BoundsMessage);
        RuleFor(v => v.Request.Zoom).NotNull().InclusiveBetween(0, 22).WithMessage("Zoom must be between 0 and 22.");
        RuleFor(v => v.Request.MaxPoints).InclusiveBetween(1, 2000).WithMessage("Max points must be between 1 and 2000.");
    }
}
#endregion

#region --- HANDLER ---
internal sealed class GetGeoTagPointMapQueryHandler(ITrackingScopeRepository scopeRepository, IGeoTagRepository geoTagRepository)
    : IRequestHandler<GetGeoTagPointMapQuery, Result<GeoTagPointMapResponse>>
{
    public async Task<Result<GeoTagPointMapResponse>> Handle(GetGeoTagPointMapQuery query, CancellationToken cancellationToken)
    {
        var request = query.Request;
        var viewer = await scopeRepository.GetViewerAsync(query.UserId, cancellationToken);
        if (GeoTagPointRules.CheckScope(viewer, request.OrganizationUnitId!.Value) is { } denied) return denied;

        var setting = await scopeRepository.GetTrackingSettingAsync(cancellationToken);
        var bounds = request.Bounds!;
        var result = await geoTagRepository.QueryPointsAsync(GeoTagPointRules.QueryOf("Map", request) with
        {
            South = bounds.South,
            West = bounds.West,
            North = bounds.North,
            East = bounds.East,
            Zoom = request.Zoom,
            MaxPoints = request.MaxPoints
        }, cancellationToken);

        var radius = setting?.TaskLocationMatchInMeters;
        var points = result.Rows.Select(r => new GeoTagMapPin(
            r.Id,
            GeoTagPointRules.KindOf(r),
            r.Id,
            r.Name ?? string.Empty,
            r.Code,
            request.OrganizationUnitId!.Value,
            GeoTagPointRules.LocationOf(r)!,   // Map / Select: only tagged places
            radius,
            r.Verified,
            r.CreditOfficerId,
            r.CreditOfficerName,
            r.CreditOfficerCode,
            r.GroupId,
            r.Dpd,
            r.OverdueAmount,
            GeoTagPointRules.AvailabilityOf(r))).ToList();
        var clusters = GeoTagPointRules.FromJson<List<GeoTagMapCluster>>(result.ClustersJson) ?? [];

        return Result.Ok(new GeoTagPointMapResponse(
            result.MapMode ?? "Points",
            result.TotalRecords,
            result.Truncated,
            points,
            clusters));
    }
}
#endregion
