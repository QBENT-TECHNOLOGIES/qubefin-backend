using Microsoft.EntityFrameworkCore;
using QubeFin.Persistence;

namespace QubeFin.Global.Persistence.Repositories;

public sealed record MobileOtpRow(Guid Id, string OtpHash, int AttemptCount, DateTime GenerationDateTime, DateTime ExpirationDateTime);

public interface IMobileOtpRepository
{
    // How many OTHER members already have this mobile number
    Task<int> CountOtherMembersWithMobileAsync(Guid memberId, string mobileNo, CancellationToken cancellationToken);
    // The newest OTP of the member for this number that is not verified yet
    Task<MobileOtpRow?> GetLatestPendingAsync(Guid memberId, string mobileNo, CancellationToken cancellationToken);
    Task AddAsync(Guid id, Guid memberId, string mobileNo, string otpHash, DateTime generatedOn, DateTime expiresOn, CancellationToken cancellationToken);
    Task AddAttemptAsync(Guid id, CancellationToken cancellationToken);
    Task MarkVerifiedAsync(Guid id, CancellationToken cancellationToken);
}

// [Global].[Tbl_MemberMobileOtp] (Docs/Sms/Tbl_MemberMobileOtp.sql) is read and written with SQL, so no entity is needed.
public class MobileOtpRepository(QubeFinDataContext context) : IMobileOtpRepository
{
    // Shape of the row read back
    private sealed class OtpRow
    {
        public Guid Id { get; set; }
        public string OtpHash { get; set; } = string.Empty;
        public int AttemptCount { get; set; }
        public DateTime GenerationDateTime { get; set; }
        public DateTime ExpirationDateTime { get; set; }
    }

    public async Task<int> CountOtherMembersWithMobileAsync(Guid memberId, string mobileNo, CancellationToken cancellationToken) =>
        await context.TblMembers.AsNoTracking().CountAsync(m => m.Id != memberId && m.MobileNo == mobileNo, cancellationToken);

    public async Task<MobileOtpRow?> GetLatestPendingAsync(Guid memberId, string mobileNo, CancellationToken cancellationToken)
    {
        var row = (await context.Database
            .SqlQuery<OtpRow>($"SELECT TOP 1 Id, OtpHash, AttemptCount, GenerationDateTime, ExpirationDateTime FROM [Global].[Tbl_MemberMobileOtp] WHERE MemberId = {memberId} AND MobileNo = {mobileNo} AND IsVerified = 0 ORDER BY GenerationDateTime DESC")
            .ToListAsync(cancellationToken))
            .FirstOrDefault();
        return row is null ? null : new MobileOtpRow(row.Id, row.OtpHash, row.AttemptCount, row.GenerationDateTime, row.ExpirationDateTime);
    }

    public async Task AddAsync(Guid id, Guid memberId, string mobileNo, string otpHash, DateTime generatedOn, DateTime expiresOn, CancellationToken cancellationToken) =>
        await context.Database.ExecuteSqlInterpolatedAsync(
            $"INSERT INTO [Global].[Tbl_MemberMobileOtp] (Id, MemberId, MobileNo, OtpHash, IsVerified, AttemptCount, GenerationDateTime, ExpirationDateTime) VALUES ({id}, {memberId}, {mobileNo}, {otpHash}, 0, 0, {generatedOn}, {expiresOn})",
            cancellationToken);

    public async Task AddAttemptAsync(Guid id, CancellationToken cancellationToken) =>
        await context.Database.ExecuteSqlInterpolatedAsync(
            $"UPDATE [Global].[Tbl_MemberMobileOtp] SET AttemptCount = AttemptCount + 1 WHERE Id = {id}", cancellationToken);

    public async Task MarkVerifiedAsync(Guid id, CancellationToken cancellationToken) =>
        await context.Database.ExecuteSqlInterpolatedAsync(
            $"UPDATE [Global].[Tbl_MemberMobileOtp] SET IsVerified = 1 WHERE Id = {id}", cancellationToken);
}
