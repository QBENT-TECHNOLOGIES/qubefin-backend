using System.Text.Json;
using FluentResults;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using QubeFin.Core.Results;
using QubeFin.External.Persistence.Repositories;
using QubeFin.Global.Persistence.Repositories;
using QubeFin.Persistence;
using QubeFin.Persistence.Entities;
using QubeFin.External.Application.Verifications;

namespace QubeFin.Global.Application.Members.Commands;

#region --- COMMAND ---
// Verifies the member's voter ID with Cashfree and, when it is Valid, saves the Voter ID document on the member
// (number, verified, the voter photo as its file). The address is not touched: it comes from the Aadhaar verification.
public record VerifyMemberVoterIdCommand(Guid UserId, Guid MemberId, string? EpicNumber) : IRequest<Result<MemberVoterIdResponse>>;
#endregion

#region --- RESPONSE ---
public record MemberVoterIdResponse(
    VerificationResponse Verification,
    bool NameMatches,
    bool DocumentSaved,
    bool PhotoSaved);
#endregion

#region --- VALIDATOR ---
public class VerifyMemberVoterIdCommandValidator : AbstractValidator<VerifyMemberVoterIdCommand>
{
    public VerifyMemberVoterIdCommandValidator()
    {
        RuleFor(v => v.UserId).NotEmpty().WithMessage("User Id is required.");
        RuleFor(v => v.MemberId).NotEmpty().WithMessage("Member Id is required.");
        RuleFor(v => v.EpicNumber).Matches("^[A-Za-z]{3}[0-9]{7}$").WithMessage("Voter ID (EPIC) number is not valid.")
            .When(v => !string.IsNullOrWhiteSpace(v.EpicNumber));
    }
}
#endregion

#region --- HANDLER ---
internal sealed class VerifyMemberVoterIdCommandHandler(
    QubeFinDataContext context,
    IUnitOfWork unitOfWork,
    IVerificationService verificationService,
    IAwsFileStorage fileStorage,
    IHttpClientFactory httpClientFactory)
    : IRequestHandler<VerifyMemberVoterIdCommand, Result<MemberVoterIdResponse>>
{
    private const string KycFolder = "MemberKyc";
    private const long MaxPhotoBytes = 5 * 1024 * 1024; // 5 MB

    public async Task<Result<MemberVoterIdResponse>> Handle(VerifyMemberVoterIdCommand command, CancellationToken cancellationToken)
    {
        // Same rule as the KYC screen: a member made from a group stays locked until the signed application form is uploaded
        if (await MemberApplicationForm.IsLockedAsync(context, command.MemberId, cancellationToken))
            return new ValidationError("Upload the signed Member Application Form first.");

        var member = await context.TblMembers.FirstOrDefaultAsync(m => m.Id == command.MemberId, cancellationToken);
        if (member is null) return new RecordNotFoundError("Member not found");

        // The Voter ID document type (found by name, as the KYC screen does)
        var voterTypes = await context.TblKycDocuments.AsNoTracking()
            .Where(k => k.Name.ToLower().Contains("voter"))
            .ToListAsync(cancellationToken);
        if (voterTypes.Count == 0) return new ValidationError("The Voter ID document type is not set up.");
        if (voterTypes.Count > 1) return new ValidationError("More than one Voter ID document type exists.");
        var voterType = voterTypes[0];

        var document = await context.TblMemberDocuments
            .FirstOrDefaultAsync(d => d.MemberId == command.MemberId && d.CoBorrowerId == null && d.KycDocumentId == voterType.Id, cancellationToken);

        // The number: the one typed now, else the one already on the member's Voter ID document
        var epic = (string.IsNullOrWhiteSpace(command.EpicNumber) ? document?.DocumentNo : command.EpicNumber)?.Trim().ToUpperInvariant();
        if (string.IsNullOrWhiteSpace(epic)) return new ValidationError("Enter the member's Voter ID (EPIC) number.");

        var verified = await verificationService.VerifyVoterIdAsync(
            new VoterIdVerifyRequest(epic, null, "Member", command.MemberId), command.UserId, cancellationToken);
        if (verified.IsFailed) return Result.Fail<MemberVoterIdResponse>(verified.Errors);

        var verification = verified.Value;
        var nameMatches = SameName(member.FullName, verification.ResultName);
        if (verification.Status != "Valid")
            return Result.Ok(new MemberVoterIdResponse(verification, nameMatches, false, false));

        var now = DateTime.Now;
        var remarks = $"Verified by Cashfree (ref {verification.ProviderReferenceId})";
        if (document is null)
        {
            document = new TblMemberDocument
            {
                Id = Guid.NewGuid(),
                MemberId = command.MemberId,
                KycDocumentId = voterType.Id,
                CreatedBy = command.UserId,
                CreatedOn = now
            };
            context.TblMemberDocuments.Add(document);
        }
        else
        {
            document.LastModifiedBy = command.UserId;
            document.LastModifiedOn = now;
        }
        document.DocumentNo = epic;
        document.IsVerify = true;
        document.Remarks = remarks;

        var photoSaved = await SavePhotoAsync(document, verification.Result, epic, cancellationToken);

        await unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Ok(new MemberVoterIdResponse(verification, nameMatches, true, photoSaved));
    }

    // The voter photo link from Cashfree (it expires after 24 hours) is downloaded and kept as the document's front side.
    // A photo that cannot be fetched is not an error: the document is still saved.
    private async Task<bool> SavePhotoAsync(TblMemberDocument document, JsonElement? result, string epic, CancellationToken cancellationToken)
    {
        var url = result is { ValueKind: JsonValueKind.Object } r && r.TryGetProperty("photo", out var p) && p.ValueKind == JsonValueKind.String ? p.GetString() : null;
        if (string.IsNullOrWhiteSpace(url) || !Uri.TryCreate(url, UriKind.Absolute, out var uri) || uri.Scheme != Uri.UriSchemeHttps)
            return false;
        try
        {
            using var response = await httpClientFactory.CreateClient().GetAsync(uri, HttpCompletionOption.ResponseHeadersRead, cancellationToken);
            if (!response.IsSuccessStatusCode) return false;
            var contentType = response.Content.Headers.ContentType?.MediaType ?? "image/png";
            if (!contentType.StartsWith("image/", StringComparison.OrdinalIgnoreCase)) return false;
            if (response.Content.Headers.ContentLength > MaxPhotoBytes) return false;

            await using var source = await response.Content.ReadAsStreamAsync(cancellationToken);
            using var buffer = new MemoryStream();
            await source.CopyToAsync(buffer, cancellationToken);
            if (buffer.Length == 0 || buffer.Length > MaxPhotoBytes) return false;
            buffer.Position = 0;

            var extension = contentType.Contains("jpeg", StringComparison.OrdinalIgnoreCase) || contentType.Contains("jpg", StringComparison.OrdinalIgnoreCase) ? "jpg" : "png";
            var displayName = $"VoterId_{epic}.{extension}";
            document.FontSideFileSequence = await fileStorage.UploadAsync(buffer, displayName, KycFolder, cancellationToken);
            document.FontSideFileName = displayName;
            return true;
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or Amazon.S3.AmazonS3Exception)
        {
            return false;
        }
    }

    private static bool SameName(string? a, string? b) =>
        !string.IsNullOrWhiteSpace(a) && !string.IsNullOrWhiteSpace(b)
        && string.Equals(Normalize(a), Normalize(b), StringComparison.OrdinalIgnoreCase);

    private static string Normalize(string name) => string.Join(' ', name.Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries));
}
#endregion
