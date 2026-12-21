using QubeFin.Persistence.Entities;

namespace QubeFin.Global.Application.Members
{
    // A member is first entered with the initial info only (name, husband/father name, mobile no, marital status).
    // The rest is filled later on the Member page. Used at Group Creation and when a member is added to a group.
    public static class MemberInitialInfo
    {
        // Builds the Tbl_Member row and the Tbl_MemberTransfer row of the member's place (branch + group).
        // Code is built by the database from BranchCode and CodeVal; CodeVal is set by the repository when the member is added.
        public static (TblMember Member, TblMemberTransfer Transfer) Build(
            string name, string guardianName, string mobileNo, string? maritalStatus,
            int branchCode, Guid branchOrganizationUnitId, Guid groupId, Guid designationId, Guid userId, DateTime now)
        {
            var (first, middle, last) = SplitName(name);
            var member = new TblMember
            {
                Id = Guid.NewGuid(),
                BranchCode = branchCode,
                FirstName = first,
                MiddleName = middle,
                LastName = last,
                FullName = string.Join(' ', new[] { first, middle, last }.Where(p => !string.IsNullOrEmpty(p))),
                GuardianName = string.IsNullOrWhiteSpace(guardianName) ? null : guardianName.Trim(),
                MaritalStatus = string.IsNullOrWhiteSpace(maritalStatus) ? null : maritalStatus.Trim(),
                MobileNo = mobileNo.Trim(),
                // The column cannot be NULL; the Aadhaar is entered on the Member page (the existing code also saves an empty text).
                AadharNo = string.Empty,
                GroupId = groupId,
                DesignationId = designationId,
                CreatedBy = userId,
                CreatedOn = now
            };
            var transfer = new TblMemberTransfer
            {
                Id = Guid.NewGuid(),
                MemberId = member.Id,
                OrganizationUnitId = branchOrganizationUnitId,
                GroupId = groupId,
                EffectiveFrom = now
            };
            return (member, transfer);
        }

        // First word = First Name, last word = Last Name, the rest = Middle Name (a one-word name has no last name).
        public static (string First, string? Middle, string? Last) SplitName(string name)
        {
            var parts = name.Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            if (parts.Length == 0) return (string.Empty, null, null);
            if (parts.Length == 1) return (parts[0], null, null);
            if (parts.Length == 2) return (parts[0], null, parts[1]);
            return (parts[0], string.Join(' ', parts[1..^1]), parts[^1]);
        }
    }
}
