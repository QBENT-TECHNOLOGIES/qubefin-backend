using System.Globalization;
using System.Text.Json;
using FluentResults;
using FluentValidation;
using QubeFin.Core.Results;
using QubeFin.Persistence.Models.Tracking;
using QubeFin.Tracking.Application.Enums;
using QubeFin.Tracking.Persistence.Repositories;

namespace QubeFin.Tracking.Application.GeoTags.Points;

// The shared filter rules of B5a / B5b / B5c
public class GeoTagPointFilterValidator : AbstractValidator<GeoTagPointFilter>
{
    private static readonly GeoTagKind[] PickerKinds = [GeoTagKind.GroupCentre, GeoTagKind.Member, GeoTagKind.OdMember];

    public GeoTagPointFilterValidator()
    {
        RuleFor(v => v.OrganizationUnitId)
            .Must(id => id.HasValue && id.Value != Guid.Empty).WithMessage("Organization unit is required.");
        RuleFor(v => v.Kinds)
            .Must(kinds => kinds!.All(PickerKinds.Contains)).WithMessage("Kinds must be GroupCentre, Member or OdMember.")
            .When(v => v.Kinds is not null);
        RuleFor(v => v.SearchText).MaximumLength(200).WithMessage("Search text can be at most 200 characters.");
        RuleFor(v => v)
            .Must(v => v.StartDate!.Value <= v.EndDate!.Value).WithMessage("Start date must be on or before end date.")
            .When(v => v.StartDate.HasValue && v.EndDate.HasValue);
    }
}

internal static class GeoTagPointRules
{
    public static readonly string BoundsMessage = "Bounds are invalid.";

    public static bool ValidBounds(GeoBounds? b) =>
        b is not null
        && b.South >= -90 && b.North <= 90 && b.West >= -180 && b.East <= 180
        && b.South < b.North && b.West < b.East;

    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    // The branch must be in the user's scope (every branch for an Admin)
    public static Error? CheckScope(TrackingViewer? viewer, Guid organizationUnitId)
    {
        if (viewer is null) return new ForbiddenError("You do not have access to Tracking.");
        if (!viewer.BranchIds.Contains(organizationUnitId)) return new ForbiddenError("You do not have access to this branch.");
        return null;
    }

    public static GeoTagPointQuery QueryOf(string mode, GeoTagPointFilter f)
    {
        var (dpdMin, dpdMax) = f.DpdRange switch
        {
            DpdRange.Days1To30 => ((int?)1, (int?)30),
            DpdRange.Days31To60 => (31, 60),
            DpdRange.Days61To90 => (61, 90),
            DpdRange.Over90 => (91, (int?)null),
            _ => ((int?)null, (int?)null)
        };
        var kinds = f.Kinds is { Count: > 0 } ? f.Kinds.Distinct().Select(k => k.ToString()).ToList() : null;
        return new GeoTagPointQuery(
            mode,
            f.OrganizationUnitId!.Value,
            TrackingClock.Today(),
            kinds,
            f.SearchText,
            f.CreditOfficerId,
            f.GroupId,
            dpdMin,
            dpdMax,
            f.Verification.ToString(),
            f.Availability.ToString(),
            f.AssigneeId,
            f.StartDate,
            f.EndDate,
            f.JobId);
    }

    // POLYGON((lng lat, ...)) closed on its first point, for geometry::STGeomFromText
    public static string PolygonWkt(IReadOnlyList<GeoLatLng> points)
    {
        var ring = points.Append(points[0]).Select(p =>
            $"{p.Lng.ToString("R", CultureInfo.InvariantCulture)} {p.Lat.ToString("R", CultureInfo.InvariantCulture)}");
        return $"POLYGON(({string.Join(", ", ring)}))";
    }

    public static GeoPoint? LocationOf(GeoTagPointRowResult r) =>
        r.Lat.HasValue && r.Lng.HasValue ? new(Math.Round((decimal)r.Lat.Value, 6), Math.Round((decimal)r.Lng.Value, 6)) : null;

    public static AvailabilityResponse AvailabilityOf(GeoTagPointRowResult r)
    {
        var state = Enum.TryParse<AvailabilityState>(r.State, out var s) ? s : AvailabilityState.Available;
        AvailabilityReason? reason = Enum.TryParse<AvailabilityReason>(r.Reason, out var why) ? why : null;
        var pendingWith = state == AvailabilityState.Available || string.IsNullOrEmpty(r.PendingWithJson)
            ? []
            : JsonSerializer.Deserialize<List<PendingWithResponse>>(r.PendingWithJson, JsonOptions) ?? [];
        return new AvailabilityResponse(state, reason, pendingWith);
    }

    public static GeoTagKind KindOf(GeoTagPointRowResult r) => Enum.Parse<GeoTagKind>(r.Kind);

    public static T? FromJson<T>(string? json) where T : class =>
        string.IsNullOrEmpty(json) ? null : JsonSerializer.Deserialize<T>(json, JsonOptions);
}
