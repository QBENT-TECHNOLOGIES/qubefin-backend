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

    public string CalculationMethod { get; set; } = null!;

    public string InterestAccrualFrequency { get; set; } = null!;

    public Guid PrincipalGlaccount { get; set; }

    public Guid InterestGlaccount { get; set; }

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

    public virtual TblLoanType LoanType { get; set; } = null!;

    public virtual ICollection<TblLoanApplication> TblLoanApplications { get; set; } = new List<TblLoanApplication>();

    public virtual ICollection<TblLoanProductBranch> TblLoanProductBranches { get; set; } = new List<TblLoanProductBranch>();

    public virtual ICollection<TblLoanProductQuestion> TblLoanProductQuestions { get; set; } = new List<TblLoanProductQuestion>();

    public virtual ICollection<TblLoanProductStep> TblLoanProductSteps { get; set; } = new List<TblLoanProductStep>();

    public virtual ICollection<TblLoanSettingParameter> TblLoanSettingParameters { get; set; } = new List<TblLoanSettingParameter>();

    public virtual ICollection<TblLoanWorkflow> TblLoanWorkflows { get; set; } = new List<TblLoanWorkflow>();
}
