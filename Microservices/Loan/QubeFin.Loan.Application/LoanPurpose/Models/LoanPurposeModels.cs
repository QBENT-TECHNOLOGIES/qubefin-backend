namespace QubeFin.Loan.Application.LoanPurpose.Models;

public record LoanPurposeSummaryResponse(
    int TotalPurposes,
    int TotalSubPurposes,
    int InactiveCount
);

public record LoanPurposeResponse(
    Guid Id,
    string Description,
    bool IsActive,
    int SubPurposeCount,
    DateTime CreatedOn,
    string CreatedBy,
    string? LastModifiedBy,
    DateTime? LastModifiedOn
);

public record LoanSubPurposeResponse(
    Guid Id,
    Guid PurposeId,
    string Description,
    bool IsActive,
    DateTime CreatedOn,
    string CreatedBy,
    string? LastModifiedBy,
    DateTime? LastModifiedOn
);

public record PagedLoanPurposeResponse<T>(
    List<T> Results,
    int TotalRecords
);

public class LoanPurposeSearchRequest
{
    public string? SearchText { get; set; }
    public bool? IsActive { get; set; }
    public int Skip { get; set; } = 0;
    public int Take { get; set; } = 10;
}

public class LoanSubPurposeSearchRequest
{
    public Guid PurposeId { get; set; }
    public string? SearchText { get; set; }
    public bool? IsActive { get; set; }
    public int Skip { get; set; } = 0;
    public int Take { get; set; } = 10;
}


public class SaveLoanPurposeRequest
{
    public Guid? Id { get; set; }
    public string Description { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
}

public class SaveLoanSubPurposeRequest
{
    public Guid? Id { get; set; }
    public Guid PurposeId { get; set; }
    public string Description { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
}
