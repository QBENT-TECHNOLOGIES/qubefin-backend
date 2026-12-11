using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using QubeFin.Persistence;
using QubeFin.Persistence.Entities;
using QubeFin.Persistence.Mappers.App;
using QubeFin.Persistence.Models.App;

namespace QubeFin.Auth.Persistence.Repositories;

public interface IAuthRepository
{
    Task<User?> ValidateLoginAsync(string userName, string password);
    Task CreateUserSessionAsync(UserSession userSession);
    Task<UserSession?> GetUserSessionByTokenAsync(string sessionToken);
    //Task<UserSession?> GetUserSessionByUserIdAsync(UserId userId);
    Task<User?> GetUserBySessionTokenAsync(string sessionToken);
    Task<List<string>> GetPermissionsAsync(Guid userId);
    void UpdateSession(UserSession userSession);
    Task<bool?> ValidateDevice(Guid UserId, string DeviceId);
    Task<string?> DeviceTagUsername(Guid UserId, string DeviceId);
    void RegisterDevice(UserDevice userDevice);
    Task<TblUser?> GetUserByUserNameAsync(string userName);
    Task CloseActiveSessionsAsync(Guid userId, bool isMobile, CancellationToken cancellationToken = default);
}

public class AuthRepository(QubeFinDataContext context) : IAuthRepository
{
    public Task CreateUserSessionAsync(UserSession userSession)
    {
        context.TblUserSessions.Add(userSession.ToEntity());
        return Task.CompletedTask;
    }

    public async Task<List<string>> GetPermissionsAsync(Guid userId)
    {
        var userEntity = await context.TblUsers.AsNoTracking()
            .Where(m => m.Id == userId).FirstOrDefaultAsync();

        if (userEntity == null)
        {
            return [];
        }
        if (userEntity.IsSuperAdmin)
        {
            return await context.TblRoleMenuPermissions
                .AsNoTracking()
                .Select(m => m.AccessClaimToken)
                .Distinct()
                .ToListAsync();
        }

        var employeeEntity = await context
            .TblEmployees.AsNoTracking()
            .FirstOrDefaultAsync(m => m.Id == userEntity.EmployeeId);

        if (employeeEntity == null)
        {
            return [];
        }

        var roleEntity = await context.TblEmployeeDesignations
            .AsNoTracking()
            .Where(m => m.EmployeeId == userEntity.EmployeeId && m.EffectiveTo == null)
            .FirstOrDefaultAsync();

        if (roleEntity == null)
        {
            return [];
        }

        return await context.TblRoleMenuPermissions
            .AsNoTracking()
            //.Where(m => m.RoleId == roleEntity.Id)
            .Select(m => m.AccessClaimToken)
            .Distinct()
            .ToListAsync();
    }

    public async Task<User?> GetUserBySessionTokenAsync(string sessionToken)
    {
        var userSessionEntity = await context
            .TblUserSessions
            .AsNoTracking()
            .Where(m => m.SessionToken.Equals(sessionToken))
            .FirstOrDefaultAsync();

        if (userSessionEntity is null)
        {
            return null;
        }

        var userEntity = await context
            .TblUsers
            .Include(m => m.Employee)
            .AsNoTracking()
            .Where(m => m.Id == userSessionEntity.UserId)
            .FirstOrDefaultAsync();

        if (userEntity is null)
        {
            return null;
        }

        return userEntity.ToDomain();
    }

    public async Task<UserSession?> GetUserSessionByTokenAsync(string sessionToken)
    {
        var userSessionEntity = await context.TblUserSessions
            .AsNoTracking()
            .Where(m => m.SessionToken.Equals(sessionToken))
            .FirstOrDefaultAsync();

        return userSessionEntity is null ? null : userSessionEntity.ToDomain();
    }

    public async Task CloseActiveSessionsAsync(Guid userId, bool isMobile, CancellationToken cancellationToken = default)
    {
        var query = context.TblUserSessions
            .Where(m => m.UserId == userId && m.LogoutTime == null && !m.SessionToken.StartsWith("FP_"));

        query = isMobile
            ? query.Where(m => m.DeviceId != null && m.DeviceId.Trim() != "")
            : query.Where(m => m.DeviceId == null || m.DeviceId.Trim() == "");

        var activeSessions = await query.ToListAsync(cancellationToken);
        var now = DateTime.Now;
        foreach (var session in activeSessions)
        {
            session.LogoutTime = now;
        }
    }

    public void UpdateSession(UserSession userSession)
    {
        context.TblUserSessions.Update(userSession.ToEntity());
    }

    public async Task<User?> ValidateLoginAsync(string userName, string password)
    {
        var userEntity = await context.TblUsers.AsNoTracking()
            .Where(m => m.UserName == userName).FirstOrDefaultAsync();

        if (userEntity is null)
        {
            throw new Exception($"User not found for username: {userName}");
        }

        var appUser = new AppUser(userName, password);
        var passwordHasher = new PasswordHasher<AppUser>();
        var result = passwordHasher.VerifyHashedPassword(appUser, userEntity.Password, password);

        if (result == PasswordVerificationResult.Failed)
        {
            throw new Exception($"Invalid password for username: {userName}");
        }
        return userEntity.ToDomain();
    }

    public async Task<bool?> ValidateDevice(Guid UserId, string DeviceId)
    {
        // All unreleased devices of the user (normally one)
        var userDeviceIds = await context.TblUserDevices.AsNoTracking()
            .Where(m => m.UserId == UserId && !m.IsReleased)
            .Select(m => m.DeviceId)
            .ToListAsync();
        if (userDeviceIds.Count == 0)
        {
            return null;
        }
        return userDeviceIds.Any(d => string.Equals(d.Trim(), DeviceId.Trim(), StringComparison.OrdinalIgnoreCase));
    }

    // Username of another user holding this device unreleased, null if the device is free (or only held by this user)
    public async Task<string?> DeviceTagUsername(Guid UserId, string DeviceId)
    {
        var userDeviceEntity = await context.TblUserDevices.Include(u => u.User).AsNoTracking().
            Where(m => m.DeviceId.Trim() == DeviceId.Trim() && !m.IsReleased && m.UserId != UserId).
            FirstOrDefaultAsync();
        if (userDeviceEntity is null)
        {
            return null;
        }
        return userDeviceEntity.User.UserName;
    }

    public void RegisterDevice(UserDevice userDevice)
    {
        context.TblUserDevices.Add(userDevice.ToEntity());
    }
    public async Task<TblUser?> GetUserByUserNameAsync(string userName)
    {
        return await context.TblUsers.FirstOrDefaultAsync(x => x.UserName == userName);
    }
}
