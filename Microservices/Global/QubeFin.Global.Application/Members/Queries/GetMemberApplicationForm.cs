using FluentResults;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using QubeFin.Core.Results;
using QubeFin.External.Persistence.Repositories;
using QubeFin.Global.Persistence.Repositories;
using QubeFin.Persistence;

namespace QubeFin.Global.Application.Members.Queries;

#region --- QUERY ---
public record GetMemberApplicationFormQuery(Guid MemberId, Guid EmployeeId) : IRequest<Result<MemberApplicationFormResponse>>;
#endregion

#region --- VALIDATOR ---
public class GetMemberApplicationFormQueryValidator : AbstractValidator<GetMemberApplicationFormQuery>
{
    public GetMemberApplicationFormQueryValidator()
    {
        RuleFor(v => v.MemberId).NotEmpty().WithMessage("Member Id is required.");
    }
}
#endregion

#region --- RESPONSE ---
public class MemberApplicationFormResponse
{
    public Guid MemberId { get; set; }
    // True once the signed form is uploaded.
    public bool Uploaded { get; set; }
    public string? FileName { get; set; }
    public string? FileUrl { get; set; }
    public DateTime? UploadedOn { get; set; }
    // Only the Credit Officer who owns the member's group can upload the signed form.
    public bool CanUpload { get; set; }
    // The member was made from a group and the signed form is not uploaded yet: the rest of the member data is locked.
    public bool Locked { get; set; }
    // The member was made from a group (so the signed form applies).
    public bool Required { get; set; }
}
#endregion

#region --- HANDLER ---
internal sealed class GetMemberApplicationFormQueryHandler(
    QubeFinDataContext context,
    IAwsFileStorage fileStorage) : IRequestHandler<GetMemberApplicationFormQuery, Result<MemberApplicationFormResponse>>
{
    public async Task<Result<MemberApplicationFormResponse>> Handle(GetMemberApplicationFormQuery request, CancellationToken cancellationToken)
    {
        var member = await context.TblMembers.AsNoTracking()
            .Where(m => m.Id == request.MemberId)
            .Select(m => new { m.Id, m.GroupId })
            .FirstOrDefaultAsync(cancellationToken);
        if (member is null)
            return new RecordNotFoundError("Member not found.");

        var response = new MemberApplicationFormResponse { MemberId = member.Id };
        response.Required = await context.TblMemberTransfers.AsNoTracking().AnyAsync(x => x.MemberId == member.Id, cancellationToken);

        // The signed form is the member document of the type "Member Application Form".
        var document = await context.TblMemberDocuments.AsNoTracking()
            .Where(d => d.MemberId == request.MemberId && d.KycDocument.Name == MemberApplicationForm.KycDocumentName)
            .OrderByDescending(d => d.CreatedOn)
            .FirstOrDefaultAsync(cancellationToken);
        if (document is not null && !string.IsNullOrWhiteSpace(document.FontSideFileSequence))
        {
            response.Uploaded = true;
            response.FileName = document.FontSideFileName;
            response.UploadedOn = document.LastModifiedOn ?? document.CreatedOn;
            // A problem with the file storage must not stop the page from opening.
            try { response.FileUrl = await fileStorage.GetUrlAsync(MemberApplicationForm.Folder, document.FontSideFileSequence); }
            catch { response.FileUrl = null; }
        }

        // Only the Credit Officer who owns the group.
        if (member.GroupId.HasValue)
        {
            response.CanUpload = await context.TblGroups.AsNoTracking().AnyAsync(g =>
                g.Id == member.GroupId
                && g.DesignationId != null
                && context.TblEmployeeDesignations.Any(ed => ed.EmployeeId == request.EmployeeId
                    && ed.EffectiveTo == null && ed.DesignationId == g.DesignationId), cancellationToken);
        }

        response.Locked = response.Required && !response.Uploaded;
        return Result.Ok(response);
    }
}
#endregion
