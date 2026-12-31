using Microsoft.EntityFrameworkCore;
using QubeFin.Persistence;
using QubeFin.Persistence.Entities;
using QubeFin.Persistence.Models.External;
using QubeFin.Persistence.Models.Loan;

namespace QubeFin.External.Persistence.Repositories;

// What is sent to the credit bureau about a member. StateName is the state of the permanent address ("West Bengal").
public record MemberCreditInput(
    Guid MemberId,
    string Code,
    string FirstName,
    string? MiddleName,
    string? LastName,
    DateOnly? DateOfBirth,
    string? MobileNo,
    string? PanNo,
    string? FamilyMemberName,
    string? AddressLine,
    string? StateName,
    string? PinCode);

public interface ICreditBureauRepository
{
    Task<MemberCreditInput?> GetMemberInputAsync(Guid memberId, CancellationToken cancellationToken = default);
    // The bureau's id in TblCreditOrganization; the row is added when it does not exist yet.
    Task<Guid> GetOrCreateOrganizationAsync(string name, Guid userId, CancellationToken cancellationToken = default);
    // Stores the report (the PDF goes to file storage first) and links it to the member's loan application:
    // loanApplicationId when given, else the member's latest application.
    Task SaveReportAsync(TblCreditBureauReport report, byte[]? pdf, Guid? loanApplicationId, CancellationToken cancellationToken = default);
    Task<CreditCheckResult?> GetLatestReportAsync(Guid memberId, CancellationToken cancellationToken = default);
    Task<BreResult?> GetBreResultAsync(Guid memberId, CancellationToken cancellationToken = default);
}

public class CreditBureauRepository(QubeFinDataContext context, IAwsFileStorage files) : ICreditBureauRepository
{
    public const string PdfFolder = "CreditReports";

    public async Task<MemberCreditInput?> GetMemberInputAsync(Guid memberId, CancellationToken cancellationToken = default)
    {
        var member = await context.TblMembers.AsNoTracking().FirstOrDefaultAsync(m => m.Id == memberId, cancellationToken);
        if (member is null) return null;

        var address = await context.TblMemberAddresses.AsNoTracking()
            .Where(a => a.MemberId == memberId)
            .OrderByDescending(a => a.IsDefault).ThenBy(a => a.Sequence)
            .FirstOrDefaultAsync(cancellationToken);

        var line = address is null ? null : string.Join(", ",
            new[] { address.ParmanentHouseNo, address.ParmanentStreetName, address.ParmanentPostOffice, address.ParmanentCity }.Where(p => !string.IsNullOrWhiteSpace(p)));

        return new MemberCreditInput(member.Id, member.Code ?? member.Id.ToString("N")[..10], member.FirstName, member.MiddleName, member.LastName,
            member.DateOfBirth, member.MobileNo, member.PanNo,
            !string.IsNullOrWhiteSpace(member.GuardianName) ? member.GuardianName : member.SpouseName,
            string.IsNullOrWhiteSpace(line) ? null : line,
            address is null ? null : await FindStateNameAsync(address.ParmanentAdministrativeUnitId, cancellationToken),
            address?.ParmanentPinCode);
    }

    // The administrative unit is a district / block / village etc.: walk up until a unit whose type is "State".
    private async Task<string?> FindStateNameAsync(Guid unitId, CancellationToken cancellationToken)
    {
        Guid? current = unitId;
        for (var depth = 0; current is not null && depth < 8; depth++)
        {
            var unit = await context.TblAdministrativeUnits.AsNoTracking()
                .Where(u => u.Id == current)
                .Select(u => new { u.Name, u.ParentId, TypeName = context.TblAdministrativeUnitTypes.Where(t => t.Id == u.AdministrativeUnitTypeId).Select(t => t.Name).FirstOrDefault() })
                .FirstOrDefaultAsync(cancellationToken);
            if (unit is null) return null;
            if (unit.TypeName is not null && unit.TypeName.Contains("state", StringComparison.OrdinalIgnoreCase)) return unit.Name;
            current = unit.ParentId;
        }
        return null;
    }

    public async Task<Guid> GetOrCreateOrganizationAsync(string name, Guid userId, CancellationToken cancellationToken = default)
    {
        var existing = await context.TblCreditOrganizations.FirstOrDefaultAsync(o => o.Name == name, cancellationToken);
        if (existing is not null) return existing.Id;

        var organization = new TblCreditOrganization { Id = Guid.NewGuid(), Name = name, IsActive = true, CreatedBy = userId, CreatedOn = DateTime.Now };
        context.TblCreditOrganizations.Add(organization);
        await context.SaveChangesAsync(cancellationToken);
        return organization.Id;
    }

    public async Task SaveReportAsync(TblCreditBureauReport report, byte[]? pdf, Guid? loanApplicationId, CancellationToken cancellationToken = default)
    {
        if (pdf is { Length: > 0 })
        {
            using var stream = new MemoryStream(pdf);
            report.ReportPdfFileName = await files.UploadAsync(stream, $"CreditReport_{report.ReportOrderNumber ?? report.Id.ToString("N")}.pdf", PdfFolder, cancellationToken);
        }

        context.TblCreditBureauReports.Add(report);

        var application = await context.TblLoanApplications
            .Where(a => a.BorrowerId == report.MemberId && !a.IsCancelled && (loanApplicationId == null || a.Id == loanApplicationId))
            .OrderByDescending(a => a.ApplicationDate)
            .FirstOrDefaultAsync(cancellationToken);
        if (application is not null) application.BorrowerCreditDataId = report.Id;

        try
        {
            await context.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException ex)
        {
            // the generic EF message hides the real cause (column too long, required value missing ...), so surface it
            throw new InvalidOperationException("Could not save the credit report: " + (ex.GetBaseException().Message), ex);
        }
    }

    public Task<CreditCheckResult?> GetLatestReportAsync(Guid memberId, CancellationToken cancellationToken = default) =>
        context.SP_GetCreditCheck(memberId, cancellationToken);

    public Task<BreResult?> GetBreResultAsync(Guid memberId, CancellationToken cancellationToken = default) =>
        context.SP_GetBreResult(memberId, cancellationToken);
}
