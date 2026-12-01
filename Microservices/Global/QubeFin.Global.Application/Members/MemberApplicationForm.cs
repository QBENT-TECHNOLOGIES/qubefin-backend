using Microsoft.EntityFrameworkCore;
using QubeFin.Persistence;

namespace QubeFin.Global.Application.Members
{
    // The signed Member Application Form is kept as a member document of its own document type.
    public static class MemberApplicationForm
    {
        // The row of Tbl_KycDocument that was added for the signed application form.
        public const string KycDocumentName = "Member Application Form";
        // Tbl_MemberDocument needs a document number; the signed form has none.
        public const string DocumentNo = "MEMBER-APPLICATION";
        // The folder of the file in the file storage.
        public const string Folder = "MemberApplication";
        public const long MaxFileSizeInBytes = 5 * 1024 * 1024; // 5 MB
        public static readonly string[] AllowedContentTypes = ["application/pdf", "image/jpeg", "image/jpg", "image/png", "image/webp"];

        // A member made from a group (has a member transfer row) is locked until the signed form is uploaded.
        // Members created before this rule (no transfer row) are never locked.
        public static async Task<bool> IsLockedAsync(QubeFinDataContext context, Guid memberId, CancellationToken cancellationToken)
        {
            if (!await context.TblMemberTransfers.AnyAsync(t => t.MemberId == memberId, cancellationToken))
                return false;
            return !await context.TblMemberDocuments.AnyAsync(d => d.MemberId == memberId
                && d.KycDocument.Name == KycDocumentName && d.FontSideFileSequence != null && d.FontSideFileSequence != "", cancellationToken);
        }
    }
}
