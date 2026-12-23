namespace QubeFin.Persistence.Models.Loan;

public class LoanProduct
{
    public Guid Id { get; private set; }

    public string Name { get; private set; } = null!;

    public string Alias { get; private set; } = null!;

    public string ProductCode { get; private set; } = null!;

    public Guid LoanTypeId { get; private set; }

    public string? LoanTypeName { get; private set; }

    public bool IsActive { get; private set; }

    public string Methodology { get; private set; } = null!;

    public string RepaymentFrequency { get; private set; } = null!;

    public string HolidayAdjustmentType { get; private set; } = "NWD";

    public DateTime CreatedOn { get; private set; }

    public Guid CreatedBy { get; private set; }

    public DateTime? LastModifiedOn { get; private set; }

    public Guid? LastModifiedBy { get; private set; }

    public List<LoanProductBranch> Branches { get; private set; } = [];

    private LoanProduct() { }

    public LoanProduct(
        Guid id,
        string name,
        string alias,
        string productCode,
        Guid loanTypeId,
        bool isActive,
        string methodology,
        string repaymentFrequency,
        DateTime createdOn,
        Guid createdBy,
        DateTime? lastModifiedOn,
        Guid? lastModifiedBy,
        string? loanTypeName = null,
        string holidayAdjustmentType = "NWD",
        List<LoanProductBranch>? branches = null)
    {
        Id = id;
        Name = name;
        Alias = alias;
        ProductCode = productCode;
        LoanTypeId = loanTypeId;
        LoanTypeName = loanTypeName;
        IsActive = isActive;
        Methodology = methodology;
        RepaymentFrequency = repaymentFrequency;
        HolidayAdjustmentType = holidayAdjustmentType;
        CreatedOn = createdOn;
        CreatedBy = createdBy;
        LastModifiedOn = lastModifiedOn;
        LastModifiedBy = lastModifiedBy;
        Branches = branches ?? [];
    }

    public static LoanProduct Create(
        Guid id,
        string name,
        string alias,
        string productCode,
        Guid loanTypeId,
        string repaymentFrequency,
        string holidayAdjustmentType,
        bool isActive,
        Guid createdBy)
    {
        return new LoanProduct
        {
            Id = id,
            Name = name,
            Alias = alias,
            ProductCode = productCode,
            LoanTypeId = loanTypeId,
            IsActive = isActive,
            Methodology = string.Empty,
            RepaymentFrequency = repaymentFrequency,
            HolidayAdjustmentType = holidayAdjustmentType,
            CreatedBy = createdBy,
            CreatedOn = DateTime.UtcNow
        };
    }

    public void UpdateBasicInfo(
        string name,
        string alias,
        string productCode,
        Guid loanTypeId,
        string repaymentFrequency,
        string holidayAdjustmentType,
        bool isActive,
        Guid modifiedBy)
    {
        Name = name;
        Alias = alias;
        ProductCode = productCode;
        LoanTypeId = loanTypeId;
        RepaymentFrequency = repaymentFrequency;
        HolidayAdjustmentType = holidayAdjustmentType;
        IsActive = isActive;
        SetModified(modifiedBy);
    }

    public void SetModified(Guid userId)
    {
        LastModifiedBy = userId;
        LastModifiedOn = DateTime.UtcNow;
    }
}

public class LoanProductBranch
{
    public Guid Id { get; private set; }

    public Guid LoanProductId { get; private set; }

    public Guid OrganizationUnitId { get; private set; }

    public LoanProductBranch(Guid id, Guid loanProductId, Guid organizationUnitId)
    {
        Id = id;
        LoanProductId = loanProductId;
        OrganizationUnitId = organizationUnitId;
    }
}