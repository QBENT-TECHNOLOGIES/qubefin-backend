using FluentResults;
using FluentValidation;
using MediatR;
using QubeFin.Core.Results;
using QubeFin.Persistence.Models.Tracking;
using QubeFin.Tracking.Application.Enums;
using QubeFin.Tracking.Persistence.Repositories;

namespace QubeFin.Tracking.Application.GeoTags.Points;

#region --- QUERY ---
// Task picker, Employee kind: active employees in the user's scope whose home can become an EmployeeVisit task.
// SearchText: every word in the name, code or designation. IsLocationTagged: true = location and photo saved,
// false = not yet, null = all. Sorted by name.
public class TaskEmployeeSearchRequest
{
    public string? SearchText { get; set; }
    public bool? IsLocationTagged { get; set; }
    public int PageIndex { get; set; }
    public int PageSize { get; set; } = 50;
}

public record SearchTaskEmployeesQuery(Guid UserId, TaskEmployeeSearchRequest Request) : IRequest<Result<TaskEmployeeSearchResponse>>;
#endregion

#region --- VALIDATOR ---
public class SearchTaskEmployeesQueryValidator : AbstractValidator<SearchTaskEmployeesQuery>
{
    public SearchTaskEmployeesQueryValidator()
    {
        RuleFor(v => v.UserId).NotEmpty().WithMessage("User Id is required.");
        RuleFor(v => v.Request.SearchText).MaximumLength(200).WithMessage("Search text can be at most 200 characters.");
        RuleFor(v => v.Request.PageIndex).GreaterThanOrEqualTo(0).WithMessage("Page index cannot be negative.");
        RuleFor(v => v.Request.PageSize).InclusiveBetween(1, 100).WithMessage("Page size must be between 1 and 100.");
    }
}
#endregion

#region --- RESPONSE ---
// For an EmployeeVisit task send kind "Employee" with originRefId = Id. IsLocationAvailable: location and photo both saved.
public record TaskEmployeeItem(
    Guid Id,
    string? Code,
    string EmployeeName,
    string? Designation,
    string? Company,
    string? OrganizationUnit,
    string? MobileNo,
    string? PresentAddress,
    bool IsLocationAvailable);

public record TaskEmployeeSearchResponse(List<TaskEmployeeItem> Items, int TotalRecords);
#endregion

#region --- HANDLER ---
// Active employees (no separation date) posted in the user's units (every employee for an Admin), with or without a home
// location. An employee without a location can still be picked: the task is created to update the location.
internal sealed class SearchTaskEmployeesQueryHandler(ITrackingScopeRepository scopeRepository, IGeoTagRepository geoTagRepository)
    : IRequestHandler<SearchTaskEmployeesQuery, Result<TaskEmployeeSearchResponse>>
{
    public async Task<Result<TaskEmployeeSearchResponse>> Handle(SearchTaskEmployeesQuery query, CancellationToken cancellationToken)
    {
        var request = query.Request;
        var viewer = await scopeRepository.GetViewerAsync(query.UserId, cancellationToken);
        if (viewer is null) return new ForbiddenError("You do not have access to Tracking.");

        var isAdmin = viewer.Role == TrackingRole.Admin;

        var result = await geoTagRepository.SearchTaskEmployeesAsync(new TaskEmployeeQuery(
            isAdmin ? null : viewer.UnitIdsInScope,
            request.SearchText,
            request.IsLocationTagged,
            request.PageIndex,
            request.PageSize), cancellationToken);

        var items = result.Rows.Select(r => new TaskEmployeeItem(
            r.Id,
            r.Code,
            r.EmployeeName ?? string.Empty,
            r.Designation,
           !string.IsNullOrWhiteSpace(r.Company) ? r.Company.Trim() : null,
            r.OrganizationUnit,
            r.MobileNo,
            r.PresentAddress,
            r.IsLocationAvailable)).ToList();

        return Result.Ok(new TaskEmployeeSearchResponse(items, result.TotalRecords));
    }
}
#endregion
