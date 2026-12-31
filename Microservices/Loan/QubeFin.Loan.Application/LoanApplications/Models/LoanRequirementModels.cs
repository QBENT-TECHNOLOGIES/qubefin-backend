namespace QubeFin.Loan.Application.LoanApplications.Models;

public record LoanRequirementRequest(
    Guid MemberId,
    Guid LoanProductId,
    Guid LoanPurposeId,
    Guid? LoanSubPurposeId,
    decimal LoanAmount,
    int TenureMonths);

public record LoanRequirementResponse(
    Guid ApplicationId,
    string ApplicationNo,
    Guid MemberId,
    Guid LoanTypeId,
    Guid LoanProductId,
    string LoanProductName,
    Guid? LoanPurposeId,
    string? LoanPurposeName,
    Guid? LoanSubPurposeId,
    string? LoanSubPurposeName,
    decimal? LoanAmount,
    decimal? InterestRate,
    int? TenureMonths,
    decimal? ProposedEmi,
    decimal? ProcessingFeeAmount,
    decimal? TotalCharges,
    // True once the application is submitted: nothing can be changed after that
    bool IsLocked);

public record LoanProductOption(Guid Id, string Name, string Code);

public record LoanSubPurposeOption(Guid Id, string Description);
