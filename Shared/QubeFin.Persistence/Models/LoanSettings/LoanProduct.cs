namespace QubeFin.Persistence.Models.LoanSettings;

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

    public DateTime CreatedOn { get; private set; }

    public Guid CreatedBy { get; private set; }

    public DateTime? LastModifiedOn { get; private set; }

    public Guid? LastModifiedBy { get; private set; }

    private LoanProduct() { }

    public LoanProduct(Guid id, string name, string alias, string productCode, Guid loanTypeId, bool isActive, string methodology, string repaymentFrequency, DateTime createdOn, Guid createdBy, DateTime? lastModifiedOn, Guid? lastModifiedBy, string? loanTypeName = null)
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
        CreatedOn = createdOn;
        CreatedBy = createdBy;
        LastModifiedOn = lastModifiedOn;
        LastModifiedBy = lastModifiedBy;
    }
}
