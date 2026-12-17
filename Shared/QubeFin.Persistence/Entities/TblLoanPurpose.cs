using System;
using System.Collections.Generic;

namespace QubeFin.Persistence.Entities;

public partial class TblLoanPurpose
{
    public Guid Id { get; set; }

    public string Description { get; set; } = null!;

    public bool IsActive { get; set; }

    public Guid CreatedBy { get; set; }

    public DateTime CreatedOn { get; set; }

    public Guid? LastModifiedBy { get; set; }

    public DateTime? LastModifiedOn { get; set; }

    public virtual ICollection<TblLoanSubPurpose> TblLoanSubPurposes { get; set; } = new List<TblLoanSubPurpose>();
}
