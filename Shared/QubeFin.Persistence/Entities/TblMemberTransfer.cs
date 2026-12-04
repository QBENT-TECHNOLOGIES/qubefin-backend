using System;
using System.Collections.Generic;

namespace QubeFin.Persistence.Entities;

public partial class TblMemberTransfer
{
    public Guid Id { get; set; }

    public Guid MemberId { get; set; }

    public Guid OrganizationUnitId { get; set; }

    public Guid GroupId { get; set; }

    public DateTime EffectiveFrom { get; set; }

    public DateTime? EffectiveTo { get; set; }

    public virtual TblGroup Group { get; set; } = null!;

    public virtual TblMember Member { get; set; } = null!;

    public virtual TblOrganizationUnit OrganizationUnit { get; set; } = null!;
}
