using FluentResults;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using QubeFin.Core.Results;
using QubeFin.Global.Application.Members.Models;
using QubeFin.Persistence;

namespace QubeFin.Global.Application.Members.Queries;

#region --- BANK ACCOUNT ---
// The member's active (verified) bank account, or null when there is none yet.
public record GetMemberBankAccountQuery(Guid MemberId) : IRequest<Result<MemberBankAccountResponse?>>;

public class GetMemberBankAccountQueryValidator : AbstractValidator<GetMemberBankAccountQuery>
{
    public GetMemberBankAccountQueryValidator()
    {
        RuleFor(v => v.MemberId).NotEmpty().WithMessage("Member Id is required.");
    }
}

internal sealed class GetMemberBankAccountQueryHandler(QubeFinDataContext context)
    : IRequestHandler<GetMemberBankAccountQuery, Result<MemberBankAccountResponse?>>
{
    public async Task<Result<MemberBankAccountResponse?>> Handle(GetMemberBankAccountQuery query, CancellationToken cancellationToken)
    {
        if (!await context.TblMembers.AnyAsync(m => m.Id == query.MemberId, cancellationToken))
            return new RecordNotFoundError("Member not found");
        return Result.Ok(await MemberKyc.ActiveBankAccountAsync(context, query.MemberId, cancellationToken));
    }
}
#endregion

#region --- KYC STATUS ---
// Where the member is in the onboarding: signed application form, personal info, Aadhaar eKYC, Voter ID, bank account.
public record GetMemberKycStatusQuery(Guid MemberId) : IRequest<Result<MemberKycStatusResponse>>;

public record MemberKycDocumentStatus(bool Verified, string? Number, DateTime? VerifiedOn, string? Remarks);

public record MemberKycStatusResponse(
    Guid MemberId,
    string? MemberCode,
    string FullName,
    string? GuardianName,
    Guid? GroupId,
    string? GroupName,
    string? GroupCode,
    string MobileNo,
    bool IsMobileVerified,
    bool ApplicationFormUploaded,
    bool PersonalInfoSaved,
    MemberKycDocumentStatus Aadhaar,
    MemberKycDocumentStatus VoterId,
    MemberBankAccountResponse? BankAccount,
    // ApplicationForm, PersonalInfo, Aadhaar, VoterId, BankAccount or Completed: the first step still to do
    string Stage);

public class GetMemberKycStatusQueryValidator : AbstractValidator<GetMemberKycStatusQuery>
{
    public GetMemberKycStatusQueryValidator()
    {
        RuleFor(v => v.MemberId).NotEmpty().WithMessage("Member Id is required.");
    }
}

internal sealed class GetMemberKycStatusQueryHandler(QubeFinDataContext context)
    : IRequestHandler<GetMemberKycStatusQuery, Result<MemberKycStatusResponse>>
{
    public async Task<Result<MemberKycStatusResponse>> Handle(GetMemberKycStatusQuery query, CancellationToken cancellationToken)
    {
        var statuses = await MemberKyc.StatusesAsync(context, [query.MemberId], cancellationToken);
        if (statuses.Count == 0) return new RecordNotFoundError("Member not found");
        return Result.Ok(statuses[0]);
    }
}
#endregion

#region --- GROUP MEMBERS KYC STATUS ---
// The KYC status of every member of a group in one call (same order as the group's member list).
public record GetGroupMembersKycStatusQuery(Guid GroupId) : IRequest<Result<List<MemberKycStatusResponse>>>;

public class GetGroupMembersKycStatusQueryValidator : AbstractValidator<GetGroupMembersKycStatusQuery>
{
    public GetGroupMembersKycStatusQueryValidator()
    {
        RuleFor(v => v.GroupId).NotEmpty().WithMessage("Group Id is required.");
    }
}

internal sealed class GetGroupMembersKycStatusQueryHandler(QubeFinDataContext context)
    : IRequestHandler<GetGroupMembersKycStatusQuery, Result<List<MemberKycStatusResponse>>>
{
    public async Task<Result<List<MemberKycStatusResponse>>> Handle(GetGroupMembersKycStatusQuery query, CancellationToken cancellationToken)
    {
        if (!await context.TblGroups.AnyAsync(g => g.Id == query.GroupId, cancellationToken))
            return new RecordNotFoundError("Group not found.");

        var memberIds = await context.TblMembers.AsNoTracking()
            .Where(m => m.GroupId == query.GroupId)
            .OrderBy(m => m.CreatedOn).ThenBy(m => m.FullName)
            .Select(m => m.Id)
            .ToListAsync(cancellationToken);
        return Result.Ok(await MemberKyc.StatusesAsync(context, memberIds, cancellationToken));
    }
}
#endregion

#region --- GROUPS KYC SUMMARY ---
// KYC counts of many groups in one call. A member is KYC verified once Aadhaar and Voter ID are both verified.
public record GetGroupsKycSummaryQuery(List<Guid>? GroupIds) : IRequest<Result<List<GroupKycSummaryResponse>>>;

public record GroupKycSummaryResponse(Guid GroupId, int Members, int Verified, int Pending);

public class GetGroupsKycSummaryQueryValidator : AbstractValidator<GetGroupsKycSummaryQuery>
{
    public GetGroupsKycSummaryQueryValidator()
    {
        RuleFor(v => v.GroupIds).NotEmpty().WithMessage("Group Ids are required.");
        RuleFor(v => v.GroupIds!.Count).LessThanOrEqualTo(500).WithMessage("At most 500 groups at a time.")
            .When(v => v.GroupIds is not null);
    }
}

internal sealed class GetGroupsKycSummaryQueryHandler(QubeFinDataContext context)
    : IRequestHandler<GetGroupsKycSummaryQuery, Result<List<GroupKycSummaryResponse>>>
{
    public async Task<Result<List<GroupKycSummaryResponse>>> Handle(GetGroupsKycSummaryQuery query, CancellationToken cancellationToken)
    {
        var groupIds = query.GroupIds!.Distinct().ToList();

        // one row per member: verified when the member is Aadhaar verified (and the Aadhaar document, if any, is verified)
        // and the Voter ID document is verified. Same rule as MemberKyc.StatusesAsync.
        var rows = await context.TblMembers.AsNoTracking()
            .Where(m => m.GroupId != null && groupIds.Contains(m.GroupId.Value))
            .Select(m => new
            {
                GroupId = m.GroupId!.Value,
                Verified = m.IsAadharVerified
                    && !m.TblMemberDocuments.Any(d => d.CoBorrowerId == null && !d.IsVerify
                        && (d.KycDocument.Name.ToLower().Contains("aadhar") || d.KycDocument.Name.ToLower().Contains("aadhaar")))
                    && m.TblMemberDocuments.Any(d => d.CoBorrowerId == null && d.IsVerify && d.KycDocument.Name.ToLower().Contains("voter"))
            })
            .GroupBy(r => r.GroupId)
            .Select(g => new { GroupId = g.Key, Members = g.Count(), Verified = g.Count(r => r.Verified) })
            .ToListAsync(cancellationToken);

        var byGroup = rows.ToDictionary(r => r.GroupId);
        return Result.Ok(groupIds
            .Select(id => byGroup.TryGetValue(id, out var r)
                ? new GroupKycSummaryResponse(id, r.Members, r.Verified, r.Members - r.Verified)
                : new GroupKycSummaryResponse(id, 0, 0, 0))
            .ToList());
    }
}
#endregion

internal static class MemberKyc
{
    // The KYC status of many members with a fixed number of queries (not one round per member). Members not found are left out.
    public static async Task<List<MemberKycStatusResponse>> StatusesAsync(QubeFinDataContext context, IReadOnlyList<Guid> memberIds, CancellationToken cancellationToken)
    {
        if (memberIds.Count == 0) return [];
        var ids = memberIds.Distinct().ToList();

        var members = await context.TblMembers.AsNoTracking()
            .Where(m => ids.Contains(m.Id))
            .Select(m => new
            {
                m.Id, m.Code, m.FullName, m.GuardianName, m.SpouseName, m.MobileNo, m.IsMobileVerified, m.DateOfBirth, m.Gender, m.IsAadharVerified, m.AadharNo,
                GroupId = m.GroupId ?? context.TblMemberTransfers.Where(t => t.MemberId == m.Id).Select(t => (Guid?)t.GroupId).FirstOrDefault()
            })
            .ToListAsync(cancellationToken);
        if (members.Count == 0) return [];

        var groupIds = members.Where(m => m.GroupId != null).Select(m => m.GroupId!.Value).Distinct().ToList();
        var groups = await context.TblGroups.AsNoTracking()
            .Where(g => groupIds.Contains(g.Id))
            .Select(g => new { g.Id, g.Name, g.Code })
            .ToDictionaryAsync(g => g.Id, cancellationToken);

        var documents = (await context.TblMemberDocuments.AsNoTracking()
            .Where(d => d.MemberId != null && ids.Contains(d.MemberId.Value) && d.CoBorrowerId == null)
            .Select(d => new { MemberId = d.MemberId!.Value, Type = d.KycDocument.Name.ToLower(), d.DocumentNo, d.IsVerify, d.Remarks, d.FontSideFileSequence, On = d.LastModifiedOn ?? d.CreatedOn })
            .ToListAsync(cancellationToken))
            .ToLookup(d => d.MemberId);

        // Same rule as MemberApplicationForm.IsLockedAsync: a member with a transfer row is locked until the signed form is uploaded
        var transferred = (await context.TblMemberTransfers.AsNoTracking()
            .Where(t => ids.Contains(t.MemberId))
            .Select(t => t.MemberId)
            .ToListAsync(cancellationToken)).ToHashSet();
        var formName = MemberApplicationForm.KycDocumentName.ToLower();

        var banks = await ActiveBankAccountsAsync(context, ids, cancellationToken);

        var result = new List<MemberKycStatusResponse>(members.Count);
        foreach (var id in memberIds.Distinct())
        {
            var member = members.FirstOrDefault(m => m.Id == id);
            if (member is null) continue;
            var docs = documents[id].ToList();

            var applicationFormUploaded = !transferred.Contains(id)
                || docs.Any(d => d.Type == formName && !string.IsNullOrEmpty(d.FontSideFileSequence));
            var personalInfoSaved = member.DateOfBirth is not null && !string.IsNullOrWhiteSpace(member.Gender);

            var aadhaarDoc = docs.FirstOrDefault(d => d.Type.Contains("aadhar") || d.Type.Contains("aadhaar"));
            var aadhaarDigits = new string((aadhaarDoc?.DocumentNo ?? member.AadharNo ?? string.Empty).Where(char.IsDigit).ToArray());
            var aadhaar = new MemberKycDocumentStatus(
                member.IsAadharVerified && (aadhaarDoc?.IsVerify ?? true),
                aadhaarDigits.Length >= 4 ? "XXXX XXXX " + aadhaarDigits[^4..] : null,
                aadhaarDoc?.IsVerify == true ? aadhaarDoc.On : null,
                aadhaarDoc?.Remarks);

            var voterDoc = docs.FirstOrDefault(d => d.Type.Contains("voter"));
            var voter = new MemberKycDocumentStatus(voterDoc?.IsVerify == true, voterDoc?.DocumentNo, voterDoc?.IsVerify == true ? voterDoc.On : null, voterDoc?.Remarks);

            banks.TryGetValue(id, out var bank);

            var stage = !applicationFormUploaded ? "ApplicationForm"
                : !personalInfoSaved ? "PersonalInfo"
                : !aadhaar.Verified ? "Aadhaar"
                : !voter.Verified ? "VoterId"
                : bank is not { IsVerified: true } ? "BankAccount"
                : "Completed";

            var group = member.GroupId is { } gid && groups.TryGetValue(gid, out var g) ? g : null;
            result.Add(new MemberKycStatusResponse(member.Id, member.Code, member.FullName, member.GuardianName ?? member.SpouseName,
                member.GroupId, group?.Name, group?.Code, member.MobileNo, member.IsMobileVerified, applicationFormUploaded, personalInfoSaved, aadhaar, voter, bank, stage));
        }
        return result;
    }

    public static async Task<MemberBankAccountResponse?> ActiveBankAccountAsync(QubeFinDataContext context, Guid memberId, CancellationToken cancellationToken)
    {
        var banks = await ActiveBankAccountsAsync(context, [memberId], cancellationToken);
        return banks.TryGetValue(memberId, out var bank) ? bank : null;
    }

    private static async Task<Dictionary<Guid, MemberBankAccountResponse>> ActiveBankAccountsAsync(QubeFinDataContext context, List<Guid> memberIds, CancellationToken cancellationToken)
    {
        var rows = await context.TblApplicationBankAccounts.AsNoTracking()
            .Where(b => memberIds.Contains(b.MemberId) && b.IsActive)
            .Select(b => new { Bank = b, VerificationId = b.VerificationTransaction != null ? b.VerificationTransaction.VerificationId : null })
            .ToListAsync(cancellationToken);
        return rows
            .GroupBy(r => r.Bank.MemberId)
            .ToDictionary(g => g.Key, g =>
            {
                var latest = g.OrderByDescending(r => r.Bank.CreatedOn).First();
                return MemberBankAccounts.Map(latest.Bank, latest.VerificationId);
            });
    }
}
