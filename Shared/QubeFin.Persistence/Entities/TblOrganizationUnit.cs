using System;
using System.Collections.Generic;

namespace QubeFin.Persistence.Entities;

public partial class TblOrganizationUnit
{
    public Guid Id { get; set; }

    public Guid OrganizationUnitTypeId { get; set; }

    public string Name { get; set; } = null!;

    public int CodeVal { get; set; }

    public string? Esafcode { get; set; }

    public Guid? ParentId { get; set; }

    public Guid? DistrictId { get; set; }

    public DateTime CreatedOn { get; set; }

    public Guid CreatedBy { get; set; }

    public DateTime? LastModifiedOn { get; set; }

    public Guid? LastModifiedBy { get; set; }

    public decimal? Latitude { get; set; }

    public decimal? Longitude { get; set; }

    public Guid? TaggedBy { get; set; }

    public DateTime? TaggedOn { get; set; }

    public TimeOnly? AttendanceInTime { get; set; }

    public TimeOnly? AttendanceOutTime { get; set; }

    public int? CheckRadiusInMeter { get; set; }

    public Guid? CompanyId { get; set; }

    public virtual TblCompany? Company { get; set; }

    public virtual TblUser CreatedByNavigation { get; set; } = null!;

    public virtual TblAdministrativeUnit? District { get; set; }

    public virtual ICollection<TblOrganizationUnit> InverseParent { get; set; } = new List<TblOrganizationUnit>();

    public virtual TblUser? LastModifiedByNavigation { get; set; }

    public virtual TblOrganizationUnitType OrganizationUnitType { get; set; } = null!;

    public virtual TblOrganizationUnit? Parent { get; set; }

    public virtual TblUser? TaggedByNavigation { get; set; }

    public virtual ICollection<TblAttendance> TblAttendanceCheckinOrganizationUnits { get; set; } = new List<TblAttendance>();

    public virtual ICollection<TblAttendance> TblAttendanceCheckoutOrganizationUnits { get; set; } = new List<TblAttendance>();

    public virtual ICollection<TblBcgroupTransfer> TblBcgroupTransferFromOrganizationUnits { get; set; } = new List<TblBcgroupTransfer>();

    public virtual ICollection<TblBcgroupTransfer> TblBcgroupTransferToOrganizationUnits { get; set; } = new List<TblBcgroupTransfer>();

    public virtual ICollection<TblBcgroup> TblBcgroups { get; set; } = new List<TblBcgroup>();

    public virtual ICollection<TblBranchSurvey> TblBranchSurveys { get; set; } = new List<TblBranchSurvey>();

    public virtual ICollection<TblDesignation> TblDesignations { get; set; } = new List<TblDesignation>();

    public virtual ICollection<TblEmployeeLop> TblEmployeeLops { get; set; } = new List<TblEmployeeLop>();

    public virtual ICollection<TblEmployeeTransfer> TblEmployeeTransfers { get; set; } = new List<TblEmployeeTransfer>();

    public virtual ICollection<TblEmployee> TblEmployees { get; set; } = new List<TblEmployee>();

    public virtual ICollection<TblInterviewCandidate> TblInterviewCandidatePostedOrganizationUnits { get; set; } = new List<TblInterviewCandidate>();

    public virtual ICollection<TblInterviewCandidate> TblInterviewCandidateVenueOrganizationUnits { get; set; } = new List<TblInterviewCandidate>();

    public virtual ICollection<TblJobTask> TblJobTasks { get; set; } = new List<TblJobTask>();

    public virtual ICollection<TblLoanApplication> TblLoanApplications { get; set; } = new List<TblLoanApplication>();

    public virtual ICollection<TblLoanProductBranch> TblLoanProductBranches { get; set; } = new List<TblLoanProductBranch>();

    public virtual ICollection<TblMemberTransfer> TblMemberTransfers { get; set; } = new List<TblMemberTransfer>();

    public virtual ICollection<TblPayRoll> TblPayRolls { get; set; } = new List<TblPayRoll>();

    public virtual ICollection<TblSurvey> TblSurveys { get; set; } = new List<TblSurvey>();
}
