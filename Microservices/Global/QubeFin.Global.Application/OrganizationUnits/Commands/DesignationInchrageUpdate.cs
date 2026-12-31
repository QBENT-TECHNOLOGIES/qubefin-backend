using FluentResults;
using FluentValidation;
using MediatR;
using QubeFin.Core.Results;
using QubeFin.Global.Persistence.Repositories;
using QubeFin.Persistence;

namespace QubeFin.Global.Application.OrganizationUnits.Commands;

#region --- COMMAND ---
public record DesignationInchargeUpdateCommand(Guid DesignationId, Guid UserId) : IRequest<Result<string>>;
#endregion

#region --- VALIDATION ---
public class DesignationInchargeUpdateValidator : AbstractValidator<DesignationInchargeUpdateCommand>
{
    public DesignationInchargeUpdateValidator()
    {
        RuleFor(x => x.DesignationId ).NotEmpty().WithMessage("Designation Id is required.");
    }
}
#endregion

#region --- HANDLER ---
internal sealed class DesignationInchargeUpdateCommandHandler(IUnitOfWork unitOfWork, IOrganizationUnitRepository organizationUnitRepository) : IRequestHandler<DesignationInchargeUpdateCommand, Result<string>>
{
    public async Task<Result<string>> Handle(DesignationInchargeUpdateCommand request, CancellationToken cancellationToken)
    {
        var designation = await organizationUnitRepository.GetDesignationForInchargeAsync(request.DesignationId, cancellationToken);

        if (designation is null) return new RecordNotFoundError("Designation not found.");
        if (designation.IsIncharge) return new ValidationError("This designation is already marked as incharge.");
        if (!designation.IsActive) return new ValidationError("Enable this designation first.");
        if (!designation.HasEmployee) return new ValidationError("A designation without an employee cannot be incharge.");

        var previousIds = await organizationUnitRepository.SetInchargeAsync(request.DesignationId, request.UserId, cancellationToken);
        var reassignment = await organizationUnitRepository.ReassignPendingApprovalsAsync(previousIds, request.DesignationId, cancellationToken);

        await unitOfWork.SaveChangesAsync(cancellationToken);

        var message = $"Designation incharge updated successfully. {reassignment.Moved} pending approval(s) reassigned.";
        if (reassignment.Unassigned > 0)
            message += $" {reassignment.Unassigned} of the new incharge's own request(s) could not be reassigned: no approver found above.";

        return Result.Ok(message);
    }
}
#endregion