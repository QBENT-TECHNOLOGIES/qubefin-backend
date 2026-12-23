using System;
using System.Collections.Generic;

namespace QubeFin.Persistence.Entities;

public partial class TblLoanProduct
{
    public Guid Id { get; set; }

    public string Name { get; set; } = null!;

    public string Alias { get; set; } = null!;

    public string ProductCode { get; set; } = null!;

    public Guid LoanTypeId { get; set; }

    public bool IsActive { get; set; }

    public string Methodology { get; set; } = null!;

    public bool TopupAllowed { get; set; }

    public string RepaymentFrequency { get; set; } = null!;

    public int MoratoriumPeriodInMonth { get; set; }

    public string HolidayAdjustmentType { get; set; } = null!;

    public bool PartialCollectionAllowed { get; set; }

    public bool AdvanceCollectionAllowed { get; set; }

    public bool PrepaymentCollectionAllowed { get; set; }

    public int MinApplicantAge { get; set; }

    public int MaxApplicantAge { get; set; }

    public int MinCoApplicantAge { get; set; }

    public int MaxCoApplicantAge { get; set; }

    public decimal? MaxHouseholdIncome { get; set; }

    public decimal? MaxFoirPercent { get; set; }

    public decimal? MaxHouseholdIndebtedness { get; set; }

    public int? MaxNumberOfLenders { get; set; }

    public string? ResidenceType { get; set; }

    public int? MinResidencePeriodInMonth { get; set; }

    public int? MinBusinessExperienceInMonth { get; set; }

    public int? MaxDistanceFromBranch { get; set; }

    public bool NomineeRequired { get; set; }

    public bool GroupMembershipRequired { get; set; }

    public bool CreditBureauCheck { get; set; }

    public int MaxBureauReportValidityInDays { get; set; }

    public Guid? PrincipalGlaccount { get; set; }

    public Guid? InterestGlaccount { get; set; }

    public Guid? ProcessingFeesGlaccount { get; set; }

    public Guid? Sgstgglaccount { get; set; }

    public Guid? Cgstglaccount { get; set; }

    public Guid? Igstglaccount { get; set; }

    public Guid? InsuranceGlaccount { get; set; }

    public Guid? DocumentationGlaccount { get; set; }

    public Guid? LoanWriteOffGlaccount { get; set; }

    public Guid? LoanRecoveryGlaccount { get; set; }

    public Guid? RoundoffGlaccount { get; set; }

    public Guid CreatedBy { get; set; }

    public DateTime CreatedOn { get; set; }

    public Guid? LastModifiedBy { get; set; }

    public DateTime? LastModifiedOn { get; set; }

    public decimal? MaxExistingOverdueAmount { get; set; }

    public bool WrittenOffCheck { get; set; }

    public bool KycVerificationRequired { get; set; }

    public bool DuplicateCustomerCheck { get; set; }

    public bool ResidenceVerificationRequired { get; set; }

    public bool GroupRecognitionTestRequired { get; set; }

    public bool NegativeLocationCheck { get; set; }

    public bool BankAccountVerificationRequired { get; set; }

    public virtual TblLoanType LoanType { get; set; } = null!;

    public virtual ICollection<TblLoanProductAssessmentParameter> TblLoanProductAssessmentParameters { get; set; } = new List<TblLoanProductAssessmentParameter>();

    public virtual ICollection<TblLoanProductCeilingBand> TblLoanProductCeilingBands { get; set; } = new List<TblLoanProductCeilingBand>();

    public virtual ICollection<TblLoanProductScoreParameter> TblLoanProductScoreParameters { get; set; } = new List<TblLoanProductScoreParameter>();
}
