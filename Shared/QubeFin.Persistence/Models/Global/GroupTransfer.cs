namespace QubeFin.Persistence.Models.Global;

// One row of Global.USP_GetGroupsForTransfer
public class GroupForTransferItem
{
    public Guid Id { get; set; }
    public string Code { get; set; } = null!;
    public string Name { get; set; } = null!;
    public string? EsafCode { get; set; }
    public Guid OrganizationUnitId { get; set; }
    public string OrganizationUnitName { get; set; } = null!;
    public Guid DesignationId { get; set; }
    public int MemberCount { get; set; }
    public DateOnly? FormationDate { get; set; }
    public double? Latitude { get; set; }
    public double? Longitude { get; set; }
}

// One row of Global.USP_GetRecentGroupTransfers and Global.USP_GetGroupTransferHistory
public class GroupTransferRowResult
{
    public Guid Id { get; set; }
    public Guid? TransferBatchId { get; set; }
    public Guid GroupId { get; set; }
    public string GroupCode { get; set; } = null!;
    public string GroupName { get; set; } = null!;
    public string? FromOrganizationUnitName { get; set; }
    public string? FromCoName { get; set; }
    public string? ToOrganizationUnitName { get; set; }
    public string? ToCoName { get; set; }
    public DateOnly? EffectedFrom { get; set; }
    public DateOnly? EffectedTo { get; set; }
    public string? Remarks { get; set; }
    public string? TransferredByName { get; set; }
    public DateTime TransferredOn { get; set; }
}
