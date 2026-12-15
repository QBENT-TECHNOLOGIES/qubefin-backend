using System;
using System.Collections.Generic;

namespace QubeFin.Persistence.Entities;

public partial class TblLoanSettingParameter
{
    public Guid Id { get; set; }

    public Guid LoanProductId { get; set; }

    public string TenureUnit { get; set; } = null!;

    public int Tenure { get; set; }

    public decimal MinLoanAmount { get; set; }

    public decimal MaxLoanAmount { get; set; }

    public decimal MinInterestRate { get; set; }

    public decimal MaxInterestRate { get; set; }

    public decimal DefaultInterestRate { get; set; }

    public string CalculationMethod { get; set; } = null!;

    public string InterestAccrualFrequency { get; set; } = null!;

    public decimal? ProcessingFeePercent { get; set; }

    public decimal? ProcessingFeeSgstpercent { get; set; }

    public decimal? ProcessingFeeCgstpercent { get; set; }

    public decimal? ProcessingFeeIgstpercent { get; set; }

    public decimal? InsurancePremiumCharge { get; set; }

    public decimal? DocumentationCharge { get; set; }

    public decimal? CreditBureauCharges { get; set; }

    public decimal? ValuationCharges { get; set; }

    public decimal? LegalVerificationCharges { get; set; }

    public decimal? PenaltyCharge { get; set; }

    public decimal? ForeclosureCharge { get; set; }

    public DateOnly EffectedFrom { get; set; }

    public DateOnly? EffectedTo { get; set; }
}
