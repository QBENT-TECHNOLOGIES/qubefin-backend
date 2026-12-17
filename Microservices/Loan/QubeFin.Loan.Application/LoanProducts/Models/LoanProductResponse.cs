using QubeFin.Persistence.Models;
using QubeFin.Persistence.Models.Global;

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
public class LoanProductBranchItem
{
    public Guid OrganizationUnitId { get; set; }
    public string Name { get; set; } = string.Empty;
}
public class LoanProductViewResponse
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Alias { get; set; } = string.Empty;
    public string ProductCode { get; set; } = string.Empty;
    public Guid LoanTypeId { get; set; }
    public string? LoanTypeName { get; set; }
    public string Methodology { get; set; } = string.Empty;
    public string RepaymentFrequency { get; set; } = string.Empty;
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

    // Branches
    public bool IsAllBranches { get; set; }
    public IReadOnlyList<LoanProductBranchItem> Branches { get; set; } = [];
    //Work Flow
    // Audit Information
    public AuditInfo AuditInfo { get; set; } = new();
}