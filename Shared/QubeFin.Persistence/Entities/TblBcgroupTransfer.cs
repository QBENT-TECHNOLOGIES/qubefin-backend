using System;
using System.Collections.Generic;

namespace QubeFin.Persistence.Entities;

public partial class TblBcgroupTransfer
{
    public Guid Id { get; set; }

    public Guid GroupId { get; set; }

    public Guid? TransferBatchId { get; set; }

    public Guid? FromOrganizationUnitId { get; set; }

    public Guid? FromDesignationId { get; set; }

    public Guid? ToOrganizationUnitId { get; set; }

    public Guid? ToDesignationId { get; set; }

    public string? Remarks { get; set; }

    public DateOnly? EffectedFrom { get; set; }

    public DateOnly? EffectedTo { get; set; }

    public Guid? TransferredBy { get; set; }

    public DateTime TransferredOn { get; set; }

    public virtual TblDesignation? FromDesignation { get; set; }

    public virtual TblOrganizationUnit? FromOrganizationUnit { get; set; }

    public virtual TblBcgroup Group { get; set; } = null!;

    public virtual TblDesignation? ToDesignation { get; set; }

    public virtual TblOrganizationUnit? ToOrganizationUnit { get; set; }

    public virtual TblUser? TransferredByNavigation { get; set; }
}
