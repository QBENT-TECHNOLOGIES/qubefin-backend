using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using QubeFin.Persistence.Entities;

namespace QubeFin.Persistence;

public partial class QubeFinDataContext : DbContext
{
    public QubeFinDataContext()
    {
    }

    public QubeFinDataContext(DbContextOptions<QubeFinDataContext> options)
        : base(options)
    {
    }

    public virtual DbSet<DboTempEmpBranch> DboTempEmpBranches { get; set; }

    public virtual DbSet<HrmsTblEmployeeTransfer> HrmsTblEmployeeTransfers { get; set; }

    public virtual DbSet<TblAccountGroup> TblAccountGroups { get; set; }

    public virtual DbSet<TblAccountHead> TblAccountHeads { get; set; }

    public virtual DbSet<TblAccountLedger> TblAccountLedgers { get; set; }

    public virtual DbSet<TblAdministrativeUnit> TblAdministrativeUnits { get; set; }

    public virtual DbSet<TblAdministrativeUnitType> TblAdministrativeUnitTypes { get; set; }

    public virtual DbSet<TblAnswer> TblAnswers { get; set; }

    public virtual DbSet<TblApiAuditLog> TblApiAuditLogs { get; set; }

    public virtual DbSet<TblApplicationBankAccount> TblApplicationBankAccounts { get; set; }

    public virtual DbSet<TblApplicationDocument> TblApplicationDocuments { get; set; }

    public virtual DbSet<TblApplicationStep> TblApplicationSteps { get; set; }

    public virtual DbSet<TblApprovalRequestEvent> TblApprovalRequestEvents { get; set; }

    public virtual DbSet<TblApprovalWorkflow> TblApprovalWorkflows { get; set; }

    public virtual DbSet<TblApprovalWorkflowEvent> TblApprovalWorkflowEvents { get; set; }

    public virtual DbSet<TblApprovalWorkflowStep> TblApprovalWorkflowSteps { get; set; }

    public virtual DbSet<TblAttendance> TblAttendances { get; set; }

    public virtual DbSet<TblAttendanceRegularization> TblAttendanceRegularizations { get; set; }

    public virtual DbSet<TblBcgroup> TblBcgroups { get; set; }

    public virtual DbSet<TblBcgroupTransfer> TblBcgroupTransfers { get; set; }

    public virtual DbSet<TblBcloan> TblBcloans { get; set; }

    public virtual DbSet<TblBcloanCollection> TblBcloanCollections { get; set; }

    public virtual DbSet<TblBcmember> TblBcmembers { get; set; }

    public virtual DbSet<TblBcmemberTransfer> TblBcmemberTransfers { get; set; }

    public virtual DbSet<TblBcmigratedDatum> TblBcmigratedData { get; set; }

    public virtual DbSet<TblBranchSurvey> TblBranchSurveys { get; set; }

    public virtual DbSet<TblBranchSurveyCompetitor> TblBranchSurveyCompetitors { get; set; }

    public virtual DbSet<TblCalenderYear> TblCalenderYears { get; set; }

    public virtual DbSet<TblCoBorrower> TblCoBorrowers { get; set; }

    public virtual DbSet<TblCompany> TblCompanies { get; set; }

    public virtual DbSet<TblCompanyBankAccount> TblCompanyBankAccounts { get; set; }

    public virtual DbSet<TblCreditBureauReport> TblCreditBureauReports { get; set; }

    public virtual DbSet<TblCreditBureauReportAccount> TblCreditBureauReportAccounts { get; set; }

    public virtual DbSet<TblCreditBureauReportAccountHistory> TblCreditBureauReportAccountHistories { get; set; }

    public virtual DbSet<TblCreditBureauReportAddress> TblCreditBureauReportAddresses { get; set; }

    public virtual DbSet<TblCreditBureauReportIdentity> TblCreditBureauReportIdentities { get; set; }

    public virtual DbSet<TblCreditBureauReportIncome> TblCreditBureauReportIncomes { get; set; }

    public virtual DbSet<TblCreditBureauReportPhone> TblCreditBureauReportPhones { get; set; }

    public virtual DbSet<TblCreditBureauReportScoreFactor> TblCreditBureauReportScoreFactors { get; set; }

    public virtual DbSet<TblCreditBureauReportSummary> TblCreditBureauReportSummaries { get; set; }

    public virtual DbSet<TblCreditOrganization> TblCreditOrganizations { get; set; }

    public virtual DbSet<TblDepartment> TblDepartments { get; set; }

    public virtual DbSet<TblDesignation> TblDesignations { get; set; }

    public virtual DbSet<TblDesignationGradeMapping> TblDesignationGradeMappings { get; set; }

    public virtual DbSet<TblDesignationRole> TblDesignationRoles { get; set; }

    public virtual DbSet<TblEmployee> TblEmployees { get; set; }

    public virtual DbSet<TblEmployeeAttendanceException> TblEmployeeAttendanceExceptions { get; set; }

    public virtual DbSet<TblEmployeeDependentNominee> TblEmployeeDependentNominees { get; set; }

    public virtual DbSet<TblEmployeeDesignation> TblEmployeeDesignations { get; set; }

    public virtual DbSet<TblEmployeeDocument> TblEmployeeDocuments { get; set; }

    public virtual DbSet<TblEmployeeEmployment> TblEmployeeEmployments { get; set; }

    public virtual DbSet<TblEmployeeGrossSalary> TblEmployeeGrossSalaries { get; set; }

    public virtual DbSet<TblEmployeeLop> TblEmployeeLops { get; set; }

    public virtual DbSet<TblEmployeeLopDetail> TblEmployeeLopDetails { get; set; }

    public virtual DbSet<TblEmployeeQualification> TblEmployeeQualifications { get; set; }

    public virtual DbSet<TblEmployeeReference> TblEmployeeReferences { get; set; }

    public virtual DbSet<TblEmployeeTransfer> TblEmployeeTransfers { get; set; }

    public virtual DbSet<TblEwsRiskCategory> TblEwsRiskCategories { get; set; }

    public virtual DbSet<TblFinancialInstitute> TblFinancialInstitutes { get; set; }

    public virtual DbSet<TblFinancialYear> TblFinancialYears { get; set; }

    public virtual DbSet<TblGeofenceVisit> TblGeofenceVisits { get; set; }

    public virtual DbSet<TblGpsTracking> TblGpsTrackings { get; set; }

    public virtual DbSet<TblGroup> TblGroups { get; set; }

    public virtual DbSet<TblGroupBorrower> TblGroupBorrowers { get; set; }

    public virtual DbSet<TblGroupCgt> TblGroupCgts { get; set; }

    public virtual DbSet<TblGroupCgtTopic> TblGroupCgtTopics { get; set; }

    public virtual DbSet<TblGroupExcelDatum> TblGroupExcelData { get; set; }

    public virtual DbSet<TblGroupGrt> TblGroupGrts { get; set; }

    public virtual DbSet<TblGroupGrtComponent> TblGroupGrtComponents { get; set; }

    public virtual DbSet<TblGroupSurvey> TblGroupSurveys { get; set; }

    public virtual DbSet<TblHoliday> TblHolidays { get; set; }

    public virtual DbSet<TblImportJob> TblImportJobs { get; set; }

    public virtual DbSet<TblImportType> TblImportTypes { get; set; }

    public virtual DbSet<TblInterviewCandidate> TblInterviewCandidates { get; set; }

    public virtual DbSet<TblInterviewPanel> TblInterviewPanels { get; set; }

    public virtual DbSet<TblJob> TblJobs { get; set; }

    public virtual DbSet<TblJobHistory> TblJobHistories { get; set; }

    public virtual DbSet<TblJobTask> TblJobTasks { get; set; }

    public virtual DbSet<TblJoiningInfo> TblJoiningInfos { get; set; }

    public virtual DbSet<TblKycDocument> TblKycDocuments { get; set; }

    public virtual DbSet<TblLeavePrayer> TblLeavePrayers { get; set; }

    public virtual DbSet<TblLeaveRequest> TblLeaveRequests { get; set; }

    public virtual DbSet<TblLeaveRequestDocument> TblLeaveRequestDocuments { get; set; }

    public virtual DbSet<TblLeaveStatus> TblLeaveStatuses { get; set; }

    public virtual DbSet<TblLeaveTransaction> TblLeaveTransactions { get; set; }

    public virtual DbSet<TblLeaveType> TblLeaveTypes { get; set; }

    public virtual DbSet<TblLoanApplication> TblLoanApplications { get; set; }

    public virtual DbSet<TblLoanApplicationWorkflow> TblLoanApplicationWorkflows { get; set; }

    public virtual DbSet<TblLoanApplicationWorkflowDocument> TblLoanApplicationWorkflowDocuments { get; set; }

    public virtual DbSet<TblLoanApplicationWorkflowStep> TblLoanApplicationWorkflowSteps { get; set; }

    public virtual DbSet<TblLoanIncomeExpance> TblLoanIncomeExpances { get; set; }

    public virtual DbSet<TblLoanProduct> TblLoanProducts { get; set; }

    public virtual DbSet<TblLoanProductAssessmentParameter> TblLoanProductAssessmentParameters { get; set; }

    public virtual DbSet<TblLoanProductBranch> TblLoanProductBranches { get; set; }

    public virtual DbSet<TblLoanProductCeilingBand> TblLoanProductCeilingBands { get; set; }

    public virtual DbSet<TblLoanProductQuestion> TblLoanProductQuestions { get; set; }

    public virtual DbSet<TblLoanProductScoreBand> TblLoanProductScoreBands { get; set; }

    public virtual DbSet<TblLoanProductScoreParameter> TblLoanProductScoreParameters { get; set; }

    public virtual DbSet<TblLoanProductStep> TblLoanProductSteps { get; set; }

    public virtual DbSet<TblLoanPurpose> TblLoanPurposes { get; set; }

    public virtual DbSet<TblLoanSettingParameter> TblLoanSettingParameters { get; set; }

    public virtual DbSet<TblLoanSubPurpose> TblLoanSubPurposes { get; set; }

    public virtual DbSet<TblLoanType> TblLoanTypes { get; set; }

    public virtual DbSet<TblLoanWorkflow> TblLoanWorkflows { get; set; }

    public virtual DbSet<TblLoanWorkflowDocument> TblLoanWorkflowDocuments { get; set; }

    public virtual DbSet<TblLoanWorkflowStep> TblLoanWorkflowSteps { get; set; }

    public virtual DbSet<TblMember> TblMembers { get; set; }

    public virtual DbSet<TblMemberAddress> TblMemberAddresses { get; set; }

    public virtual DbSet<TblMemberDocument> TblMemberDocuments { get; set; }

    public virtual DbSet<TblMemberMobileOtp> TblMemberMobileOtps { get; set; }

    public virtual DbSet<TblMemberTransfer> TblMemberTransfers { get; set; }

    public virtual DbSet<TblMenu> TblMenus { get; set; }

    public virtual DbSet<TblMenuPermission> TblMenuPermissions { get; set; }

    public virtual DbSet<TblMobileAppVersion> TblMobileAppVersions { get; set; }

    public virtual DbSet<TblMotionHistory> TblMotionHistories { get; set; }

    public virtual DbSet<TblNotification> TblNotifications { get; set; }

    public virtual DbSet<TblOrganizationUnit> TblOrganizationUnits { get; set; }

    public virtual DbSet<TblOrganizationUnitType> TblOrganizationUnitTypes { get; set; }

    public virtual DbSet<TblPayRoll> TblPayRolls { get; set; }

    public virtual DbSet<TblPayRollComponent> TblPayRollComponents { get; set; }

    public virtual DbSet<TblPermission> TblPermissions { get; set; }

    public virtual DbSet<TblPoliceStation> TblPoliceStations { get; set; }

    public virtual DbSet<TblPost> TblPosts { get; set; }

    public virtual DbSet<TblPostOffice> TblPostOffices { get; set; }

    public virtual DbSet<TblQuestion> TblQuestions { get; set; }

    public virtual DbSet<TblRole> TblRoles { get; set; }

    public virtual DbSet<TblRoleMenuPermission> TblRoleMenuPermissions { get; set; }

    public virtual DbSet<TblSalaryComponent> TblSalaryComponents { get; set; }

    public virtual DbSet<TblSalaryComponentCategory> TblSalaryComponentCategories { get; set; }

    public virtual DbSet<TblSalaryGrade> TblSalaryGrades { get; set; }

    public virtual DbSet<TblSalaryStructure> TblSalaryStructures { get; set; }

    public virtual DbSet<TblSalaryStructureComponent> TblSalaryStructureComponents { get; set; }

    public virtual DbSet<TblSmsProviderToken> TblSmsProviderTokens { get; set; }

    public virtual DbSet<TblSurvey> TblSurveys { get; set; }

    public virtual DbSet<TblSurveyApproval> TblSurveyApprovals { get; set; }

    public virtual DbSet<TblSurveyAssigned> TblSurveyAssigneds { get; set; }

    public virtual DbSet<TblSurveyCommittee> TblSurveyCommittees { get; set; }

    public virtual DbSet<TblSurveyCommitteeEvaluation> TblSurveyCommitteeEvaluations { get; set; }

    public virtual DbSet<TblSurveyDocument> TblSurveyDocuments { get; set; }

    public virtual DbSet<TblSystemValue> TblSystemValues { get; set; }

    public virtual DbSet<TblTempBranch> TblTempBranches { get; set; }

    public virtual DbSet<TblTrackingSetting> TblTrackingSettings { get; set; }

    public virtual DbSet<TblUser> TblUsers { get; set; }

    public virtual DbSet<TblUserDevice> TblUserDevices { get; set; }

    public virtual DbSet<TblUserMenuPermission> TblUserMenuPermissions { get; set; }

    public virtual DbSet<TblUserSession> TblUserSessions { get; set; }

    public virtual DbSet<TblVerificationTransaction> TblVerificationTransactions { get; set; }

    public virtual DbSet<TempEmployee> TempEmployees { get; set; }

    public virtual DbSet<TmpLeaveBalanceLop> TmpLeaveBalanceLops { get; set; }

    public virtual DbSet<WegrowConsolidateEmployee> WegrowConsolidateEmployees { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<DboTempEmpBranch>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("dbo.Temp_Emp_Branch");

            entity.Property(e => e.Code)
                .HasMaxLength(50)
                .HasColumnName("code");
            entity.Property(e => e.Designation)
                .HasMaxLength(100)
                .HasColumnName("designation");
            entity.Property(e => e.Location)
                .HasMaxLength(50)
                .HasColumnName("location");
        });

        modelBuilder.Entity<HrmsTblEmployeeTransfer>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Hrms.Tbl_EmployeeTransfer");

            entity.Property(e => e.GrossSalary).HasColumnType("numeric(18, 2)");
        });

        modelBuilder.Entity<TblAccountGroup>(entity =>
        {
            entity.ToTable("Tbl_AccountGroup", "Finance");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Code).HasMaxLength(10);
            entity.Property(e => e.CreatedOn).HasColumnType("datetime");
            entity.Property(e => e.LastModifiedOn).HasColumnType("datetime");
            entity.Property(e => e.Name).HasMaxLength(50);

            entity.HasOne(d => d.AccHead).WithMany(p => p.TblAccountGroups)
                .HasForeignKey(d => d.AccHeadId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Tbl_AccountGroup_Tbl_AccountHead");

            entity.HasOne(d => d.Parent).WithMany(p => p.InverseParent)
                .HasForeignKey(d => d.ParentId)
                .HasConstraintName("FK_Tbl_AccountGroup_Tbl_AccountGroup1");
        });

        modelBuilder.Entity<TblAccountHead>(entity =>
        {
            entity.ToTable("Tbl_AccountHead", "Finance");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.CreatedOn).HasColumnType("datetime");
            entity.Property(e => e.LastModifiedOn).HasColumnType("datetime");
            entity.Property(e => e.Name).HasMaxLength(50);
        });

        modelBuilder.Entity<TblAccountLedger>(entity =>
        {
            entity.ToTable("Tbl_AccountLedger", "Finance");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Alias).HasMaxLength(100);
            entity.Property(e => e.Code).HasMaxLength(50);
            entity.Property(e => e.CreatedOn).HasColumnType("datetime");
            entity.Property(e => e.Description).HasMaxLength(100);
            entity.Property(e => e.LastModifiedOn).HasColumnType("datetime");
            entity.Property(e => e.OpeningBalance)
                .HasDefaultValue(0m, "DF_Tbl_AccountLedger_OpeningBalance")
                .HasColumnType("numeric(18, 2)");
        });

        modelBuilder.Entity<TblAdministrativeUnit>(entity =>
        {
            entity.ToTable("Tbl_AdministrativeUnit", "Global");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.CreatedOn).HasColumnType("datetime");
            entity.Property(e => e.IsActive).HasDefaultValue(true, "DF_Tbl_AdministrativeUnit_IsActive");
            entity.Property(e => e.LastModifiedOn).HasColumnType("datetime");
            entity.Property(e => e.Name).HasMaxLength(50);

            entity.HasOne(d => d.AdministrativeUnitType).WithMany(p => p.TblAdministrativeUnits)
                .HasForeignKey(d => d.AdministrativeUnitTypeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Tbl_AdministrativeUnit_Tbl_AdministrativeUnitType");

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.TblAdministrativeUnitCreatedByNavigations)
                .HasForeignKey(d => d.CreatedBy)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Tbl_AdministrativeUnit_Tbl_User");

            entity.HasOne(d => d.LastModifiedByNavigation).WithMany(p => p.TblAdministrativeUnitLastModifiedByNavigations)
                .HasForeignKey(d => d.LastModifiedBy)
                .HasConstraintName("FK_Tbl_AdministrativeUnit_Tbl_User1");

            entity.HasOne(d => d.Parent).WithMany(p => p.InverseParent)
                .HasForeignKey(d => d.ParentId)
                .HasConstraintName("FK_Tbl_AdministrativeUnit_Tbl_AdministrativeUnit");
        });

        modelBuilder.Entity<TblAdministrativeUnitType>(entity =>
        {
            entity.ToTable("Tbl_AdministrativeUnitType", "Global");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Category).HasMaxLength(10);
            entity.Property(e => e.Icon).HasMaxLength(30);
            entity.Property(e => e.Name).HasMaxLength(30);
        });

        modelBuilder.Entity<TblAnswer>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_Tbl_HouseVisitAnswer");

            entity.ToTable("Tbl_Answer", "Loan");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Descripton).HasMaxLength(100);

            entity.HasOne(d => d.Question).WithMany(p => p.TblAnswers)
                .HasForeignKey(d => d.QuestionId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Tbl_HouseVisitAnswer_Tbl_HouseVisitQuestion");
        });

        modelBuilder.Entity<TblApiAuditLog>(entity =>
        {
            entity.ToTable("Tbl_ApiAuditLog", "Global");

            entity.HasIndex(e => e.TransactionId, "IX_Tbl_ApiAuditLog_Transaction");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.CreatedOn)
                .HasDefaultValueSql("(getdate())", "DF_Tbl_ApiAuditLog_CreatedOn")
                .HasColumnType("datetime");
            entity.Property(e => e.ErrorMessage).HasMaxLength(500);
            entity.Property(e => e.HttpMethod).HasMaxLength(10);
            entity.Property(e => e.Operation).HasMaxLength(60);
            entity.Property(e => e.Provider).HasMaxLength(30);
            entity.Property(e => e.Url).HasMaxLength(500);

            entity.HasOne(d => d.Transaction).WithMany(p => p.TblApiAuditLogs)
                .HasForeignKey(d => d.TransactionId)
                .HasConstraintName("FK_Tbl_ApiAuditLog_Transaction");
        });

        modelBuilder.Entity<TblApplicationBankAccount>(entity =>
        {
            entity.ToTable("Tbl_ApplicationBankAccount", "Loan");

            entity.HasIndex(e => e.LoanApplicationId, "IX_Tbl_ApplicationBankAccount_LoanApplicationId").HasFilter("([LoanApplicationId] IS NOT NULL)");

            entity.HasIndex(e => e.MemberId, "IX_Tbl_ApplicationBankAccount_MemberId");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.AccountHolderName).HasMaxLength(200);
            entity.Property(e => e.AccountNumber).HasMaxLength(20);
            entity.Property(e => e.AccountType).HasMaxLength(20);
            entity.Property(e => e.BankName).HasMaxLength(200);
            entity.Property(e => e.BranchName).HasMaxLength(200);
            entity.Property(e => e.City).HasMaxLength(100);
            entity.Property(e => e.CreatedOn).HasColumnType("datetime");
            entity.Property(e => e.Ifsc).HasMaxLength(11);
            entity.Property(e => e.LastModifiedOn).HasColumnType("datetime");
            entity.Property(e => e.NameAtBank).HasMaxLength(200);
            entity.Property(e => e.NameMatchResult).HasMaxLength(50);
            entity.Property(e => e.NameMatchScore).HasColumnType("decimal(5, 2)");
            entity.Property(e => e.Utr).HasMaxLength(50);
            entity.Property(e => e.VerifiedOn).HasColumnType("datetime");

            entity.HasOne(d => d.LoanApplication).WithMany(p => p.TblApplicationBankAccounts)
                .HasForeignKey(d => d.LoanApplicationId)
                .HasConstraintName("FK_Tbl_ApplicationBankAccount_Tbl_LoanApplication");

            entity.HasOne(d => d.Member).WithMany(p => p.TblApplicationBankAccounts)
                .HasForeignKey(d => d.MemberId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Tbl_ApplicationBankAccount_Tbl_Member");

            entity.HasOne(d => d.VerificationTransaction).WithMany(p => p.TblApplicationBankAccounts)
                .HasForeignKey(d => d.VerificationTransactionId)
                .HasConstraintName("FK_Tbl_ApplicationBankAccount_Tbl_VerificationTransaction");
        });

        modelBuilder.Entity<TblApplicationDocument>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_Tbl_ApplicatoinDocument");

            entity.ToTable("Tbl_ApplicationDocument", "Loan");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Name).HasMaxLength(100);
            entity.Property(e => e.Sequence).ValueGeneratedOnAdd();
        });

        modelBuilder.Entity<TblApplicationStep>(entity =>
        {
            entity.ToTable("Tbl_ApplicationStep", "Loan");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Category).HasMaxLength(50);
            entity.Property(e => e.Color).HasMaxLength(10);
            entity.Property(e => e.Component).HasMaxLength(100);
            entity.Property(e => e.Description).HasMaxLength(50);
        });

        modelBuilder.Entity<TblApprovalRequestEvent>(entity =>
        {
            entity.ToTable("Tbl_ApprovalRequestEvent", "Hrms");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Category).HasMaxLength(20);
            entity.Property(e => e.EventDate).HasPrecision(0);
            entity.Property(e => e.Remarks).HasMaxLength(500);
            entity.Property(e => e.SubmittedOn).HasColumnType("datetime");

            entity.HasOne(d => d.ApprovalWorkflowStep).WithMany(p => p.TblApprovalRequestEventApprovalWorkflowSteps)
                .HasForeignKey(d => d.ApprovalWorkflowStepId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Tbl_ApprovalRequestEvent_Tbl_ApprovalWorkflowStep");

            entity.HasOne(d => d.NextApprovalWorkflowStep).WithMany(p => p.TblApprovalRequestEventNextApprovalWorkflowSteps)
                .HasForeignKey(d => d.NextApprovalWorkflowStepId)
                .HasConstraintName("FK_Tbl_ApprovalRequestEvent_Tbl_ApprovalWorkflowStep1");

            entity.HasOne(d => d.ReceiverDesignation).WithMany(p => p.TblApprovalRequestEventReceiverDesignations)
                .HasForeignKey(d => d.ReceiverDesignationId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Tbl_ApprovalRequestEvent_Tbl_Designation1");

            entity.HasOne(d => d.SenderDesignation).WithMany(p => p.TblApprovalRequestEventSenderDesignations)
                .HasForeignKey(d => d.SenderDesignationId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Tbl_ApprovalRequestEvent_Tbl_Designation");
        });

        modelBuilder.Entity<TblApprovalWorkflow>(entity =>
        {
            entity.ToTable("Tbl_ApprovalWorkflow", "Hrms");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Category).HasMaxLength(20);
            entity.Property(e => e.CreatedOn).HasColumnType("datetime");
            entity.Property(e => e.LastModifiedOn).HasColumnType("datetime");

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.TblApprovalWorkflowCreatedByNavigations)
                .HasForeignKey(d => d.CreatedBy)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Tbl_ApprovalWorkflow_Tbl_User");

            entity.HasOne(d => d.LastModifiedByNavigation).WithMany(p => p.TblApprovalWorkflowLastModifiedByNavigations)
                .HasForeignKey(d => d.LastModifiedBy)
                .HasConstraintName("FK_Tbl_ApprovalWorkflow_Tbl_User1");

            entity.HasOne(d => d.LeaveType).WithMany(p => p.TblApprovalWorkflows)
                .HasForeignKey(d => d.LeaveTypeId)
                .HasConstraintName("FK_Tbl_ApprovalWorkflow_Tbl_LeaveType");

            entity.HasOne(d => d.OrganizationUnitType).WithMany(p => p.TblApprovalWorkflows)
                .HasForeignKey(d => d.OrganizationUnitTypeId)
                .HasConstraintName("FK_Tbl_ApprovalWorkflow_Tbl_OrganizationUnitType");

            entity.HasOne(d => d.Post).WithMany(p => p.TblApprovalWorkflows)
                .HasForeignKey(d => d.PostId)
                .HasConstraintName("FK_Tbl_ApprovalWorkflow_Tbl_Post");

            entity.HasOne(d => d.SalaryGrade).WithMany(p => p.TblApprovalWorkflows)
                .HasForeignKey(d => d.SalaryGradeId)
                .HasConstraintName("FK_Tbl_ApprovalWorkflow_Tbl_SalaryGrade");
        });

        modelBuilder.Entity<TblApprovalWorkflowEvent>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_Tbl_WorkflowEvent");

            entity.ToTable("Tbl_ApprovalWorkflowEvent", "Hrms");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Category).HasMaxLength(20);
            entity.Property(e => e.EventButtonText).HasMaxLength(50);
            entity.Property(e => e.EventStatus).HasMaxLength(50);

            entity.HasOne(d => d.LeaveType).WithMany(p => p.TblApprovalWorkflowEvents)
                .HasForeignKey(d => d.LeaveTypeId)
                .HasConstraintName("FK_Tbl_ApprovalWorkflowEvent_Tbl_LeaveType");

            entity.HasOne(d => d.OrganizationUnitType).WithMany(p => p.TblApprovalWorkflowEvents)
                .HasForeignKey(d => d.OrganizationUnitTypeId)
                .HasConstraintName("FK_Tbl_ApprovalWorkflowEvent_Tbl_OrganizationUnitType");

            entity.HasOne(d => d.Post).WithMany(p => p.TblApprovalWorkflowEventPosts)
                .HasForeignKey(d => d.PostId)
                .HasConstraintName("FK_Tbl_ApprovalWorkflowEvent_Tbl_Post");

            entity.HasOne(d => d.ReceiverPost).WithMany(p => p.TblApprovalWorkflowEventReceiverPosts)
                .HasForeignKey(d => d.ReceiverPostId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Tbl_ApprovalWorkflowEvent_Tbl_Post1");

            entity.HasOne(d => d.SalaryGrade).WithMany(p => p.TblApprovalWorkflowEvents)
                .HasForeignKey(d => d.SalaryGradeId)
                .HasConstraintName("FK_Tbl_ApprovalWorkflowEvent_Tbl_SalaryGrade");
        });

        modelBuilder.Entity<TblApprovalWorkflowStep>(entity =>
        {
            entity.ToTable("Tbl_ApprovalWorkflowStep", "Hrms");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.EventButtonText).HasMaxLength(50);
            entity.Property(e => e.EventStatus).HasMaxLength(50);

            entity.HasOne(d => d.ApprovalWorkflow).WithMany(p => p.TblApprovalWorkflowSteps)
                .HasForeignKey(d => d.ApprovalWorkflowId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Tbl_ApprovalWorkflowStep_Tbl_ApprovalWorkflow");

            entity.HasOne(d => d.OrganizationUnitType).WithMany(p => p.TblApprovalWorkflowSteps)
                .HasForeignKey(d => d.OrganizationUnitTypeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Tbl_ApprovalWorkflowStep_Tbl_OrganizationUnitType");

            entity.HasOne(d => d.ReceiverPost).WithMany(p => p.TblApprovalWorkflowSteps)
                .HasForeignKey(d => d.ReceiverPostId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Tbl_ApprovalWorkflowStep_Tbl_Post");
        });

        modelBuilder.Entity<TblAttendance>(entity =>
        {
            entity.ToTable("Tbl_Attendance", "Hrms");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.EndMileage).HasColumnType("decimal(10, 1)");
            entity.Property(e => e.EndMileagePhoto).HasMaxLength(200);
            entity.Property(e => e.InTimeLatitude).HasColumnType("numeric(9, 6)");
            entity.Property(e => e.InTimeLongitude).HasColumnType("numeric(9, 6)");
            entity.Property(e => e.OutTimeLatitude).HasColumnType("numeric(9, 6)");
            entity.Property(e => e.OutTimeLongitude).HasColumnType("numeric(9, 6)");
            entity.Property(e => e.PersonalUseKm).HasColumnType("decimal(10, 1)");
            entity.Property(e => e.StartMileage).HasColumnType("decimal(10, 1)");
            entity.Property(e => e.StartMileagePhoto).HasMaxLength(200);

            entity.HasOne(d => d.CheckinOrganizationUnit).WithMany(p => p.TblAttendanceCheckinOrganizationUnits)
                .HasForeignKey(d => d.CheckinOrganizationUnitId)
                .HasConstraintName("FK_Tbl_Attendance_Tbl_OrganizationUnit1");

            entity.HasOne(d => d.CheckoutOrganizationUnit).WithMany(p => p.TblAttendanceCheckoutOrganizationUnits)
                .HasForeignKey(d => d.CheckoutOrganizationUnitId)
                .HasConstraintName("FK_Tbl_Attendance_Tbl_OrganizationUnit2");

            entity.HasOne(d => d.Employee).WithMany(p => p.TblAttendances)
                .HasForeignKey(d => d.EmployeeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Tbl_Attendance_Tbl_Employee");
        });

        modelBuilder.Entity<TblAttendanceRegularization>(entity =>
        {
            entity.ToTable("Tbl_AttendanceRegularization", "Hrms");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Attachment).HasMaxLength(500);
            entity.Property(e => e.CreatedOn).HasColumnType("datetime");
            entity.Property(e => e.CurrentStatus).HasMaxLength(30);
            entity.Property(e => e.Reason).HasMaxLength(50);
            entity.Property(e => e.RegularizationDates).HasMaxLength(200);
            entity.Property(e => e.RegularizationFor).HasMaxLength(50);
            entity.Property(e => e.RegularizationType).HasMaxLength(50);
            entity.Property(e => e.Remarks).HasMaxLength(200);

            entity.HasOne(d => d.Employee).WithMany(p => p.TblAttendanceRegularizations)
                .HasForeignKey(d => d.EmployeeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Tbl_AttendanceRegularization_Tbl_Employee");
        });

        modelBuilder.Entity<TblBcgroup>(entity =>
        {
            entity.ToTable("Tbl_BCGroup", "BC");

            entity.HasIndex(e => e.DesignationId, "IX_Tbl_BCGroup_DesignationId");

            entity.HasIndex(e => new { e.OrganizationUnitId, e.DesignationId }, "IX_Tbl_BCGroup_OrganizationUnitId_DesignationId");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.AddressLine1).HasMaxLength(50);
            entity.Property(e => e.Code).HasMaxLength(50);
            entity.Property(e => e.CollectionDay).HasMaxLength(20);
            entity.Property(e => e.ContactNo).HasMaxLength(10);
            entity.Property(e => e.CreatedDate).HasColumnType("datetime");
            entity.Property(e => e.Esafcode)
                .HasMaxLength(50)
                .HasColumnName("ESAFCode");
            entity.Property(e => e.LocationPhoto).HasMaxLength(50);
            entity.Property(e => e.Name).HasMaxLength(50);
            entity.Property(e => e.PinCode).HasMaxLength(10);
            entity.Property(e => e.TaggedOn).HasColumnType("datetime");

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.TblBcgroupCreatedByNavigations)
                .HasForeignKey(d => d.CreatedBy)
                .HasConstraintName("FK_Tbl_BCGroup_Tbl_User");

            entity.HasOne(d => d.Designation).WithMany(p => p.TblBcgroups)
                .HasForeignKey(d => d.DesignationId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Tbl_BCGroup_Tbl_Designation");

            entity.HasOne(d => d.OrganizationUnit).WithMany(p => p.TblBcgroups)
                .HasForeignKey(d => d.OrganizationUnitId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Tbl_BCGroup_Tbl_OrganizationUnit");

            entity.HasOne(d => d.TaggedByNavigation).WithMany(p => p.TblBcgroupTaggedByNavigations)
                .HasForeignKey(d => d.TaggedBy)
                .HasConstraintName("FK_Tbl_BCGroup_Tbl_User1");
        });

        modelBuilder.Entity<TblBcgroupTransfer>(entity =>
        {
            entity.ToTable("Tbl_BCGroupTransfer", "BC");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Remarks).HasMaxLength(500);
            entity.Property(e => e.TransferredOn).HasColumnType("datetime");

            entity.HasOne(d => d.FromDesignation).WithMany(p => p.TblBcgroupTransferFromDesignations)
                .HasForeignKey(d => d.FromDesignationId)
                .HasConstraintName("FK_Tbl_BCGroupTransfer_Tbl_Designation");

            entity.HasOne(d => d.FromOrganizationUnit).WithMany(p => p.TblBcgroupTransferFromOrganizationUnits)
                .HasForeignKey(d => d.FromOrganizationUnitId)
                .HasConstraintName("FK_Tbl_BCGroupTransfer_Tbl_OrganizationUnit");

            entity.HasOne(d => d.Group).WithMany(p => p.TblBcgroupTransfers)
                .HasForeignKey(d => d.GroupId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Tbl_BCGroupTransfer_Tbl_BCGroup");

            entity.HasOne(d => d.ToDesignation).WithMany(p => p.TblBcgroupTransferToDesignations)
                .HasForeignKey(d => d.ToDesignationId)
                .HasConstraintName("FK_Tbl_BCGroupTransfer_Tbl_Designation1");

            entity.HasOne(d => d.ToOrganizationUnit).WithMany(p => p.TblBcgroupTransferToOrganizationUnits)
                .HasForeignKey(d => d.ToOrganizationUnitId)
                .HasConstraintName("FK_Tbl_BCGroupTransfer_Tbl_OrganizationUnit1");

            entity.HasOne(d => d.TransferredByNavigation).WithMany(p => p.TblBcgroupTransfers)
                .HasForeignKey(d => d.TransferredBy)
                .HasConstraintName("FK_Tbl_BCGroupTransfer_Tbl_User");
        });

        modelBuilder.Entity<TblBcloan>(entity =>
        {
            entity.ToTable("Tbl_BCLoan", "BC");

            entity.HasIndex(e => e.Id, "IX_Tbl_BCLoan").IsUnique();

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.BcmemberId).HasColumnName("BCMemberId");
            entity.Property(e => e.CreatedOn).HasColumnType("datetime");
            entity.Property(e => e.CurrentOutstadingAmount)
                .HasDefaultValue(0m, "DF_Tbl_BCLoan_CurrentOutstadingAmount")
                .HasColumnType("numeric(18, 2)");
            entity.Property(e => e.DisburseAmount)
                .HasDefaultValue(0m, "DF_Tbl_BCLoan_DisburseAmount")
                .HasColumnType("numeric(18, 2)");
            entity.Property(e => e.Dpddays)
                .HasDefaultValue(0, "DF_Tbl_BCLoan_DPDDays")
                .HasColumnName("DPDDays");
            entity.Property(e => e.Emiamount)
                .HasDefaultValue(0m, "DF_Tbl_BCLoan_EMIAmount")
                .HasColumnType("numeric(18, 2)")
                .HasColumnName("EMIAmount");
            entity.Property(e => e.LoanAmount)
                .HasDefaultValue(0m, "DF_Tbl_BCLoan_LoanAmount")
                .HasColumnType("numeric(18, 2)");
            entity.Property(e => e.LoanNo).HasMaxLength(50);
            entity.Property(e => e.LoanProductName).HasMaxLength(50);
            entity.Property(e => e.LoanPurpose).HasMaxLength(50);
            entity.Property(e => e.LoanTenure).HasDefaultValue(0, "DF_Tbl_BCLoan_LoanTenure");
            entity.Property(e => e.ModifiedOn).HasColumnType("datetime");
            entity.Property(e => e.OverdueAmount)
                .HasDefaultValue(0m, "DF_Tbl_BCLoan_OverdueAmount")
                .HasColumnType("numeric(18, 2)");
            entity.Property(e => e.RateOfInterest)
                .HasDefaultValue(0m, "DF_Tbl_BCLoan_RateOfInterest")
                .HasColumnType("numeric(18, 2)");
            entity.Property(e => e.TotalPaidAmount)
                .HasDefaultValue(0m, "DF_Tbl_BCLoan_TotalPaidAmount")
                .HasColumnType("numeric(18, 2)");
            entity.Property(e => e.TotalPaidInstallment).HasDefaultValue(0, "DF_Tbl_BCLoan_TotalPaidInstallment");

            entity.HasOne(d => d.Bcmember).WithMany(p => p.TblBcloans)
                .HasForeignKey(d => d.BcmemberId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Tbl_BCLoan_Tbl_BCMember");

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.TblBcloanCreatedByNavigations)
                .HasForeignKey(d => d.CreatedBy)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Tbl_BCLoan_Tbl_User1");

            entity.HasOne(d => d.ModifiedByNavigation).WithMany(p => p.TblBcloanModifiedByNavigations)
                .HasForeignKey(d => d.ModifiedBy)
                .HasConstraintName("FK_Tbl_BCLoan_Tbl_User");
        });

        modelBuilder.Entity<TblBcloanCollection>(entity =>
        {
            entity.ToTable("Tbl_BCLoanCollection", "BC");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.CollectionAmount).HasColumnType("numeric(18, 2)");
            entity.Property(e => e.CreatedOn).HasColumnType("datetime");
            entity.Property(e => e.EmiAmount).HasColumnType("numeric(18, 2)");
            entity.Property(e => e.LessCollection)
                .HasComputedColumnSql("(case when [CollectionAmount]<[EmiAmount] then [CollectionAmount]-[EmiAmount] else (0) end)", false)
                .HasColumnType("numeric(19, 2)");
            entity.Property(e => e.MoreCollection)
                .HasComputedColumnSql("(case when [CollectionAmount]>[EmiAmount] then [CollectionAmount]-[EmiAmount] else (0) end)", false)
                .HasColumnType("numeric(19, 2)");
            entity.Property(e => e.PostedOn).HasColumnType("datetime");
            entity.Property(e => e.Remarks).HasMaxLength(50);
            entity.Property(e => e.UtrNo).HasMaxLength(50);

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.TblBcloanCollections)
                .HasForeignKey(d => d.CreatedBy)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Tbl_BCLoanCollection_Tbl_User");

            entity.HasOne(d => d.Loan).WithMany(p => p.TblBcloanCollections)
                .HasForeignKey(d => d.LoanId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Tbl_BCLoanCollection_Tbl_BCLoan");
        });

        modelBuilder.Entity<TblBcmember>(entity =>
        {
            entity.ToTable("Tbl_BCMember", "BC");

            entity.HasIndex(e => e.BcgroupId, "IX_Tbl_BCMember_BCGroupId");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.AadharNo).HasMaxLength(20);
            entity.Property(e => e.AddressLine1).HasMaxLength(50);
            entity.Property(e => e.AddressLine2).HasMaxLength(50);
            entity.Property(e => e.BcgroupId).HasColumnName("BCGroupId");
            entity.Property(e => e.Caste).HasMaxLength(20);
            entity.Property(e => e.Code).HasMaxLength(50);
            entity.Property(e => e.CreatedDate).HasColumnType("datetime");
            entity.Property(e => e.FatherName).HasMaxLength(50);
            entity.Property(e => e.FirstName).HasMaxLength(50);
            entity.Property(e => e.FullName).HasMaxLength(50);
            entity.Property(e => e.Gender).HasMaxLength(10);
            entity.Property(e => e.LastName).HasMaxLength(50);
            entity.Property(e => e.LocationPhoto).HasMaxLength(50);
            entity.Property(e => e.MaritalStatus).HasMaxLength(10);
            entity.Property(e => e.MiddleName).HasMaxLength(50);
            entity.Property(e => e.MobileNo).HasMaxLength(20);
            entity.Property(e => e.Pan)
                .HasMaxLength(20)
                .HasColumnName("PAN");
            entity.Property(e => e.PinCode).HasMaxLength(10);
            entity.Property(e => e.Qualification).HasMaxLength(50);
            entity.Property(e => e.Religion).HasMaxLength(20);
            entity.Property(e => e.TaggedOn).HasColumnType("datetime");
            entity.Property(e => e.VoterNo).HasMaxLength(30);

            entity.HasOne(d => d.Bcgroup).WithMany(p => p.TblBcmembers)
                .HasForeignKey(d => d.BcgroupId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Tbl_BCMember_Tbl_BCGroup");

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.TblBcmemberCreatedByNavigations)
                .HasForeignKey(d => d.CreatedBy)
                .HasConstraintName("FK_Tbl_BCMember_Tbl_User");

            entity.HasOne(d => d.TaggedByNavigation).WithMany(p => p.TblBcmemberTaggedByNavigations)
                .HasForeignKey(d => d.TaggedBy)
                .HasConstraintName("FK_Tbl_BCMember_Tbl_User1");
        });

        modelBuilder.Entity<TblBcmemberTransfer>(entity =>
        {
            entity.ToTable("Tbl_BCMemberTransfer", "BC");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.BcgroupId).HasColumnName("BCGroupId");
            entity.Property(e => e.BcmemberId).HasColumnName("BCMemberId");

            entity.HasOne(d => d.Bcgroup).WithMany(p => p.TblBcmemberTransfers)
                .HasForeignKey(d => d.BcgroupId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Tbl_BCMemberTransfer_Tbl_BCGroup");

            entity.HasOne(d => d.Bcmember).WithMany(p => p.TblBcmemberTransfers)
                .HasForeignKey(d => d.BcmemberId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Tbl_BCMemberTransfer_Tbl_BCMember");
        });

        modelBuilder.Entity<TblBcmigratedDatum>(entity =>
        {
            entity.ToTable("Tbl_BCMigratedData", "BC");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.AccountId).HasMaxLength(20);
            entity.Property(e => e.AgingOfOverdue).HasMaxLength(30);
            entity.Property(e => e.BranchId).HasMaxLength(10);
            entity.Property(e => e.BranchName).HasMaxLength(50);
            entity.Property(e => e.ClientId).HasMaxLength(50);
            entity.Property(e => e.ClientName).HasMaxLength(100);
            entity.Property(e => e.CreditOfficerId).HasMaxLength(20);
            entity.Property(e => e.CreditOfficerName).HasMaxLength(50);
            entity.Property(e => e.CurrentInstallmentNo).HasDefaultValue(0, "DF_Tbl_BCMigratedData_CurrentInstallmentNo");
            entity.Property(e => e.DueDays).HasDefaultValue(0, "DF_Tbl_BCMigratedData_DueDays");
            entity.Property(e => e.FunderId).HasMaxLength(50);
            entity.Property(e => e.GroupId).HasMaxLength(20);
            entity.Property(e => e.GroupName).HasMaxLength(50);
            entity.Property(e => e.InstallmentFrequency).HasMaxLength(30);
            entity.Property(e => e.InterestAmount)
                .HasDefaultValue(0m, "DF_Tbl_BCMigratedData_InterestAmount")
                .HasColumnType("numeric(18, 2)");
            entity.Property(e => e.InterestArrear)
                .HasDefaultValue(0m, "DF_Tbl_BCMigratedData_InterestArrear")
                .HasColumnType("numeric(18, 2)");
            entity.Property(e => e.InterestDue)
                .HasDefaultValue(0m, "DF_Tbl_BCMigratedData_InterestDue")
                .HasColumnType("numeric(18, 2)");
            entity.Property(e => e.InterestOutstanding)
                .HasDefaultValue(0m, "DF_Tbl_BCMigratedData_InterestOutstanding")
                .HasColumnType("numeric(18, 2)");
            entity.Property(e => e.InterestPaid)
                .HasDefaultValue(0m, "DF_Tbl_BCMigratedData_InterestPaid")
                .HasColumnType("numeric(18, 2)");
            entity.Property(e => e.InterestPrePaid)
                .HasDefaultValue(0m, "DF_Tbl_BCMigratedData_InterestPrePaid")
                .HasColumnType("numeric(18, 2)");
            entity.Property(e => e.LoanAmount)
                .HasDefaultValue(0m, "DF_Tbl_BCMigratedData_LoanAmount")
                .HasColumnType("numeric(18, 2)");
            entity.Property(e => e.LoanPurpose).HasMaxLength(50);
            entity.Property(e => e.LoanSeries).HasMaxLength(5);
            entity.Property(e => e.LoanStatus).HasMaxLength(20);
            entity.Property(e => e.MobileNo).HasMaxLength(20);
            entity.Property(e => e.NoOfInstallmentDue).HasDefaultValue(0, "DF_Tbl_BCMigratedData_NoOfInstallmentDue");
            entity.Property(e => e.PrincipalArrear)
                .HasDefaultValue(0m, "DF_Tbl_BCMigratedData_PrincipalArrear")
                .HasColumnType("numeric(18, 2)");
            entity.Property(e => e.PrincipalDue)
                .HasDefaultValue(0m, "DF_Tbl_BCMigratedData_PrincipalDue")
                .HasColumnType("numeric(18, 2)");
            entity.Property(e => e.PrincipalOutstanding)
                .HasDefaultValue(0m, "DF_Tbl_BCMigratedData_PrincipalOutstanding")
                .HasColumnType("numeric(18, 2)");
            entity.Property(e => e.PrincipalPaid)
                .HasDefaultValue(0m, "DF_Tbl_BCMigratedData_PrincipalPaid")
                .HasColumnType("numeric(18, 2)");
            entity.Property(e => e.PrincipalPrePaid)
                .HasDefaultValue(0m, "DF_Tbl_BCMigratedData_PrincipalPrePaid")
                .HasColumnType("numeric(18, 2)");
            entity.Property(e => e.ProductId).HasMaxLength(10);
            entity.Property(e => e.SectorName).HasMaxLength(50);
            entity.Property(e => e.SubGroupName).HasMaxLength(50);
            entity.Property(e => e.TerritoryId).HasMaxLength(5);
            entity.Property(e => e.TerritoryName).HasMaxLength(50);
            entity.Property(e => e.TotalAdvancePaid)
                .HasDefaultValue(0m, "DF_Tbl_BCMigratedData_TotalAdvancePaid")
                .HasColumnType("numeric(18, 2)");
            entity.Property(e => e.TotalArrear)
                .HasDefaultValue(0m, "DF_Tbl_BCMigratedData_TotalArrear")
                .HasColumnType("numeric(18, 2)");
            entity.Property(e => e.TotalDue)
                .HasDefaultValue(0m, "DF_Tbl_BCMigratedData_TotalDue")
                .HasColumnType("numeric(18, 2)");
            entity.Property(e => e.TotalOutstading)
                .HasDefaultValue(0m, "DF_Tbl_BCMigratedData_TotalOutstading")
                .HasColumnType("numeric(18, 2)");
            entity.Property(e => e.TotalPaid)
                .HasDefaultValue(0m, "DF_Tbl_BCMigratedData_TotalPaid")
                .HasColumnType("numeric(18, 2)");
            entity.Property(e => e.TotalPrePaid)
                .HasDefaultValue(0m, "DF_Tbl_BCMigratedData_TotalPrePaid")
                .HasColumnType("numeric(18, 2)");
            entity.Property(e => e.UnitName).HasMaxLength(50);
            entity.Property(e => e.UploadDate)
                .HasComputedColumnSql("(getdate())", false)
                .HasColumnType("datetime");
        });

        modelBuilder.Entity<TblBranchSurvey>(entity =>
        {
            entity.ToTable("Tbl_BranchSurvey", "Global");

            entity.HasIndex(e => e.SurveyId, "UQ_Tbl_BranchSurvey_SurveyId").IsUnique();

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.AccessibilityByMotorCycle).HasMaxLength(10);
            entity.Property(e => e.ActionOn).HasColumnType("datetime");
            entity.Property(e => e.AdministrativeStatus).HasMaxLength(30);
            entity.Property(e => e.AgriculturalLabour).HasColumnType("decimal(5, 2)");
            entity.Property(e => e.AgriculturePercent).HasColumnType("decimal(5, 2)");
            entity.Property(e => e.ApproxPortfolio).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.AreaVisitedPhysically).HasMaxLength(10);
            entity.Property(e => e.Atms).HasColumnName("ATMs");
            entity.Property(e => e.AutoTotoAvailability).HasMaxLength(10);
            entity.Property(e => e.AverageFamilySize).HasColumnType("decimal(5, 2)");
            entity.Property(e => e.BusConnectivity).HasMaxLength(100);
            entity.Property(e => e.BusConnectivityAvailable).HasMaxLength(10);
            entity.Property(e => e.BusinessRisk).HasMaxLength(20);
            entity.Property(e => e.CollectionRisk).HasMaxLength(20);
            entity.Property(e => e.CommiteeSubmitOn).HasColumnType("datetime");
            entity.Property(e => e.CommunalIssuesRisk).HasMaxLength(20);
            entity.Property(e => e.CompetitionRisk).HasMaxLength(20);
            entity.Property(e => e.CompetitorVerificationCompleted).HasMaxLength(10);
            entity.Property(e => e.CottageSmallIndustries).HasColumnType("decimal(5, 2)");
            entity.Property(e => e.CreatedOn).HasColumnType("datetime");
            entity.Property(e => e.CycloneRisk).HasMaxLength(20);
            entity.Property(e => e.DailyWageEarners).HasColumnType("decimal(5, 2)");
            entity.Property(e => e.DairyLivestock).HasColumnType("decimal(5, 2)");
            entity.Property(e => e.DigitalPaymentAcceptance).HasMaxLength(100);
            entity.Property(e => e.DistanceFromDistrictHeadquarters).HasColumnType("decimal(8, 2)");
            entity.Property(e => e.DistanceFromExistingWeGrowBranch).HasColumnType("decimal(8, 2)");
            entity.Property(e => e.DrinkingWaterAvailability).HasMaxLength(100);
            entity.Property(e => e.DroughtRisk).HasMaxLength(20);
            entity.Property(e => e.ElectricitySupply).HasMaxLength(100);
            entity.Property(e => e.EstimatedCollectionEfficiency).HasColumnType("decimal(5, 2)");
            entity.Property(e => e.EstimatedLoanPortfolioPotential).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.EstimatedNumberOfJlgsCentres).HasColumnName("EstimatedNumberOfJLGsCentres");
            entity.Property(e => e.ExistingCustomersContacted).HasMaxLength(10);
            entity.Property(e => e.ExpectedMonthlyDisbursement).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.FemalePopulationPercent).HasColumnType("decimal(5, 2)");
            entity.Property(e => e.FloodRisk).HasMaxLength(20);
            entity.Property(e => e.FraudRisk).HasMaxLength(20);
            entity.Property(e => e.GeoTag).HasMaxLength(200);
            entity.Property(e => e.Gpsverified)
                .HasMaxLength(10)
                .HasColumnName("GPSVerified");
            entity.Property(e => e.InternetAvailability).HasMaxLength(100);
            entity.Property(e => e.Jlgpotential).HasColumnName("JLGPotential");
            entity.Property(e => e.LandslideRisk).HasMaxLength(20);
            entity.Property(e => e.LastModifiedOn).HasColumnType("datetime");
            entity.Property(e => e.LeanSeason).HasMaxLength(200);
            entity.Property(e => e.LiteracyRate).HasColumnType("decimal(5, 2)");
            entity.Property(e => e.LocalReferencesVerified).HasMaxLength(10);
            entity.Property(e => e.MainCrop).HasMaxLength(200);
            entity.Property(e => e.MigrationRisk).HasMaxLength(20);
            entity.Property(e => e.MigrationTrend).HasMaxLength(100);
            entity.Property(e => e.MinorityPopulationPercent).HasColumnType("decimal(5, 2)");
            entity.Property(e => e.MobileNetworkCoverage).HasMaxLength(100);
            entity.Property(e => e.MultipleLendingRisk).HasMaxLength(20);
            entity.Property(e => e.NameOfInstitution).HasMaxLength(200);
            entity.Property(e => e.NearestLandmark).HasMaxLength(200);
            entity.Property(e => e.OtherIncomeGeneratingActivities).HasMaxLength(500);
            entity.Property(e => e.OverallEconomicCondition).HasMaxLength(20);
            entity.Property(e => e.Parpercent)
                .HasColumnType("decimal(5, 2)")
                .HasColumnName("PARPercent");
            entity.Property(e => e.PeakBusinessSeason).HasMaxLength(200);
            entity.Property(e => e.PettyTrade).HasColumnType("decimal(5, 2)");
            entity.Property(e => e.PhotographsAttached).HasMaxLength(10);
            entity.Property(e => e.PinCode)
                .HasMaxLength(6)
                .IsUnicode(false);
            entity.Property(e => e.PoliceStation).HasMaxLength(100);
            entity.Property(e => e.PoliticalDisturbanceRisk).HasMaxLength(20);
            entity.Property(e => e.PortfolioYear1).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.PortfolioYear2).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.PortfolioYear3).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.ProposedOperationalArea).HasMaxLength(200);
            entity.Property(e => e.PublicTransportAvailability).HasMaxLength(100);
            entity.Property(e => e.RailConnectivity).HasMaxLength(10);
            entity.Property(e => e.RailwayConnectivity).HasMaxLength(100);
            entity.Property(e => e.Recommendation).HasMaxLength(30);
            entity.Property(e => e.RoadAccessibility).HasMaxLength(10);
            entity.Property(e => e.RoadCondition).HasMaxLength(20);
            entity.Property(e => e.SafetyOfArea).HasMaxLength(100);
            entity.Property(e => e.ScheduledCastePercent).HasColumnType("decimal(5, 2)");
            entity.Property(e => e.ScheduledTribePercent).HasColumnType("decimal(5, 2)");
            entity.Property(e => e.ServiceHolders).HasColumnType("decimal(5, 2)");
            entity.Property(e => e.SmallBusiness).HasColumnType("decimal(5, 2)");
            entity.Property(e => e.SurveyorComments).HasMaxLength(1000);
            entity.Property(e => e.SurveyorSubmitOn).HasColumnType("datetime");
            entity.Property(e => e.TransportActivities).HasColumnType("decimal(5, 2)");

            entity.HasOne(d => d.AdministrativeUnit).WithMany(p => p.TblBranchSurveys)
                .HasForeignKey(d => d.AdministrativeUnitId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Tbl_BranchSurvey_Tbl_AdministrativeUnit");

            entity.HasOne(d => d.CreatedOrganizationUnit).WithMany(p => p.TblBranchSurveys)
                .HasForeignKey(d => d.CreatedOrganizationUnitId)
                .HasConstraintName("FK_Tbl_BranchSurvey_Tbl_OrganizationUnit");

            entity.HasOne(d => d.Survey).WithOne(p => p.TblBranchSurvey)
                .HasForeignKey<TblBranchSurvey>(d => d.SurveyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Tbl_BranchSurvey_Tbl_Survey");
        });

        modelBuilder.Entity<TblBranchSurveyCompetitor>(entity =>
        {
            entity.ToTable("Tbl_BranchSurveyCompetitor", "Global");

            entity.HasIndex(e => e.BranchSurveyId, "IX_Tbl_BranchSurveyCompetitor_BranchSurveyId");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.ApproxPortfolio).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.CreatedOn).HasColumnType("datetime");
            entity.Property(e => e.LastModifiedOn).HasColumnType("datetime");
            entity.Property(e => e.NameOfInstitution).HasMaxLength(200);
            entity.Property(e => e.Parpercent)
                .HasColumnType("decimal(5, 2)")
                .HasColumnName("PARPercent");

            entity.HasOne(d => d.BranchSurvey).WithMany(p => p.TblBranchSurveyCompetitors)
                .HasForeignKey(d => d.BranchSurveyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Tbl_BranchSurveyCompetitor_Tbl_BranchSurvey");
        });

        modelBuilder.Entity<TblCalenderYear>(entity =>
        {
            entity.ToTable("Tbl_CalenderYear", "Global");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Caption).HasMaxLength(20);
        });

        modelBuilder.Entity<TblCoBorrower>(entity =>
        {
            entity.ToTable("Tbl_CoBorrower", "Global");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.AadharNo).HasMaxLength(12);
            entity.Property(e => e.CreatedOn).HasColumnType("datetime");
            entity.Property(e => e.FirstName).HasMaxLength(30);
            entity.Property(e => e.FullName)
                .HasMaxLength(92)
                .HasComputedColumnSql("((([FirstName]+' ')+isnull([MiddleName]+' ',''))+[LastName])", false);
            entity.Property(e => e.LastModifiedOn).HasColumnType("datetime");
            entity.Property(e => e.LastName).HasMaxLength(30);
            entity.Property(e => e.MiddleName).HasMaxLength(30);
            entity.Property(e => e.MobileNo).HasMaxLength(20);

            entity.HasOne(d => d.Member).WithMany(p => p.TblCoBorrowers)
                .HasForeignKey(d => d.MemberId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Tbl_CoBorrower_Tbl_Member");
        });

        modelBuilder.Entity<TblCompany>(entity =>
        {
            entity.ToTable("Tbl_Company", "Global");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.EmpCodeAlias)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.LogoUrl).HasMaxLength(500);
            entity.Property(e => e.Name).HasMaxLength(200);
        });

        modelBuilder.Entity<TblCompanyBankAccount>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_Tbl_CompanyBankFinanceount");

            entity.ToTable("Tbl_CompanyBankAccount", "Finance");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.AccountNo).HasMaxLength(20);
            entity.Property(e => e.BranchName).HasMaxLength(50);
            entity.Property(e => e.CreatedOn).HasColumnType("datetime");
            entity.Property(e => e.IfscCode).HasMaxLength(20);
            entity.Property(e => e.LastModifiedOn).HasColumnType("datetime");

            entity.HasOne(d => d.Company).WithMany(p => p.TblCompanyBankAccounts)
                .HasForeignKey(d => d.CompanyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Tbl_CompanyBankAccount_Tbl_Company");

            entity.HasOne(d => d.FinancialInstitute).WithMany(p => p.TblCompanyBankAccounts)
                .HasForeignKey(d => d.FinancialInstituteId)
                .HasConstraintName("FK_Tbl_CompanyBankAccount_Tbl_FinancialInstitute");

            entity.HasOne(d => d.Ledger).WithMany(p => p.TblCompanyBankAccounts)
                .HasForeignKey(d => d.LedgerId)
                .HasConstraintName("FK_Tbl_CompanyBankAccount_Tbl_AccountLedger");
        });

        modelBuilder.Entity<TblCreditBureauReport>(entity =>
        {
            entity.ToTable("Tbl_CreditBureauReport", "Global");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.AliasName).HasMaxLength(200);
            entity.Property(e => e.ConsumerFullName).HasMaxLength(200);
            entity.Property(e => e.CreatedOn).HasColumnType("datetime");
            entity.Property(e => e.CreditScoreVersion).HasMaxLength(10);
            entity.Property(e => e.Gender).HasMaxLength(20);
            entity.Property(e => e.LastModifiedOn).HasColumnType("datetime");
            entity.Property(e => e.MaritalStatus).HasMaxLength(30);
            entity.Property(e => e.MicrofinanceScore).HasDefaultValue(0, "DF_Tbl_CreditBureauReport_MfiScore");
            entity.Property(e => e.MicrofinanceScoreVersion).HasMaxLength(10);
            entity.Property(e => e.MonthlyFamilyIncomeAmount).HasColumnType("numeric(18, 2)");
            entity.Property(e => e.NoOfActiveAccounts).HasDefaultValue(0, "DF_Tbl_CreditBureauReport_NoOfActiveAcc");
            entity.Property(e => e.NoOfPastDueAccounts).HasDefaultValue(0, "DF_Tbl_CreditBureauReport_NoOfPastDueAcc");
            entity.Property(e => e.Occupation).HasMaxLength(100);
            entity.Property(e => e.ReportOrderNumber).HasMaxLength(50);
            entity.Property(e => e.ReportPdfFileName).HasMaxLength(200);
            entity.Property(e => e.TotalMonthlyInstallmentAmount)
                .HasDefaultValue(0m, "DF_Tbl_CreditBureauReport_TotalMonthlyInstAmount")
                .HasColumnType("numeric(18, 2)");
            entity.Property(e => e.TotalOutstandingBalanceAmount)
                .HasDefaultValue(0m, "DF_Tbl_CreditBureauReport_TotalOutstandingBalanceAmount")
                .HasColumnType("numeric(18, 2)");
            entity.Property(e => e.TotalOutstandingDelinquentAmount).HasColumnType("numeric(18, 2)");
            entity.Property(e => e.TotalOutstandingUnsecuredAmount).HasColumnType("numeric(18, 2)");

            entity.HasOne(d => d.CoBorrower).WithMany(p => p.TblCreditBureauReports)
                .HasForeignKey(d => d.CoBorrowerId)
                .HasConstraintName("FK_Tbl_CreditBureauReport_Tbl_CoBorrower");

            entity.HasOne(d => d.CreditOrganization).WithMany(p => p.TblCreditBureauReports)
                .HasForeignKey(d => d.CreditOrganizationId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Tbl_CreditBureauReport_Tbl_CreditOrganization");

            entity.HasOne(d => d.Member).WithMany(p => p.TblCreditBureauReports)
                .HasForeignKey(d => d.MemberId)
                .HasConstraintName("FK_Tbl_CreditBureauReport_Tbl_Member");
        });

        modelBuilder.Entity<TblCreditBureauReportAccount>(entity =>
        {
            entity.ToTable("Tbl_CreditBureauReportAccounts", "Global");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.AccountNumber).HasMaxLength(50);
            entity.Property(e => e.AccountSegment).HasMaxLength(10);
            entity.Property(e => e.AccountStatus).HasMaxLength(50);
            entity.Property(e => e.AccountType).HasMaxLength(100);
            entity.Property(e => e.AssetClassification).HasMaxLength(50);
            entity.Property(e => e.ClosureReason).HasMaxLength(200);
            entity.Property(e => e.CreditLimitAmount).HasColumnType("numeric(18, 2)");
            entity.Property(e => e.CurrentBalanceAmount).HasColumnType("numeric(18, 2)");
            entity.Property(e => e.DataSource).HasMaxLength(50);
            entity.Property(e => e.DisbursedAmount).HasColumnType("numeric(18, 2)");
            entity.Property(e => e.InstallmentAmount).HasColumnType("numeric(18, 2)");
            entity.Property(e => e.Institution).HasMaxLength(200);
            entity.Property(e => e.InstitutionType).HasMaxLength(50);
            entity.Property(e => e.InsurancePolicyAmount).HasColumnType("numeric(18, 2)");
            entity.Property(e => e.InsuranceType).HasMaxLength(100);
            entity.Property(e => e.InterestRatePercent).HasColumnType("numeric(9, 4)");
            entity.Property(e => e.KeyPersonAssociation).HasMaxLength(50);
            entity.Property(e => e.KeyPersonName).HasMaxLength(100);
            entity.Property(e => e.KeyPersonRelation).HasMaxLength(50);
            entity.Property(e => e.LoanAppliedAmount).HasColumnType("numeric(18, 2)");
            entity.Property(e => e.LoanCategory).HasMaxLength(100);
            entity.Property(e => e.LoanCycleId).HasMaxLength(50);
            entity.Property(e => e.LoanPurpose).HasMaxLength(100);
            entity.Property(e => e.LoanSecurityType).HasMaxLength(30);
            entity.Property(e => e.MfiBranchId).HasMaxLength(50);
            entity.Property(e => e.MfiClientName).HasMaxLength(200);
            entity.Property(e => e.MfiKendraId).HasMaxLength(50);
            entity.Property(e => e.MfiMemberId).HasMaxLength(50);
            entity.Property(e => e.OwnershipType).HasMaxLength(50);
            entity.Property(e => e.PastDueAmount).HasColumnType("numeric(18, 2)");
            entity.Property(e => e.RepaymentFrequency).HasMaxLength(50);
            entity.Property(e => e.SanctionAmount).HasColumnType("numeric(18, 2)");

            entity.HasOne(d => d.CreditBureauReport).WithMany(p => p.TblCreditBureauReportAccounts)
                .HasForeignKey(d => d.CreditBureauReportId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Tbl_CreditBureauReportAccounts_Tbl_CreditBureauReport");
        });

        modelBuilder.Entity<TblCreditBureauReportAccountHistory>(entity =>
        {
            entity.ToTable("Tbl_CreditBureauReportAccountHistory", "Global");

            entity.HasIndex(e => new { e.CreditBureauReportAccountId, e.HistoryMonthDate }, "UQ_Tbl_CreditBureauReportAccountHistory_Account_Month").IsUnique();

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.AssetClassificationStatus).HasMaxLength(20);
            entity.Property(e => e.PaymentStatus).HasMaxLength(20);
            entity.Property(e => e.SuitFiledStatus).HasMaxLength(20);

            entity.HasOne(d => d.CreditBureauReportAccount).WithMany(p => p.TblCreditBureauReportAccountHistories)
                .HasForeignKey(d => d.CreditBureauReportAccountId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Tbl_CreditBureauReportAccountHistory_Tbl_CreditBureauReportAccounts");
        });

        modelBuilder.Entity<TblCreditBureauReportAddress>(entity =>
        {
            entity.ToTable("Tbl_CreditBureauReportAddress", "Global");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.FullAddress).HasMaxLength(500);
            entity.Property(e => e.PostalCode).HasMaxLength(10);
            entity.Property(e => e.State).HasMaxLength(50);

            entity.HasOne(d => d.CreditBureauReport).WithMany(p => p.TblCreditBureauReportAddresses)
                .HasForeignKey(d => d.CreditBureauReportId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Tbl_CreditBureauReportAddress_Tbl_CreditBureauReport");
        });

        modelBuilder.Entity<TblCreditBureauReportIdentity>(entity =>
        {
            entity.ToTable("Tbl_CreditBureauReportIdentities", "Global");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.IdentityNumber).HasMaxLength(50);
            entity.Property(e => e.IdentityType).HasMaxLength(50);

            entity.HasOne(d => d.CreditBureauReport).WithMany(p => p.TblCreditBureauReportIdentities)
                .HasForeignKey(d => d.CreditBureauReportId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Tbl_CreditBureauReportIdentities_Tbl_CreditBureauReport");
        });

        modelBuilder.Entity<TblCreditBureauReportIncome>(entity =>
        {
            entity.ToTable("Tbl_CreditBureauReportIncomes", "Global");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.MonthlyExpenseAmount).HasColumnType("numeric(18, 2)");
            entity.Property(e => e.MonthlyIncomeAmount).HasColumnType("numeric(18, 2)");
            entity.Property(e => e.Occupation).HasMaxLength(50);

            entity.HasOne(d => d.CreditBureauReport).WithMany(p => p.TblCreditBureauReportIncomes)
                .HasForeignKey(d => d.CreditBureauReportId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Tbl_CreditBureauReportIncomes_Tbl_CreditBureauReport");
        });

        modelBuilder.Entity<TblCreditBureauReportPhone>(entity =>
        {
            entity.ToTable("Tbl_CreditBureauReportPhone", "Global");

            entity.HasIndex(e => e.CreditBureauReportId, "IX_Tbl_CreditBureauReportPhone_CreditBureauReportId");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.PhoneNumber).HasMaxLength(20);
            entity.Property(e => e.PhoneType).HasMaxLength(20);

            entity.HasOne(d => d.CreditBureauReport).WithMany(p => p.TblCreditBureauReportPhones)
                .HasForeignKey(d => d.CreditBureauReportId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Tbl_CreditBureauReportPhone_Tbl_CreditBureauReport");
        });

        modelBuilder.Entity<TblCreditBureauReportScoreFactor>(entity =>
        {
            entity.ToTable("Tbl_CreditBureauReportScoreFactor", "Global");

            entity.HasIndex(e => e.CreditBureauReportId, "IX_Tbl_CreditBureauReportScoreFactor_CreditBureauReportId");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.FactorCode).HasMaxLength(20);
            entity.Property(e => e.FactorDescription).HasMaxLength(300);
            entity.Property(e => e.ScoreType).HasMaxLength(10);

            entity.HasOne(d => d.CreditBureauReport).WithMany(p => p.TblCreditBureauReportScoreFactors)
                .HasForeignKey(d => d.CreditBureauReportId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Tbl_CreditBureauReportScoreFactor_Tbl_CreditBureauReport");
        });

        modelBuilder.Entity<TblCreditBureauReportSummary>(entity =>
        {
            entity.ToTable("Tbl_CreditBureauReportSummary", "Global");

            entity.HasIndex(e => new { e.CreditBureauReportId, e.AccountSegment }, "UQ_Tbl_CreditBureauReportSummary_CreditBureauReport_Segment").IsUnique();

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.AccountSegment).HasMaxLength(10);
            entity.Property(e => e.AverageOpenBalanceAmount).HasColumnType("numeric(18, 2)");
            entity.Property(e => e.SingleHighestBalanceAmount).HasColumnType("numeric(18, 2)");
            entity.Property(e => e.SingleHighestCreditAmount).HasColumnType("numeric(18, 2)");
            entity.Property(e => e.SingleHighestSanctionAmount).HasColumnType("numeric(18, 2)");
            entity.Property(e => e.TotalCreditLimitAmount).HasColumnType("numeric(18, 2)");
            entity.Property(e => e.TotalHighCreditAmount).HasColumnType("numeric(18, 2)");
            entity.Property(e => e.TotalMonthlyPaymentAmount).HasColumnType("numeric(18, 2)");
            entity.Property(e => e.TotalOutstandingBalanceAmount).HasColumnType("numeric(18, 2)");
            entity.Property(e => e.TotalOutstandingDelinquentAmount).HasColumnType("numeric(18, 2)");
            entity.Property(e => e.TotalOutstandingUnsecuredAmount).HasColumnType("numeric(18, 2)");
            entity.Property(e => e.TotalPastDueAmount).HasColumnType("numeric(18, 2)");
            entity.Property(e => e.TotalSanctionAmount).HasColumnType("numeric(18, 2)");
            entity.Property(e => e.TotalWrittenOffAmount).HasColumnType("numeric(18, 2)");

            entity.HasOne(d => d.CreditBureauReport).WithMany(p => p.TblCreditBureauReportSummaries)
                .HasForeignKey(d => d.CreditBureauReportId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Tbl_CreditBureauReportSummary_Tbl_CreditBureauReport");
        });

        modelBuilder.Entity<TblCreditOrganization>(entity =>
        {
            entity.ToTable("Tbl_CreditOrganization", "Global");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.CreatedOn).HasColumnType("datetime");
            entity.Property(e => e.LastModifiedOn).HasColumnType("datetime");
            entity.Property(e => e.Name).HasMaxLength(50);
        });

        modelBuilder.Entity<TblDepartment>(entity =>
        {
            entity.ToTable("Tbl_Department", "Hrms");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.CreatedOn).HasColumnType("datetime");
            entity.Property(e => e.LastModifiedOn).HasColumnType("datetime");
            entity.Property(e => e.Name).HasMaxLength(20);
            entity.Property(e => e.RowVersion)
                .IsRowVersion()
                .IsConcurrencyToken();

            entity.HasOne(d => d.HodEmployee).WithMany(p => p.TblDepartments)
                .HasForeignKey(d => d.HodEmployeeId)
                .HasConstraintName("FK_Tbl_Department_Tbl_Employee");
        });

        modelBuilder.Entity<TblDesignation>(entity =>
        {
            entity.ToTable("Tbl_Designation", "Hrms");

            entity.Property(e => e.Id).HasDefaultValueSql("(newid())", "DF_Tbl_Designation_Id");
            entity.Property(e => e.CreatedOn).HasColumnType("datetime");
            entity.Property(e => e.LastModifiedOn).HasColumnType("datetime");
            entity.Property(e => e.Name).HasMaxLength(50);

            entity.HasOne(d => d.OrganizationUnit).WithMany(p => p.TblDesignations)
                .HasForeignKey(d => d.OrganizationUnitId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Tbl_Designation_Tbl_OrganizationUnit");

            entity.HasOne(d => d.Post).WithMany(p => p.TblDesignations)
                .HasForeignKey(d => d.PostId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Tbl_Designation_Tbl_Post");
        });

        modelBuilder.Entity<TblDesignationGradeMapping>(entity =>
        {
            entity.ToTable("Tbl_DesignationGradeMapping", "Hrms");

            entity.Property(e => e.Id).HasDefaultValueSql("(newid())", "DF_Tbl_DesignationGradeMapping_Id");

            entity.HasOne(d => d.Designation).WithMany(p => p.TblDesignationGradeMappings)
                .HasForeignKey(d => d.DesignationId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Tbl_DesignationGradeMapping_Tbl_Designation");

            entity.HasOne(d => d.Grade).WithMany(p => p.TblDesignationGradeMappings)
                .HasForeignKey(d => d.GradeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Tbl_DesignationGradeMapping_Tbl_SalaryGrade");
        });

        modelBuilder.Entity<TblDesignationRole>(entity =>
        {
            entity.ToTable("Tbl_DesignationRole", "Hrms");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.CreatedOn).HasColumnType("datetime");
            entity.Property(e => e.LastModifiedOn).HasColumnType("datetime");

            entity.HasOne(d => d.Designation).WithMany(p => p.TblDesignationRoles)
                .HasForeignKey(d => d.DesignationId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Tbl_DesignationRole_Tbl_Designation");

            entity.HasOne(d => d.Role).WithMany(p => p.TblDesignationRoles)
                .HasForeignKey(d => d.RoleId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Tbl_DesignationRole_Tbl_Role");
        });

        modelBuilder.Entity<TblEmployee>(entity =>
        {
            entity.ToTable("Tbl_Employee", "Hrms");

            entity.HasIndex(e => e.OrganizationUnitId, "IX_Tbl_Employee_OrganizationUnitId");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.BankAccountType).HasMaxLength(10);
            entity.Property(e => e.BankBranch).HasMaxLength(50);
            entity.Property(e => e.BankHolderName).HasMaxLength(50);
            entity.Property(e => e.BloodGroup)
                .HasMaxLength(3)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.Caste).HasMaxLength(50);
            entity.Property(e => e.Code).HasMaxLength(20);
            entity.Property(e => e.CreatedDate).HasColumnType("datetime");
            entity.Property(e => e.DisablityType).HasMaxLength(50);
            entity.Property(e => e.EmergencyContactMobile1)
                .HasMaxLength(10)
                .IsFixedLength();
            entity.Property(e => e.EmergencyContactMobile2)
                .HasMaxLength(10)
                .IsFixedLength();
            entity.Property(e => e.EmergencyContactName1).HasMaxLength(50);
            entity.Property(e => e.EmergencyContactName2).HasMaxLength(50);
            entity.Property(e => e.EmergencyContactRelation1).HasMaxLength(20);
            entity.Property(e => e.EmergencyContactRelation2).HasMaxLength(20);
            entity.Property(e => e.EmployementType).HasMaxLength(20);
            entity.Property(e => e.Esafcode)
                .HasMaxLength(50)
                .HasColumnName("ESAFCode");
            entity.Property(e => e.Esiipno)
                .HasMaxLength(20)
                .HasColumnName("ESIIPNo");
            entity.Property(e => e.FatherName).HasMaxLength(100);
            entity.Property(e => e.FirstName).HasMaxLength(30);
            entity.Property(e => e.FullName)
                .HasMaxLength(92)
                .HasComputedColumnSql("(concat_ws(' ',[FirstName],[MiddleName],[LastName]))", false);
            entity.Property(e => e.Gender).HasMaxLength(10);
            entity.Property(e => e.HowYouKnow).HasMaxLength(200);
            entity.Property(e => e.HusbandName).HasMaxLength(100);
            entity.Property(e => e.IfscCode)
                .HasMaxLength(11)
                .IsUnicode(false);
            entity.Property(e => e.LastModifiedOn).HasColumnType("datetime");
            entity.Property(e => e.LastName).HasMaxLength(30);
            entity.Property(e => e.LocationPhoto).HasMaxLength(50);
            entity.Property(e => e.MaritalStatus)
                .HasMaxLength(10)
                .IsFixedLength();
            entity.Property(e => e.MiddleName).HasMaxLength(30);
            entity.Property(e => e.MobileNo).HasMaxLength(10);
            entity.Property(e => e.MotherName).HasMaxLength(100);
            entity.Property(e => e.Nationality).HasMaxLength(25);
            entity.Property(e => e.OfficialEmail).HasMaxLength(100);
            entity.Property(e => e.PermanentAddress).HasMaxLength(250);
            entity.Property(e => e.PermanentHouseNo).HasMaxLength(20);
            entity.Property(e => e.PermanentLandMark).HasMaxLength(100);
            entity.Property(e => e.PermanentOwnerShipOfHouse).HasMaxLength(20);
            entity.Property(e => e.PermanentPinCode)
                .HasMaxLength(6)
                .IsFixedLength();
            entity.Property(e => e.PermanentRoadName).HasMaxLength(50);
            entity.Property(e => e.PersonalEmail).HasMaxLength(100);
            entity.Property(e => e.PfaccountNo)
                .HasMaxLength(50)
                .HasColumnName("PFAccountNo");
            entity.Property(e => e.PresentAddress).HasMaxLength(250);
            entity.Property(e => e.PresentHouseNo).HasMaxLength(20);
            entity.Property(e => e.PresentLandMark).HasMaxLength(100);
            entity.Property(e => e.PresentOwnerShipOfHouse).HasMaxLength(10);
            entity.Property(e => e.PresentPinCode)
                .HasMaxLength(6)
                .IsFixedLength();
            entity.Property(e => e.PresentRoadName).HasMaxLength(50);
            entity.Property(e => e.Religion).HasMaxLength(25);
            entity.Property(e => e.RetirementDate).HasComputedColumnSql("(dateadd(year,(60),[DateOfBirth]))", false);
            entity.Property(e => e.Salutation).HasMaxLength(20);
            entity.Property(e => e.TaggedOn).HasColumnType("datetime");
            entity.Property(e => e.UniversalAccountNo).HasMaxLength(50);

            entity.HasOne(d => d.Bank).WithMany(p => p.TblEmployees)
                .HasForeignKey(d => d.BankId)
                .HasConstraintName("FK_Tbl_Employee_Tbl_FinancialInstitute");

            entity.HasOne(d => d.Candidate).WithMany(p => p.TblEmployees)
                .HasForeignKey(d => d.CandidateId)
                .HasConstraintName("FK_Tbl_Employee_Tbl_InterviewCandidate");

            entity.HasOne(d => d.Company).WithMany(p => p.TblEmployees)
                .HasForeignKey(d => d.CompanyId)
                .HasConstraintName("FK_Tbl_Employee_Tbl_Company");

            entity.HasOne(d => d.Department).WithMany(p => p.TblEmployees)
                .HasForeignKey(d => d.DepartmentId)
                .HasConstraintName("FK_Tbl_Employee_Tbl_Department");

            entity.HasOne(d => d.OrganizationUnit).WithMany(p => p.TblEmployees)
                .HasForeignKey(d => d.OrganizationUnitId)
                .HasConstraintName("FK_Tbl_Employee_Tbl_OrganizationUnit");

            entity.HasOne(d => d.PermanentAdministrativeUnit).WithMany(p => p.TblEmployeePermanentAdministrativeUnits)
                .HasForeignKey(d => d.PermanentAdministrativeUnitId)
                .HasConstraintName("FK_Tbl_Employee_Tbl_AdministrativeUnit");

            entity.HasOne(d => d.PresentAdministrativeUnit).WithMany(p => p.TblEmployeePresentAdministrativeUnits)
                .HasForeignKey(d => d.PresentAdministrativeUnitId)
                .HasConstraintName("FK_Tbl_Employee_Tbl_AdministrativeUnit1");

            entity.HasOne(d => d.Supervisor).WithMany(p => p.InverseSupervisor)
                .HasForeignKey(d => d.SupervisorId)
                .HasConstraintName("FK_Tbl_Employee_Tbl_Employee1");

            entity.HasOne(d => d.TaggedByNavigation).WithMany(p => p.TblEmployees)
                .HasForeignKey(d => d.TaggedBy)
                .HasConstraintName("FK_Tbl_Employee_Tbl_User");
        });

        modelBuilder.Entity<TblEmployeeAttendanceException>(entity =>
        {
            entity.ToTable("Tbl_EmployeeAttendanceException", "Payroll");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.ApprovedOn).HasColumnType("datetime");
            entity.Property(e => e.NegativeElcount).HasColumnName("NegativeELCount");
        });

        modelBuilder.Entity<TblEmployeeDependentNominee>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Tbl_Empl__3214EC078A19BE1B");

            entity.ToTable("Tbl_EmployeeDependentNominee", "Hrms");

            entity.Property(e => e.Id).HasDefaultValueSql("(newid())", "DF__Tbl_Employee__Id__65CC03DF");
            entity.Property(e => e.AadharNumber)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.AbhaAddress)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("ABHA_Address");
            entity.Property(e => e.Age).HasComputedColumnSql("(datediff(year,[DateOfBirth],getdate())-case when datepart(month,[DateOfBirth])>datepart(month,getdate()) OR datepart(month,[DateOfBirth])=datepart(month,getdate()) AND datepart(day,[DateOfBirth])>datepart(day,getdate()) then (1) else (0) end)", false);
            entity.Property(e => e.IsResidingWithIp).HasColumnName("IsResidingWithIP");
            entity.Property(e => e.NomineeName)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Percentage).HasColumnType("numeric(9, 2)");
            entity.Property(e => e.RelationWithInsuredPerson)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Uan)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("UAN");
            entity.Property(e => e.UhidAbhaNumber)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("UHID_ABHA_Number");
            entity.Property(e => e.VoterIdnumber)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("VoterIDNumber");

            entity.HasOne(d => d.Employee).WithMany(p => p.TblEmployeeDependentNominees)
                .HasForeignKey(d => d.EmployeeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Tbl_EmployeeDependentNominee_Tbl_Employee");
        });

        modelBuilder.Entity<TblEmployeeDesignation>(entity =>
        {
            entity.ToTable("Tbl_EmployeeDesignation", "Hrms");

            entity.HasIndex(e => new { e.DesignationId, e.EffectiveTo }, "IX_Tbl_EmployeeDesignation_DesignationId_EffectiveTo");

            entity.HasIndex(e => new { e.EmployeeId, e.EffectiveTo }, "IX_Tbl_EmployeeDesignation_EmployeeId_EffectiveTo");

            entity.Property(e => e.Id).ValueGeneratedNever();

            entity.HasOne(d => d.Designation).WithMany(p => p.TblEmployeeDesignations)
                .HasForeignKey(d => d.DesignationId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Tbl_EmployeeDesignation_Tbl_Designation");

            entity.HasOne(d => d.Employee).WithMany(p => p.TblEmployeeDesignations)
                .HasForeignKey(d => d.EmployeeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Tbl_EmployeeDesignation_Tbl_Employee");
        });

        modelBuilder.Entity<TblEmployeeDocument>(entity =>
        {
            entity.ToTable("Tbl_EmployeeDocument", "Hrms");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.CreatedOn).HasColumnType("datetime");
            entity.Property(e => e.DocumentCategory).HasMaxLength(20);
            entity.Property(e => e.DocumentName).HasMaxLength(50);
            entity.Property(e => e.DocumentNo).HasMaxLength(50);
            entity.Property(e => e.FileName).HasMaxLength(150);
            entity.Property(e => e.FileNo).HasMaxLength(200);
            entity.Property(e => e.LastModifiedOn).HasColumnType("datetime");
            entity.Property(e => e.UploadedOn).HasColumnType("datetime");

            entity.HasOne(d => d.Employee).WithMany(p => p.TblEmployeeDocuments)
                .HasForeignKey(d => d.EmployeeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Tbl_EmployeeDocument_Tbl_Employee");
        });

        modelBuilder.Entity<TblEmployeeEmployment>(entity =>
        {
            entity.ToTable("Tbl_EmployeeEmployment", "Hrms");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.CreatedOn).HasColumnType("datetime");
            entity.Property(e => e.Designation).HasMaxLength(100);
            entity.Property(e => e.EmployerName).HasMaxLength(100);
            entity.Property(e => e.ExpCertFileName).HasMaxLength(200);
            entity.Property(e => e.ExpCertFileNo).HasMaxLength(200);
            entity.Property(e => e.JobTitle).HasMaxLength(200);
            entity.Property(e => e.LastDrawnSalary).HasColumnType("numeric(18, 2)");
            entity.Property(e => e.LastModifiedOn).HasColumnType("datetime");
            entity.Property(e => e.NocFileName).HasMaxLength(200);
            entity.Property(e => e.NocFileNo).HasMaxLength(200);

            entity.HasOne(d => d.Employee).WithMany(p => p.TblEmployeeEmployments)
                .HasForeignKey(d => d.EmployeeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Tbl_EmployeeEmployment_Tbl_Employee");
        });

        modelBuilder.Entity<TblEmployeeGrossSalary>(entity =>
        {
            entity.ToTable("Tbl_EmployeeGrossSalary", "Payroll");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.GrossSalary).HasColumnType("numeric(18, 2)");
            entity.Property(e => e.PfAmount).HasColumnType("numeric(18, 2)");

            entity.HasOne(d => d.Employee).WithMany(p => p.TblEmployeeGrossSalaries)
                .HasForeignKey(d => d.EmployeeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Tbl_EmployeeGrossSalary_Tbl_Employee");
        });

        modelBuilder.Entity<TblEmployeeLop>(entity =>
        {
            entity.ToTable("Tbl_EmployeeLop", "Hrms");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.CreatedOn).HasColumnType("datetime");
            entity.Property(e => e.ModifiedOn).HasColumnType("datetime");
            entity.Property(e => e.Remarks).HasMaxLength(100);

            entity.HasOne(d => d.Employee).WithMany(p => p.TblEmployeeLops)
                .HasForeignKey(d => d.EmployeeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Tbl_EmployeeLop_Tbl_Employee");

            entity.HasOne(d => d.OrganizationUnit).WithMany(p => p.TblEmployeeLops)
                .HasForeignKey(d => d.OrganizationUnitId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Tbl_EmployeeLop_Tbl_OrganizationUnit");
        });

        modelBuilder.Entity<TblEmployeeLopDetail>(entity =>
        {
            entity.ToTable("Tbl_EmployeeLopDetails", "Hrms");

            entity.Property(e => e.Id).ValueGeneratedNever();

            entity.HasOne(d => d.EmployeeLop).WithMany(p => p.TblEmployeeLopDetails)
                .HasForeignKey(d => d.EmployeeLopId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Tbl_EmployeeLopDetails_Tbl_EmployeeLop");

            entity.HasOne(d => d.LeaveType).WithMany(p => p.TblEmployeeLopDetails)
                .HasForeignKey(d => d.LeaveTypeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Tbl_EmployeeLopDetails_Tbl_LeaveType");
        });

        modelBuilder.Entity<TblEmployeeQualification>(entity =>
        {
            entity.ToTable("Tbl_EmployeeQualification", "Hrms");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.AcademicStream).HasMaxLength(50);
            entity.Property(e => e.DocFileName).HasMaxLength(100);
            entity.Property(e => e.DocFileNo).HasMaxLength(50);
            entity.Property(e => e.GradeOrMarks).HasMaxLength(20);
            entity.Property(e => e.SchoolOrCollege).HasMaxLength(100);
            entity.Property(e => e.Specialization).HasMaxLength(50);
            entity.Property(e => e.UniversityOrBoard).HasMaxLength(100);

            entity.HasOne(d => d.Employee).WithMany(p => p.TblEmployeeQualifications)
                .HasForeignKey(d => d.EmployeeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Tbl_EmployeeQualification_Tbl_Employee");
        });

        modelBuilder.Entity<TblEmployeeReference>(entity =>
        {
            entity.ToTable("Tbl_EmployeeReference", "Hrms");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Address).HasMaxLength(200);
            entity.Property(e => e.Email).HasMaxLength(100);
            entity.Property(e => e.HowDoYouKnow).HasMaxLength(200);
            entity.Property(e => e.Mobile).HasMaxLength(10);
            entity.Property(e => e.Occupation).HasMaxLength(100);
            entity.Property(e => e.PersonName).HasMaxLength(100);

            entity.HasOne(d => d.Employee).WithMany(p => p.TblEmployeeReferences)
                .HasForeignKey(d => d.EmployeeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Tbl_EmployeeReference_Tbl_Employee");
        });

        modelBuilder.Entity<TblEmployeeTransfer>(entity =>
        {
            entity.ToTable("Tbl_EmployeeTransfer", "Hrms");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.GrossSalary).HasColumnType("numeric(18, 2)");

            entity.HasOne(d => d.Designation).WithMany(p => p.TblEmployeeTransfers)
                .HasForeignKey(d => d.DesignationId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Tbl_EmployeeTransfer_Tbl_Designation");

            entity.HasOne(d => d.Employee).WithMany(p => p.TblEmployeeTransfers)
                .HasForeignKey(d => d.EmployeeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Tbl_EmployeeTransfer_Tbl_Employee");

            entity.HasOne(d => d.OrganisationUnit).WithMany(p => p.TblEmployeeTransfers)
                .HasForeignKey(d => d.OrganisationUnitId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Tbl_EmployeeTransfer_Tbl_OrganizationUnit");

            entity.HasOne(d => d.SalaryGrade).WithMany(p => p.TblEmployeeTransfers)
                .HasForeignKey(d => d.SalaryGradeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Tbl_EmployeeTransfer_Tbl_SalaryGrade");
        });

        modelBuilder.Entity<TblEwsRiskCategory>(entity =>
        {
            entity.ToTable("Tbl_EwsRiskCategory", "Tracking");

            entity.HasIndex(e => new { e.ItemType, e.RiskCategory, e.Particular }, "UQ_Tbl_EwsRiskCategory").IsUnique();

            entity.Property(e => e.Id).HasDefaultValueSql("(newid())", "DF_Tbl_EwsRiskCategory_Id");
            entity.Property(e => e.CreatedOn)
                .HasDefaultValueSql("(getdate())", "DF_Tbl_EwsRiskCategory_CreatedOn")
                .HasColumnType("datetime");
            entity.Property(e => e.IsActive).HasDefaultValue(true, "DF_Tbl_EwsRiskCategory_IsActive");
            entity.Property(e => e.ItemType).HasMaxLength(20);
            entity.Property(e => e.ModifiedOn).HasColumnType("datetime");
            entity.Property(e => e.Particular).HasMaxLength(200);
            entity.Property(e => e.RiskCategory).HasMaxLength(50);
        });

        modelBuilder.Entity<TblFinancialInstitute>(entity =>
        {
            entity.ToTable("Tbl_FinancialInstitute", "Finance");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.CreatedOn).HasColumnType("datetime");
            entity.Property(e => e.LastModifiedOn).HasColumnType("datetime");
            entity.Property(e => e.Name).HasMaxLength(50);
        });

        modelBuilder.Entity<TblFinancialYear>(entity =>
        {
            entity.ToTable("Tbl_FinancialYear", "Finance");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.AssessmentYear).HasMaxLength(10);
            entity.Property(e => e.Caption).HasMaxLength(20);
        });

        modelBuilder.Entity<TblGeofenceVisit>(entity =>
        {
            entity.ToTable("Tbl_GeofenceVisit", "Tracking");

            entity.HasIndex(e => new { e.EmployeeId, e.EnteredAt }, "IX_Tbl_GeofenceVisit_Employee_EnteredAt");

            entity.HasIndex(e => new { e.EmployeeId, e.TaskId }, "IX_Tbl_GeofenceVisit_Open").HasFilter("([ExitedAt] IS NULL)");

            entity.HasIndex(e => new { e.TaskId, e.EnteredAt }, "IX_Tbl_GeofenceVisit_Task");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.CreatedAt)
                .HasPrecision(3)
                .HasDefaultValueSql("(sysutcdatetime())", "DF_Tbl_GeofenceVisit_CreatedAt");
            entity.Property(e => e.EnteredAt).HasPrecision(3);
            entity.Property(e => e.ExitReason)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.ExitedAt).HasPrecision(3);
            entity.Property(e => e.TaskName).HasMaxLength(500);
            entity.Property(e => e.UpdatedAt)
                .HasPrecision(3)
                .HasDefaultValueSql("(sysutcdatetime())", "DF_Tbl_GeofenceVisit_UpdatedAt");
        });

        modelBuilder.Entity<TblGpsTracking>(entity =>
        {
            entity.HasKey(e => new { e.Id, e.GpsTime });

            entity.ToTable("Tbl_GpsTracking", "Tracking");

            entity.HasIndex(e => new { e.GpsTime, e.LocationId }, "IX_Tbl_GpsTracking_Location_ID");

            entity.HasIndex(e => new { e.UserId, e.GpsTime }, "IX_Tbl_GpsTracking_User_Time");

            entity.HasIndex(e => new { e.LocationId, e.GpsTime }, "UQ_Tbl_GpsTracking_Location_Time").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.GpsTime).HasColumnName("gps_time");
            entity.Property(e => e.Accuracy).HasColumnName("accuracy");
            entity.Property(e => e.BatteryPercentage).HasColumnName("battery_percentage");
            entity.Property(e => e.CourseDegree).HasColumnName("course_degree");
            entity.Property(e => e.IsMockLocation).HasColumnName("is_mock_location");
            entity.Property(e => e.LocationId)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("location_id");
            entity.Property(e => e.ReceivedAt).HasColumnName("received_at");
            entity.Property(e => e.Speed).HasColumnName("speed");
            entity.Property(e => e.UserId)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("user_id");
        });

        modelBuilder.Entity<TblGroup>(entity =>
        {
            entity.ToTable("Tbl_Group", "Global");

            entity.HasIndex(e => new { e.BranchCode, e.CodeVal }, "UX_Tbl_Group_BranchCode_CodeVal").IsUnique();

            entity.HasIndex(e => e.SurveyId, "UX_Tbl_Group_SurveyId")
                .IsUnique()
                .HasFilter("([SurveyId] IS NOT NULL)");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Address).HasMaxLength(500);
            entity.Property(e => e.Code)
                .HasMaxLength(4000)
                .HasComputedColumnSql("(format([BranchCode],'000')+format([CodeVal],'00000'))", false);
            entity.Property(e => e.CreatedOn).HasColumnType("datetime");
            entity.Property(e => e.CurrentStatus)
                .HasMaxLength(10)
                .IsFixedLength();
            entity.Property(e => e.LandMark).HasMaxLength(100);
            entity.Property(e => e.LastModifiedOn).HasColumnType("datetime");
            entity.Property(e => e.MobileNo).HasMaxLength(15);
            entity.Property(e => e.Name).HasMaxLength(50);
            entity.Property(e => e.PhotoScan).HasMaxLength(500);
            entity.Property(e => e.PinCode)
                .HasMaxLength(6)
                .IsFixedLength();
            entity.Property(e => e.PoliceStation).HasMaxLength(100);
            entity.Property(e => e.PostOffice).HasMaxLength(100);
            entity.Property(e => e.SittingPlace).HasMaxLength(200);
            entity.Property(e => e.VerifiedOn).HasColumnType("datetime");
            entity.Property(e => e.VerifiedRemarks).HasMaxLength(200);

            entity.HasOne(d => d.AdministrativeUnit).WithMany(p => p.TblGroups)
                .HasForeignKey(d => d.AdministrativeUnitId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Tbl_Group_Tbl_AdministrativeUnit");

            entity.HasOne(d => d.Designation).WithMany(p => p.TblGroups)
                .HasForeignKey(d => d.DesignationId)
                .HasConstraintName("FK_Tbl_Group_Tbl_Designation");

            entity.HasOne(d => d.Survey).WithOne(p => p.TblGroup)
                .HasForeignKey<TblGroup>(d => d.SurveyId)
                .HasConstraintName("FK_Tbl_Group_Tbl_Survey");
        });

        modelBuilder.Entity<TblGroupBorrower>(entity =>
        {
            entity.ToTable("Tbl_GroupBorrower", "Global");

            entity.HasIndex(e => e.GroupId, "IX_Tbl_GroupBorrower_GroupId");

            entity.HasIndex(e => e.SurveyId, "IX_Tbl_GroupBorrower_SurveyId");

            entity.HasIndex(e => new { e.GroupId, e.GroupRole }, "UX_Tbl_GroupBorrower_Group_Role")
                .IsUnique()
                .HasFilter("([GroupRole] IS NOT NULL)");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.CreatedOn).HasColumnType("datetime");
            entity.Property(e => e.DecisionReason).HasMaxLength(500);
            entity.Property(e => e.EligibleRemarks).HasMaxLength(500);
            entity.Property(e => e.FlagReasons).HasMaxLength(500);
            entity.Property(e => e.GroupRole).HasMaxLength(20);
            entity.Property(e => e.GuardianName).HasMaxLength(100);
            entity.Property(e => e.Income).HasColumnType("decimal(14, 2)");
            entity.Property(e => e.IncomeActivity).HasMaxLength(200);
            entity.Property(e => e.LastModifiedOn).HasColumnType("datetime");
            entity.Property(e => e.LoanAmount).HasColumnType("decimal(14, 2)");
            entity.Property(e => e.LoanPurpose).HasMaxLength(200);
            entity.Property(e => e.MaritalStatus).HasMaxLength(20);
            entity.Property(e => e.MobileNo).HasMaxLength(15);
            entity.Property(e => e.Name).HasMaxLength(100);
            entity.Property(e => e.ProposedLoanAmount).HasColumnType("decimal(14, 2)");
            entity.Property(e => e.RejectReason).HasMaxLength(500);
            entity.Property(e => e.Status)
                .HasMaxLength(20)
                .HasDefaultValue("Pending", "DF_Tbl_GroupBorrower_Status");

            entity.HasOne(d => d.Group).WithMany(p => p.TblGroupBorrowers)
                .HasForeignKey(d => d.GroupId)
                .HasConstraintName("FK_Tbl_GroupBorrower_Tbl_Group");

            entity.HasOne(d => d.Member).WithMany(p => p.TblGroupBorrowers)
                .HasForeignKey(d => d.MemberId)
                .HasConstraintName("FK_Tbl_GroupBorrower_Tbl_Member");

            entity.HasOne(d => d.Survey).WithMany(p => p.TblGroupBorrowers)
                .HasForeignKey(d => d.SurveyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Tbl_GroupBorrower_Tbl_Survey");
        });

        modelBuilder.Entity<TblGroupCgt>(entity =>
        {
            entity.ToTable("Tbl_GroupCgt", "Global");

            entity.HasIndex(e => e.SurveyId, "UQ_Tbl_GroupCgt_SurveyId").IsUnique();

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.CompletedOn).HasColumnType("datetime");
            entity.Property(e => e.CreatedOn).HasColumnType("datetime");
            entity.Property(e => e.LastModifiedOn).HasColumnType("datetime");
            entity.Property(e => e.Status)
                .HasMaxLength(20)
                .HasDefaultValue("In Progress", "DF_Tbl_GroupCgt_Status");

            entity.HasOne(d => d.ConductedByEmployee).WithMany(p => p.TblGroupCgts)
                .HasForeignKey(d => d.ConductedByEmployeeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Tbl_GroupCgt_Tbl_Employee");

            entity.HasOne(d => d.Survey).WithOne(p => p.TblGroupCgt)
                .HasForeignKey<TblGroupCgt>(d => d.SurveyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Tbl_GroupCgt_Tbl_Survey");
        });

        modelBuilder.Entity<TblGroupCgtTopic>(entity =>
        {
            entity.ToTable("Tbl_GroupCgtTopic", "Global");

            entity.HasIndex(e => new { e.CgtId, e.TopicNo }, "UQ_Tbl_GroupCgtTopic_Cgt_Topic").IsUnique();

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Remarks).HasMaxLength(500);

            entity.HasOne(d => d.Cgt).WithMany(p => p.TblGroupCgtTopics)
                .HasForeignKey(d => d.CgtId)
                .HasConstraintName("FK_Tbl_GroupCgtTopic_Tbl_GroupCgt");
        });

        modelBuilder.Entity<TblGroupExcelDatum>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Tbl_GroupExcelData", "BC");

            entity.Property(e => e.Biweeklystartdate).HasColumnName("BIWEEKLYSTARTDATE");
            entity.Property(e => e.BranchId).HasMaxLength(50);
            entity.Property(e => e.BranchName).HasMaxLength(50);
            entity.Property(e => e.Collday)
                .HasMaxLength(50)
                .HasColumnName("COLLDAY");
            entity.Property(e => e.Coname)
                .HasMaxLength(50)
                .HasColumnName("CONAME");
            entity.Property(e => e.Esafgravityid)
                .HasMaxLength(50)
                .HasColumnName("ESAFGRAVITYID");
            entity.Property(e => e.GroupId)
                .HasMaxLength(50)
                .HasColumnName("GroupID");
            entity.Property(e => e.GroupName).HasMaxLength(50);
            entity.Property(e => e.Installmentfrequency).HasMaxLength(50);
            entity.Property(e => e.Wegrowid)
                .HasMaxLength(50)
                .HasColumnName("WEGROWID");
        });

        modelBuilder.Entity<TblGroupGrt>(entity =>
        {
            entity.ToTable("Tbl_GroupGrt", "Global");

            entity.HasIndex(e => e.SurveyId, "UQ_Tbl_GroupGrt_SurveyId").IsUnique();

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.ClientProtectionAwareness).HasMaxLength(20);
            entity.Property(e => e.CompletedOn).HasColumnType("datetime");
            entity.Property(e => e.CreatedOn).HasColumnType("datetime");
            entity.Property(e => e.FinancialLiteracy).HasMaxLength(20);
            entity.Property(e => e.GrievanceAwareness).HasMaxLength(20);
            entity.Property(e => e.GroupDiscipline).HasMaxLength(20);
            entity.Property(e => e.KnowledgeOfJointLiability).HasMaxLength(20);
            entity.Property(e => e.LastModifiedOn).HasColumnType("datetime");
            entity.Property(e => e.LeadershipQuality).HasMaxLength(20);
            entity.Property(e => e.LoanUtilizationAwareness).HasMaxLength(20);
            entity.Property(e => e.MeetingConduct).HasMaxLength(20);
            entity.Property(e => e.OverallRecommendation).HasMaxLength(10);
            entity.Property(e => e.ParticipationOfMembers).HasMaxLength(20);
            entity.Property(e => e.Status)
                .HasMaxLength(20)
                .HasDefaultValue("In Progress", "DF_Tbl_GroupGrt_Status");
            entity.Property(e => e.UnderstandingOfLoanPolicies).HasMaxLength(20);

            entity.HasOne(d => d.ConductedByEmployee).WithMany(p => p.TblGroupGrts)
                .HasForeignKey(d => d.ConductedByEmployeeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Tbl_GroupGrt_Tbl_Employee");

            entity.HasOne(d => d.Survey).WithOne(p => p.TblGroupGrt)
                .HasForeignKey<TblGroupGrt>(d => d.SurveyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Tbl_GroupGrt_Tbl_Survey");
        });

        modelBuilder.Entity<TblGroupGrtComponent>(entity =>
        {
            entity.ToTable("Tbl_GroupGrtComponent", "Global");

            entity.HasIndex(e => new { e.GrtId, e.ComponentNo }, "UQ_Tbl_GroupGrtComponent_Grt_No").IsUnique();

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Remarks).HasMaxLength(500);

            entity.HasOne(d => d.Grt).WithMany(p => p.TblGroupGrtComponents)
                .HasForeignKey(d => d.GrtId)
                .HasConstraintName("FK_Tbl_GroupGrtComponent_Tbl_GroupGrt");
        });

        modelBuilder.Entity<TblGroupSurvey>(entity =>
        {
            entity.ToTable("Tbl_GroupSurvey", "Global");

            entity.HasIndex(e => e.SurveyId, "UX_Tbl_GroupSurvey_SurveyId").IsUnique();

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.AutoTotoAvailability)
                .HasMaxLength(3)
                .IsUnicode(false);
            entity.Property(e => e.Block).HasMaxLength(100);
            entity.Property(e => e.BranchManagerActionOn).HasColumnType("datetime");
            entity.Property(e => e.BranchManagerComments).HasMaxLength(1000);
            entity.Property(e => e.BranchManagerRecommendation)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.CommunityHarmony)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.CommunityResponseTowardsWeGrow)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.CreatedOn).HasColumnType("datetime");
            entity.Property(e => e.CycloneRisk)
                .HasMaxLength(3)
                .IsUnicode(false);
            entity.Property(e => e.DistanceFromBranchKm).HasColumnType("decimal(7, 2)");
            entity.Property(e => e.DistanceFromNearestCompetingCentreKm).HasColumnType("decimal(7, 2)");
            entity.Property(e => e.DistanceFromNearestWeGrowCentreKm).HasColumnType("decimal(7, 2)");
            entity.Property(e => e.DroughtProne)
                .HasMaxLength(3)
                .IsUnicode(false);
            entity.Property(e => e.ElectionRelatedIssues)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.FlashFloodRisk)
                .HasMaxLength(3)
                .IsUnicode(false);
            entity.Property(e => e.FloodProne)
                .HasMaxLength(3)
                .IsUnicode(false);
            entity.Property(e => e.GramPanchayatMunicipality).HasMaxLength(100);
            entity.Property(e => e.LastModifiedOn).HasColumnType("datetime");
            entity.Property(e => e.Latitude).HasColumnType("decimal(9, 6)");
            entity.Property(e => e.LocalInfluenceOnLending)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.Longitude).HasColumnType("decimal(9, 6)");
            entity.Property(e => e.MainOccupation)
                .HasMaxLength(40)
                .IsUnicode(false);
            entity.Property(e => e.MainOccupationOther).HasMaxLength(100);
            entity.Property(e => e.NearestLandmark).HasMaxLength(200);
            entity.Property(e => e.OtherNaturalRisks)
                .HasMaxLength(3)
                .IsUnicode(false);
            entity.Property(e => e.OtherObservations).HasMaxLength(1000);
            entity.Property(e => e.PoliticalDisturbance)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.PoliticalStability)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.RiverErosion)
                .HasMaxLength(3)
                .IsUnicode(false);
            entity.Property(e => e.RoadAccessibility)
                .HasMaxLength(3)
                .IsUnicode(false);
            entity.Property(e => e.SocialAcceptanceOfMicrofinance)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.SuitableMeetingPlaces)
                .HasMaxLength(3)
                .IsUnicode(false);
            entity.Property(e => e.SurveyorComments).HasMaxLength(1000);
            entity.Property(e => e.SurveyorRecommendation)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.SurveyorSubmitOn).HasColumnType("datetime");
            entity.Property(e => e.VillageLocality).HasMaxLength(100);
            entity.Property(e => e.WaterLogging)
                .HasMaxLength(3)
                .IsUnicode(false);
            entity.Property(e => e.WomenEconomicParticipation)
                .HasMaxLength(10)
                .IsUnicode(false);

            entity.HasOne(d => d.BranchManagerEmployee).WithMany(p => p.TblGroupSurveys)
                .HasForeignKey(d => d.BranchManagerEmployeeId)
                .HasConstraintName("FK_Tbl_GroupSurvey_Tbl_Employee_BranchManager");

            entity.HasOne(d => d.Survey).WithOne(p => p.TblGroupSurvey)
                .HasForeignKey<TblGroupSurvey>(d => d.SurveyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Tbl_GroupSurvey_Tbl_Survey");
        });

        modelBuilder.Entity<TblHoliday>(entity =>
        {
            entity.ToTable("Tbl_Holiday", "Hrms");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.CreatedOn).HasColumnType("datetime");
            entity.Property(e => e.Description).HasMaxLength(50);
            entity.Property(e => e.LastModifiedOn).HasColumnType("datetime");
            entity.Property(e => e.RowVersion)
                .IsRowVersion()
                .IsConcurrencyToken();
        });

        modelBuilder.Entity<TblImportJob>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Tbl_Impo__3214EC075CE4EE7A");

            entity.ToTable("Tbl_ImportJob", "Global");

            entity.Property(e => e.Id).HasDefaultValueSql("(newid())");
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.OriginalFileName)
                .HasMaxLength(260)
                .IsUnicode(false);
            entity.Property(e => e.Status)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.StoredFilePath)
                .HasMaxLength(500)
                .IsUnicode(false);

            entity.HasOne(d => d.ImportType).WithMany(p => p.TblImportJobs)
                .HasForeignKey(d => d.ImportTypeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Tbl_ImportJob_ImportType");
        });

        modelBuilder.Entity<TblImportType>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Tbl_Impo__3214EC070A538455");

            entity.ToTable("Tbl_ImportType", "Global");

            entity.Property(e => e.Id).HasDefaultValueSql("(newid())");
            entity.Property(e => e.Columns).IsUnicode(false);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.Name)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.SpName)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.TemplateUrl)
                .HasMaxLength(500)
                .IsUnicode(false);
        });

        modelBuilder.Entity<TblInterviewCandidate>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_Tbl_Candidate");

            entity.ToTable("Tbl_InterviewCandidate", "Hrms");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.AadharNumber).HasMaxLength(12);
            entity.Property(e => e.Address).HasMaxLength(200);
            entity.Property(e => e.CreatedOn).HasColumnType("datetime");
            entity.Property(e => e.CreditBureauReportLink).HasMaxLength(200);
            entity.Property(e => e.CurrentSalary).HasColumnType("numeric(18, 2)");
            entity.Property(e => e.CvFile).HasMaxLength(250);
            entity.Property(e => e.Email).HasMaxLength(100);
            entity.Property(e => e.ExpectedSalary).HasColumnType("numeric(18, 2)");
            entity.Property(e => e.FatherName).HasMaxLength(50);
            entity.Property(e => e.FirstName).HasMaxLength(50);
            entity.Property(e => e.Gender).HasMaxLength(10);
            entity.Property(e => e.HouseNo).HasMaxLength(20);
            entity.Property(e => e.HrBureauReportLink).HasMaxLength(200);
            entity.Property(e => e.InterviewMode).HasMaxLength(10);
            entity.Property(e => e.IsSelectedForOffer).HasDefaultValue(false, "DF_Tbl_InterviewCandidate_IsSelectedForOffer");
            entity.Property(e => e.JobApplicationFile).HasMaxLength(250);
            entity.Property(e => e.LandMark).HasMaxLength(100);
            entity.Property(e => e.LastName).HasMaxLength(50);
            entity.Property(e => e.MiddleName).HasMaxLength(50);
            entity.Property(e => e.MobileNo).HasMaxLength(10);
            entity.Property(e => e.ModifiedOn).HasColumnType("datetime");
            entity.Property(e => e.MonthlyCostCompany).HasColumnType("numeric(18, 2)");
            entity.Property(e => e.OverallPerformance).HasMaxLength(50);
            entity.Property(e => e.Pan).HasMaxLength(20);
            entity.Property(e => e.PinCode)
                .HasMaxLength(6)
                .IsFixedLength();
            entity.Property(e => e.PreferredLocation).HasMaxLength(50);
            entity.Property(e => e.RatingStatus).HasMaxLength(20);
            entity.Property(e => e.RecommendationStatus).HasMaxLength(100);
            entity.Property(e => e.RecruitmentSource).HasMaxLength(20);
            entity.Property(e => e.ReferedBy).HasMaxLength(100);
            entity.Property(e => e.ReferenceNo).HasMaxLength(50);
            entity.Property(e => e.RoadName).HasMaxLength(50);
            entity.Property(e => e.SignedJoiningLetterFile).HasMaxLength(500);
            entity.Property(e => e.SuitableRoleDepartment).HasMaxLength(50);
            entity.Property(e => e.Uan).HasMaxLength(50);
            entity.Property(e => e.VacancyReference).HasMaxLength(50);
            entity.Property(e => e.VoterNumber).HasMaxLength(20);
            entity.Property(e => e.WrittenInterviewFile)
                .HasMaxLength(100)
                .HasColumnName("WrittenInterviewFIle");

            entity.HasOne(d => d.AdministrativeUnit).WithMany(p => p.TblInterviewCandidates)
                .HasForeignKey(d => d.AdministrativeUnitId)
                .HasConstraintName("FK_Tbl_Candidate_Tbl_AdministrativeUnit");

            entity.HasOne(d => d.Company).WithMany(p => p.TblInterviewCandidates)
                .HasForeignKey(d => d.CompanyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Tbl_InterviewCandidate_Tbl_Company");

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.TblInterviewCandidateCreatedByNavigations)
                .HasForeignKey(d => d.CreatedBy)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Tbl_Candidate_Tbl_User");

            entity.HasOne(d => d.Department).WithMany(p => p.TblInterviewCandidates)
                .HasForeignKey(d => d.DepartmentId)
                .HasConstraintName("FK_Tbl_InterviewCandidate_Tbl_Department");

            entity.HasOne(d => d.InterviewPostNavigation).WithMany(p => p.TblInterviewCandidates)
                .HasForeignKey(d => d.InterviewPost)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Tbl_InterviewCandidate_Tbl_Post");

            entity.HasOne(d => d.ModifiedByNavigation).WithMany(p => p.TblInterviewCandidateModifiedByNavigations)
                .HasForeignKey(d => d.ModifiedBy)
                .HasConstraintName("FK_Tbl_Candidate_Tbl_User1");

            entity.HasOne(d => d.PoliceStation).WithMany(p => p.TblInterviewCandidates)
                .HasForeignKey(d => d.PoliceStationId)
                .HasConstraintName("FK_Tbl_Candidate_Tbl_PoliceStation");

            entity.HasOne(d => d.PostOffice).WithMany(p => p.TblInterviewCandidates)
                .HasForeignKey(d => d.PostOfficeId)
                .HasConstraintName("FK_Tbl_Candidate_Tbl_PostOffice");

            entity.HasOne(d => d.PostedOrganizationUnit).WithMany(p => p.TblInterviewCandidatePostedOrganizationUnits)
                .HasForeignKey(d => d.PostedOrganizationUnitId)
                .HasConstraintName("FK_Tbl_InterviewCandidate_Tbl_OrganizationUnit");

            entity.HasOne(d => d.VenueOrganizationUnit).WithMany(p => p.TblInterviewCandidateVenueOrganizationUnits)
                .HasForeignKey(d => d.VenueOrganizationUnitId)
                .HasConstraintName("FK_Tbl_Candidate_Tbl_OrganizationUnit");
        });

        modelBuilder.Entity<TblInterviewPanel>(entity =>
        {
            entity.HasKey(e => new { e.Id, e.CandidateId, e.EmployeeId });

            entity.ToTable("Tbl_InterviewPanel", "Hrms");

            entity.Property(e => e.AcknowledgedDate).HasColumnType("datetime");
            entity.Property(e => e.AmbitionRemarks).HasMaxLength(100);
            entity.Property(e => e.AnyOtherJobsSuitedRemarks).HasMaxLength(100);
            entity.Property(e => e.AppearanceAttitudeRemarks).HasMaxLength(100);
            entity.Property(e => e.AttenedRemarks).HasMaxLength(100);
            entity.Property(e => e.CommunicationRemarks).HasMaxLength(100);
            entity.Property(e => e.EducationRemarks).HasMaxLength(100);
            entity.Property(e => e.FlexibilityRemarks).HasMaxLength(100);
            entity.Property(e => e.ModifiedOn).HasColumnType("datetime");
            entity.Property(e => e.NegativeRemarks).HasMaxLength(100);
            entity.Property(e => e.OthersRemarks).HasMaxLength(100);
            entity.Property(e => e.PersonalityRemarks).HasMaxLength(100);
            entity.Property(e => e.PositiveRemarks).HasMaxLength(100);
            entity.Property(e => e.PotentialRemarks).HasMaxLength(100);
            entity.Property(e => e.SubmissionDate).HasColumnType("datetime");
            entity.Property(e => e.TechnicalCompetenceRemarks).HasMaxLength(100);
            entity.Property(e => e.WorkExperienceRemarks).HasMaxLength(100);

            entity.HasOne(d => d.Candidate).WithMany(p => p.TblInterviewPanels)
                .HasForeignKey(d => d.CandidateId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Tbl_InterviewPanel_Tbl_InterviewCandidate");

            entity.HasOne(d => d.Employee).WithMany(p => p.TblInterviewPanels)
                .HasForeignKey(d => d.EmployeeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Tbl_InterviewPanel_Tbl_Employee");

            entity.HasOne(d => d.ModifiedByNavigation).WithMany(p => p.TblInterviewPanels)
                .HasForeignKey(d => d.ModifiedBy)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Tbl_InterviewPanel_Tbl_User");
        });

        modelBuilder.Entity<TblJob>(entity =>
        {
            entity.ToTable("Tbl_Job", "Tracking");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.CancelReason).HasMaxLength(200);
            entity.Property(e => e.CreatedOn).HasColumnType("datetime");
            entity.Property(e => e.JobCode).HasMaxLength(50);
            entity.Property(e => e.JobDescription).HasMaxLength(500);
            entity.Property(e => e.JobTitle).HasMaxLength(300);
            entity.Property(e => e.ModifiedOn).HasColumnType("datetime");

            entity.HasOne(d => d.AssignToNavigation).WithMany(p => p.TblJobs)
                .HasForeignKey(d => d.AssignTo)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Tbl_Job_Tbl_Employee");

            entity.HasOne(d => d.CanceledByNavigation).WithMany(p => p.TblJobCanceledByNavigations)
                .HasForeignKey(d => d.CanceledBy)
                .HasConstraintName("FK_Tbl_Job_Tbl_User2");

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.TblJobCreatedByNavigations)
                .HasForeignKey(d => d.CreatedBy)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Tbl_Job_Tbl_User");

            entity.HasOne(d => d.ModifiedByNavigation).WithMany(p => p.TblJobModifiedByNavigations)
                .HasForeignKey(d => d.ModifiedBy)
                .HasConstraintName("FK_Tbl_Job_Tbl_User1");

            entity.HasOne(d => d.TransferJobRef).WithMany(p => p.InverseTransferJobRef)
                .HasForeignKey(d => d.TransferJobRefId)
                .HasConstraintName("FK_Tbl_Job_Tbl_Job");
        });

        modelBuilder.Entity<TblJobHistory>(entity =>
        {
            entity.ToTable("Tbl_JobHistory", "Tracking");

            entity.HasIndex(e => new { e.JobId, e.PerformedAt }, "IX_Tbl_JobHistory_JobId_PerformedAt").IsDescending(false, true);

            entity.Property(e => e.Id).HasDefaultValueSql("(newsequentialid())", "DF_Tbl_JobHistory_Id");
            entity.Property(e => e.Actions)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.PerformedAt).HasDefaultValueSql("(sysdatetimeoffset())", "DF_Tbl_JobHistory_PerformedAt");
            entity.Property(e => e.Remarks).HasMaxLength(1000);

            entity.HasOne(d => d.FromAssignee).WithMany(p => p.TblJobHistoryFromAssignees)
                .HasForeignKey(d => d.FromAssigneeId)
                .HasConstraintName("FK_Tbl_JobHistory_Tbl_Employee");

            entity.HasOne(d => d.Job).WithMany(p => p.TblJobHistoryJobs)
                .HasForeignKey(d => d.JobId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Tbl_JobHistory_Job");

            entity.HasOne(d => d.PerformedBy).WithMany(p => p.TblJobHistories)
                .HasForeignKey(d => d.PerformedById)
                .HasConstraintName("FK_Tbl_JobHistory_Tbl_User");

            entity.HasOne(d => d.RelatedJob).WithMany(p => p.TblJobHistoryRelatedJobs)
                .HasForeignKey(d => d.RelatedJobId)
                .HasConstraintName("FK_Tbl_JobHistory_RelatedJob");

            entity.HasOne(d => d.ToAssignee).WithMany(p => p.TblJobHistoryToAssignees)
                .HasForeignKey(d => d.ToAssigneeId)
                .HasConstraintName("FK_Tbl_JobHistory_Tbl_Employee1");

            entity.HasMany(d => d.Tasks).WithMany(p => p.Histories)
                .UsingEntity<Dictionary<string, object>>(
                    "TblJobHistoryTask",
                    r => r.HasOne<TblJobTask>().WithMany()
                        .HasForeignKey("TaskId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_Tbl_JobHistoryTasks_Task"),
                    l => l.HasOne<TblJobHistory>().WithMany()
                        .HasForeignKey("HistoryId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_Tbl_JobHistoryTasks_History"),
                    j =>
                    {
                        j.HasKey("HistoryId", "TaskId");
                        j.ToTable("Tbl_JobHistoryTasks", "Tracking");
                        j.HasIndex(new[] { "TaskId" }, "IX_Tbl_JobHistoryTasks_TaskId");
                    });
        });

        modelBuilder.Entity<TblJobTask>(entity =>
        {
            entity.ToTable("Tbl_JobTask", "Tracking");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.ArriveDistanceMeters).HasColumnType("decimal(9, 6)");
            entity.Property(e => e.ArrivedOn).HasColumnType("datetime");
            entity.Property(e => e.CompletedDistanceMeter).HasColumnType("decimal(9, 6)");
            entity.Property(e => e.EwsBorrowerCondition).HasMaxLength(20);
            entity.Property(e => e.EwsBorrowerStatus).HasMaxLength(10);
            entity.Property(e => e.EwsFollowUpFrequency).HasMaxLength(20);
            entity.Property(e => e.EwsLoanOutstanding).HasColumnType("numeric(18, 2)");
            entity.Property(e => e.EwsOverdueAmount).HasColumnType("numeric(18, 2)");
            entity.Property(e => e.IsEmireceived).HasColumnName("IsEMIReceived");
            entity.Property(e => e.ModifiedOn).HasColumnType("datetime");
            entity.Property(e => e.Notes).HasMaxLength(100);
            entity.Property(e => e.Odptpdate).HasColumnName("ODPtpdate");
            entity.Property(e => e.PhotoUrl).HasMaxLength(500);
            entity.Property(e => e.Priority).HasMaxLength(50);
            entity.Property(e => e.ReceivedAmount).HasColumnType("numeric(18, 2)");
            entity.Property(e => e.Remarks).HasMaxLength(500);
            entity.Property(e => e.Status).HasMaxLength(30);
            entity.Property(e => e.TargetName).HasMaxLength(50);
            entity.Property(e => e.TaskAddedOn).HasColumnType("datetime");
            entity.Property(e => e.TaskCancelDate).HasColumnType("datetime");
            entity.Property(e => e.TaskCancelReason).HasMaxLength(50);
            entity.Property(e => e.TaskCompletedOn).HasColumnType("datetime");
            entity.Property(e => e.TaskNo).HasMaxLength(20);
            entity.Property(e => e.TaskTitle).HasMaxLength(200);
            entity.Property(e => e.TaskType).HasMaxLength(50);

            entity.HasOne(d => d.Branch).WithMany(p => p.TblJobTasks)
                .HasForeignKey(d => d.BranchId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Tbl_JobTask_Tbl_OrganizationUnit");

            entity.HasOne(d => d.CoOrdinatedByNavigation).WithMany(p => p.TblJobTasks)
                .HasForeignKey(d => d.CoOrdinatedBy)
                .HasConstraintName("FK_Tbl_JobTask_Tbl_Employee");

            entity.HasOne(d => d.EwsKeyIndicator).WithMany(p => p.TblJobTaskEwsKeyIndicators)
                .HasForeignKey(d => d.EwsKeyIndicatorId)
                .HasConstraintName("FK_Tbl_JobTask_EwsKeyIndicator");

            entity.HasOne(d => d.EwsLoan).WithMany(p => p.TblJobTasks)
                .HasForeignKey(d => d.EwsLoanId)
                .HasConstraintName("FK_Tbl_JobTask_EwsLoan");

            entity.HasOne(d => d.EwsRecommendation).WithMany(p => p.TblJobTaskEwsRecommendations)
                .HasForeignKey(d => d.EwsRecommendationId)
                .HasConstraintName("FK_Tbl_JobTask_EwsRecommendation");

            entity.HasOne(d => d.Job).WithMany(p => p.TblJobTasks)
                .HasForeignKey(d => d.JobId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Tbl_JobTask_Tbl_Job");

            entity.HasOne(d => d.TaskAddedByNavigation).WithMany(p => p.TblJobTaskTaskAddedByNavigations)
                .HasForeignKey(d => d.TaskAddedBy)
                .HasConstraintName("FK_Tbl_JobTask_Tbl_User1");

            entity.HasOne(d => d.TaskCancelByNavigation).WithMany(p => p.TblJobTaskTaskCancelByNavigations)
                .HasForeignKey(d => d.TaskCancelBy)
                .HasConstraintName("FK_Tbl_JobTask_Tbl_User2");

            entity.HasOne(d => d.TaskCompletedByNavigation).WithMany(p => p.TblJobTaskTaskCompletedByNavigations)
                .HasForeignKey(d => d.TaskCompletedBy)
                .HasConstraintName("FK_Tbl_JobTask_Tbl_User");
        });

        modelBuilder.Entity<TblJoiningInfo>(entity =>
        {
            entity.ToTable("Tbl_JoiningInfo", "Hrms");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.ApprovalStatus).HasMaxLength(20);
            entity.Property(e => e.CreatedOn).HasColumnType("datetime");
            entity.Property(e => e.LastModifiedOn).HasColumnType("datetime");
            entity.Property(e => e.MonthlyCtc)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("MonthlyCTC");
            entity.Property(e => e.ReferenceNo).HasMaxLength(50);

            entity.HasOne(d => d.ApprovedRejectedByNavigation).WithMany(p => p.TblJoiningInfoApprovedRejectedByNavigations)
                .HasForeignKey(d => d.ApprovedRejectedBy)
                .HasConstraintName("FK_Tbl_JoiningInfo_Tbl_User2");

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.TblJoiningInfoCreatedByNavigations)
                .HasForeignKey(d => d.CreatedBy)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Tbl_JoiningInfo_Tbl_User");

            entity.HasOne(d => d.Employee).WithMany(p => p.TblJoiningInfos)
                .HasForeignKey(d => d.EmployeeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Tbl_JoiningInfo_Tbl_Employee");

            entity.HasOne(d => d.LastModifiedByNavigation).WithMany(p => p.TblJoiningInfoLastModifiedByNavigations)
                .HasForeignKey(d => d.LastModifiedBy)
                .HasConstraintName("FK_Tbl_JoiningInfo_Tbl_User1");
        });

        modelBuilder.Entity<TblKycDocument>(entity =>
        {
            entity.ToTable("Tbl_KycDocument", "Global");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Name).HasMaxLength(100);
        });

        modelBuilder.Entity<TblLeavePrayer>(entity =>
        {
            entity.ToTable("Tbl_LeavePrayer", "Hrms");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Attachment).HasMaxLength(500);
            entity.Property(e => e.CreatedOn).HasColumnType("datetime");
            entity.Property(e => e.CurrentStatus).HasMaxLength(30);
            entity.Property(e => e.Remarks).HasMaxLength(200);

            entity.HasOne(d => d.Employee).WithMany(p => p.TblLeavePrayers)
                .HasForeignKey(d => d.EmployeeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Tbl_LeavePrayer_Tbl_Employee");

            entity.HasOne(d => d.LeaveType).WithMany(p => p.TblLeavePrayers)
                .HasForeignKey(d => d.LeaveTypeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Tbl_LeavePrayer_Tbl_LeaveType");
        });

        modelBuilder.Entity<TblLeaveRequest>(entity =>
        {
            entity.ToTable("Tbl_LeaveRequest", "Hrms");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Address).HasMaxLength(100);
            entity.Property(e => e.ApprovedOrRejectedOn).HasColumnType("datetime");
            entity.Property(e => e.CurrentStatus).HasMaxLength(30);
            entity.Property(e => e.EnclosedDocName).HasMaxLength(200);
            entity.Property(e => e.EnclosedDocNo).HasMaxLength(200);
            entity.Property(e => e.FitnessReportApprovedOn).HasColumnType("datetime");
            entity.Property(e => e.FitnessReportAttachment).HasMaxLength(300);
            entity.Property(e => e.FitnessReportUploadOn).HasColumnType("datetime");
            entity.Property(e => e.Reason).HasMaxLength(500);
            entity.Property(e => e.RejectedReason).HasMaxLength(50);
            entity.Property(e => e.RequestDate).HasColumnType("datetime");
            entity.Property(e => e.SubmittedOn).HasColumnType("datetime");
            entity.Property(e => e.TotalDays).HasComputedColumnSql("(datediff(day,[FromDate],[ToDate])+(1))", false);

            entity.HasOne(d => d.Employee).WithMany(p => p.TblLeaveRequests)
                .HasForeignKey(d => d.EmployeeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Tbl_LeaveRequest_Tbl_Employee");

            entity.HasOne(d => d.LeavePrayer).WithMany(p => p.TblLeaveRequests)
                .HasForeignKey(d => d.LeavePrayerId)
                .HasConstraintName("FK_Tbl_LeaveRequest_Tbl_LeavePrayer");

            entity.HasOne(d => d.LeaveType).WithMany(p => p.TblLeaveRequests)
                .HasForeignKey(d => d.LeaveTypeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Tbl_LeaveRequest_Tbl_LeaveType");
        });

        modelBuilder.Entity<TblLeaveRequestDocument>(entity =>
        {
            entity.ToTable("Tbl_LeaveRequestDocuments", "Hrms");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.DocumentFileNo).HasMaxLength(200);
            entity.Property(e => e.DocumentFileSeq).HasMaxLength(200);
            entity.Property(e => e.DocumentType).HasMaxLength(100);
            entity.Property(e => e.UploadedOn).HasColumnType("datetime");
        });

        modelBuilder.Entity<TblLeaveStatus>(entity =>
        {
            entity.ToTable("Tbl_LeaveStatus", "Hrms");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Title).HasMaxLength(50);
        });

        modelBuilder.Entity<TblLeaveTransaction>(entity =>
        {
            entity.ToTable("Tbl_LeaveTransaction", "Hrms");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.LeaveCredit).HasColumnType("numeric(6, 3)");
            entity.Property(e => e.LeaveDebit).HasColumnType("numeric(6, 3)");
            entity.Property(e => e.Remarks).HasMaxLength(200);

            entity.HasOne(d => d.Employee).WithMany(p => p.TblLeaveTransactions)
                .HasForeignKey(d => d.EmployeeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Tbl_LeaveTransaction_Tbl_Employee");

            entity.HasOne(d => d.LeaveType).WithMany(p => p.TblLeaveTransactions)
                .HasForeignKey(d => d.LeaveTypeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Tbl_LeaveTransaction_Tbl_LeaveType");
        });

        modelBuilder.Entity<TblLeaveType>(entity =>
        {
            entity.ToTable("Tbl_LeaveType", "Hrms");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Alias).HasMaxLength(5);
            entity.Property(e => e.CreatedOn).HasColumnType("datetime");
            entity.Property(e => e.LastModifiedOn).HasColumnType("datetime");
            entity.Property(e => e.Title).HasMaxLength(50);

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.TblLeaveTypeCreatedByNavigations)
                .HasForeignKey(d => d.CreatedBy)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Tbl_LeaveType_Tbl_User");

            entity.HasOne(d => d.LastModifiedByNavigation).WithMany(p => p.TblLeaveTypeLastModifiedByNavigations)
                .HasForeignKey(d => d.LastModifiedBy)
                .HasConstraintName("FK_Tbl_LeaveType_Tbl_User1");
        });

        modelBuilder.Entity<TblLoanApplication>(entity =>
        {
            entity.ToTable("Tbl_LoanApplication", "Loan");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.AdjustedAmount).HasColumnType("numeric(18, 2)");
            entity.Property(e => e.ApplicationAmount).HasColumnType("numeric(18, 2)");
            entity.Property(e => e.ApplicationNo).HasMaxLength(20);
            entity.Property(e => e.ApprovedFlatRate).HasColumnType("numeric(18, 2)");
            entity.Property(e => e.ApprovedInterestRate).HasColumnType("numeric(18, 2)");
            entity.Property(e => e.AprovedAmount).HasColumnType("numeric(18, 2)");
            entity.Property(e => e.BorCoBorRelation).HasMaxLength(50);
            entity.Property(e => e.BpiAmount).HasColumnType("numeric(18, 2)");
            entity.Property(e => e.CersaiCgstamount)
                .HasComputedColumnSql("(([CersaiCharge]*[CersaiCGSTPercent])/(100))", false)
                .HasColumnType("numeric(38, 6)")
                .HasColumnName("CersaiCGSTAmount");
            entity.Property(e => e.CersaiCgstpercent)
                .HasColumnType("numeric(18, 2)")
                .HasColumnName("CersaiCGSTPercent");
            entity.Property(e => e.CersaiCharge).HasColumnType("numeric(18, 2)");
            entity.Property(e => e.CersaiSgstamount)
                .HasComputedColumnSql("(([CersaiCharge]*[CersaiSGSTPercent])/(100))", false)
                .HasColumnType("numeric(38, 6)")
                .HasColumnName("CersaiSGSTAmount");
            entity.Property(e => e.CersaiSgstpercent)
                .HasColumnType("numeric(18, 2)")
                .HasColumnName("CersaiSGSTPercent");
            entity.Property(e => e.CreatedOn).HasColumnType("datetime");
            entity.Property(e => e.DisbursedAmount).HasColumnType("numeric(18, 2)");
            entity.Property(e => e.DisbursedOn).HasColumnType("datetime");
            entity.Property(e => e.DocumentCharge).HasColumnType("numeric(18, 2)");
            entity.Property(e => e.DownloadFileName).HasMaxLength(30);
            entity.Property(e => e.EnachComplete).HasMaxLength(10);
            entity.Property(e => e.InspectionChargeAmount).HasColumnType("numeric(18, 2)");
            entity.Property(e => e.InspectionChargePercent).HasColumnType("numeric(18, 2)");
            entity.Property(e => e.InstallmentInYear).HasColumnType("numeric(2, 1)");
            entity.Property(e => e.LastModifiedOn).HasColumnType("datetime");
            entity.Property(e => e.LoanApprovedDate).HasColumnType("datetime");
            entity.Property(e => e.LoginFees).HasColumnType("numeric(18, 2)");
            entity.Property(e => e.MortalityCoverageAmount).HasColumnType("numeric(18, 2)");
            entity.Property(e => e.MortalityCoveragePercent).HasColumnType("numeric(18, 2)");
            entity.Property(e => e.Neftno)
                .HasMaxLength(50)
                .HasColumnName("NEFTNo");
            entity.Property(e => e.OngikarnamaPhoto).HasMaxLength(500);
            entity.Property(e => e.PaymentSchedule)
                .HasMaxLength(1)
                .IsFixedLength();
            entity.Property(e => e.ProcessingFeeAmount)
                .HasComputedColumnSql("(([AprovedAmount]*[ProcessingFeePercent])/(100))", false)
                .HasColumnType("numeric(38, 6)");
            entity.Property(e => e.ProcessingFeeCgstamount)
                .HasComputedColumnSql("(((([AprovedAmount]*[ProcessingFeePercent])/(100))*[ProcessingFeeCGSTPercent])/(100))", false)
                .HasColumnType("numeric(38, 6)")
                .HasColumnName("ProcessingFeeCGSTAmount");
            entity.Property(e => e.ProcessingFeeCgstpercent)
                .HasColumnType("numeric(18, 2)")
                .HasColumnName("ProcessingFeeCGSTPercent");
            entity.Property(e => e.ProcessingFeeIgstamount)
                .HasComputedColumnSql("(((([AprovedAmount]*[ProcessingFeePercent])/(100))*[ProcessingFeeIGSTPercent])/(100))", false)
                .HasColumnType("numeric(38, 6)")
                .HasColumnName("ProcessingFeeIGSTAmount");
            entity.Property(e => e.ProcessingFeeIgstpercent)
                .HasColumnType("numeric(18, 2)")
                .HasColumnName("ProcessingFeeIGSTPercent");
            entity.Property(e => e.ProcessingFeePercent).HasColumnType("numeric(18, 2)");
            entity.Property(e => e.ProcessingFeeSgstamount)
                .HasComputedColumnSql("(((([AprovedAmount]*[ProcessingFeePercent])/(100))*[ProcessingFeeSGSTPercent])/(100))", false)
                .HasColumnType("numeric(38, 6)")
                .HasColumnName("ProcessingFeeSGSTAmount");
            entity.Property(e => e.ProcessingFeeSgstpercent)
                .HasColumnType("numeric(18, 2)")
                .HasColumnName("ProcessingFeeSGSTPercent");
            entity.Property(e => e.ProposedEmi)
                .HasColumnType("numeric(18, 2)")
                .HasColumnName("ProposedEMI");
            entity.Property(e => e.Remarks).HasMaxLength(500);
            entity.Property(e => e.TotalCharges).HasColumnType("numeric(18, 2)");
            entity.Property(e => e.TotalMortalityAmount)
                .HasComputedColumnSql("([MortalityCoverageAmount]*case when [CoBorrowerMortalityApplied]=(1) then (2) else (1) end)", false)
                .HasColumnType("numeric(29, 2)");
            entity.Property(e => e.UdyamRegNo).HasMaxLength(50);

            entity.HasOne(d => d.BorrowerAddress).WithMany(p => p.TblLoanApplicationBorrowerAddresses)
                .HasForeignKey(d => d.BorrowerAddressId)
                .HasConstraintName("FK_Tbl_LoanApplication_Tbl_MemberAddress");

            entity.HasOne(d => d.BorrowerCreditData).WithMany(p => p.TblLoanApplicationBorrowerCreditData)
                .HasForeignKey(d => d.BorrowerCreditDataId)
                .HasConstraintName("FK_Tbl_LoanApplication_Tbl_CreditData");

            entity.HasOne(d => d.Borrower).WithMany(p => p.TblLoanApplications)
                .HasForeignKey(d => d.BorrowerId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Tbl_LoanApplication_Tbl_Member");

            entity.HasOne(d => d.CoBorrowerAddress).WithMany(p => p.TblLoanApplicationCoBorrowerAddresses)
                .HasForeignKey(d => d.CoBorrowerAddressId)
                .HasConstraintName("FK_Tbl_LoanApplication_Tbl_MemberAddress1");

            entity.HasOne(d => d.CoBorrowerCreditData).WithMany(p => p.TblLoanApplicationCoBorrowerCreditData)
                .HasForeignKey(d => d.CoBorrowerCreditDataId)
                .HasConstraintName("FK_Tbl_LoanApplication_Tbl_CreditData1");

            entity.HasOne(d => d.CoBorrower).WithMany(p => p.TblLoanApplications)
                .HasForeignKey(d => d.CoBorrowerId)
                .HasConstraintName("FK_Tbl_LoanApplication_Tbl_CoBorrower");

            entity.HasOne(d => d.CompanyAccount).WithMany(p => p.TblLoanApplications)
                .HasForeignKey(d => d.CompanyAccountId)
                .HasConstraintName("FK_Tbl_LoanApplication_Tbl_CompanyBankAccount");

            entity.HasOne(d => d.Designation).WithMany(p => p.TblLoanApplications)
                .HasForeignKey(d => d.DesignationId)
                .HasConstraintName("FK_Tbl_LoanApplication_Tbl_Designation");

            entity.HasOne(d => d.Group).WithMany(p => p.TblLoanApplications)
                .HasForeignKey(d => d.GroupId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Tbl_LoanApplication_Tbl_Group");

            entity.HasOne(d => d.OrganizationUnit).WithMany(p => p.TblLoanApplications)
                .HasForeignKey(d => d.OrganizationUnitId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Tbl_LoanApplication_Tbl_OrganizationUnit");
        });

        modelBuilder.Entity<TblLoanApplicationWorkflow>(entity =>
        {
            entity.ToTable("Tbl_LoanApplicationWorkflow", "Loan");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.EndDate).HasColumnType("datetime");
            entity.Property(e => e.Otp).HasMaxLength(6);
            entity.Property(e => e.StartDate).HasColumnType("datetime");
            entity.Property(e => e.WorkflowComment).HasMaxLength(500);

            entity.HasOne(d => d.Designation).WithMany(p => p.TblLoanApplicationWorkflows)
                .HasForeignKey(d => d.DesignationId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Tbl_LoanApplicationWorkflow_Tbl_Designation");

            entity.HasOne(d => d.LoanApplication).WithMany(p => p.TblLoanApplicationWorkflows)
                .HasForeignKey(d => d.LoanApplicationId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Tbl_LoanApplicationWorkflow_Tbl_LoanApplication");

            entity.HasOne(d => d.User).WithMany(p => p.TblLoanApplicationWorkflows)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("FK_Tbl_LoanApplicationWorkflow_Tbl_User");

            entity.HasOne(d => d.Workflow).WithMany(p => p.TblLoanApplicationWorkflows)
                .HasForeignKey(d => d.WorkflowId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Tbl_LoanApplicationWorkflow_Tbl_LoanWorkflow");
        });

        modelBuilder.Entity<TblLoanApplicationWorkflowDocument>(entity =>
        {
            entity.ToTable("Tbl_LoanApplicationWorkflowDocument", "Loan");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.FileName).HasMaxLength(500);
            entity.Property(e => e.FileSequence).HasMaxLength(500);
            entity.Property(e => e.UploadOn).HasColumnType("datetime");

            entity.HasOne(d => d.Document).WithMany(p => p.TblLoanApplicationWorkflowDocuments)
                .HasForeignKey(d => d.DocumentId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Tbl_LoanApplicationWorkflowDocument_Tbl_ApplicatoinDocument");

            entity.HasOne(d => d.LoanApplicationWorkflow).WithMany(p => p.TblLoanApplicationWorkflowDocuments)
                .HasForeignKey(d => d.LoanApplicationWorkflowId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Tbl_LoanApplicationWorkflowDocument_Tbl_LoanApplicationWorkflow");
        });

        modelBuilder.Entity<TblLoanApplicationWorkflowStep>(entity =>
        {
            entity.ToTable("Tbl_LoanApplicationWorkflowStep", "Loan");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.CompletedOn).HasColumnType("datetime");

            entity.HasOne(d => d.ApplicationStep).WithMany(p => p.TblLoanApplicationWorkflowSteps)
                .HasForeignKey(d => d.ApplicationStepId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Tbl_LoanApplicationWorkflowStep_Tbl_ApplicationStep");

            entity.HasOne(d => d.LoanApplicationWorkflow).WithMany(p => p.TblLoanApplicationWorkflowSteps)
                .HasForeignKey(d => d.LoanApplicationWorkflowId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Tbl_LoanApplicationWorkflowStep_Tbl_LoanApplicationWorkflow");
        });

        modelBuilder.Entity<TblLoanIncomeExpance>(entity =>
        {
            entity.ToTable("Tbl_LoanIncomeExpance", "Loan");

            entity.HasIndex(e => e.LoanApplicationId, "IX_Tbl_LoanIncomeExpance_LoanApplicationId").HasFilter("([LoanApplicationId] IS NOT NULL)");

            entity.HasIndex(e => e.MemberId, "IX_Tbl_LoanIncomeExpance_MemberId");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.CreatedOn).HasColumnType("datetime");
            entity.Property(e => e.DifficultyArrangingInstalments).HasMaxLength(20);
            entity.Property(e => e.DifficultyMeetingExpenses).HasMaxLength(20);
            entity.Property(e => e.EligibleLoanAmount).HasColumnType("decimal(12, 2)");
            entity.Property(e => e.ExistingMonthlyObligation).HasColumnType("decimal(12, 2)");
            entity.Property(e => e.ExpenseClothing).HasColumnType("decimal(12, 2)");
            entity.Property(e => e.ExpenseFood).HasColumnType("decimal(12, 2)");
            entity.Property(e => e.ExpenseHouseShopRent).HasColumnType("decimal(12, 2)");
            entity.Property(e => e.ExpenseMedicalCosts).HasColumnType("decimal(12, 2)");
            entity.Property(e => e.ExpenseSchoolCollegeFee).HasColumnType("decimal(12, 2)");
            entity.Property(e => e.ExpenseTransport).HasColumnType("decimal(12, 2)");
            entity.Property(e => e.ExpenseUtility).HasColumnType("decimal(12, 2)");
            entity.Property(e => e.FoirPercent).HasColumnType("decimal(6, 2)");
            entity.Property(e => e.HardStopReason).HasMaxLength(200);
            entity.Property(e => e.IncomeAgriculture).HasColumnType("decimal(12, 2)");
            entity.Property(e => e.IncomeAlliedActivity).HasColumnType("decimal(12, 2)");
            entity.Property(e => e.IncomeBusinessTrade).HasColumnType("decimal(12, 2)");
            entity.Property(e => e.IncomeDecreasedLastSixMonths).HasMaxLength(20);
            entity.Property(e => e.IncomeGovtTransfer).HasColumnType("decimal(12, 2)");
            entity.Property(e => e.IncomeManufacturing).HasColumnType("decimal(12, 2)");
            entity.Property(e => e.IncomeOthers).HasColumnType("decimal(12, 2)");
            entity.Property(e => e.IncomePension).HasColumnType("decimal(12, 2)");
            entity.Property(e => e.IncomeRemittance).HasColumnType("decimal(12, 2)");
            entity.Property(e => e.IncomeRentLease).HasColumnType("decimal(12, 2)");
            entity.Property(e => e.IncomeScholarship).HasColumnType("decimal(12, 2)");
            entity.Property(e => e.IncomeService).HasColumnType("decimal(12, 2)");
            entity.Property(e => e.IncomeSupportingEvidence).HasMaxLength(30);
            entity.Property(e => e.IncomeWages).HasColumnType("decimal(12, 2)");
            entity.Property(e => e.IrregularEducationalExpenses).HasColumnType("decimal(12, 2)");
            entity.Property(e => e.IrregularFunctions).HasColumnType("decimal(12, 2)");
            entity.Property(e => e.IrregularHouseRenovation).HasColumnType("decimal(12, 2)");
            entity.Property(e => e.IrregularHouseholdGoods).HasColumnType("decimal(12, 2)");
            entity.Property(e => e.IrregularMedicalExpenses).HasColumnType("decimal(12, 2)");
            entity.Property(e => e.LastModifiedOn).HasColumnType("datetime");
            entity.Property(e => e.MonthlySurplus).HasColumnType("decimal(12, 2)");
            entity.Property(e => e.NatureOfHouseholdIncome).HasMaxLength(20);
            entity.Property(e => e.NetMonthlySurplus).HasColumnType("decimal(12, 2)");
            entity.Property(e => e.OverallFinancialStress).HasMaxLength(20);
            entity.Property(e => e.ProposedMonthlyInstalment).HasColumnType("decimal(12, 2)");
            entity.Property(e => e.Remarks).HasMaxLength(500);
            entity.Property(e => e.TotalYearlyExpenditure).HasColumnType("decimal(12, 2)");
            entity.Property(e => e.TotalYearlyIncome).HasColumnType("decimal(12, 2)");
            entity.Property(e => e.YearlySurplus).HasColumnType("decimal(12, 2)");

            entity.HasOne(d => d.CreditData).WithMany(p => p.TblLoanIncomeExpances)
                .HasForeignKey(d => d.CreditDataId)
                .HasConstraintName("FK_Tbl_LoanIncomeExpance_Tbl_CreditData");

            entity.HasOne(d => d.LoanApplication).WithMany(p => p.TblLoanIncomeExpances)
                .HasForeignKey(d => d.LoanApplicationId)
                .HasConstraintName("FK_Tbl_LoanIncomeExpance_Tbl_LoanApplication");

            entity.HasOne(d => d.Member).WithMany(p => p.TblLoanIncomeExpances)
                .HasForeignKey(d => d.MemberId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Tbl_LoanIncomeExpance_Tbl_Member");
        });

        modelBuilder.Entity<TblLoanProduct>(entity =>
        {
            entity.ToTable("Tbl_LoanProduct", "Loan");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Alias).HasMaxLength(20);
            entity.Property(e => e.Cgstglaccount).HasColumnName("CGSTGLAccount");
            entity.Property(e => e.CreatedOn).HasColumnType("datetime");
            entity.Property(e => e.DocumentationGlaccount).HasColumnName("DocumentationGLAccount");
            entity.Property(e => e.HolidayAdjustmentType)
                .HasMaxLength(3)
                .IsFixedLength()
                .HasDefaultValue("PWD", "DF_Tbl_LoanProduct_HolidayAdjustmentType");
            entity.Property(e => e.Igstglaccount).HasColumnName("IGSTGLAccount");
            entity.Property(e => e.InsuranceGlaccount).HasColumnName("InsuranceGLAccount");
            entity.Property(e => e.InterestGlaccount).HasColumnName("InterestGLAccount");
            entity.Property(e => e.LastModifiedOn).HasColumnType("datetime");
            entity.Property(e => e.LoanRecoveryGlaccount).HasColumnName("LoanRecoveryGLAccount");
            entity.Property(e => e.LoanWriteOffGlaccount).HasColumnName("LoanWriteOffGLAccount");
            entity.Property(e => e.MaxExistingOverdueAmount).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.MaxFoirPercent).HasColumnType("numeric(9, 2)");
            entity.Property(e => e.MaxHouseholdIncome).HasColumnType("numeric(18, 2)");
            entity.Property(e => e.MaxHouseholdIndebtedness).HasColumnType("numeric(18, 2)");
            entity.Property(e => e.Methodology).HasMaxLength(50);
            entity.Property(e => e.Name).HasMaxLength(50);
            entity.Property(e => e.PrincipalGlaccount).HasColumnName("PrincipalGLAccount");
            entity.Property(e => e.ProcessingFeesGlaccount).HasColumnName("ProcessingFeesGLAccount");
            entity.Property(e => e.ProductCode).HasMaxLength(50);
            entity.Property(e => e.RepaymentFrequency)
                .HasMaxLength(1)
                .IsFixedLength();
            entity.Property(e => e.ResidenceType).HasMaxLength(50);
            entity.Property(e => e.RoundoffGlaccount).HasColumnName("RoundoffGLAccount");
            entity.Property(e => e.Sgstgglaccount).HasColumnName("SGSTGGLAccount");

            entity.HasOne(d => d.LoanType).WithMany(p => p.TblLoanProducts)
                .HasForeignKey(d => d.LoanTypeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Tbl_LoanProduct_Tbl_LoanType");
        });

        modelBuilder.Entity<TblLoanProductAssessmentParameter>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_LoanProductAssessmentParameter");

            entity.ToTable("Tbl_LoanProductAssessmentParameter", "Loan");

            entity.HasIndex(e => new { e.LoanProductId, e.ParameterCode }, "UQ_LoanProductAssessmentParameter").IsUnique();

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.ParameterCode)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.ParameterName)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Requirement)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();

            entity.HasOne(d => d.LoanProduct).WithMany(p => p.TblLoanProductAssessmentParameters)
                .HasForeignKey(d => d.LoanProductId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_LoanProductAssessmentParameter_Product");
        });

        modelBuilder.Entity<TblLoanProductBranch>(entity =>
        {
            entity.ToTable("Tbl_LoanProductBranch", "Loan");

            entity.Property(e => e.Id).ValueGeneratedNever();

            entity.HasOne(d => d.OrganizationUnit).WithMany(p => p.TblLoanProductBranches)
                .HasForeignKey(d => d.OrganizationUnitId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Tbl_LoanProductBranch_Tbl_OrganizationUnit");
        });

        modelBuilder.Entity<TblLoanProductCeilingBand>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_LoanProductCeilingBand");

            entity.ToTable("Tbl_LoanProductCeilingBand", "Loan");

            entity.HasIndex(e => new { e.LoanProductId, e.RiskGrade }, "UQ_LoanProductCeilingBand").IsUnique();

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.GradeDescription)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.IncomePercent).HasColumnType("decimal(5, 2)");
            entity.Property(e => e.MaxLoanCeiling).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.MaxOutstandingLimit).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.Recommendation)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.RiskGrade)
                .HasMaxLength(5)
                .IsUnicode(false);

            entity.HasOne(d => d.LoanProduct).WithMany(p => p.TblLoanProductCeilingBands)
                .HasForeignKey(d => d.LoanProductId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_LoanProductCeilingBand_Product");
        });

        modelBuilder.Entity<TblLoanProductQuestion>(entity =>
        {
            entity.HasKey(e => new { e.LoanProductId, e.QuestionId, e.PostId });

            entity.ToTable("Tbl_LoanProductQuestion", "Loan");

            entity.HasOne(d => d.Post).WithMany(p => p.TblLoanProductQuestions)
                .HasForeignKey(d => d.PostId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Tbl_LoanProductHVQuestion_Tbl_Post");

            entity.HasOne(d => d.Question).WithMany(p => p.TblLoanProductQuestions)
                .HasForeignKey(d => d.QuestionId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Tbl_LoanProductQuestion_Tbl_HouseVisitQuestion");
        });

        modelBuilder.Entity<TblLoanProductScoreBand>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_LoanProductScoreBand");

            entity.ToTable("Tbl_LoanProductScoreBand", "Loan");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Label)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.MaxValue).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.MinValue).HasColumnType("decimal(18, 2)");

            entity.HasOne(d => d.ScoreParameter).WithMany(p => p.TblLoanProductScoreBands)
                .HasForeignKey(d => d.ScoreParameterId)
                .HasConstraintName("FK_LoanProductScoreBand_Parameter");
        });

        modelBuilder.Entity<TblLoanProductScoreParameter>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_LoanProductScoreParameter");

            entity.ToTable("Tbl_LoanProductScoreParameter", "Loan");

            entity.HasIndex(e => new { e.LoanProductId, e.ParameterCode }, "UQ_LoanProductScoreParameter").IsUnique();

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.InputType)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.ParameterCode)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.ParameterName)
                .HasMaxLength(150)
                .IsUnicode(false);

            entity.HasOne(d => d.LoanProduct).WithMany(p => p.TblLoanProductScoreParameters)
                .HasForeignKey(d => d.LoanProductId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_LoanProductScoreParameter_Product");
        });

        modelBuilder.Entity<TblLoanProductStep>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_Tbl_LoanProductApplicationStep");

            entity.ToTable("Tbl_LoanProductStep", "Loan");

            entity.Property(e => e.Id).ValueGeneratedNever();

            entity.HasOne(d => d.ApplicationStep).WithMany(p => p.TblLoanProductSteps)
                .HasForeignKey(d => d.ApplicationStepId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Tbl_LoanProductApplicationStep_Tbl_ApplicationStep");
        });

        modelBuilder.Entity<TblLoanPurpose>(entity =>
        {
            entity.ToTable("Tbl_LoanPurpose", "Loan");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.CreatedOn).HasColumnType("datetime");
            entity.Property(e => e.Description).HasMaxLength(200);
            entity.Property(e => e.LastModifiedOn).HasColumnType("datetime");
        });

        modelBuilder.Entity<TblLoanSettingParameter>(entity =>
        {
            entity.ToTable("Tbl_LoanSettingParameter", "Loan");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.CalculationMethod)
                .HasMaxLength(1)
                .IsFixedLength();
            entity.Property(e => e.CreditBureauCharges).HasColumnType("numeric(9, 2)");
            entity.Property(e => e.DefaultInterestRate).HasColumnType("numeric(9, 2)");
            entity.Property(e => e.DocumentationCharge).HasColumnType("numeric(9, 2)");
            entity.Property(e => e.ForeclosureCharge).HasColumnType("numeric(9, 2)");
            entity.Property(e => e.InsurancePremiumCharge).HasColumnType("numeric(9, 2)");
            entity.Property(e => e.InterestAccrualFrequency)
                .HasMaxLength(1)
                .IsFixedLength();
            entity.Property(e => e.LegalVerificationCharges).HasColumnType("numeric(9, 2)");
            entity.Property(e => e.MaxInterestRate).HasColumnType("numeric(9, 2)");
            entity.Property(e => e.MaxLoanAmount).HasColumnType("numeric(18, 2)");
            entity.Property(e => e.MinInterestRate).HasColumnType("numeric(9, 2)");
            entity.Property(e => e.MinLoanAmount).HasColumnType("numeric(18, 2)");
            entity.Property(e => e.PenaltyCharge).HasColumnType("numeric(9, 2)");
            entity.Property(e => e.ProcessingFeeCgstpercent)
                .HasColumnType("numeric(9, 2)")
                .HasColumnName("ProcessingFeeCGSTPercent");
            entity.Property(e => e.ProcessingFeeIgstpercent)
                .HasColumnType("numeric(9, 2)")
                .HasColumnName("ProcessingFeeIGSTPercent");
            entity.Property(e => e.ProcessingFeePercent).HasColumnType("numeric(9, 2)");
            entity.Property(e => e.ProcessingFeeSgstpercent)
                .HasColumnType("numeric(9, 2)")
                .HasColumnName("ProcessingFeeSGSTPercent");
            entity.Property(e => e.TenureUnit).HasMaxLength(50);
            entity.Property(e => e.ValuationCharges).HasColumnType("numeric(9, 2)");
        });

        modelBuilder.Entity<TblLoanSubPurpose>(entity =>
        {
            entity.ToTable("Tbl_LoanSubPurpose", "Loan");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.CreatedOn).HasColumnType("datetime");
            entity.Property(e => e.Description).HasMaxLength(200);
            entity.Property(e => e.LastModifiedOn).HasColumnType("datetime");

            entity.HasOne(d => d.Purpose).WithMany(p => p.TblLoanSubPurposes)
                .HasForeignKey(d => d.PurposeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Tbl_LoanSubPurpose_Tbl_LoanPurpose");
        });

        modelBuilder.Entity<TblLoanType>(entity =>
        {
            entity.ToTable("Tbl_LoanType", "Loan");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Alias).HasMaxLength(20);
            entity.Property(e => e.CreatedOn).HasColumnType("datetime");
            entity.Property(e => e.LastModifiedOn).HasColumnType("datetime");
            entity.Property(e => e.Name).HasMaxLength(100);
        });

        modelBuilder.Entity<TblLoanWorkflow>(entity =>
        {
            entity.ToTable("Tbl_LoanWorkflow", "Loan");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.IsActive).HasDefaultValue(true, "DF_Tbl_LoanWorkflow_IsActive");
            entity.Property(e => e.WorkflowStatus).HasMaxLength(100);

            entity.HasOne(d => d.Post).WithMany(p => p.TblLoanWorkflows)
                .HasForeignKey(d => d.PostId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Tbl_LoanWorkflow_Tbl_Post");
        });

        modelBuilder.Entity<TblLoanWorkflowDocument>(entity =>
        {
            entity.ToTable("Tbl_LoanWorkflowDocument", "Loan");

            entity.Property(e => e.Id).ValueGeneratedNever();

            entity.HasOne(d => d.Document).WithMany(p => p.TblLoanWorkflowDocuments)
                .HasForeignKey(d => d.DocumentId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Tbl_LoanWorkflowDocument_Tbl_ApplicatoinDocument");

            entity.HasOne(d => d.Workflow).WithMany(p => p.TblLoanWorkflowDocuments)
                .HasForeignKey(d => d.WorkflowId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Tbl_LoanWorkflowDocument_Tbl_LoanWorkflow");
        });

        modelBuilder.Entity<TblLoanWorkflowStep>(entity =>
        {
            entity.ToTable("Tbl_LoanWorkflowStep", "Loan");

            entity.Property(e => e.Id).ValueGeneratedNever();

            entity.HasOne(d => d.ApplicationStep).WithMany(p => p.TblLoanWorkflowSteps)
                .HasForeignKey(d => d.ApplicationStepId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Tbl_LoanWorkflowStep_Tbl_ApplicationStep");

            entity.HasOne(d => d.Workflow).WithMany(p => p.TblLoanWorkflowSteps)
                .HasForeignKey(d => d.WorkflowId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Tbl_LoanWorkflowStep_Tbl_LoanWorkflow");
        });

        modelBuilder.Entity<TblMember>(entity =>
        {
            entity.ToTable("Tbl_Member", "Global");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.AadharNo).HasMaxLength(12);
            entity.Property(e => e.AdmissionDate).HasColumnType("datetime");
            entity.Property(e => e.AlternateMobileNo).HasMaxLength(20);
            entity.Property(e => e.Caste)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.CkycNumber).HasMaxLength(50);
            entity.Property(e => e.Code)
                .HasMaxLength(4000)
                .HasComputedColumnSql("(format([BranchCode],'000')+format([CodeVal],'000000'))", false);
            entity.Property(e => e.CreatedOn).HasColumnType("datetime");
            entity.Property(e => e.FirstName).HasMaxLength(30);
            entity.Property(e => e.FullName)
                .HasMaxLength(104)
                .HasComputedColumnSql("((isnull([Salutaion]+' ','')+(([FirstName]+' ')+isnull([MiddleName]+' ','')))+isnull([LastName]+' ',''))", false);
            entity.Property(e => e.Gender)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.GuardianName).HasMaxLength(200);
            entity.Property(e => e.GuardianRelation).HasMaxLength(50);
            entity.Property(e => e.LastModifiedOn).HasColumnType("datetime");
            entity.Property(e => e.LastName).HasMaxLength(30);
            entity.Property(e => e.MaritalStatus)
                .HasMaxLength(10)
                .IsFixedLength();
            entity.Property(e => e.MiddleName).HasMaxLength(30);
            entity.Property(e => e.MobileNo).HasMaxLength(20);
            entity.Property(e => e.MotherName).HasMaxLength(200);
            entity.Property(e => e.Nationality)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.Occupation)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.PanNo).HasMaxLength(10);
            entity.Property(e => e.Qualification)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Religion)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Salutaion).HasMaxLength(10);
            entity.Property(e => e.SpouseName).HasMaxLength(100);

            entity.HasOne(d => d.Designation).WithMany(p => p.TblMembers)
                .HasForeignKey(d => d.DesignationId)
                .HasConstraintName("FK_Tbl_Member_Tbl_Designation");

            entity.HasOne(d => d.Group).WithMany(p => p.TblMembers)
                .HasForeignKey(d => d.GroupId)
                .HasConstraintName("FK_Tbl_Member_Tbl_Group");
        });

        modelBuilder.Entity<TblMemberAddress>(entity =>
        {
            entity.ToTable("Tbl_MemberAddress", "Global");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.ParmanentCity).HasMaxLength(50);
            entity.Property(e => e.ParmanentHouseNo).HasMaxLength(100);
            entity.Property(e => e.ParmanentNearestLandmark).HasMaxLength(100);
            entity.Property(e => e.ParmanentPinCode).HasMaxLength(10);
            entity.Property(e => e.ParmanentPostOffice).HasMaxLength(100);
            entity.Property(e => e.ParmanentStreetName).HasMaxLength(100);
            entity.Property(e => e.PresentCity).HasMaxLength(50);
            entity.Property(e => e.PresentHouseNo).HasMaxLength(100);
            entity.Property(e => e.PresentNearestLandmark).HasMaxLength(100);
            entity.Property(e => e.PresentPinCode).HasMaxLength(10);
            entity.Property(e => e.PresentPostOffice).HasMaxLength(100);
            entity.Property(e => e.PresentStreetName).HasMaxLength(100);
            entity.Property(e => e.Sequence).ValueGeneratedOnAdd();

            entity.HasOne(d => d.Member).WithMany(p => p.TblMemberAddresses)
                .HasForeignKey(d => d.MemberId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Tbl_MemberAddress_Tbl_Member");

            entity.HasOne(d => d.ParmanentAdministrativeUnit).WithMany(p => p.TblMemberAddressParmanentAdministrativeUnits)
                .HasForeignKey(d => d.ParmanentAdministrativeUnitId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Tbl_MemberAddress_Tbl_AdministrativeUnit");

            entity.HasOne(d => d.ParmanentPoliceStation).WithMany(p => p.TblMemberAddressParmanentPoliceStations)
                .HasForeignKey(d => d.ParmanentPoliceStationId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Tbl_MemberAddress_Tbl_PoliceStation");

            entity.HasOne(d => d.PresentAdministrativeUnit).WithMany(p => p.TblMemberAddressPresentAdministrativeUnits)
                .HasForeignKey(d => d.PresentAdministrativeUnitId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Tbl_MemberAddress_Tbl_AdministrativeUnit1");

            entity.HasOne(d => d.PresentPoliceStation).WithMany(p => p.TblMemberAddressPresentPoliceStations)
                .HasForeignKey(d => d.PresentPoliceStationId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Tbl_MemberAddress_Tbl_PoliceStation1");
        });

        modelBuilder.Entity<TblMemberDocument>(entity =>
        {
            entity.ToTable("Tbl_MemberDocument", "Global");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.BackSideFileName).HasMaxLength(200);
            entity.Property(e => e.BackSideFileSequence).HasMaxLength(200);
            entity.Property(e => e.CreatedOn).HasColumnType("datetime");
            entity.Property(e => e.DocumentNo).HasMaxLength(50);
            entity.Property(e => e.FontSideFileName).HasMaxLength(200);
            entity.Property(e => e.FontSideFileSequence).HasMaxLength(200);
            entity.Property(e => e.LastModifiedOn).HasColumnType("datetime");
            entity.Property(e => e.Remarks).HasMaxLength(200);

            entity.HasOne(d => d.CoBorrower).WithMany(p => p.TblMemberDocuments)
                .HasForeignKey(d => d.CoBorrowerId)
                .HasConstraintName("FK_Tbl_MemberDocument_Tbl_CoBorrower");

            entity.HasOne(d => d.KycDocument).WithMany(p => p.TblMemberDocuments)
                .HasForeignKey(d => d.KycDocumentId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Tbl_MemberDocument_Tbl_KycDocument");

            entity.HasOne(d => d.Member).WithMany(p => p.TblMemberDocuments)
                .HasForeignKey(d => d.MemberId)
                .HasConstraintName("FK_Tbl_MemberDocument_Tbl_Member");
        });

        modelBuilder.Entity<TblMemberMobileOtp>(entity =>
        {
            entity.ToTable("Tbl_MemberMobileOtp", "Global");

            entity.HasIndex(e => new { e.MemberId, e.GenerationDateTime }, "IX_Tbl_MemberMobileOtp_MemberId").IsDescending(false, true);

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.ExpirationDateTime).HasColumnType("datetime");
            entity.Property(e => e.GenerationDateTime)
                .HasDefaultValueSql("(getdate())", "DF_Tbl_MemberMobileOtp_Generation")
                .HasColumnType("datetime");
            entity.Property(e => e.MobileNo)
                .HasMaxLength(15)
                .IsUnicode(false);
            entity.Property(e => e.OtpHash)
                .HasMaxLength(64)
                .IsUnicode(false);
        });

        modelBuilder.Entity<TblMemberTransfer>(entity =>
        {
            entity.ToTable("Tbl_MemberTransfer", "Global");

            entity.HasIndex(e => e.GroupId, "IX_Tbl_MemberTransfer_GroupId");

            entity.HasIndex(e => e.MemberId, "IX_Tbl_MemberTransfer_MemberId");

            entity.HasIndex(e => e.MemberId, "UX_Tbl_MemberTransfer_Current")
                .IsUnique()
                .HasFilter("([EffectiveTo] IS NULL)");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.EffectiveFrom).HasColumnType("datetime");
            entity.Property(e => e.EffectiveTo).HasColumnType("datetime");

            entity.HasOne(d => d.Group).WithMany(p => p.TblMemberTransfers)
                .HasForeignKey(d => d.GroupId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Tbl_MemberTransfer_Tbl_Group");

            entity.HasOne(d => d.Member).WithOne(p => p.TblMemberTransfer)
                .HasForeignKey<TblMemberTransfer>(d => d.MemberId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Tbl_MemberTransfer_Tbl_Member");

            entity.HasOne(d => d.OrganizationUnit).WithMany(p => p.TblMemberTransfers)
                .HasForeignKey(d => d.OrganizationUnitId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Tbl_MemberTransfer_Tbl_OrganizationUnit");
        });

        modelBuilder.Entity<TblMenu>(entity =>
        {
            entity.ToTable("Tbl_Menu", "Auth");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.CreatedOn).HasColumnType("datetime");
            entity.Property(e => e.Icon).HasMaxLength(20);
            entity.Property(e => e.LastModifiedOn).HasColumnType("datetime");
            entity.Property(e => e.Name).HasMaxLength(50);
            entity.Property(e => e.Target).HasMaxLength(100);

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.TblMenuCreatedByNavigations)
                .HasForeignKey(d => d.CreatedBy)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Tbl_Menu_Tbl_User");

            entity.HasOne(d => d.LastModifiedByNavigation).WithMany(p => p.TblMenuLastModifiedByNavigations)
                .HasForeignKey(d => d.LastModifiedBy)
                .HasConstraintName("FK_Tbl_Menu_Tbl_User1");

            entity.HasOne(d => d.Parent).WithMany(p => p.InverseParent)
                .HasForeignKey(d => d.ParentId)
                .HasConstraintName("FK_Tbl_Menu_Tbl_Menu");
        });

        modelBuilder.Entity<TblMenuPermission>(entity =>
        {
            entity.ToTable("Tbl_MenuPermission", "Auth");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.CreatedOn).HasColumnType("datetime");
            entity.Property(e => e.LastModifiedOn).HasColumnType("datetime");

            entity.HasOne(d => d.Menu).WithMany(p => p.TblMenuPermissions)
                .HasForeignKey(d => d.MenuId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Tbl_MenuPermission_Tbl_Menu");

            entity.HasOne(d => d.Permission).WithMany(p => p.TblMenuPermissions)
                .HasForeignKey(d => d.PermissionId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Tbl_MenuPermission_Tbl_Permission");
        });

        modelBuilder.Entity<TblMobileAppVersion>(entity =>
        {
            entity.ToTable("Tbl_MobileAppVersion", "Global");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.AppUrl).HasMaxLength(200);
            entity.Property(e => e.CreatedOn).HasColumnType("datetime");
            entity.Property(e => e.Version).HasMaxLength(50);
        });

        modelBuilder.Entity<TblMotionHistory>(entity =>
        {
            entity.ToTable("Tbl_MotionHistory", "Tracking");

            entity.HasIndex(e => new { e.EmployeeId, e.EndedAt, e.StartedAt }, "IX_Tbl_MotionHistory_Active").IsDescending(false, false, true);

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.EmployeeId).HasColumnName("employeeId");
            entity.Property(e => e.EndedAt).HasColumnName("endedAt");
            entity.Property(e => e.Motion)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("motion");
            entity.Property(e => e.Source)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("source");
            entity.Property(e => e.StartedAt).HasColumnName("startedAt");
        });

        modelBuilder.Entity<TblNotification>(entity =>
        {
            entity.ToTable("Tbl_Notification", "Global");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.ActionUrl).HasMaxLength(200);
            entity.Property(e => e.CreatedOn).HasColumnType("datetime");
            entity.Property(e => e.Icon).HasMaxLength(50);
            entity.Property(e => e.Message).HasMaxLength(200);
            entity.Property(e => e.NotificationType)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.ReadDate).HasColumnType("datetime");
            entity.Property(e => e.ReferenceType)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Title).HasMaxLength(50);

            entity.HasOne(d => d.Designation).WithMany(p => p.TblNotifications)
                .HasForeignKey(d => d.DesignationId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Tbl_Notification_Tbl_Designation");
        });

        modelBuilder.Entity<TblOrganizationUnit>(entity =>
        {
            entity.ToTable("Tbl_OrganizationUnit", "Global");

            entity.Property(e => e.Id).HasDefaultValueSql("(newid())", "DF_Tbl_OrganizationUnit_Id");
            entity.Property(e => e.CreatedOn).HasColumnType("datetime");
            entity.Property(e => e.Esafcode)
                .HasMaxLength(50)
                .HasColumnName("ESAFCode");
            entity.Property(e => e.LastModifiedOn).HasColumnType("datetime");
            entity.Property(e => e.Latitude).HasColumnType("numeric(19, 15)");
            entity.Property(e => e.Longitude).HasColumnType("numeric(19, 15)");
            entity.Property(e => e.Name).HasMaxLength(50);
            entity.Property(e => e.TaggedOn).HasColumnType("datetime");

            entity.HasOne(d => d.Company).WithMany(p => p.TblOrganizationUnits)
                .HasForeignKey(d => d.CompanyId)
                .HasConstraintName("FK_Tbl_OrganizationUnit_Tbl_Company");

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.TblOrganizationUnitCreatedByNavigations)
                .HasForeignKey(d => d.CreatedBy)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Tbl_OrganizationUnit_Tbl_User");

            entity.HasOne(d => d.District).WithMany(p => p.TblOrganizationUnits)
                .HasForeignKey(d => d.DistrictId)
                .HasConstraintName("FK_Tbl_OrganizationUnit_Tbl_AdministrativeUnit");

            entity.HasOne(d => d.LastModifiedByNavigation).WithMany(p => p.TblOrganizationUnitLastModifiedByNavigations)
                .HasForeignKey(d => d.LastModifiedBy)
                .HasConstraintName("FK_Tbl_OrganizationUnit_Tbl_User1");

            entity.HasOne(d => d.OrganizationUnitType).WithMany(p => p.TblOrganizationUnits)
                .HasForeignKey(d => d.OrganizationUnitTypeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Tbl_OrganizationUnit_Tbl_OrganizationUnitType");

            entity.HasOne(d => d.Parent).WithMany(p => p.InverseParent)
                .HasForeignKey(d => d.ParentId)
                .HasConstraintName("FK_Tbl_OrganizationUnit_Tbl_OrganizationUnit");

            entity.HasOne(d => d.TaggedByNavigation).WithMany(p => p.TblOrganizationUnitTaggedByNavigations)
                .HasForeignKey(d => d.TaggedBy)
                .HasConstraintName("FK_Tbl_OrganizationUnit_Tbl_User2");
        });

        modelBuilder.Entity<TblOrganizationUnitType>(entity =>
        {
            entity.ToTable("Tbl_OrganizationUnitType", "Global");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Icon).HasMaxLength(30);
            entity.Property(e => e.Name).HasMaxLength(30);
        });

        modelBuilder.Entity<TblPayRoll>(entity =>
        {
            entity.ToTable("Tbl_PayRoll", "Payroll");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.CreatedOn).HasColumnType("datetime");

            entity.HasOne(d => d.Company).WithMany(p => p.TblPayRolls)
                .HasForeignKey(d => d.CompanyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Tbl_PayRoll_Tbl_Company");

            entity.HasOne(d => d.Designation).WithMany(p => p.TblPayRolls)
                .HasForeignKey(d => d.DesignationId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Tbl_PayRoll_Tbl_Designation");

            entity.HasOne(d => d.Employee).WithMany(p => p.TblPayRolls)
                .HasForeignKey(d => d.EmployeeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Tbl_PayRoll_Tbl_Employee");

            entity.HasOne(d => d.FinYear).WithMany(p => p.TblPayRolls)
                .HasForeignKey(d => d.FinYearId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("Fk_Tbl_FinancialYear_Tbl_Payroll");

            entity.HasOne(d => d.OrganizationUnit).WithMany(p => p.TblPayRolls)
                .HasForeignKey(d => d.OrganizationUnitId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Tbl_PayRoll_Tbl_OrganizationUnit");

            entity.HasOne(d => d.SalaryGrade).WithMany(p => p.TblPayRolls)
                .HasForeignKey(d => d.SalaryGradeId)
                .HasConstraintName("Fk_Tbl_SalaryGrade_Tbl_Payroll");

            entity.HasOne(d => d.SalaryStructure).WithMany(p => p.TblPayRolls)
                .HasForeignKey(d => d.SalaryStructureId)
                .HasConstraintName("FK_Tbl_PayRoll_Tbl_SalaryStructure");
        });

        modelBuilder.Entity<TblPayRollComponent>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_Tbl_PayrollComponent");

            entity.ToTable("Tbl_PayRollComponent", "Payroll");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Amount).HasColumnType("numeric(18, 2)");
            entity.Property(e => e.Percentage).HasColumnType("numeric(9, 2)");

            entity.HasOne(d => d.PayRoll).WithMany(p => p.TblPayRollComponents)
                .HasForeignKey(d => d.PayRollId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Tbl_PayRollComponent_Tbl_PayRoll");

            entity.HasOne(d => d.SalaryComponent).WithMany(p => p.TblPayRollComponents)
                .HasForeignKey(d => d.SalaryComponentId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Tbl_PayRollComponent_Tbl_SalaryComponent");
        });

        modelBuilder.Entity<TblPermission>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_Tbl_Permission_1");

            entity.ToTable("Tbl_Permission", "Auth");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.BackgroundClass).HasMaxLength(200);
            entity.Property(e => e.Description).HasMaxLength(50);
            entity.Property(e => e.Icon).HasMaxLength(30);
            entity.Property(e => e.IconClass).HasMaxLength(200);
            entity.Property(e => e.PermissionToken)
                .HasMaxLength(20)
                .HasDefaultValue("", "DF__Tbl_Permi__Acces__1EA48E88");
        });

        modelBuilder.Entity<TblPoliceStation>(entity =>
        {
            entity.ToTable("Tbl_PoliceStation", "Global");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.CreatedOn).HasColumnType("datetime");
            entity.Property(e => e.LastModifiedOn).HasColumnType("datetime");
            entity.Property(e => e.Name).HasMaxLength(50);

            entity.HasOne(d => d.District).WithMany(p => p.TblPoliceStations)
                .HasForeignKey(d => d.DistrictId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Tbl_PoliceStation_Tbl_AdministrativeUnit");
        });

        modelBuilder.Entity<TblPost>(entity =>
        {
            entity.ToTable("Tbl_Post", "Hrms");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.CreatedOn).HasColumnType("datetime");
            entity.Property(e => e.LastModifiedOn).HasColumnType("datetime");
            entity.Property(e => e.Name).HasMaxLength(50);
            entity.Property(e => e.RowVersion)
                .IsRowVersion()
                .IsConcurrencyToken();
        });

        modelBuilder.Entity<TblPostOffice>(entity =>
        {
            entity.ToTable("Tbl_PostOffice", "Global");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.CreatedOn).HasColumnType("datetime");
            entity.Property(e => e.LastModifiedOn).HasColumnType("datetime");
            entity.Property(e => e.Name).HasMaxLength(50);
            entity.Property(e => e.Pincode)
                .HasMaxLength(6)
                .IsFixedLength();
        });

        modelBuilder.Entity<TblQuestion>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_Tbl_HouseVisitQuestion");

            entity.ToTable("Tbl_Question", "Loan");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.AnswerType).HasMaxLength(50);
            entity.Property(e => e.Category).HasMaxLength(30);
            entity.Property(e => e.CreatedOn).HasColumnType("datetime");
            entity.Property(e => e.Description).HasMaxLength(500);
            entity.Property(e => e.LastModifiedOn).HasColumnType("datetime");
        });

        modelBuilder.Entity<TblRole>(entity =>
        {
            entity.ToTable("Tbl_Role", "Auth");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.CreatedOn).HasColumnType("datetime");
            entity.Property(e => e.LastModifiedOn).HasColumnType("datetime");
            entity.Property(e => e.Name).HasMaxLength(30);

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.TblRoleCreatedByNavigations)
                .HasForeignKey(d => d.CreatedBy)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Tbl_Role_Tbl_User");

            entity.HasOne(d => d.LastModifiedByNavigation).WithMany(p => p.TblRoleLastModifiedByNavigations)
                .HasForeignKey(d => d.LastModifiedBy)
                .HasConstraintName("FK_Tbl_Role_Tbl_User1");
        });

        modelBuilder.Entity<TblRoleMenuPermission>(entity =>
        {
            entity.HasKey(e => new { e.RoleId, e.MenuPermissionId }).HasName("PK_Tbl_RolePermission");

            entity.ToTable("Tbl_RoleMenuPermission", "Auth");

            entity.Property(e => e.AccessClaimToken).HasMaxLength(50);
            entity.Property(e => e.CreatedOn).HasColumnType("datetime");

            entity.HasOne(d => d.MenuPermission).WithMany(p => p.TblRoleMenuPermissions)
                .HasForeignKey(d => d.MenuPermissionId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Tbl_RoleMenuPermission_Tbl_MenuPermission");

            entity.HasOne(d => d.Role).WithMany(p => p.TblRoleMenuPermissions)
                .HasForeignKey(d => d.RoleId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Tbl_RoleMenuPermission_Tbl_Role");
        });

        modelBuilder.Entity<TblSalaryComponent>(entity =>
        {
            entity.ToTable("Tbl_SalaryComponent", "Payroll");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Code).HasMaxLength(20);
            entity.Property(e => e.CreatedOn).HasColumnType("datetime");
            entity.Property(e => e.IsCtccomponent).HasColumnName("IsCTCComponent");
            entity.Property(e => e.IsEsiapplicable).HasColumnName("IsESIApplicable");
            entity.Property(e => e.IsPfapplicable).HasColumnName("IsPFApplicable");
            entity.Property(e => e.LastModifiedOn).HasColumnType("datetime");
            entity.Property(e => e.Name).HasMaxLength(50);

            entity.HasOne(d => d.Category).WithMany(p => p.TblSalaryComponents)
                .HasForeignKey(d => d.CategoryId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Tbl_SalaryComponent_Tbl_SalaryComponentCategory");
        });

        modelBuilder.Entity<TblSalaryComponentCategory>(entity =>
        {
            entity.ToTable("Tbl_SalaryComponentCategory", "Payroll");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Name).HasMaxLength(30);
        });

        modelBuilder.Entity<TblSalaryGrade>(entity =>
        {
            entity.ToTable("Tbl_SalaryGrade", "Payroll");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Code).HasMaxLength(10);
            entity.Property(e => e.CreatedOn).HasColumnType("datetime");
            entity.Property(e => e.LastModifiedOn).HasColumnType("datetime");
            entity.Property(e => e.Name).HasMaxLength(50);
        });

        modelBuilder.Entity<TblSalaryStructure>(entity =>
        {
            entity.ToTable("Tbl_SalaryStructure", "Payroll");

            entity.Property(e => e.Id).HasDefaultValueSql("(newid())", "DF_Tbl_SalaryStructure_Id");
            entity.Property(e => e.CreatedOn).HasColumnType("datetime");
            entity.Property(e => e.GrossAmount).HasColumnType("numeric(18, 2)");
            entity.Property(e => e.LastModifiedOn).HasColumnType("datetime");
            entity.Property(e => e.Remarks).HasMaxLength(100);

            entity.HasOne(d => d.Grade).WithMany(p => p.TblSalaryStructures)
                .HasForeignKey(d => d.GradeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Tbl_SalaryStructure_Tbl_SalaryGrade");
        });

        modelBuilder.Entity<TblSalaryStructureComponent>(entity =>
        {
            entity.ToTable("Tbl_SalaryStructureComponent", "Payroll");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.CalculationMethod).HasMaxLength(30);
            entity.Property(e => e.FixedAmount).HasColumnType("numeric(18, 2)");
            entity.Property(e => e.Formula).HasMaxLength(500);
            entity.Property(e => e.Percentage).HasColumnType("numeric(9, 2)");

            entity.HasOne(d => d.SalaryComponent).WithMany(p => p.TblSalaryStructureComponents)
                .HasForeignKey(d => d.SalaryComponentId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Tbl_SalaryStructureComponent_Tbl_SalaryComponent");

            entity.HasOne(d => d.SalaryStructure).WithMany(p => p.TblSalaryStructureComponents)
                .HasForeignKey(d => d.SalaryStructureId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Tbl_SalaryStructureComponent_Tbl_SalaryStructure");
        });

        modelBuilder.Entity<TblSmsProviderToken>(entity =>
        {
            entity.ToTable("Tbl_SmsProviderToken", "Global");

            entity.Property(e => e.Id).HasDefaultValueSql("(newid())", "DF_Tbl_SmsProviderToken_Id");
            entity.Property(e => e.ExpiryDate).HasColumnType("datetime");
            entity.Property(e => e.Token).HasMaxLength(2000);
            entity.Property(e => e.UpdatedOn)
                .HasDefaultValueSql("(getdate())", "DF_Tbl_SmsProviderToken_UpdatedOn")
                .HasColumnType("datetime");
        });

        modelBuilder.Entity<TblSurvey>(entity =>
        {
            entity.ToTable("Tbl_Survey", "Global");

            entity.HasIndex(e => e.CompanyId, "IX_Tbl_Survey_CompanyId");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.AssignmentNo).HasMaxLength(50);
            entity.Property(e => e.CreatedOn).HasColumnType("datetime");
            entity.Property(e => e.LastModifiedOn).HasColumnType("datetime");
            entity.Property(e => e.ProposedArea).HasMaxLength(200);
            entity.Property(e => e.Sequence).ValueGeneratedOnAdd();
            entity.Property(e => e.Status)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasDefaultValue("Assigned", "DF_Tbl_Survey_Status");
            entity.Property(e => e.SurveyType).HasMaxLength(50);

            entity.HasOne(d => d.AdministrativeUnit).WithMany(p => p.TblSurveys)
                .HasForeignKey(d => d.AdministrativeUnitId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Tbl_Survey_Tbl_AdministrativeUnit");

            entity.HasOne(d => d.BranchOrganizationUnit).WithMany(p => p.TblSurveys)
                .HasForeignKey(d => d.BranchOrganizationUnitId)
                .HasConstraintName("FK_Tbl_Survey_Tbl_OrganizationUnit");

            entity.HasOne(d => d.Company).WithMany(p => p.TblSurveys)
                .HasForeignKey(d => d.CompanyId)
                .HasConstraintName("FK_Tbl_Survey_Tbl_Company");

            entity.HasOne(d => d.PreviousSurvey).WithMany(p => p.InversePreviousSurvey)
                .HasForeignKey(d => d.PreviousSurveyId)
                .HasConstraintName("FK_Tbl_Survey_Tbl_Survey_Previous");
        });

        modelBuilder.Entity<TblSurveyApproval>(entity =>
        {
            entity.ToTable("Tbl_SurveyApproval", "Global");

            entity.HasIndex(e => e.SurveyId, "IX_Tbl_SurveyApproval_SurveyId");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Action)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.ActionOn).HasColumnType("datetime");
            entity.Property(e => e.Comments).HasMaxLength(500);

            entity.HasOne(d => d.AuthorityEmployee).WithMany(p => p.TblSurveyApprovals)
                .HasForeignKey(d => d.AuthorityEmployeeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Tbl_SurveyApproval_Tbl_Employee");

            entity.HasOne(d => d.Survey).WithMany(p => p.TblSurveyApprovals)
                .HasForeignKey(d => d.SurveyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Tbl_SurveyApproval_Tbl_Survey");
        });

        modelBuilder.Entity<TblSurveyAssigned>(entity =>
        {
            entity.ToTable("Tbl_SurveyAssigned", "Global");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.AssignedDate).HasColumnType("datetime");

            entity.HasOne(d => d.Employee).WithMany(p => p.TblSurveyAssigneds)
                .HasForeignKey(d => d.EmployeeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Tbl_SurveyAssigned_Tbl_Employee");

            entity.HasOne(d => d.Survey).WithMany(p => p.TblSurveyAssigneds)
                .HasForeignKey(d => d.SurveyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Tbl_SurveyAssigned_Tbl_Survey");
        });

        modelBuilder.Entity<TblSurveyCommittee>(entity =>
        {
            entity.ToTable("Tbl_SurveyCommittee", "Global");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.CreatedOn).HasColumnType("datetime");
            entity.Property(e => e.LastModifiedOn).HasColumnType("datetime");

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.TblSurveyCommitteeCreatedByNavigations)
                .HasForeignKey(d => d.CreatedBy)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Tbl_SurveyCommittee_Tbl_User");

            entity.HasOne(d => d.Employee).WithMany(p => p.TblSurveyCommittees)
                .HasForeignKey(d => d.EmployeeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Tbl_SurveyCommittee_Tbl_Employee");

            entity.HasOne(d => d.LastModifiedByNavigation).WithMany(p => p.TblSurveyCommitteeLastModifiedByNavigations)
                .HasForeignKey(d => d.LastModifiedBy)
                .HasConstraintName("FK_Tbl_SurveyCommittee_Tbl_User1");
        });

        modelBuilder.Entity<TblSurveyCommitteeEvaluation>(entity =>
        {
            entity.ToTable("Tbl_SurveyCommitteeEvaluation", "Global");

            entity.HasIndex(e => new { e.SurveyId, e.EmployeeId }, "UX_Tbl_SurveyCommitteeEvaluation_Active")
                .IsUnique()
                .HasFilter("([IsArchived]=(0))");

            entity.HasIndex(e => e.SurveyId, "UX_Tbl_SurveyCommitteeEvaluation_Final")
                .IsUnique()
                .HasFilter("([IsFinal]=(1) AND [IsArchived]=(0))");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.ArchivedOn).HasColumnType("datetime");
            entity.Property(e => e.Comments).HasMaxLength(500);
            entity.Property(e => e.EvaluationDate).HasColumnType("datetime");
            entity.Property(e => e.Status)
                .HasMaxLength(50)
                .IsUnicode(false);

            entity.HasOne(d => d.Employee).WithMany(p => p.TblSurveyCommitteeEvaluations)
                .HasForeignKey(d => d.EmployeeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Tbl_SurveyCommitteeEvaluation_Tbl_Employee");

            entity.HasOne(d => d.Survey).WithOne(p => p.TblSurveyCommitteeEvaluation)
                .HasForeignKey<TblSurveyCommitteeEvaluation>(d => d.SurveyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Tbl_SurveyCommitteeEvaluation_Tbl_Survey");
        });

        modelBuilder.Entity<TblSurveyDocument>(entity =>
        {
            entity.ToTable("Tbl_SurveyDocument", "Global");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.CreatedOn).HasColumnType("datetime");
            entity.Property(e => e.DocumentType)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasDefaultValue("Photograph", "DF_Tbl_SurveyDocument_DocumentType");
            entity.Property(e => e.FileName).HasMaxLength(300);
            entity.Property(e => e.FileSequence).HasMaxLength(300);
            entity.Property(e => e.Sequence).ValueGeneratedOnAdd();

            entity.HasOne(d => d.Survey).WithMany(p => p.TblSurveyDocuments)
                .HasForeignKey(d => d.SurveyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Tbl_SurveyDocument_Tbl_Survey");
        });

        modelBuilder.Entity<TblSystemValue>(entity =>
        {
            entity.HasKey(e => new { e.SysKey, e.SysVal });

            entity.ToTable("Tbl_SystemValue", "Global");

            entity.Property(e => e.SysKey).HasMaxLength(30);
            entity.Property(e => e.SysVal).HasMaxLength(100);
        });

        modelBuilder.Entity<TblTempBranch>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Tbl_TempBranches");

            entity.Property(e => e.Address).HasMaxLength(500);
            entity.Property(e => e.GoogleAddress).HasMaxLength(500);
            entity.Property(e => e.Lat).HasMaxLength(50);
            entity.Property(e => e.Lon).HasMaxLength(50);
            entity.Property(e => e.Name).HasMaxLength(200);
        });

        modelBuilder.Entity<TblTrackingSetting>(entity =>
        {
            entity.ToTable("Tbl_TrackingSetting", "Tracking");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.CreatedOn).HasColumnType("datetime");
            entity.Property(e => e.ModifiedOn).HasColumnType("datetime");

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.TblTrackingSettingCreatedByNavigations)
                .HasForeignKey(d => d.CreatedBy)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Tbl_TrackingSetting_Tbl_User");

            entity.HasOne(d => d.ModifiedByNavigation).WithMany(p => p.TblTrackingSettingModifiedByNavigations)
                .HasForeignKey(d => d.ModifiedBy)
                .HasConstraintName("FK_Tbl_TrackingSetting_Tbl_User1");
        });

        modelBuilder.Entity<TblUser>(entity =>
        {
            entity.ToTable("Tbl_User", "Auth");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.FcmInstallationId).HasMaxLength(200);
            entity.Property(e => e.MfaSecret).HasMaxLength(50);
            entity.Property(e => e.Password).HasMaxLength(500);
            entity.Property(e => e.UserName).HasMaxLength(30);

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.InverseCreatedByNavigation)
                .HasForeignKey(d => d.CreatedBy)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Tbl_User_Tbl_User");

            entity.HasOne(d => d.Employee).WithMany(p => p.TblUsers)
                .HasForeignKey(d => d.EmployeeId)
                .HasConstraintName("FK_Tbl_User_Tbl_Employee");

            entity.HasOne(d => d.LastModifiedByNavigation).WithMany(p => p.InverseLastModifiedByNavigation)
                .HasForeignKey(d => d.LastModifiedBy)
                .HasConstraintName("FK_Tbl_User_Tbl_User1");
        });

        modelBuilder.Entity<TblUserDevice>(entity =>
        {
            entity.ToTable("Tbl_UserDevice", "Auth");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.AssignDate).HasColumnType("datetime");
            entity.Property(e => e.DeviceId).HasMaxLength(100);
            entity.Property(e => e.ReleaseDate).HasColumnType("datetime");

            entity.HasOne(d => d.User).WithMany(p => p.TblUserDevices)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Tbl_UserDevice_Tbl_User");
        });

        modelBuilder.Entity<TblUserMenuPermission>(entity =>
        {
            entity.HasKey(e => new { e.UserId, e.MenuPermissionId }).HasName("PK_Tbl_UserPermission");

            entity.ToTable("Tbl_UserMenuPermission", "Auth");

            entity.Property(e => e.AccessClaimToken).HasMaxLength(50);
            entity.Property(e => e.CreatedOn).HasColumnType("datetime");

            entity.HasOne(d => d.MenuPermission).WithMany(p => p.TblUserMenuPermissions)
                .HasForeignKey(d => d.MenuPermissionId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Tbl_UserMenuPermission_Tbl_MenuPermission");

            entity.HasOne(d => d.User).WithMany(p => p.TblUserMenuPermissions)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Tbl_UserMenuPermission_Tbl_User");
        });

        modelBuilder.Entity<TblUserSession>(entity =>
        {
            entity.ToTable("Tbl_UserSession", "Auth");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.DeviceId).HasMaxLength(100);
            entity.Property(e => e.RefreshToken).HasMaxLength(50);
            entity.Property(e => e.SessionToken).HasMaxLength(50);
            entity.Property(e => e.UserAgent).HasMaxLength(500);

            entity.HasOne(d => d.User).WithMany(p => p.TblUserSessions).HasForeignKey(d => d.UserId);
        });

        modelBuilder.Entity<TblVerificationTransaction>(entity =>
        {
            entity.ToTable("Tbl_VerificationTransaction", "Global");

            entity.HasIndex(e => new { e.LinkedType, e.LinkedId }, "IX_Tbl_VerificationTransaction_Linked");

            entity.HasIndex(e => new { e.Provider, e.VerificationType, e.VerificationId }, "UQ_Tbl_VerificationTransaction").IsUnique();

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.CompletedOn).HasColumnType("datetime");
            entity.Property(e => e.CreatedOn)
                .HasDefaultValueSql("(getdate())", "DF_Tbl_VerificationTransaction_CreatedOn")
                .HasColumnType("datetime");
            entity.Property(e => e.ErrorMessage).HasMaxLength(500);
            entity.Property(e => e.InputIdentifier).HasMaxLength(100);
            entity.Property(e => e.InputName).HasMaxLength(200);
            entity.Property(e => e.LastModifiedOn).HasColumnType("datetime");
            entity.Property(e => e.LinkedType).HasMaxLength(30);
            entity.Property(e => e.Provider).HasMaxLength(30);
            entity.Property(e => e.ProviderReferenceId).HasMaxLength(100);
            entity.Property(e => e.ProviderStatus).HasMaxLength(100);
            entity.Property(e => e.ResultName).HasMaxLength(200);
            entity.Property(e => e.Status).HasMaxLength(20);
            entity.Property(e => e.VerificationId).HasMaxLength(50);
            entity.Property(e => e.VerificationType).HasMaxLength(30);
        });

        modelBuilder.Entity<TempEmployee>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("TEMP_EMPLOYEES");

            entity.Property(e => e.AC2PfAdminCharges)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("A_C_2_PF_ADMIN_CHARGES");
            entity.Property(e => e.AadharNo)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("Aadhar_No");
            entity.Property(e => e.AbryBenefits)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("ABRY_BENEFITS");
            entity.Property(e => e.AdhocRemark).HasColumnName("Adhoc_Remark");
            entity.Property(e => e.Area)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.ArrearDays)
                .HasColumnType("decimal(9, 2)")
                .HasColumnName("Arrear_Days");
            entity.Property(e => e.ArrearEarlyGoingLop)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("ARREAR_EARLY_GOING_LOP");
            entity.Property(e => e.ArrearLateComingLop)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("ARREAR_LATE_COMING_LOP");
            entity.Property(e => e.ArrearOther)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("ARREAR_OTHER");
            entity.Property(e => e.ArrearOvertime)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("ARREAR_OVERTIME");
            entity.Property(e => e.ArrearOvertimeHours)
                .HasColumnType("decimal(9, 2)")
                .HasColumnName("Arrear_Overtime_Hours");
            entity.Property(e => e.ArrearPaidHolidays)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("ARREAR_PAID_HOLIDAYS");
            entity.Property(e => e.BankAccountNo)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("Bank_Account_No");
            entity.Property(e => e.BankBranchCode)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("Bank_Branch_Code");
            entity.Property(e => e.BankName)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("Bank_Name");
            entity.Property(e => e.BasicSalary)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("BASIC_SALARY");
            entity.Property(e => e.BasicSalary2)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("BASIC_SALARY_2");
            entity.Property(e => e.BasicSalaryArrears)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("BASIC_SALARY_ARREARS");
            entity.Property(e => e.Bonus)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("BONUS");
            entity.Property(e => e.Bonus2)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("BONUS_2");
            entity.Property(e => e.BonusArrears)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("BONUS_ARREARS");
            entity.Property(e => e.BonusCtc)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("BONUS_CTC");
            entity.Property(e => e.BonusCurrentFy)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("BONUS_CURRENT_FY");
            entity.Property(e => e.BonusPreviousFy)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("BONUS_PREVIOUS_FY");
            entity.Property(e => e.BonusProvision)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("BONUS_PROVISION");
            entity.Property(e => e.BonusProvision2)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("BONUS_PROVISION_2");
            entity.Property(e => e.CanteenDeduction)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("CANTEEN_DEDUCTION");
            entity.Property(e => e.CanteenDeduction2)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("CANTEEN_DEDUCTION_2");
            entity.Property(e => e.CessForThePeriod)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("CESS_FOR_THE_PERIOD");
            entity.Property(e => e.City)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.ClaimExpensePayment)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("CLAIM_EXPENSE_PAYMENT");
            entity.Property(e => e.ClaimExpensePayment2)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("CLAIM_EXPENSE_PAYMENT_2");
            entity.Property(e => e.ClaimExpensePaymentArrears)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("CLAIM_EXPENSE_PAYMENT_ARREARS");
            entity.Property(e => e.Company)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.CompanyId)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("Company_Id");
            entity.Property(e => e.CompanyProvidentFund)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("COMPANY_PROVIDENT_FUND");
            entity.Property(e => e.CompanyProvidentFundArrear)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("COMPANY_PROVIDENT_FUND_ARREAR");
            entity.Property(e => e.ConfirmationDate).HasColumnName("Confirmation_Date");
            entity.Property(e => e.ConveyanceAllowance)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("CONVEYANCE_ALLOWANCE");
            entity.Property(e => e.ConveyanceAllowance2)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("CONVEYANCE_ALLOWANCE_2");
            entity.Property(e => e.ConveyanceAllowanceArrears)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("CONVEYANCE_ALLOWANCE_ARREARS");
            entity.Property(e => e.CtcTotal)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("CTC_TOTAL");
            entity.Property(e => e.Currency)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.Da)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("DA");
            entity.Property(e => e.Da2)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("DA_2");
            entity.Property(e => e.DaArrears)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("DA_ARREARS");
            entity.Property(e => e.DateOfBirth).HasColumnName("Date_of_Birth");
            entity.Property(e => e.DateOfJoining).HasColumnName("Date_of_Joining");
            entity.Property(e => e.DateOfLeaving).HasColumnName("Date_of_Leaving");
            entity.Property(e => e.DaysInMonth)
                .HasColumnType("decimal(9, 2)")
                .HasColumnName("Days_In_Month");
            entity.Property(e => e.DaysWorked)
                .HasColumnType("decimal(9, 2)")
                .HasColumnName("Days_Worked");
            entity.Property(e => e.Department)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Designation).HasMaxLength(50);
            entity.Property(e => e.DriverReimbursement)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("DRIVER_REIMBURSEMENT");
            entity.Property(e => e.DriverReimbursement2)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("DRIVER_REIMBURSEMENT_2");
            entity.Property(e => e.DriverReimbursementArrears)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("DRIVER_REIMBURSEMENT_ARREARS");
            entity.Property(e => e.EarlyGoingDeduction)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("EARLY_GOING_DEDUCTION");
            entity.Property(e => e.EarlyGoingDeduction2)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("EARLY_GOING_DEDUCTION_2");
            entity.Property(e => e.EarlyGoingDeductionArrears)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("EARLY_GOING_DEDUCTION_ARREARS");
            entity.Property(e => e.EdliAdminCharges)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("EDLI_ADMIN_CHARGES");
            entity.Property(e => e.EdliContribution)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("EDLI_CONTRIBUTION");
            entity.Property(e => e.EducationAllowance)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("EDUCATION_ALLOWANCE");
            entity.Property(e => e.EducationAllowance2)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("EDUCATION_ALLOWANCE_2");
            entity.Property(e => e.EducationAllowanceArrears)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("EDUCATION_ALLOWANCE_ARREARS");
            entity.Property(e => e.EmailId)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("Email_Id");
            entity.Property(e => e.EmpCode)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("Emp_Code");
            entity.Property(e => e.EmployeeEsiCtc)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("EMPLOYEE_ESI_CTC");
            entity.Property(e => e.EmployeePensionScheme)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("EMPLOYEE_PENSION_SCHEME");
            entity.Property(e => e.EmployeePfCtc)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("EMPLOYEE_PF_CTC");
            entity.Property(e => e.EmployeeStateInsurance)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("EMPLOYEE_STATE_INSURANCE");
            entity.Property(e => e.EmployerContributionEsi)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("EMPLOYER_CONTRIBUTION_ESI");
            entity.Property(e => e.EmployerContributionEsiArrears)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("EMPLOYER_CONTRIBUTION_ESI_ARREARS");
            entity.Property(e => e.EmployerEdliCtc)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("EMPLOYER_EDLI_CTC");
            entity.Property(e => e.EmployerEsiCtc)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("EMPLOYER_ESI_CTC");
            entity.Property(e => e.EmployerPfAdminChargesCtc)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("EMPLOYER_PF_ADMIN_CHARGES_CTC");
            entity.Property(e => e.EmployerPfCtc)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("EMPLOYER_PF_CTC");
            entity.Property(e => e.EpsArrear)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("EPS_ARREAR");
            entity.Property(e => e.EpsContributionArrearsManual)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("EPS_CONTRIBUTION_ARREARS_MANUAL");
            entity.Property(e => e.EpsContributionManual)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("EPS_CONTRIBUTION_MANUAL");
            entity.Property(e => e.EsiArrears)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("ESI_ARREARS");
            entity.Property(e => e.EsicEmployeeContributionArrearsManual)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("ESIC_EMPLOYEE_CONTRIBUTION_ARREARS_MANUAL");
            entity.Property(e => e.EsicEmployeeContributionManual)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("ESIC_EMPLOYEE_CONTRIBUTION_MANUAL");
            entity.Property(e => e.EsicNo)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("ESIC_No");
            entity.Property(e => e.ExGratia)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("EX_GRATIA");
            entity.Property(e => e.ExGratia2)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("EX_GRATIA_2");
            entity.Property(e => e.ExGratiaArrears)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("EX_GRATIA_ARREARS");
            entity.Property(e => e.ExgratiaCurrentFy)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("EXGRATIA_CURRENT_FY");
            entity.Property(e => e.ExgratiaPreviousFy)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("EXGRATIA_PREVIOUS_FY");
            entity.Property(e => e.ExgratiaProvision)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("EXGRATIA_PROVISION");
            entity.Property(e => e.ExgratiaProvision2)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("EXGRATIA_PROVISION_2");
            entity.Property(e => e.FatherName)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("Father_Name");
            entity.Property(e => e.FuelReimbursement)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("FUEL_REIMBURSEMENT");
            entity.Property(e => e.FuelReimbursement2)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("FUEL_REIMBURSEMENT_2");
            entity.Property(e => e.FuelReimbursementArrears)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("FUEL_REIMBURSEMENT_ARREARS");
            entity.Property(e => e.Gender)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Grade)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Gratuity)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("GRATUITY");
            entity.Property(e => e.GratuityAmountManual)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("GRATUITY_AMOUNT_MANUAL");
            entity.Property(e => e.GratuityContributionCtc)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("GRATUITY_CONTRIBUTION_CTC");
            entity.Property(e => e.GratuityProvision)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("GRATUITY_PROVISION");
            entity.Property(e => e.GratuityProvision2)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("GRATUITY_PROVISION_2");
            entity.Property(e => e.GrossSalary)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("Gross_Salary");
            entity.Property(e => e.HouseRentAllowance)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("HOUSE_RENT_ALLOWANCE");
            entity.Property(e => e.HouseRentAllowance2)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("HOUSE_RENT_ALLOWANCE_2");
            entity.Property(e => e.HouseRentAllowanceArrears)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("HOUSE_RENT_ALLOWANCE_ARREARS");
            entity.Property(e => e.HraPercentage)
                .HasColumnType("decimal(9, 2)")
                .HasColumnName("HRA_PERCENTAGE");
            entity.Property(e => e.IfscCode)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("IFSC_Code");
            entity.Property(e => e.IncomeTax)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("INCOME_TAX");
            entity.Property(e => e.LastWorkingDate).HasColumnName("Last_Working_Date");
            entity.Property(e => e.LateComingDeduction)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("LATE_COMING_DEDUCTION");
            entity.Property(e => e.LateComingDeduction2)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("LATE_COMING_DEDUCTION_2");
            entity.Property(e => e.LateComingDeductionArrears)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("LATE_COMING_DEDUCTION_ARREARS");
            entity.Property(e => e.LateLop)
                .HasColumnType("decimal(9, 2)")
                .HasColumnName("Late_LOP");
            entity.Property(e => e.LeaveEncashment)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("LEAVE_ENCASHMENT");
            entity.Property(e => e.LeaveEncashment2)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("LEAVE_ENCASHMENT_2");
            entity.Property(e => e.LeaveEncashmentArrears)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("LEAVE_ENCASHMENT_ARREARS");
            entity.Property(e => e.LeaveTravelAllowance)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("LEAVE_TRAVEL_ALLOWANCE");
            entity.Property(e => e.LeaveTravelAllowance2)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("LEAVE_TRAVEL_ALLOWANCE_2");
            entity.Property(e => e.LeaveTravelAllowanceArrears)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("LEAVE_TRAVEL_ALLOWANCE_ARREARS");
            entity.Property(e => e.Location)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Lop)
                .HasColumnType("decimal(9, 2)")
                .HasColumnName("LOP");
            entity.Property(e => e.LtaReimbursement)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("LTA_REIMBURSEMENT");
            entity.Property(e => e.LtaReimbursement2)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("LTA_REIMBURSEMENT_2");
            entity.Property(e => e.LtaReimbursementArrears)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("LTA_REIMBURSEMENT_ARREARS");
            entity.Property(e => e.LwfEmployerContribution)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("LWF_EMPLOYER_CONTRIBUTION");
            entity.Property(e => e.LwfManual)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("LWF_MANUAL");
            entity.Property(e => e.MaritalStatus)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("Marital_Status");
            entity.Property(e => e.MedicalAllowance)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("MEDICAL_ALLOWANCE");
            entity.Property(e => e.MedicalAllowance2)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("MEDICAL_ALLOWANCE_2");
            entity.Property(e => e.MedicalAllowanceArrears)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("MEDICAL_ALLOWANCE_ARREARS");
            entity.Property(e => e.MedicalReimbursement)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("MEDICAL_REIMBURSEMENT");
            entity.Property(e => e.MedicalReimbursement2)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("MEDICAL_REIMBURSEMENT_2");
            entity.Property(e => e.MedicalReimbursementArrears)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("MEDICAL_REIMBURSEMENT_ARREARS");
            entity.Property(e => e.MinimumWage)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("MINIMUM_WAGE");
            entity.Property(e => e.MobileNo)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("Mobile_No");
            entity.Property(e => e.ModeOfPayment)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("Mode_of_Payment");
            entity.Property(e => e.MonthlyGross)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("MONTHLY_GROSS");
            entity.Property(e => e.MpfContributionArrearsManual)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("MPF_CONTRIBUTION_ARREARS_MANUAL");
            entity.Property(e => e.MpfContributionManual)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("MPF_CONTRIBUTION_MANUAL");
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.NetPay)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("Net_Pay");
            entity.Property(e => e.NetPayCtc)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("NET_PAY_CTC");
            entity.Property(e => e.OldCode)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("Old_Code");
            entity.Property(e => e.OtherAllowance)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("OTHER_ALLOWANCE");
            entity.Property(e => e.OtherAllowance2)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("OTHER_ALLOWANCE_2");
            entity.Property(e => e.OtherAllowanceArrears)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("OTHER_ALLOWANCE_ARREARS");
            entity.Property(e => e.OtherDeduction)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("OTHER_DEDUCTION");
            entity.Property(e => e.OtherDeduction2)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("OTHER_DEDUCTION_2");
            entity.Property(e => e.OtherIncome)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("OTHER_INCOME");
            entity.Property(e => e.OtherIncome2)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("OTHER_INCOME_2");
            entity.Property(e => e.OtherIncomeArrears)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("OTHER_INCOME_ARREARS");
            entity.Property(e => e.OvertimeHours)
                .HasColumnType("decimal(9, 2)")
                .HasColumnName("Overtime_Hours");
            entity.Property(e => e.Pan)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("PAN");
            entity.Property(e => e.PfNo)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("PF_No");
            entity.Property(e => e.PostId)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("Post_Id");
            entity.Property(e => e.Pran)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("PRAN");
            entity.Property(e => e.PrevMonthRoundOffRecovery)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("PREV_MONTH_ROUND_OFF_RECOVERY");
            entity.Property(e => e.PrevMonthRoundOffRecovery2)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("PREV_MONTH_ROUND_OFF_RECOVERY_2");
            entity.Property(e => e.ProfTax)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("PROF_TAX");
            entity.Property(e => e.ProfTaxCtc)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("PROF_TAX_CTC");
            entity.Property(e => e.ProfTaxManual)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("PROF_TAX_MANUAL");
            entity.Property(e => e.ProvidentFund)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("PROVIDENT_FUND");
            entity.Property(e => e.ProvidentFundArrear)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("PROVIDENT_FUND_ARREAR");
            entity.Property(e => e.RawtaxForThePeriod)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("RAWTAX_FOR_THE_PERIOD");
            entity.Property(e => e.RetirementDate).HasColumnName("Retirement_Date");
            entity.Property(e => e.RoleId)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("Role_Id");
            entity.Property(e => e.RoundingOff)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("Rounding_Off");
            entity.Property(e => e.SalaryAdvance)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("SALARY_ADVANCE");
            entity.Property(e => e.SalaryAdvance2)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("SALARY_ADVANCE_2");
            entity.Property(e => e.SpecialAllowance)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("SPECIAL_ALLOWANCE");
            entity.Property(e => e.SpecialAllowance2)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("SPECIAL_ALLOWANCE_2");
            entity.Property(e => e.SpecialAllowanceArrears)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("SPECIAL_ALLOWANCE_ARREARS");
            entity.Property(e => e.Status)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.StopPaymentFromDate).HasColumnName("Stop_Payment_FromDate");
            entity.Property(e => e.StopPaymentTillDate).HasColumnName("Stop_Payment_TillDate");
            entity.Property(e => e.SuperannuationId)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("Superannuation_ID");
            entity.Property(e => e.SurchargeForThePeriod)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("SURCHARGE_FOR_THE_PERIOD");
            entity.Property(e => e.TdsManual)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("TDS_MANUAL");
            entity.Property(e => e.Title)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.TotalArrear)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("Total_Arrear");
            entity.Property(e => e.TotalDeduction)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("Total_Deduction");
            entity.Property(e => e.TotalEarning)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("Total_Earning");
            entity.Property(e => e.TransferDate).HasColumnName("Transfer_Date");
            entity.Property(e => e.TravelExpensePayment)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("TRAVEL_EXPENSE_PAYMENT");
            entity.Property(e => e.TravelExpensePayment2)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("TRAVEL_EXPENSE_PAYMENT_2");
            entity.Property(e => e.TravelExpensePaymentArrears)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("TRAVEL_EXPENSE_PAYMENT_ARREARS");
            entity.Property(e => e.UanNo)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("UAN_No");
            entity.Property(e => e.VoluntaryProvidentFund)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("VOLUNTARY_PROVIDENT_FUND");
            entity.Property(e => e.VoluntaryProvidentFundArrear)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("VOLUNTARY_PROVIDENT_FUND_ARREAR");
            entity.Property(e => e.VpfContribution)
                .HasColumnType("decimal(9, 2)")
                .HasColumnName("VPF_CONTRIBUTION");
            entity.Property(e => e.VpfContributionAmount)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("VPF_CONTRIBUTION_AMOUNT");
            entity.Property(e => e.VpfContributionArrearsAmount)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("VPF_CONTRIBUTION_ARREARS_AMOUNT");
            entity.Property(e => e.WorkableDays)
                .HasColumnType("decimal(9, 2)")
                .HasColumnName("Workable_Days");
        });

        modelBuilder.Entity<TmpLeaveBalanceLop>(entity =>
        {
            entity.HasKey(e => e.EmpCode);

            entity.ToTable("Tmp_LeaveBalance_Lop");

            entity.Property(e => e.EmpCode).HasMaxLength(20);
            entity.Property(e => e.Clbalance)
                .HasDefaultValue(0m, "DF_Tmp_LeaveBalance_Lop_CLBalance")
                .HasColumnType("numeric(18, 2)")
                .HasColumnName("CLBalance");
            entity.Property(e => e.Elbalance)
                .HasDefaultValue(0m, "DF_Tmp_LeaveBalance_Lop_ELBalance")
                .HasColumnType("numeric(18, 2)")
                .HasColumnName("ELBalance");
            entity.Property(e => e.Lop)
                .HasDefaultValue(0, "DF_Tmp_LeaveBalance_Lop_LOP")
                .HasColumnName("LOP");
            entity.Property(e => e.Mlbalance)
                .HasDefaultValue(0m, "DF_Tmp_LeaveBalance_Lop_MLBalance")
                .HasColumnType("numeric(18, 2)")
                .HasColumnName("MLBalance");
            entity.Property(e => e.Name).HasMaxLength(100);
            entity.Property(e => e.RoleName).HasMaxLength(50);
        });

        modelBuilder.Entity<WegrowConsolidateEmployee>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Wegrow_Consolidate_Employees");

            entity.Property(e => e.AC2PfAdminCharges).HasColumnName("A_C_2_PF_ADMIN_CHARGES");
            entity.Property(e => e.AadharNo)
                .HasMaxLength(50)
                .HasColumnName("Aadhar_No");
            entity.Property(e => e.AbryBenefits).HasColumnName("ABRY_BENEFITS");
            entity.Property(e => e.AdhocRemark)
                .HasMaxLength(1)
                .HasColumnName("Adhoc_Remark");
            entity.Property(e => e.Area).HasMaxLength(50);
            entity.Property(e => e.ArrearDays).HasColumnName("Arrear_Days");
            entity.Property(e => e.ArrearEarlyGoingLop).HasColumnName("ARREAR_EARLY_GOING_LOP");
            entity.Property(e => e.ArrearLateComingLop).HasColumnName("ARREAR_LATE_COMING_LOP");
            entity.Property(e => e.ArrearOther).HasColumnName("ARREAR_OTHER");
            entity.Property(e => e.ArrearOvertime).HasColumnName("ARREAR_OVERTIME");
            entity.Property(e => e.ArrearOvertimeHours).HasColumnName("Arrear_Overtime_Hours");
            entity.Property(e => e.ArrearPaidHolidays).HasColumnName("ARREAR_PAID_HOLIDAYS");
            entity.Property(e => e.BankAccountNo).HasColumnName("Bank_Account_No");
            entity.Property(e => e.BankBranchCode)
                .HasMaxLength(50)
                .HasColumnName("Bank_Branch_Code");
            entity.Property(e => e.BankName)
                .HasMaxLength(50)
                .HasColumnName("Bank_Name");
            entity.Property(e => e.BasicSalary).HasColumnName("BASIC_SALARY");
            entity.Property(e => e.BasicSalary2).HasColumnName("BASIC_SALARY2");
            entity.Property(e => e.BasicSalaryArrears).HasColumnName("BASIC_SALARY_ARREARS");
            entity.Property(e => e.Bonus)
                .HasMaxLength(1)
                .HasColumnName("BONUS");
            entity.Property(e => e.Bonus2).HasColumnName("BONUS2");
            entity.Property(e => e.BonusArrears).HasColumnName("BONUS_ARREARS");
            entity.Property(e => e.BonusCtc).HasColumnName("BONUS_CTC");
            entity.Property(e => e.BonusCurrentFy).HasColumnName("BONUS_CURRENT_FY");
            entity.Property(e => e.BonusPreviousFy).HasColumnName("BONUS_PREVIOUS_FY");
            entity.Property(e => e.BonusProvision)
                .HasMaxLength(1)
                .HasColumnName("BONUS_PROVISION");
            entity.Property(e => e.BonusProvision2).HasColumnName("BONUS_PROVISION2");
            entity.Property(e => e.CanteenDeduction)
                .HasMaxLength(1)
                .HasColumnName("CANTEEN_DEDUCTION");
            entity.Property(e => e.CanteenDeduction2).HasColumnName("CANTEEN_DEDUCTION2");
            entity.Property(e => e.CessForThePeriod).HasColumnName("CESS_FOR_THE_PERIOD");
            entity.Property(e => e.City).HasMaxLength(50);
            entity.Property(e => e.ClaimExpensePayment)
                .HasMaxLength(1)
                .HasColumnName("CLAIM_EXPENSE_PAYMENT");
            entity.Property(e => e.ClaimExpensePayment2).HasColumnName("CLAIM_EXPENSE_PAYMENT2");
            entity.Property(e => e.ClaimExpensePaymentArrears).HasColumnName("CLAIM_EXPENSE_PAYMENT_ARREARS");
            entity.Property(e => e.Company).HasMaxLength(50);
            entity.Property(e => e.Company2).HasMaxLength(50);
            entity.Property(e => e.CompanyProvidentFund).HasColumnName("COMPANY_PROVIDENT_FUND");
            entity.Property(e => e.CompanyProvidentFundArrear).HasColumnName("COMPANY_PROVIDENT_FUND_ARREAR");
            entity.Property(e => e.ConfirmationDate).HasColumnName("Confirmation_Date");
            entity.Property(e => e.ConveyanceAllowance).HasColumnName("CONVEYANCE_ALLOWANCE");
            entity.Property(e => e.ConveyanceAllowance2).HasColumnName("CONVEYANCE_ALLOWANCE2");
            entity.Property(e => e.ConveyanceAllowanceArrears).HasColumnName("CONVEYANCE_ALLOWANCE_ARREARS");
            entity.Property(e => e.CtcTotal).HasColumnName("CTC_TOTAL");
            entity.Property(e => e.Currency).HasMaxLength(50);
            entity.Property(e => e.Da)
                .HasMaxLength(1)
                .HasColumnName("DA");
            entity.Property(e => e.Da2).HasColumnName("DA2");
            entity.Property(e => e.DaArrears).HasColumnName("DA_ARREARS");
            entity.Property(e => e.DateOfBirth).HasColumnName("Date_of_Birth");
            entity.Property(e => e.DateOfJoining).HasColumnName("Date_of_Joining");
            entity.Property(e => e.DateOfLeaving).HasColumnName("Date_of_Leaving");
            entity.Property(e => e.DaysInMonth).HasColumnName("Days_In_Month");
            entity.Property(e => e.DaysWorked).HasColumnName("Days_Worked");
            entity.Property(e => e.Department).HasMaxLength(50);
            entity.Property(e => e.Designation).HasMaxLength(50);
            entity.Property(e => e.DriverReimbursement)
                .HasMaxLength(1)
                .HasColumnName("DRIVER_REIMBURSEMENT");
            entity.Property(e => e.DriverReimbursement2).HasColumnName("DRIVER_REIMBURSEMENT2");
            entity.Property(e => e.DriverReimbursementArrears).HasColumnName("DRIVER_REIMBURSEMENT_ARREARS");
            entity.Property(e => e.EarlyGoingDeduction)
                .HasMaxLength(1)
                .HasColumnName("EARLY_GOING_DEDUCTION");
            entity.Property(e => e.EarlyGoingDeduction2).HasColumnName("EARLY_GOING_DEDUCTION2");
            entity.Property(e => e.EarlyGoingDeductionArrears).HasColumnName("EARLY_GOING_DEDUCTION_ARREARS");
            entity.Property(e => e.EdliAdminCharges).HasColumnName("EDLI_ADMIN_CHARGES");
            entity.Property(e => e.EdliContribution).HasColumnName("EDLI_CONTRIBUTION");
            entity.Property(e => e.EducationAllowance)
                .HasMaxLength(1)
                .HasColumnName("EDUCATION_ALLOWANCE");
            entity.Property(e => e.EducationAllowance2).HasColumnName("EDUCATION_ALLOWANCE2");
            entity.Property(e => e.EducationAllowanceArrears).HasColumnName("EDUCATION_ALLOWANCE_ARREARS");
            entity.Property(e => e.EmailId)
                .HasMaxLength(50)
                .HasColumnName("Email_Id");
            entity.Property(e => e.EmpCode)
                .HasMaxLength(50)
                .HasColumnName("Emp_Code");
            entity.Property(e => e.EmployeeEsiCtc).HasColumnName("EMPLOYEE_ESI_CTC");
            entity.Property(e => e.EmployeePensionScheme).HasColumnName("EMPLOYEE_PENSION_SCHEME");
            entity.Property(e => e.EmployeePfCtc).HasColumnName("EMPLOYEE_PF_CTC");
            entity.Property(e => e.EmployeeStateInsurance).HasColumnName("EMPLOYEE_STATE_INSURANCE");
            entity.Property(e => e.EmployerContributionEsi).HasColumnName("EMPLOYER_CONTRIBUTION_ESI");
            entity.Property(e => e.EmployerContributionEsiArrears).HasColumnName("EMPLOYER_CONTRIBUTION_ESI_ARREARS");
            entity.Property(e => e.EmployerEdliCtc).HasColumnName("EMPLOYER_EDLI_CTC");
            entity.Property(e => e.EmployerEsiCtc).HasColumnName("EMPLOYER_ESI_CTC");
            entity.Property(e => e.EmployerPfAdminChargesCtc).HasColumnName("EMPLOYER_PF_ADMIN_CHARGES_CTC");
            entity.Property(e => e.EmployerPfCtc).HasColumnName("EMPLOYER_PF_CTC");
            entity.Property(e => e.EpsArrear).HasColumnName("EPS_ARREAR");
            entity.Property(e => e.EpsContributionArrearsManual).HasColumnName("EPS_CONTRIBUTION_ARREARS_MANUAL");
            entity.Property(e => e.EpsContributionManual)
                .HasMaxLength(1)
                .HasColumnName("EPS_CONTRIBUTION_MANUAL");
            entity.Property(e => e.EsiArrears).HasColumnName("ESI_ARREARS");
            entity.Property(e => e.EsicEmployeeContributionArrearsManual)
                .HasMaxLength(1)
                .HasColumnName("ESIC_EMPLOYEE_CONTRIBUTION_ARREARS_MANUAL");
            entity.Property(e => e.EsicEmployeeContributionManual)
                .HasMaxLength(1)
                .HasColumnName("ESIC_EMPLOYEE_CONTRIBUTION_MANUAL");
            entity.Property(e => e.EsicNo).HasColumnName("ESIC_No");
            entity.Property(e => e.ExGratia)
                .HasMaxLength(1)
                .HasColumnName("EX_GRATIA");
            entity.Property(e => e.ExGratia2).HasColumnName("EX_GRATIA2");
            entity.Property(e => e.ExGratiaArrears).HasColumnName("EX_GRATIA_ARREARS");
            entity.Property(e => e.ExgratiaCurrentFy).HasColumnName("EXGRATIA_CURRENT_FY");
            entity.Property(e => e.ExgratiaPreviousFy).HasColumnName("EXGRATIA_PREVIOUS_FY");
            entity.Property(e => e.ExgratiaProvision)
                .HasMaxLength(1)
                .HasColumnName("EXGRATIA_PROVISION");
            entity.Property(e => e.FatherName)
                .HasMaxLength(50)
                .HasColumnName("Father_Name");
            entity.Property(e => e.FuelReimbursement)
                .HasMaxLength(1)
                .HasColumnName("FUEL_REIMBURSEMENT");
            entity.Property(e => e.FuelReimbursement2).HasColumnName("FUEL_REIMBURSEMENT2");
            entity.Property(e => e.FuelReimbursementArrears).HasColumnName("FUEL_REIMBURSEMENT_ARREARS");
            entity.Property(e => e.FullDays)
                .HasMaxLength(1)
                .HasColumnName("Full_Days");
            entity.Property(e => e.Gender).HasMaxLength(50);
            entity.Property(e => e.Grade).HasMaxLength(50);
            entity.Property(e => e.Gratuity).HasColumnName("GRATUITY");
            entity.Property(e => e.GratuityAmountManual)
                .HasMaxLength(1)
                .HasColumnName("GRATUITY_AMOUNT_MANUAL");
            entity.Property(e => e.GratuityContributionCtc).HasColumnName("GRATUITY_CONTRIBUTION_CTC");
            entity.Property(e => e.GratuityProvision)
                .HasMaxLength(1)
                .HasColumnName("GRATUITY_PROVISION");
            entity.Property(e => e.GrossSalary).HasColumnName("Gross_Salary");
            entity.Property(e => e.HalfDays)
                .HasMaxLength(1)
                .HasColumnName("Half_Days");
            entity.Property(e => e.HolidaysArrears).HasColumnName("Holidays_Arrears");
            entity.Property(e => e.HouseRentAllowance).HasColumnName("HOUSE_RENT_ALLOWANCE");
            entity.Property(e => e.HouseRentAllowance2).HasColumnName("HOUSE_RENT_ALLOWANCE2");
            entity.Property(e => e.HouseRentAllowanceArrears).HasColumnName("HOUSE_RENT_ALLOWANCE_ARREARS");
            entity.Property(e => e.HraPercentage)
                .HasMaxLength(1)
                .HasColumnName("HRA_PERCENTAGE");
            entity.Property(e => e.IfscCode)
                .HasMaxLength(50)
                .HasColumnName("IFSC_Code");
            entity.Property(e => e.IncomeTax).HasColumnName("INCOME_TAX");
            entity.Property(e => e.LastWorkingDate).HasColumnName("Last_Working_Date");
            entity.Property(e => e.LateComingDeduction)
                .HasMaxLength(1)
                .HasColumnName("LATE_COMING_DEDUCTION");
            entity.Property(e => e.LateComingDeduction2).HasColumnName("LATE_COMING_DEDUCTION2");
            entity.Property(e => e.LateComingDeductionArrears).HasColumnName("LATE_COMING_DEDUCTION_ARREARS");
            entity.Property(e => e.LateLop).HasColumnName("Late_LOP");
            entity.Property(e => e.LeaveEncashment)
                .HasMaxLength(1)
                .HasColumnName("LEAVE_ENCASHMENT");
            entity.Property(e => e.LeaveEncashment2).HasColumnName("LEAVE_ENCASHMENT2");
            entity.Property(e => e.LeaveEncashmentArrears).HasColumnName("LEAVE_ENCASHMENT_ARREARS");
            entity.Property(e => e.LeaveTravelAllowance)
                .HasMaxLength(1)
                .HasColumnName("LEAVE_TRAVEL_ALLOWANCE");
            entity.Property(e => e.LeaveTravelAllowance2).HasColumnName("LEAVE_TRAVEL_ALLOWANCE2");
            entity.Property(e => e.LeaveTravelAllowanceArrears).HasColumnName("LEAVE_TRAVEL_ALLOWANCE_ARREARS");
            entity.Property(e => e.Location).HasMaxLength(50);
            entity.Property(e => e.Location2).HasMaxLength(50);
            entity.Property(e => e.Lop).HasColumnName("LOP");
            entity.Property(e => e.LtaReimbursement)
                .HasMaxLength(1)
                .HasColumnName("LTA_REIMBURSEMENT");
            entity.Property(e => e.LtaReimbursement2).HasColumnName("LTA_REIMBURSEMENT2");
            entity.Property(e => e.LtaReimbursementArrears).HasColumnName("LTA_REIMBURSEMENT_ARREARS");
            entity.Property(e => e.LwfManual)
                .HasMaxLength(1)
                .HasColumnName("LWF_MANUAL");
            entity.Property(e => e.MaritalStatus)
                .HasMaxLength(50)
                .HasColumnName("Marital_Status");
            entity.Property(e => e.MedicalAllowance).HasColumnName("MEDICAL_ALLOWANCE");
            entity.Property(e => e.MedicalAllowance2).HasColumnName("MEDICAL_ALLOWANCE2");
            entity.Property(e => e.MedicalAllowanceArrears).HasColumnName("MEDICAL_ALLOWANCE_ARREARS");
            entity.Property(e => e.MedicalReimbursement)
                .HasMaxLength(1)
                .HasColumnName("MEDICAL_REIMBURSEMENT");
            entity.Property(e => e.MedicalReimbursement2).HasColumnName("MEDICAL_REIMBURSEMENT2");
            entity.Property(e => e.MedicalReimbursementArrears).HasColumnName("MEDICAL_REIMBURSEMENT_ARREARS");
            entity.Property(e => e.MinimumWage)
                .HasMaxLength(1)
                .HasColumnName("MINIMUM_WAGE");
            entity.Property(e => e.MobileNo).HasColumnName("Mobile_No");
            entity.Property(e => e.ModeOfPayment)
                .HasMaxLength(50)
                .HasColumnName("Mode_of_Payment");
            entity.Property(e => e.MonthlyGross).HasColumnName("MONTHLY_GROSS");
            entity.Property(e => e.MpfContributionArrearsManual)
                .HasMaxLength(1)
                .HasColumnName("MPF_CONTRIBUTION_ARREARS_MANUAL");
            entity.Property(e => e.MpfContributionManual)
                .HasMaxLength(1)
                .HasColumnName("MPF_CONTRIBUTION_MANUAL");
            entity.Property(e => e.Name).HasMaxLength(50);
            entity.Property(e => e.NetPay).HasColumnName("Net_Pay");
            entity.Property(e => e.NetPayCtc).HasColumnName("NET_PAY_CTC");
            entity.Property(e => e.OldCode)
                .HasMaxLength(50)
                .HasColumnName("Old_Code");
            entity.Property(e => e.OtherAllowance).HasColumnName("OTHER_ALLOWANCE");
            entity.Property(e => e.OtherAllowance2).HasColumnName("OTHER_ALLOWANCE2");
            entity.Property(e => e.OtherAllowanceArrears).HasColumnName("OTHER_ALLOWANCE_ARREARS");
            entity.Property(e => e.OtherDeduction)
                .HasMaxLength(1)
                .HasColumnName("OTHER_DEDUCTION");
            entity.Property(e => e.OtherDeduction2).HasColumnName("OTHER_DEDUCTION2");
            entity.Property(e => e.OtherIncome)
                .HasMaxLength(1)
                .HasColumnName("OTHER_INCOME");
            entity.Property(e => e.OtherIncome2).HasColumnName("OTHER_INCOME2");
            entity.Property(e => e.OtherIncomeArrears).HasColumnName("OTHER_INCOME_ARREARS");
            entity.Property(e => e.OvertimeHours).HasColumnName("Overtime_Hours");
            entity.Property(e => e.Pan)
                .HasMaxLength(50)
                .HasColumnName("PAN");
            entity.Property(e => e.PfNo)
                .HasMaxLength(50)
                .HasColumnName("PF_No");
            entity.Property(e => e.Pran)
                .HasMaxLength(1)
                .HasColumnName("PRAN");
            entity.Property(e => e.PresentDays).HasColumnName("Present_Days");
            entity.Property(e => e.PrevMonthRoundOffRecovery)
                .HasMaxLength(1)
                .HasColumnName("PREV_MONTH_ROUND_OFF_RECOVERY");
            entity.Property(e => e.PrevMonthRoundOffRecovery2).HasColumnName("PREV_MONTH_ROUND_OFF_RECOVERY2");
            entity.Property(e => e.ProfTax).HasColumnName("PROF_TAX");
            entity.Property(e => e.ProfTaxCtc).HasColumnName("PROF_TAX_CTC");
            entity.Property(e => e.ProfTaxManual)
                .HasMaxLength(1)
                .HasColumnName("PROF_TAX_MANUAL");
            entity.Property(e => e.ProvidentFund).HasColumnName("PROVIDENT_FUND");
            entity.Property(e => e.ProvidentFundArrear).HasColumnName("PROVIDENT_FUND_ARREAR");
            entity.Property(e => e.RawtaxForThePeriod).HasColumnName("RAWTAX_FOR_THE_PERIOD");
            entity.Property(e => e.RetirementDate).HasColumnName("Retirement_Date");
            entity.Property(e => e.RoundingOff).HasColumnName("Rounding_Off");
            entity.Property(e => e.SalaryAdvance)
                .HasMaxLength(1)
                .HasColumnName("SALARY_ADVANCE");
            entity.Property(e => e.SalaryAdvance2).HasColumnName("SALARY_ADVANCE2");
            entity.Property(e => e.SpecialAllowance)
                .HasMaxLength(1)
                .HasColumnName("SPECIAL_ALLOWANCE");
            entity.Property(e => e.SpecialAllowance2).HasColumnName("SPECIAL_ALLOWANCE2");
            entity.Property(e => e.SpecialAllowanceArrears).HasColumnName("SPECIAL_ALLOWANCE_ARREARS");
            entity.Property(e => e.Status).HasMaxLength(50);
            entity.Property(e => e.StopPaymentFromDate)
                .HasMaxLength(1)
                .HasColumnName("Stop_Payment_FromDate");
            entity.Property(e => e.StopPaymentTillDate)
                .HasMaxLength(1)
                .HasColumnName("Stop_Payment_TillDate");
            entity.Property(e => e.SuperannuationId)
                .HasMaxLength(1)
                .HasColumnName("Superannuation_ID");
            entity.Property(e => e.TdsManual)
                .HasMaxLength(1)
                .HasColumnName("TDS_MANUAL");
            entity.Property(e => e.Title).HasMaxLength(50);
            entity.Property(e => e.TotalArrear).HasColumnName("Total_Arrear");
            entity.Property(e => e.TotalDeduction).HasColumnName("Total_Deduction");
            entity.Property(e => e.TotalEarning).HasColumnName("Total_Earning");
            entity.Property(e => e.TransferDate)
                .HasMaxLength(1)
                .HasColumnName("Transfer_Date");
            entity.Property(e => e.TravelExpensePayment)
                .HasMaxLength(1)
                .HasColumnName("TRAVEL_EXPENSE_PAYMENT");
            entity.Property(e => e.TravelExpensePayment2).HasColumnName("TRAVEL_EXPENSE_PAYMENT2");
            entity.Property(e => e.TravelExpensePaymentArrears).HasColumnName("TRAVEL_EXPENSE_PAYMENT_ARREARS");
            entity.Property(e => e.UanNo).HasColumnName("UAN_No");
            entity.Property(e => e.VoluntaryProvidentFund).HasColumnName("VOLUNTARY_PROVIDENT_FUND");
            entity.Property(e => e.VoluntaryProvidentFundArrear).HasColumnName("VOLUNTARY_PROVIDENT_FUND_ARREAR");
            entity.Property(e => e.VpfContribution)
                .HasMaxLength(1)
                .HasColumnName("VPF_CONTRIBUTION");
            entity.Property(e => e.VpfContributionAmount)
                .HasMaxLength(1)
                .HasColumnName("VPF_CONTRIBUTION_AMOUNT");
            entity.Property(e => e.VpfContributionArrearsAmount)
                .HasMaxLength(1)
                .HasColumnName("VPF_CONTRIBUTION_ARREARS_AMOUNT");
            entity.Property(e => e.WorkableDays).HasColumnName("Workable_Days");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
