using FluentResults;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using QubeFin.External.Persistence.Repositories;
using QubeFin.Global.Application.Members.Aadhaar;
using QubeFin.Global.Persistence.Repositories;
using QubeFin.Persistence;

namespace QubeFin.Global.Application.Members.Queries;

#region --- QUERY ---
// Masked = true is for the screens that only view the documents: the Aadhaar number comes back as XXXX XXXX 1234.
public record GetMemberDocumentsQuery(Guid MemberId, bool Masked = false)
    : IRequest<Result<List<MemberDocumentResponse>>>;
#endregion

#region --- VALIDATOR ---
public class GetMemberDocumentsQueryValidator : AbstractValidator<GetMemberDocumentsQuery>
{
    public GetMemberDocumentsQueryValidator()
    {
        RuleFor(v => v.MemberId).NotEmpty().WithMessage("Member Id is required.");
    }
}
#endregion

#region --- RESPONSE ---
public record MemberDocumentResponse(
    Guid Id,
    Guid? MemberId,
    Guid KycDocumentId,
    string KycDocumentName,
    bool IsDateValidate,
    string DocumentNo,
    DateOnly? IssueDate,
    DateOnly? ExpiryDate,
    string? FontSideFileName,
    string? FontSideFileSequence,
    string? FontSideFileUrl,
    string? BackSideFileName,
    string? BackSideFileSequence,
    string? BackSideFileUrl,
    bool IsVerify,
    string? Remarks
);
#endregion

#region --- HANDLER ---
internal sealed class GetMemberDocumentsQueryHandler(
    QubeFinDataContext context,
    IAwsFileStorage fileStorage)
    : IRequestHandler<GetMemberDocumentsQuery, Result<List<MemberDocumentResponse>>>
{
    private const string KycFolder = "MemberKyc";

    private static bool IsAadhaar(string name) =>
        name.Contains("aadhaar", StringComparison.OrdinalIgnoreCase) || name.Contains("aadhar", StringComparison.OrdinalIgnoreCase);

    public async Task<Result<List<MemberDocumentResponse>>> Handle(
        GetMemberDocumentsQuery request,
        CancellationToken cancellationToken)
    {
        var docs = await context.TblMemberDocuments
            .AsNoTracking()
            .Include(d => d.KycDocument)
            // The signed Member Application Form is shown on its own box, not in the KYC list.
            .Where(d => d.MemberId == request.MemberId && d.CoBorrowerId == null
                && d.KycDocument.Name != MemberApplicationForm.KycDocumentName)
            .OrderBy(d => d.KycDocument.Sequence)
            .ToListAsync(cancellationToken);

        var responses = new List<MemberDocumentResponse>(docs.Count);

        foreach (var d in docs)
        {
            var fontUrl = !string.IsNullOrWhiteSpace(d.FontSideFileSequence)
                ? await fileStorage.GetUrlAsync(KycFolder, d.FontSideFileSequence)
                : null;

            var backUrl = !string.IsNullOrWhiteSpace(d.BackSideFileSequence)
                ? await fileStorage.GetUrlAsync(KycFolder, d.BackSideFileSequence)
                : null;

            responses.Add(new MemberDocumentResponse(
                d.Id,
                d.MemberId,
                d.KycDocumentId,
                d.KycDocument.Name,
                d.KycDocument.IsDateValidate,
                request.Masked && IsAadhaar(d.KycDocument.Name) ? AadhaarText.MaskForView(d.DocumentNo) ?? d.DocumentNo : d.DocumentNo,
                d.IssueDate,
                d.ExpiryDate,
                d.FontSideFileName,
                d.FontSideFileSequence,
                fontUrl,
                d.BackSideFileName,
                d.BackSideFileSequence,
                backUrl,
                d.IsVerify,
                d.Remarks
            ));
        }

        return Result.Ok(responses);
    }
}
#endregion