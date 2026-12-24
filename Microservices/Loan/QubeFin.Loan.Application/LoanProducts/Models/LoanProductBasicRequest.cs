namespace QubeFin.Loan.Application.LoanProducts.Models;

public class LoanProductBasicRequest
{
    public string Name { get; set; } = string.Empty;
    public string Alias { get; set; } = string.Empty;
    public Guid LoanTypeId { get; set; }
    public string RepaymentFrequency { get; set; } = "M";
    public string HolidayAdjustmentType { get; set; } = "NWD";
    public bool IsActive { get; set; } = true;
    public List<Guid> OrgUnitIds { get; set; } = [];
}

public record CreateLoanProductResponse(Guid Id, string ProductCode, string Message);

public record LoanProductBasicResponse(
    Guid Id,
    string Name,
    string Alias,
    string ProductCode,
    Guid LoanTypeId,
    string RepaymentFrequency,
    string HolidayAdjustmentType,
    bool IsActive,
    List<Guid> OrgUnitIds
);