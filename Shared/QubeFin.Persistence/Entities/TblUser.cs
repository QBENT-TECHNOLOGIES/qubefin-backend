using System;
using System.Collections.Generic;

namespace QubeFin.Persistence.Entities;

public partial class TblUser
{
    public Guid Id { get; set; }

    public string UserName { get; set; } = null!;

    public string Password { get; set; } = null!;

    public Guid? EmployeeId { get; set; }

    public bool IsActive { get; set; }

    public bool IsSuperAdmin { get; set; }

    public bool HasMfaEnabled { get; set; }

    public string MfaSecret { get; set; } = null!;

    public bool IsAttendanceOptional { get; set; }

    public string? FcmInstallationId { get; set; }

    public DateTime CreatedOn { get; set; }

    public Guid CreatedBy { get; set; }

    public DateTime? LastModifiedOn { get; set; }

    public Guid? LastModifiedBy { get; set; }

    public virtual TblUser CreatedByNavigation { get; set; } = null!;

    public virtual TblEmployee? Employee { get; set; }

    public virtual ICollection<TblUser> InverseCreatedByNavigation { get; set; } = new List<TblUser>();

    public virtual ICollection<TblUser> InverseLastModifiedByNavigation { get; set; } = new List<TblUser>();

    public virtual TblUser? LastModifiedByNavigation { get; set; }

    public virtual ICollection<TblAdministrativeUnit> TblAdministrativeUnitCreatedByNavigations { get; set; } = new List<TblAdministrativeUnit>();

    public virtual ICollection<TblAdministrativeUnit> TblAdministrativeUnitLastModifiedByNavigations { get; set; } = new List<TblAdministrativeUnit>();

    public virtual ICollection<TblApprovalWorkflow> TblApprovalWorkflowCreatedByNavigations { get; set; } = new List<TblApprovalWorkflow>();

    public virtual ICollection<TblApprovalWorkflow> TblApprovalWorkflowLastModifiedByNavigations { get; set; } = new List<TblApprovalWorkflow>();

    public virtual ICollection<TblBcgroup> TblBcgroupCreatedByNavigations { get; set; } = new List<TblBcgroup>();

    public virtual ICollection<TblBcgroup> TblBcgroupTaggedByNavigations { get; set; } = new List<TblBcgroup>();

    public virtual ICollection<TblBcgroupTransfer> TblBcgroupTransfers { get; set; } = new List<TblBcgroupTransfer>();

    public virtual ICollection<TblBcloanCollection> TblBcloanCollections { get; set; } = new List<TblBcloanCollection>();

    public virtual ICollection<TblBcloan> TblBcloanCreatedByNavigations { get; set; } = new List<TblBcloan>();

    public virtual ICollection<TblBcloan> TblBcloanModifiedByNavigations { get; set; } = new List<TblBcloan>();

    public virtual ICollection<TblBcmember> TblBcmemberCreatedByNavigations { get; set; } = new List<TblBcmember>();

    public virtual ICollection<TblBcmember> TblBcmemberTaggedByNavigations { get; set; } = new List<TblBcmember>();

    public virtual ICollection<TblEmployee> TblEmployees { get; set; } = new List<TblEmployee>();

    public virtual ICollection<TblInterviewCandidate> TblInterviewCandidateCreatedByNavigations { get; set; } = new List<TblInterviewCandidate>();

    public virtual ICollection<TblInterviewCandidate> TblInterviewCandidateModifiedByNavigations { get; set; } = new List<TblInterviewCandidate>();

    public virtual ICollection<TblInterviewPanel> TblInterviewPanels { get; set; } = new List<TblInterviewPanel>();

    public virtual ICollection<TblJob> TblJobCanceledByNavigations { get; set; } = new List<TblJob>();

    public virtual ICollection<TblJob> TblJobCreatedByNavigations { get; set; } = new List<TblJob>();

    public virtual ICollection<TblJobHistory> TblJobHistories { get; set; } = new List<TblJobHistory>();

    public virtual ICollection<TblJob> TblJobModifiedByNavigations { get; set; } = new List<TblJob>();

    public virtual ICollection<TblJobTask> TblJobTaskTaskAddedByNavigations { get; set; } = new List<TblJobTask>();

    public virtual ICollection<TblJobTask> TblJobTaskTaskCancelByNavigations { get; set; } = new List<TblJobTask>();

    public virtual ICollection<TblJobTask> TblJobTaskTaskCompletedByNavigations { get; set; } = new List<TblJobTask>();

    public virtual ICollection<TblJoiningInfo> TblJoiningInfoApprovedRejectedByNavigations { get; set; } = new List<TblJoiningInfo>();

    public virtual ICollection<TblJoiningInfo> TblJoiningInfoCreatedByNavigations { get; set; } = new List<TblJoiningInfo>();

    public virtual ICollection<TblJoiningInfo> TblJoiningInfoLastModifiedByNavigations { get; set; } = new List<TblJoiningInfo>();

    public virtual ICollection<TblLeaveType> TblLeaveTypeCreatedByNavigations { get; set; } = new List<TblLeaveType>();

    public virtual ICollection<TblLeaveType> TblLeaveTypeLastModifiedByNavigations { get; set; } = new List<TblLeaveType>();

    public virtual ICollection<TblLoanApplicationWorkflow> TblLoanApplicationWorkflows { get; set; } = new List<TblLoanApplicationWorkflow>();

    public virtual ICollection<TblMenu> TblMenuCreatedByNavigations { get; set; } = new List<TblMenu>();

    public virtual ICollection<TblMenu> TblMenuLastModifiedByNavigations { get; set; } = new List<TblMenu>();

    public virtual ICollection<TblOrganizationUnit> TblOrganizationUnitCreatedByNavigations { get; set; } = new List<TblOrganizationUnit>();

    public virtual ICollection<TblOrganizationUnit> TblOrganizationUnitLastModifiedByNavigations { get; set; } = new List<TblOrganizationUnit>();

    public virtual ICollection<TblOrganizationUnit> TblOrganizationUnitTaggedByNavigations { get; set; } = new List<TblOrganizationUnit>();

    public virtual ICollection<TblRole> TblRoleCreatedByNavigations { get; set; } = new List<TblRole>();

    public virtual ICollection<TblRole> TblRoleLastModifiedByNavigations { get; set; } = new List<TblRole>();

    public virtual ICollection<TblSurveyCommittee> TblSurveyCommitteeCreatedByNavigations { get; set; } = new List<TblSurveyCommittee>();

    public virtual ICollection<TblSurveyCommittee> TblSurveyCommitteeLastModifiedByNavigations { get; set; } = new List<TblSurveyCommittee>();

    public virtual ICollection<TblTrackingSetting> TblTrackingSettingCreatedByNavigations { get; set; } = new List<TblTrackingSetting>();

    public virtual ICollection<TblTrackingSetting> TblTrackingSettingModifiedByNavigations { get; set; } = new List<TblTrackingSetting>();

    public virtual ICollection<TblUserDevice> TblUserDevices { get; set; } = new List<TblUserDevice>();

    public virtual ICollection<TblUserMenuPermission> TblUserMenuPermissions { get; set; } = new List<TblUserMenuPermission>();

    public virtual ICollection<TblUserSession> TblUserSessions { get; set; } = new List<TblUserSession>();
}
