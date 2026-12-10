using System;
using System.Collections.Generic;
using System.Text;

namespace QubeFin.Persistence.Models.Loan;

public class LoanType
{
    public Guid Id { get; private set; }
    public string Name { get; private set; } = null!;
    public string Alias { get; private set; } = null!;
    public bool IsActive { get; private set; }
    public DateTime CreatedOn { get; private set; }
    public Guid CreatedBy { get; private set; }
    public DateTime? LastModifiedOn { get; private set; }
    public Guid? LastModifiedBy { get; private set; }

    private LoanType() { }

    public LoanType(Guid id, string name, string alias, bool isActive, DateTime createdOn, Guid createdBy, DateTime? lastModifiedOn, Guid? lastModifiedBy)
    {
        Id = id;
        Name = name;
        Alias = alias;
        IsActive = isActive;
        CreatedOn = createdOn;
        CreatedBy = createdBy;
        LastModifiedOn = lastModifiedOn;
        LastModifiedBy = lastModifiedBy;
    }

    public static LoanType Create(Guid id, string name, string alias, bool isActive, Guid createdBy)
    {
        return new LoanType(id, name, alias, isActive, DateTime.Now, createdBy, null, null);
    }
}
