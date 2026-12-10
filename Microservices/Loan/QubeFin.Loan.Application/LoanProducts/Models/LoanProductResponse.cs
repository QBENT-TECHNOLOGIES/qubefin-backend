using QubeFin.Persistence.Models;

namespace QubeFin.Loan.Application.LoanProducts.Models;

public class LoanProductSearchParam : SearchParam
{
    public Guid? LoanTypeId { get; set; }
    public bool? IsActive { get; set; }
}

public class LoanProductResponse
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Alias { get; set; } = string.Empty;
    public string ProductCode { get; set; } = string.Empty;
    public Guid LoanTypeId { get; set; }
    public string? LoanTypeName { get; set; }
    public string Methodology { get; set; } = string.Empty;
    public bool IsActive { get; set; }

    // From TblLoanSettingParameter
    public decimal? DefaultInterestRate { get; set; }
    public decimal? MinInterestRate { get; set; }
    public decimal? MaxInterestRate { get; set; }
    public string? CalculationMethod { get; set; }
    public decimal? MinLoanAmount { get; set; }
    public decimal? MaxLoanAmount { get; set; }
    public int? MinTenure { get; set; }
    public int? MaxTenure { get; set; }
    public string? TenureUnit { get; set; }
}