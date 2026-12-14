using FluentResults;
using MediatR;
using Microsoft.EntityFrameworkCore;
using QubeFin.Auth.Persistence.Repositories;
using QubeFin.Core.Results;
using QubeFin.Core.Security;
using QubeFin.Persistence;
using QubeFin.Persistence.Mappers.App;
using QubeFin.Persistence.Models.App;
using System.Security.Claims;

namespace QubeFin.Auth.Application.Accounts.Queries;

#region --- QUERY ---
public record ValidateRefreshTokenQuery(string RefreshToken, string? DeviceId) : IRequest<Result<ValidateRefreshTokenResponse>>;
#endregion

#region --- RESPONSE ---
public record ValidateRefreshTokenResponse(string AccessToken, string RefreshToken);
#endregion

#region --- HANDLER ---
internal class ValidateRefreshTokenQueryHandler(QubeFinDataContext context, IAuthRepository authRepository, IUnitOfWork unitOfWork, ITokenGenerator tokenGenerator)
    : IRequestHandler<ValidateRefreshTokenQuery, Result<ValidateRefreshTokenResponse>>
{
    public async Task<Result<ValidateRefreshTokenResponse>> Handle(ValidateRefreshTokenQuery request, CancellationToken cancellationToken)
    {
        var userSessionEntity = await context.TblUserSessions.AsNoTracking().Where(us =>
            us.RefreshToken == request.RefreshToken && us.LogoutTime == null).FirstOrDefaultAsync(cancellationToken);
        if (userSessionEntity == null && !string.IsNullOrWhiteSpace(request.DeviceId))
        {
            userSessionEntity = await context.TblUserSessions.AsNoTracking().Where(us => !string.IsNullOrEmpty(us.DeviceId) &&
            us.DeviceId.Trim() == request.DeviceId.Trim() && us.LogoutTime == null).FirstOrDefaultAsync(cancellationToken);
        }
        if (userSessionEntity is null)
        {
            var deviceInfo = string.IsNullOrWhiteSpace(request.DeviceId)
                ? "no DeviceId header was sent"
                : $"no active session matches DeviceId '{request.DeviceId.Trim()}'";
            return Fail(new UnauthorizedError(
                $"No active session found: the refresh token does not match any active session and {deviceInfo}. " +
                "The session may be logged out, deleted, or the refresh token was already replaced by a newer one."));
        }

        var userSession = userSessionEntity.ToDomain();
        var user = await authRepository.GetUserBySessionTokenAsync(userSession.SessionToken);
        if (user is null)
        {
            return Fail(new RecordNotFoundError("No User found for the session"));
        }

        if (!user.IsActive)
        {
            return Fail(new ForbiddenError("User not active or does not have any permission"));
        }

        var permissions = await authRepository.GetPermissionsAsync(userSession.UserId);
        var claims = BuildClaims(userSession.UserId, user, permissions);

        var accessToken = tokenGenerator.GenerateAccessToken(claims);
        var refreshToken = tokenGenerator.GenerateRefreshToken();

        userSession.Open(accessToken, refreshToken);
        authRepository.UpdateSession(userSession);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Ok(new ValidateRefreshTokenResponse(accessToken, refreshToken));
    }

    private static Result<ValidateRefreshTokenResponse> Fail(IError error) =>
        Result.Fail<ValidateRefreshTokenResponse>(error);

    private static List<Claim> BuildClaims(Guid userId, User user, IEnumerable<string> permissions)
    {
        var claims = permissions.Select(p => new Claim("permission", p)).ToList();
        claims.Add(new Claim("UserId", userId.ToString()));
        if (user.EmployeeId != null)
        {
            claims.Add(new Claim("EmployeeId", user.EmployeeId.Value.ToString()));
            claims.Add(new Claim("EmployeeName", user.EmployeeName ?? ""));
        }
        return claims;
    }
}
#endregion
