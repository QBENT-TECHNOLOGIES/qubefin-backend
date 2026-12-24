using Microsoft.EntityFrameworkCore;
using QubeFin.Persistence;
using QubeFin.Persistence.Mappers.Loan;
using QubeFin.Persistence.Models.Loan;

namespace QubeFin.Loan.Persistence.Repositories;

/// <summary>Ledger ids a loan product posts to (null = not mapped).</summary>
public record LoanLedgerIds(
    Guid? Principal, Guid? Interest, Guid? ProcessingFees, Guid? Documentation, Guid? Insurance,
    Guid? Sgst, Guid? Cgst, Guid? Igst, Guid? WriteOff, Guid? Recovery, Guid? Roundoff)
{
    public IEnumerable<Guid> All() => new[] { Principal, Interest, ProcessingFees, Documentation, Insurance, Sgst, Cgst, Igst, WriteOff, Recovery, Roundoff }
        .Where(id => id.HasValue && id.Value != Guid.Empty).Select(id => id!.Value);
}

public record LoanProductLedgerMapping(
    Guid ProductId, string ProductName, Guid? Principal, Guid? Interest, Guid? ProcessingFees, Guid? Documentation,
    Guid? Insurance, Guid? Sgst, Guid? Cgst, Guid? Igst, Guid? WriteOff, Guid? Recovery, Guid? Roundoff);

public record LedgerInfo(Guid Id, Guid AccGroupId, string Code, string Description);

/// <summary>Repayment, collection and eligibility rules stored on the loan product row.</summary>
public record LoanProductRulesData(
    string Methodology, bool TopupAllowed, int MoratoriumPeriodInMonth,
    bool PartialCollectionAllowed, bool AdvanceCollectionAllowed, bool PrepaymentCollectionAllowed,
    int MinApplicantAge, int MaxApplicantAge, int MinCoApplicantAge, int MaxCoApplicantAge,
    string? ResidenceType, int? MinResidencePeriodInMonth, int? MinBusinessExperienceInMonth, int? MaxDistanceFromBranch,
    decimal? MaxHouseholdIncome, decimal? MaxFoirPercent, decimal? MaxHouseholdIndebtedness, int? MaxNumberOfLenders,
    bool NomineeRequired, bool GroupMembershipRequired, bool CreditBureauCheck, int MaxBureauReportValidityInDays,
    decimal? MaxExistingOverdueAmount, bool WrittenOffCheck, bool KycVerificationRequired, bool DuplicateCustomerCheck,
    bool ResidenceVerificationRequired, bool GroupRecognitionTestRequired, bool NegativeLocationCheck,
    bool BankAccountVerificationRequired);

public record LoanProductRules(Guid ProductId, string ProductName, LoanProductRulesData Rules);

public interface ILoanProductRepository
{
    Task<LoanProduct?> GetByIdAsync(Guid id);
    Task<IEnumerable<LoanProduct>> GetAllAsync();
    Task AddAsync(LoanProduct product);
    Task UpdateBasicAsync(LoanProduct product);
    Task AddLoanTypeAsync(LoanType loanType);
    Task<bool> ExistsByProductCodeAsync(Guid? id, string productCode);
    Task<bool> ExistsByNameAsync(Guid? id, string name);
    Task<bool> ExistsAnyLoanTypeAsync(string name, string alias);

    /// <summary>Ledgers mapped on the product, or null when the product does not exist.</summary>
    Task<LoanProductLedgerMapping?> GetLedgerMappingAsync(Guid loanProductId, CancellationToken cancellationToken = default);
    /// <summary>The ledgers with the given ids (with their account group).</summary>
    Task<List<LedgerInfo>> GetLedgersAsync(IReadOnlyCollection<Guid> ledgerIds, CancellationToken cancellationToken = default);
    /// <summary>Sets the ledgers on the product. Returns false when the product does not exist. Caller saves.</summary>
    Task<bool> SetLedgerMappingAsync(Guid loanProductId, LoanLedgerIds ids, Guid userId, CancellationToken cancellationToken = default);

    /// <summary>Rules of the product, or null when the product does not exist.</summary>
    Task<LoanProductRules?> GetRulesAsync(Guid loanProductId, CancellationToken cancellationToken = default);
    /// <summary>Sets the rules on the product. Returns false when the product does not exist. Caller saves.</summary>
    Task<bool> SetRulesAsync(Guid loanProductId, LoanProductRulesData rules, Guid userId, CancellationToken cancellationToken = default);
}

public class LoanProductRepository(QubeFinDataContext context) : ILoanProductRepository
{
    public async Task<LoanProduct?> GetByIdAsync(Guid id)
    {
        var entity = await context.TblLoanProducts
            .Include(x => x.LoanType)
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id);

        return entity?.ToDomain();
    }
    public async Task<IEnumerable<LoanProduct>> GetAllAsync()
    {
        var entities = await context.TblLoanProducts
            .Include(x => x.LoanType)
            .AsNoTracking()
            .OrderBy(x => x.Name)
            .ToListAsync();
        return entities.Select(x => x.ToDomain());
    }
    public async Task AddAsync(LoanProduct product)
    {
        await context.TblLoanProducts.AddAsync(product.ToEntity());
    }

    public async Task UpdateBasicAsync(LoanProduct product)
    {
        var existing = await context.TblLoanProducts
            .FirstOrDefaultAsync(x => x.Id == product.Id);

        if (existing is null) return;

        existing.Name = product.Name;
        existing.Alias = product.Alias;
        existing.ProductCode = product.ProductCode;
        existing.RepaymentFrequency = product.RepaymentFrequency;
        existing.HolidayAdjustmentType = product.HolidayAdjustmentType;
        existing.LoanTypeId = product.LoanTypeId;
        existing.IsActive = product.IsActive;
        existing.LastModifiedBy = product.LastModifiedBy;
        existing.LastModifiedOn = product.LastModifiedOn;
    }
    public async Task AddLoanTypeAsync(LoanType loanType)
    {
        await context.TblLoanTypes.AddAsync(loanType.ToEntity());
    }
    public Task<bool> ExistsAnyLoanTypeAsync(string name, string alias)
    {
        return context.TblLoanTypes.AsNoTracking().AnyAsync(t => t.Name.ToLower() == name.ToLower() || t.Alias.ToLower() == alias.ToLower());
    }
    public async Task<bool> ExistsByProductCodeAsync(Guid? id, string productCode)
    {
        var code = productCode.Trim().ToLower();
        return await context.TblLoanProducts
            .AsNoTracking()
            .AnyAsync(x =>
                x.ProductCode.Trim().ToLower() == code &&
                (id == null || id == Guid.Empty || x.Id != id));
    }

    public async Task<bool> ExistsByNameAsync(Guid? id, string name)
    {
        var normalized = name.Trim().ToLower();
        return await context.TblLoanProducts
            .AsNoTracking()
            .AnyAsync(x =>
                x.Name.Trim().ToLower() == normalized &&
                (id == null || id == Guid.Empty || x.Id != id));
    }
    public Task<LoanProductLedgerMapping?> GetLedgerMappingAsync(Guid loanProductId, CancellationToken cancellationToken = default)
        => context.TblLoanProducts.AsNoTracking()
            .Where(p => p.Id == loanProductId)
            .Select(p => new LoanProductLedgerMapping(p.Id, p.Name, p.PrincipalGlaccount, p.InterestGlaccount,
                p.ProcessingFeesGlaccount, p.DocumentationGlaccount, p.InsuranceGlaccount, p.Sgstgglaccount,
                p.Cgstglaccount, p.Igstglaccount, p.LoanWriteOffGlaccount, p.LoanRecoveryGlaccount, p.RoundoffGlaccount))
            .FirstOrDefaultAsync(cancellationToken);

    public Task<List<LedgerInfo>> GetLedgersAsync(IReadOnlyCollection<Guid> ledgerIds, CancellationToken cancellationToken = default)
        => context.TblAccountLedgers.AsNoTracking()
            .Where(l => ledgerIds.Contains(l.Id))
            .Select(l => new LedgerInfo(l.Id, l.AccGroupId, l.Code, l.Description))
            .ToListAsync(cancellationToken);

    public async Task<bool> SetLedgerMappingAsync(Guid loanProductId, LoanLedgerIds ids, Guid userId, CancellationToken cancellationToken = default)
    {
        var product = await context.TblLoanProducts.FirstOrDefaultAsync(p => p.Id == loanProductId, cancellationToken);
        if (product is null)
        {
            return false;
        }

        product.PrincipalGlaccount = ids.Principal ?? Guid.Empty;
        product.InterestGlaccount = ids.Interest ?? Guid.Empty;
        product.ProcessingFeesGlaccount = ids.ProcessingFees;
        product.DocumentationGlaccount = ids.Documentation;
        product.InsuranceGlaccount = ids.Insurance;
        product.Sgstgglaccount = ids.Sgst;
        product.Cgstglaccount = ids.Cgst;
        product.Igstglaccount = ids.Igst;
        product.LoanWriteOffGlaccount = ids.WriteOff;
        product.LoanRecoveryGlaccount = ids.Recovery;
        product.RoundoffGlaccount = ids.Roundoff;
        product.LastModifiedBy = userId;
        product.LastModifiedOn = DateTime.Now;
        return true;
    }
    public async Task<LoanProductRules?> GetRulesAsync(Guid loanProductId, CancellationToken cancellationToken = default)
    {
        var p = await context.TblLoanProducts.AsNoTracking().FirstOrDefaultAsync(x => x.Id == loanProductId, cancellationToken);
        return p is null
            ? null
            : new LoanProductRules(p.Id, p.Name, new LoanProductRulesData(
                p.Methodology ?? string.Empty, p.TopupAllowed, p.MoratoriumPeriodInMonth,
                p.PartialCollectionAllowed, p.AdvanceCollectionAllowed, p.PrepaymentCollectionAllowed,
                p.MinApplicantAge, p.MaxApplicantAge, p.MinCoApplicantAge, p.MaxCoApplicantAge,
                p.ResidenceType, p.MinResidencePeriodInMonth, p.MinBusinessExperienceInMonth, p.MaxDistanceFromBranch,
                p.MaxHouseholdIncome, p.MaxFoirPercent, p.MaxHouseholdIndebtedness, p.MaxNumberOfLenders,
                p.NomineeRequired, p.GroupMembershipRequired, p.CreditBureauCheck, p.MaxBureauReportValidityInDays,
                p.MaxExistingOverdueAmount, p.WrittenOffCheck, p.KycVerificationRequired, p.DuplicateCustomerCheck,
                p.ResidenceVerificationRequired, p.GroupRecognitionTestRequired, p.NegativeLocationCheck,
                p.BankAccountVerificationRequired));
    }

    public async Task<bool> SetRulesAsync(Guid loanProductId, LoanProductRulesData r, Guid userId, CancellationToken cancellationToken = default)
    {
        var p = await context.TblLoanProducts.FirstOrDefaultAsync(x => x.Id == loanProductId, cancellationToken);
        if (p is null)
        {
            return false;
        }

        p.Methodology = r.Methodology;
        p.TopupAllowed = r.TopupAllowed;
        p.MoratoriumPeriodInMonth = r.MoratoriumPeriodInMonth;
        p.PartialCollectionAllowed = r.PartialCollectionAllowed;
        p.AdvanceCollectionAllowed = r.AdvanceCollectionAllowed;
        p.PrepaymentCollectionAllowed = r.PrepaymentCollectionAllowed;
        p.MinApplicantAge = r.MinApplicantAge;
        p.MaxApplicantAge = r.MaxApplicantAge;
        p.MinCoApplicantAge = r.MinCoApplicantAge;
        p.MaxCoApplicantAge = r.MaxCoApplicantAge;
        p.ResidenceType = r.ResidenceType;
        p.MinResidencePeriodInMonth = r.MinResidencePeriodInMonth;
        p.MinBusinessExperienceInMonth = r.MinBusinessExperienceInMonth;
        p.MaxDistanceFromBranch = r.MaxDistanceFromBranch;
        p.MaxHouseholdIncome = r.MaxHouseholdIncome;
        p.MaxFoirPercent = r.MaxFoirPercent;
        p.MaxHouseholdIndebtedness = r.MaxHouseholdIndebtedness;
        p.MaxNumberOfLenders = r.MaxNumberOfLenders;
        p.NomineeRequired = r.NomineeRequired;
        p.GroupMembershipRequired = r.GroupMembershipRequired;
        p.CreditBureauCheck = r.CreditBureauCheck;
        p.MaxBureauReportValidityInDays = r.MaxBureauReportValidityInDays;
        p.MaxExistingOverdueAmount = r.MaxExistingOverdueAmount;
        p.WrittenOffCheck = r.WrittenOffCheck;
        p.KycVerificationRequired = r.KycVerificationRequired;
        p.DuplicateCustomerCheck = r.DuplicateCustomerCheck;
        p.ResidenceVerificationRequired = r.ResidenceVerificationRequired;
        p.GroupRecognitionTestRequired = r.GroupRecognitionTestRequired;
        p.NegativeLocationCheck = r.NegativeLocationCheck;
        p.BankAccountVerificationRequired = r.BankAccountVerificationRequired;
        p.LastModifiedBy = userId;
        p.LastModifiedOn = DateTime.Now;
        return true;
    }
}
