using FluentResults;
using FluentValidation;
using MediatR;
using QubeFin.Core.Results;
using QubeFin.Persistence.Models.Global;
using QubeFin.Global.Persistence.Repositories;

namespace QubeFin.Global.Application.GroupTransfers.Commands;

#region --- COMMAND ---
// Branches come from user-wise-branches, Credit Officers (employee ids) from branch-wise-credit-officers.
public record TransferGroupsRequest(
    Guid? FromOrganizationUnitId,
    Guid? FromCoId,
    Guid? ToOrganizationUnitId,
    Guid? ToCoId,
    DateOnly? EffectedFrom,
    string? Remarks,
    List<Guid>? GroupIds);

public record TransferGroupsCommand(Guid UserId, TransferGroupsRequest Request) : IRequest<Result<string>>;
#endregion

#region --- VALIDATOR ---
public class TransferGroupsCommandValidator : AbstractValidator<TransferGroupsCommand>
{
    public TransferGroupsCommandValidator()
    {
        RuleFor(v => v.UserId).NotEmpty().WithMessage("User Id is required.");
        RuleFor(v => v.Request.FromOrganizationUnitId).NotEmpty().WithMessage("Select the current branch.");
        RuleFor(v => v.Request.FromCoId).NotEmpty().WithMessage("Select the current Credit Officer.");
        RuleFor(v => v.Request.ToOrganizationUnitId).NotEmpty().WithMessage("Select the branch to transfer to.");
        RuleFor(v => v.Request.ToCoId).NotEmpty().WithMessage("Select the Credit Officer to transfer to.");
        RuleFor(v => v.Request.ToCoId)
            .NotEqual(v => v.Request.FromCoId).WithMessage("Transfer to a different Credit Officer.")
            .When(v => v.Request.FromCoId.HasValue);
        RuleFor(v => v.Request.EffectedFrom).NotEmpty().WithMessage("Effective from date is required.");
        RuleFor(v => v.Request.GroupIds)
            .Must(ids => ids is { Count: > 0 }).WithMessage("Select at least one group to transfer.");
        RuleFor(v => v.Request.Remarks).MaximumLength(500).WithMessage("Remarks can be at most 500 characters.");
    }
}
#endregion

#region --- HANDLER ---
// Resolves the designations behind the two Credit Officers and runs Global.USP_GroupTransfer (all groups or none).
// From = the designation the selected groups are under now; To = the designation the new CO holds in the new branch.
internal sealed class TransferGroupsCommandHandler(
    IGroupTransferRepository groupTransferRepository) : IRequestHandler<TransferGroupsCommand, Result<string>>
{
    public async Task<Result<string>> Handle(TransferGroupsCommand command, CancellationToken cancellationToken)
    {
        var request = command.Request;
        var fromBranchId = request.FromOrganizationUnitId!.Value;
        var toBranchId = request.ToOrganizationUnitId!.Value;

        var branchIds = await groupTransferRepository.GetUserBranchIdsAsync(command.UserId, cancellationToken);
        if (branchIds.Count == 0) return new ForbiddenError("You do not have any branch to transfer groups in.");
        if (!branchIds.Contains(fromBranchId)) return new RecordNotFoundError("Current branch not found");
        if (!branchIds.Contains(toBranchId)) return new RecordNotFoundError("Branch to transfer to not found");

        var groupIds = request.GroupIds!.Distinct().ToList();

        var groupDesignations = await groupTransferRepository.GetGroupDesignationIdsAsync(groupIds, cancellationToken);
        if (groupDesignations.Count != 1)
        {
            return new ValidationError("All selected groups must be under the same Credit Officer. Reload and try again.");
        }
        var fromDesignationId = groupDesignations[0];

        var fromCoDesignations = await groupTransferRepository.GetCurrentDesignationIdsAsync(request.FromCoId!.Value, fromBranchId, cancellationToken);
        if (!fromCoDesignations.Contains(fromDesignationId))
        {
            return new ValidationError("The selected groups are not under the current Credit Officer any more. Reload and try again.");
        }

        var toDesignations = await groupTransferRepository.GetCurrentDesignationIdsAsync(request.ToCoId!.Value, toBranchId, cancellationToken);
        if (toDesignations.Count == 0) return new ValidationError("The Credit Officer to transfer to has no active designation in that branch.");
        if (toDesignations.Count > 1) return new ValidationError("The Credit Officer to transfer to holds more than one designation in that branch.");

        var message = await groupTransferRepository.TransferAsync(
            command.UserId, fromDesignationId, toDesignations[0], request.EffectedFrom!.Value, request.Remarks, groupIds, cancellationToken);

        const string success = "SUCCESS:";
        return message.StartsWith(success, StringComparison.OrdinalIgnoreCase)
            ? Result.Ok(message[success.Length..].Trim())
            : new ValidationError(message);
    }
}
#endregion
