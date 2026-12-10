using FluentResults;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using QubeFin.Core.Results;
using QubeFin.External.Persistence.Repositories;
using QubeFin.Global.Persistence.Repositories;
using QubeFin.Persistence;
using QubeFin.Persistence.Entities;

namespace QubeFin.Global.Application.Members.Commands;

#region --- COMMAND ---
public record UploadMemberApplicationFormCommand(Guid MemberId, IFormFile File, Guid UserId, Guid EmployeeId) : IRequest<Result<string>>;
#endregion

#region --- VALIDATOR ---
public class UploadMemberApplicationFormCommandValidator : AbstractValidator<UploadMemberApplicationFormCommand>
{
    public UploadMemberApplicationFormCommandValidator()
    {
        RuleFor(v => v.MemberId).NotEmpty().WithMessage("Member Id is required.");
        RuleFor(v => v.File).NotNull().WithMessage("Choose the signed form to upload.");
        RuleFor(v => v.File.Length).GreaterThan(0).WithMessage("The file is empty.")
            .LessThanOrEqualTo(MemberApplicationForm.MaxFileSizeInBytes).WithMessage("The file can be at most 5 MB.")
            .When(v => v.File != null);
        RuleFor(v => v.File.ContentType).Must(t => MemberApplicationForm.AllowedContentTypes.Contains(t))
            .WithMessage("Only PDF, JPG, PNG and WEBP files are allowed.")
            .When(v => v.File != null);
    }
}
#endregion

#region --- HANDLER ---
// Only the Credit Officer who owns the member's group uploads the signed Member Application Form (a new upload replaces the old one).
internal sealed class UploadMemberApplicationFormCommandHandler(
    QubeFinDataContext context,
    IAwsFileStorage fileStorage,
    IUnitOfWork unitOfWork) : IRequestHandler<UploadMemberApplicationFormCommand, Result<string>>
{
    public async Task<Result<string>> Handle(UploadMemberApplicationFormCommand request, CancellationToken cancellationToken)
    {
        var member = await context.TblMembers.AsNoTracking()
            .Where(m => m.Id == request.MemberId)
            .Select(m => new { m.Id, m.GroupId })
            .FirstOrDefaultAsync(cancellationToken);
        if (member is null)
            return new RecordNotFoundError("Member not found.");
        if (!member.GroupId.HasValue)
            return new ValidationError("The member is not in a group.");

        var isOwner = await context.TblGroups.AsNoTracking().AnyAsync(g =>
            g.Id == member.GroupId
            && g.DesignationId != null
            && context.TblEmployeeDesignations.Any(ed => ed.EmployeeId == request.EmployeeId
                && ed.EffectiveTo == null && ed.DesignationId == g.DesignationId), cancellationToken);
        if (!isOwner)
            return new ForbiddenError("Only the Credit Officer of the member's group can upload the signed form.");

        var kycDocumentId = await context.TblKycDocuments.AsNoTracking()
            .Where(k => k.Name == MemberApplicationForm.KycDocumentName)
            .Select(k => (Guid?)k.Id)
            .FirstOrDefaultAsync(cancellationToken);
        if (kycDocumentId is null)
            return new ValidationError($"The document type '{MemberApplicationForm.KycDocumentName}' is missing in the KYC document list.");

        var displayName = Path.GetFileName(request.File.FileName);
        string fileKey;
        await using (var stream = request.File.OpenReadStream())
        {
            fileKey = await fileStorage.UploadAsync(stream, displayName, MemberApplicationForm.Folder, cancellationToken).ConfigureAwait(false);
        }

        var now = DateTime.Now;
        var document = await context.TblMemberDocuments
            .FirstOrDefaultAsync(d => d.MemberId == request.MemberId && d.KycDocumentId == kycDocumentId, cancellationToken);
        if (document is null)
        {
            context.TblMemberDocuments.Add(new TblMemberDocument
            {
                Id = Guid.NewGuid(),
                MemberId = request.MemberId,
                KycDocumentId = kycDocumentId.Value,
                DocumentNo = MemberApplicationForm.DocumentNo,
                FontSideFileName = displayName,
                FontSideFileSequence = fileKey,
                IsVerify = false,
                CreatedBy = request.UserId,
                CreatedOn = now
            });
        }
        else
        {
            document.FontSideFileName = displayName;
            document.FontSideFileSequence = fileKey;
            document.LastModifiedBy = request.UserId;
            document.LastModifiedOn = now;
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Ok("Signed form uploaded successfully.");
    }
}
#endregion
