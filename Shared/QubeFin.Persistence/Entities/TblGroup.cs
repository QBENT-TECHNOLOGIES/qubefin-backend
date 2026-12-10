using System;
using System.Collections.Generic;
using NetTopologySuite.Geometries;

namespace QubeFin.Persistence.Entities;

public partial class TblGroup
{
    public Guid Id { get; set; }

    public int? BranchCode { get; set; }

    public string? Code { get; set; }

    public int CodeVal { get; set; }

    public string Name { get; set; } = null!;

    public int CollectionDay { get; set; }

    public TimeOnly CollectionTime { get; set; }

    public DateOnly? BiweeklyStartDate { get; set; }

    public DateOnly FormationDate { get; set; }

    public string MobileNo { get; set; } = null!;

    public Guid AdministrativeUnitId { get; set; }

    public string? PinCode { get; set; }

    public string? Address { get; set; }

    public Geometry? Location { get; set; }

    public string? LandMark { get; set; }

    public string? PhotoScan { get; set; }

    public bool IsApproved { get; set; }

    public string? CurrentStatus { get; set; }

    public Guid? VerifiedBy { get; set; }

    public DateTime? VerifiedOn { get; set; }

    public string? VerifiedRemarks { get; set; }

    public Guid? DesignationId { get; set; }

    public Guid CreatedBy { get; set; }

    public DateTime CreatedOn { get; set; }

    public Guid? LastModifiedBy { get; set; }

    public DateTime? LastModifiedOn { get; set; }

    public Guid? SurveyId { get; set; }

    public string? SittingPlace { get; set; }

    public string? PoliceStation { get; set; }

    public string? PostOffice { get; set; }

    public virtual TblAdministrativeUnit AdministrativeUnit { get; set; } = null!;

    public virtual TblDesignation? Designation { get; set; }

    public virtual TblSurvey? Survey { get; set; }

    public virtual ICollection<TblGroupBorrower> TblGroupBorrowers { get; set; } = new List<TblGroupBorrower>();

    public virtual ICollection<TblLoanApplication> TblLoanApplications { get; set; } = new List<TblLoanApplication>();

    public virtual ICollection<TblMemberTransfer> TblMemberTransfers { get; set; } = new List<TblMemberTransfer>();

    public virtual ICollection<TblMember> TblMembers { get; set; } = new List<TblMember>();
}
