using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using QubeFin.Persistence;
using QubeFin.Persistence.Models.Global;
using QubeFin.Persistence.Entities;
using QubeFin.Persistence.Mappers.Global;
using QubeFin.Persistence.Models.Members;

namespace QubeFin.Global.Persistence.Repositories;

public interface IMemberRepository
{
    Task<Member?> GetByIdAsync(Guid id);
    Task AddAsync(Member member);
    Task UpdateAsync(Member member);

    // --- Application form lock / group checks ---
    Task<bool> IsApplicationFormLockedAsync(Guid memberId, string applicationFormKycDocumentName, CancellationToken cancellationToken);
    Task<MemberGroupInfo?> GetMemberGroupInfoAsync(Guid memberId, CancellationToken cancellationToken);
    Task<bool> IsGroupOwnerAsync(Guid groupId, Guid employeeId, CancellationToken cancellationToken);

    // --- Member entity reads ---
    Task<Guid?> GetLatestDesignationIdAsync(Guid employeeId, CancellationToken cancellationToken);
    Task<TblMember?> GetMemberEntityAsync(Guid memberId, CancellationToken cancellationToken);
    Task<TblMember?> GetMemberEntityNoTrackingAsync(Guid memberId, CancellationToken cancellationToken);
    Task<TblMember?> FindMemberEntityAsync(Guid memberId, CancellationToken cancellationToken);
    Task<MemberNameInfo?> GetMemberNameInfoAsync(Guid memberId, CancellationToken cancellationToken);
    Task<string?> GetMemberFullNameAsync(Guid memberId, CancellationToken cancellationToken);

    // --- KYC document types ---
    Task<Guid?> GetKycDocumentIdByNameAsync(string name, CancellationToken cancellationToken);
    Task<List<TblKycDocument>> GetVoterKycDocumentsAsync(CancellationToken cancellationToken);
    Task<List<TblKycDocument>> GetAadhaarKycDocumentsAsync(CancellationToken cancellationToken);
    Task<Dictionary<Guid, string>> GetKycDocumentNamesAsync(List<Guid> kycDocumentIds, CancellationToken cancellationToken);

    // --- Member documents ---
    Task<List<TblMemberDocument>> GetEditableMemberDocumentsAsync(Guid memberId, string excludedKycDocumentName, CancellationToken cancellationToken);
    Task<TblMemberDocument?> GetMemberDocumentAsync(Guid memberId, Guid kycDocumentId, CancellationToken cancellationToken);
    Task<TblMemberDocument?> GetMemberOwnDocumentAsync(Guid memberId, Guid kycDocumentId, CancellationToken cancellationToken);
    void AddMemberDocument(TblMemberDocument document);
    void RemoveMemberDocuments(List<TblMemberDocument> documents);

    // --- Member addresses ---
    Task<List<TblMemberAddress>> GetMemberAddressesAsync(Guid memberId, CancellationToken cancellationToken);
    void AddMemberAddress(TblMemberAddress address);
    void RemoveMemberAddresses(List<TblMemberAddress> addresses);

    // --- Member bank accounts ---
    Task<IDbContextTransaction> BeginTransactionAsync(CancellationToken cancellationToken);
    Task DeactivateActiveBankAccountsAsync(Guid memberId, Guid userId, DateTime modifiedOn, CancellationToken cancellationToken);
    void AddBankAccount(TblApplicationBankAccount bankAccount);
    Task<TblApplicationBankAccount?> GetBankAccountByVerificationTransactionIdAsync(Guid verificationTransactionId, CancellationToken cancellationToken);

    // --- Member List ([Global].[USP_SearchMembers]) ---
    Task<List<MemberSearchRowResult>> SearchAsync(ListScope scope, int? branchCode, Guid? groupId, string? searchText, string? sortOn, string? sortDirection, int pageIndex, int pageSize, CancellationToken cancellationToken);
}


public sealed record MemberGroupInfo(Guid Id, Guid? GroupId);

public sealed record MemberNameInfo(string? FullName);

public class MemberRepository(QubeFinDataContext context) : IMemberRepository
{
    public async Task<List<MemberSearchRowResult>> SearchAsync(ListScope scope, int? branchCode, Guid? groupId, string? searchText, string? sortOn, string? sortDirection, int pageIndex, int pageSize, CancellationToken cancellationToken)
    {
        var branchCodes = string.Join(',', scope.BranchCodes);
        var designationIds = string.Join(',', scope.OwnDesignationIds);
        return await context.SP_SearchMembers(scope.SeesAll, branchCodes, designationIds, branchCode, groupId, searchText, sortOn, sortDirection, pageIndex, pageSize, cancellationToken);
    }

    public async Task AddAsync(Member member)
    {
        await context.TblMembers.AddAsync(member.ToEntity());
    }

    public async Task UpdateAsync(Member member)
    {
        var existing = await context.TblMembers
            .FirstOrDefaultAsync(x => x.Id == member.Id);

        if (existing is null)
        {
            return;
        }

        var updated = member.ToEntity();

        existing.BranchCode = updated.BranchCode;
        existing.GroupId = updated.GroupId;
        existing.Salutaion = updated.Salutaion;
        existing.FirstName = updated.FirstName;
        existing.MiddleName = updated.MiddleName;
        existing.LastName = updated.LastName;
        existing.FullName = updated.FullName;
        existing.GuardianName = updated.GuardianName;
        existing.MotherName = updated.MotherName;
        existing.SpouseName = updated.SpouseName;
        existing.DateOfBirth = updated.DateOfBirth;
        existing.Gender = updated.Gender;
        existing.Religion = updated.Religion;
        existing.Caste = updated.Caste;
        existing.Nationality = updated.Nationality;
        existing.MaritalStatus = updated.MaritalStatus;
        existing.Qualification = updated.Qualification;
        existing.MobileNo = updated.MobileNo;
        existing.AlternateMobileNo = updated.AlternateMobileNo;
        existing.LastModifiedBy = updated.LastModifiedBy;
        existing.LastModifiedOn = updated.LastModifiedOn;
    }

    public async Task<Member?> GetByIdAsync(Guid id)
    {
        var memberEntity = await context.TblMembers
            .Include(x => x.TblMemberAddresses)
            .Include(x => x.TblMemberDocuments)
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id);

        return memberEntity is null ? null : memberEntity.ToDomain();
    }

    public async Task<bool> IsApplicationFormLockedAsync(Guid memberId, string applicationFormKycDocumentName, CancellationToken cancellationToken)
    {
        // A member made from a group (has a member transfer row) is locked until the signed form is uploaded.
        // Members created before this rule (no transfer row) are never locked.
        if (!await context.TblMemberTransfers.AnyAsync(t => t.MemberId == memberId, cancellationToken))
            return false;
        return !await context.TblMemberDocuments.AnyAsync(d => d.MemberId == memberId
            && d.KycDocument.Name == applicationFormKycDocumentName && d.FontSideFileSequence != null && d.FontSideFileSequence != "", cancellationToken);
    }

    public async Task<MemberGroupInfo?> GetMemberGroupInfoAsync(Guid memberId, CancellationToken cancellationToken)
    {
        return await context.TblMembers.AsNoTracking()
            .Where(m => m.Id == memberId)
            .Select(m => new MemberGroupInfo(m.Id, m.GroupId))
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<bool> IsGroupOwnerAsync(Guid groupId, Guid employeeId, CancellationToken cancellationToken)
    {
        return await context.TblGroups.AsNoTracking().AnyAsync(g =>
            g.Id == groupId
            && g.DesignationId != null
            && context.TblEmployeeDesignations.Any(ed => ed.EmployeeId == employeeId
                && ed.EffectiveTo == null && ed.DesignationId == g.DesignationId), cancellationToken);
    }

    public async Task<Guid?> GetLatestDesignationIdAsync(Guid employeeId, CancellationToken cancellationToken)
    {
        return await context.TblEmployeeDesignations
            .AsNoTracking()
            .Where(ed => ed.EmployeeId == employeeId)
            .OrderByDescending(ed => ed.EffectiveTo == null)
            .ThenByDescending(ed => ed.EffectiveFrom)
            .Select(ed => (Guid?)ed.DesignationId)
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<TblMember?> GetMemberEntityAsync(Guid memberId, CancellationToken cancellationToken)
    {
        return await context.TblMembers.FirstOrDefaultAsync(m => m.Id == memberId, cancellationToken);
    }

    public async Task<TblMember?> GetMemberEntityNoTrackingAsync(Guid memberId, CancellationToken cancellationToken)
    {
        return await context.TblMembers.AsNoTracking().FirstOrDefaultAsync(m => m.Id == memberId, cancellationToken);
    }

    public async Task<TblMember?> FindMemberEntityAsync(Guid memberId, CancellationToken cancellationToken)
    {
        return await context.TblMembers.FindAsync([memberId], cancellationToken);
    }

    public async Task<MemberNameInfo?> GetMemberNameInfoAsync(Guid memberId, CancellationToken cancellationToken)
    {
        return await context.TblMembers.AsNoTracking()
            .Where(m => m.Id == memberId)
            .Select(m => new MemberNameInfo(m.FullName))
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<string?> GetMemberFullNameAsync(Guid memberId, CancellationToken cancellationToken)
    {
        return await context.TblMembers.Where(m => m.Id == memberId).Select(m => m.FullName).FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<Guid?> GetKycDocumentIdByNameAsync(string name, CancellationToken cancellationToken)
    {
        return await context.TblKycDocuments.AsNoTracking()
            .Where(k => k.Name == name)
            .Select(k => (Guid?)k.Id)
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<List<TblKycDocument>> GetVoterKycDocumentsAsync(CancellationToken cancellationToken)
    {
        return await context.TblKycDocuments.AsNoTracking()
            .Where(k => k.Name.ToLower().Contains("voter"))
            .ToListAsync(cancellationToken);
    }

    public async Task<List<TblKycDocument>> GetAadhaarKycDocumentsAsync(CancellationToken cancellationToken)
    {
        return await context.TblKycDocuments.AsNoTracking()
            .Where(k => k.Name.ToLower().Contains("aadhar") || k.Name.ToLower().Contains("aadhaar"))
            .ToListAsync(cancellationToken);
    }

    public async Task<Dictionary<Guid, string>> GetKycDocumentNamesAsync(List<Guid> kycDocumentIds, CancellationToken cancellationToken)
    {
        return await context.TblKycDocuments
            .AsNoTracking()
            .Where(k => kycDocumentIds.Contains(k.Id))
            .ToDictionaryAsync(k => k.Id, k => k.Name, cancellationToken);
    }

    public async Task<List<TblMemberDocument>> GetEditableMemberDocumentsAsync(Guid memberId, string excludedKycDocumentName, CancellationToken cancellationToken)
    {
        return await context.TblMemberDocuments
            // The signed Member Application Form is kept apart: the document screen neither lists nor removes it.
            .Where(d => d.MemberId == memberId && d.CoBorrowerId == null
                && d.KycDocument.Name != excludedKycDocumentName)
            .ToListAsync(cancellationToken);
    }

    public async Task<TblMemberDocument?> GetMemberDocumentAsync(Guid memberId, Guid kycDocumentId, CancellationToken cancellationToken)
    {
        return await context.TblMemberDocuments
            .FirstOrDefaultAsync(d => d.MemberId == memberId && d.KycDocumentId == kycDocumentId, cancellationToken);
    }

    public async Task<TblMemberDocument?> GetMemberOwnDocumentAsync(Guid memberId, Guid kycDocumentId, CancellationToken cancellationToken)
    {
        return await context.TblMemberDocuments
            .FirstOrDefaultAsync(d => d.MemberId == memberId && d.CoBorrowerId == null && d.KycDocumentId == kycDocumentId, cancellationToken);
    }

    public void AddMemberDocument(TblMemberDocument document)
    {
        context.TblMemberDocuments.Add(document);
    }

    public void RemoveMemberDocuments(List<TblMemberDocument> documents)
    {
        context.TblMemberDocuments.RemoveRange(documents);
    }

    public async Task<List<TblMemberAddress>> GetMemberAddressesAsync(Guid memberId, CancellationToken cancellationToken)
    {
        return await context.TblMemberAddresses
            .Where(a => a.MemberId == memberId)
            .ToListAsync(cancellationToken);
    }

    public void AddMemberAddress(TblMemberAddress address)
    {
        context.TblMemberAddresses.Add(address);
    }

    public void RemoveMemberAddresses(List<TblMemberAddress> addresses)
    {
        context.TblMemberAddresses.RemoveRange(addresses);
    }

    public async Task<IDbContextTransaction> BeginTransactionAsync(CancellationToken cancellationToken)
    {
        return await context.Database.BeginTransactionAsync(cancellationToken);
    }

    public async Task DeactivateActiveBankAccountsAsync(Guid memberId, Guid userId, DateTime modifiedOn, CancellationToken cancellationToken)
    {
        // Switched off without loading it: the scaffold maps member -> bank account as one-to-one (filtered unique index),
        // so tracking the old and the new row together would make EF delete the old one.
        await context.TblApplicationBankAccounts
            .Where(b => b.MemberId == memberId && b.IsActive)
            .ExecuteUpdateAsync(s => s
                .SetProperty(b => b.IsActive, false)
                .SetProperty(b => b.LastModifiedBy, userId)
                .SetProperty(b => b.LastModifiedOn, modifiedOn), cancellationToken);
    }

    public void AddBankAccount(TblApplicationBankAccount bankAccount)
    {
        context.TblApplicationBankAccounts.Add(bankAccount);
    }

    public async Task<TblApplicationBankAccount?> GetBankAccountByVerificationTransactionIdAsync(Guid verificationTransactionId, CancellationToken cancellationToken)
    {
        return await context.TblApplicationBankAccounts.AsNoTracking()
            .FirstOrDefaultAsync(b => b.VerificationTransactionId == verificationTransactionId, cancellationToken);
    }
}