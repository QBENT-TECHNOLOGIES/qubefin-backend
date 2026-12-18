namespace QubeFin.Persistence.Models.Global;

// One row of [Global].[USP_SearchGroups]; TotalRecords is the same on every row.
public class GroupSearchRowResult
{
    public Guid Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? BranchName { get; set; }
    public string? AreaName { get; set; }
    public string? CreditOfficerName { get; set; }
    public string? CreditOfficerCode { get; set; }
    public int CollectionDay { get; set; }
    public TimeOnly CollectionTime { get; set; }
    public DateOnly FormationDate { get; set; }
    public string CurrentStatus { get; set; } = string.Empty;
    public int TotalRecords { get; set; }
}

// One row of [Global].[USP_SearchMembers]; TotalRecords is the same on every row.
public class MemberSearchRowResult
{
    public Guid Id { get; set; }
    public int BranchCode { get; set; }
    public string? Code { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string? GuardianName { get; set; }
    public DateOnly? DateOfBirth { get; set; }
    public string? Gender { get; set; }
    public string MobileNo { get; set; } = string.Empty;
    public bool IsMobileVerified { get; set; }
    public DateTime CreatedOn { get; set; }
    public string? BranchName { get; set; }
    public string? CreditOfficerName { get; set; }
    public string? CreditOfficerCode { get; set; }
    public int TotalRecords { get; set; }
}
