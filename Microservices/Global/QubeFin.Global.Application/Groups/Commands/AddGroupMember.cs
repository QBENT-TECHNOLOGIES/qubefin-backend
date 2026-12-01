using FluentResults;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using QubeFin.Core.Results;
using QubeFin.Global.Application.Members;
using QubeFin.Persistence;

namespace QubeFin.Global.Application.Groups.Commands;

#region --- COMMAND ---
// The initial info of a member added to a group: the same as a borrower (name, husband/father name, mobile no, marital status).
public class AddGroupMemberRequest
{
    public string Name { get; set; } = string.Empty;
    public string GuardianName { get; set; } = string.Empty;
    public string MobileNo { get; set; } = string.Empty;
    public string? MaritalStatus { get; set; }
}

public record AddGroupMemberCommand(Guid GroupId, AddGroupMemberRequest Member, Guid UserId, Guid EmployeeId) : IRequest<Result<Guid>>;
#endregion

#region --- VALIDATOR ---
public class AddGroupMemberCommandValidator : AbstractValidator<AddGroupMemberCommand>
{
    public AddGroupMemberCommandValidator()
    {
        RuleFor(v => v.GroupId).NotEmpty().WithMessage("Group Id is required.");
        RuleFor(v => v.Member).NotNull();
        RuleFor(v => v.Member.Name).NotEmpty().WithMessage("Name is required.").MaximumLength(200).When(v => v.Member != null);
        RuleFor(v => v.Member.GuardianName).NotEmpty().WithMessage("Husband / Father name is required.").MaximumLength(200).When(v => v.Member != null);
        RuleFor(v => v.Member.MobileNo).NotEmpty().WithMessage("Mobile no is required.")
            .Matches(@"^[6-9]\d{9}$").WithMessage("Enter a valid 10 digit mobile no.").When(v => v.Member != null);
    }
}
#endregion

#region --- HANDLER ---
// Only the Credit Officer who owns the group adds a member. One Tbl_Member row and one Tbl_MemberTransfer row are written together.
internal sealed class AddGroupMemberCommandHandler(
    QubeFinDataContext context,
    IUnitOfWork unitOfWork) : IRequestHandler<AddGroupMemberCommand, Result<Guid>>
{
    public async Task<Result<Guid>> Handle(AddGroupMemberCommand request, CancellationToken cancellationToken)
    {
        var group = await context.TblGroups.AsNoTracking().FirstOrDefaultAsync(g => g.Id == request.GroupId, cancellationToken);
        if (group is null)
            return new RecordNotFoundError("Group not found.");
        if (group.DesignationId is null || group.BranchCode is null)
            return new ValidationError("The group has no Credit Officer or branch code.");

        var isOwner = await context.TblEmployeeDesignations.AsNoTracking()
            .AnyAsync(ed => ed.EmployeeId == request.EmployeeId && ed.EffectiveTo == null && ed.DesignationId == group.DesignationId, cancellationToken);
        if (!isOwner)
            return new ForbiddenError("Only the Credit Officer of this group can add a member.");

        // The branch (organization unit) of the group is found from its branch code.
        var branchId = await context.TblOrganizationUnits.AsNoTracking()
            .Where(o => o.CodeVal == group.BranchCode.Value && o.OrganizationUnitType.Name == "Branch")
            .Select(o => (Guid?)o.Id)
            .FirstOrDefaultAsync(cancellationToken);
        if (branchId is null)
            return new ValidationError("The branch of the group was not found.");

        var input = request.Member;
        var (member, transfer) = MemberInitialInfo.Build(input.Name, input.GuardianName, input.MobileNo, input.MaritalStatus,
            group.BranchCode.Value, branchId.Value, group.Id, group.DesignationId.Value, request.UserId, DateTime.Now);
        context.TblMembers.Add(member);
        context.TblMemberTransfers.Add(transfer);

        await unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Ok(member.Id);
    }
}
#endregion
