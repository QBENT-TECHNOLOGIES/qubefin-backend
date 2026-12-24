namespace QubeFin.Loan.Application.LoanProducts.Models;

/// <summary>Repayment, collection and eligibility rules of a loan product (GET response and PUT body).</summary>
public class LoanProductRulesModel
{
    public Guid LoanProductId { get; set; }
    public string LoanProductName { get; set; } = string.Empty;

    // Repayment and collection rules
    public string Methodology { get; set; } = string.Empty;
    public bool TopupAllowed { get; set; }
    public int MoratoriumPeriodInMonth { get; set; }
    public bool PartialCollectionAllowed { get; set; }
    public bool AdvanceCollectionAllowed { get; set; }
    public bool PrepaymentCollectionAllowed { get; set; }

    // Applicant eligibility
    public int MinApplicantAge { get; set; }
    public int MaxApplicantAge { get; set; }
    public int MinCoApplicantAge { get; set; }
    public int MaxCoApplicantAge { get; set; }
    public string? ResidenceType { get; set; }
    public int? MinResidencePeriodInMonth { get; set; }
    public int? MinBusinessExperienceInMonth { get; set; }
    public int? MaxDistanceFromBranch { get; set; }

    // Income and credit checks
    public decimal? MaxHouseholdIncome { get; set; }
    public decimal? MaxFoirPercent { get; set; }
    public decimal? MaxHouseholdIndebtedness { get; set; }
    public int? MaxNumberOfLenders { get; set; }
    public bool NomineeRequired { get; set; }
    public bool GroupMembershipRequired { get; set; }
    public bool CreditBureauCheck { get; set; }
    public int MaxBureauReportValidityInDays { get; set; }

    // Eligibility checks (BR005 - BR012)
    public decimal? MaxExistingOverdueAmount { get; set; }
    public bool WrittenOffCheck { get; set; }
    public bool KycVerificationRequired { get; set; }
    public bool DuplicateCustomerCheck { get; set; }
    public bool ResidenceVerificationRequired { get; set; }
    public bool GroupRecognitionTestRequired { get; set; }
    public bool NegativeLocationCheck { get; set; }
    public bool BankAccountVerificationRequired { get; set; }
}
