using System;
using System.Collections.Generic;

namespace QubeFin.Persistence.Entities;

public partial class TblApplicationBankAccount
{
    public Guid Id { get; set; }

    public Guid MemberId { get; set; }

    public Guid? LoanApplicationId { get; set; }

    public string AccountNumber { get; set; } = null!;

    public string Ifsc { get; set; } = null!;

    public string? AccountType { get; set; }

    public string AccountHolderName { get; set; } = null!;

    public string? NameAtBank { get; set; }

    public decimal? NameMatchScore { get; set; }

    public string? NameMatchResult { get; set; }

    public string? BankName { get; set; }

    public string? BranchName { get; set; }

    public string? City { get; set; }

    public string? Utr { get; set; }

    public Guid? VerificationTransactionId { get; set; }

    public bool IsVerified { get; set; }

    public DateTime? VerifiedOn { get; set; }

    public bool IsActive { get; set; }

    public Guid CreatedBy { get; set; }

    public DateTime CreatedOn { get; set; }

    public Guid? LastModifiedBy { get; set; }

    public DateTime? LastModifiedOn { get; set; }

    public virtual TblLoanApplication? LoanApplication { get; set; }

    public virtual TblMember Member { get; set; } = null!;

    public virtual TblVerificationTransaction? VerificationTransaction { get; set; }
}
