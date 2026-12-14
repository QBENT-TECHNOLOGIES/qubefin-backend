using MediatR;
using Microsoft.AspNetCore.Mvc;
using QubeFin.Auth.Application.Accounts.Commands;
using QubeFin.Auth.Application.Accounts.Model;
using QubeFin.Auth.Application.Accounts.Queries;
using QubeFin.Core.Endpoint;
using QubeFin.Core.Identity;
using QubeFin.Core.Results;
using System.Security.Claims;

namespace QubeFin.Auth.Api.Endpoints;

public class AuthEndpoints : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("validate-login", async (HttpContext httpContext, ValidateLoginCommand request, [FromHeader(Name = "X-Device-Id")] string? deviceId, ISender sender) =>
        {
            var userAgent = httpContext.Request.Headers.UserAgent.ToString();
            request = request with
            {
                DeviceId = deviceId,
                UserAgent = userAgent
            };

            var result = await sender.Send(request);
            return result.ToHttpResult();
        })
        .WithSummary("Validate Login")
        .WithTags("Authentication"); ;

        app.MapPost("verify-mfa", async (VerifyMfaCommand request, ISender sender) =>
        {
            var result = await sender.Send(request);
            return result.ToHttpResult();
        })
        .WithSummary("Verify MFA")
        .WithTags("Authentication");

        app.MapGet("refresh-token", async ([FromHeader(Name = "Refresh-Token")] string refreshToken, [FromHeader(Name = "X-Device-Id")] string? deviceId, ISender sender, ILogger<AuthEndpoints> logger) =>
        {
            try
            {
                var result = await sender.Send(new ValidateRefreshTokenQuery(refreshToken, deviceId));
                if (result.IsFailed)
                {
                    var error = result.Errors[0];
                    logger.LogWarning(
                        "Refresh token failed for Device {DeviceId}: {ErrorType} - {ErrorMessage}",
                        deviceId, error.GetType().Name, error.Message);
                }
                return result.ToHttpResult();
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Refresh token threw an unhandled exception for Device {DeviceId}", deviceId);
                throw;
            }
        })
        .WithSummary("Refresh Token")
        .WithTags("Authentication");

        app.MapPost("change-password", async (ClaimsPrincipal principal, ChangePasswordRequest request, ISender sender) =>
        {
            if (principal.Identity is null)
            {
                return Results.Forbid();
            }
            var userId = principal.Identity.GetUserId();
            var result = await sender.Send(new ChangePasswordCommand(request, userId));
            return result.ToHttpResult();
        })
        .RequireAuthorization()
        .WithSummary("Change Password")
        .WithTags("Authentication");

        #region FORGOT PASSWORD

        app.MapPost("forgot-password", async (HttpContext httpContext, ForgotPasswordInitiateRequest request, [FromHeader(Name = "X-Device-Id")] string? deviceId, ISender sender) =>
        {
            var userAgent = httpContext.Request.Headers.UserAgent.ToString();
            request.DeviceId = deviceId;
            request.UserAgent = userAgent;

            var result = await sender.Send(new ForgotPasswordCommand(request));
            return result.ToHttpResult();
        })
        .WithSummary("Forgot Password")
        .WithTags("Authentication"); ;

        app.MapPost("forgot-password/verify-mfa", async (ForgotPasswordVerifyMfaRequest request, ISender sender) =>
        {
            var result = await sender.Send(new VerifyForgotPasswordMfaCommand(request));
            return result.ToHttpResult();
        })
        .WithSummary("Forgot Password Verify MFA")
        .WithTags("Authentication"); ;

        app.MapPost("forgot-password/reset", async (ResetPasswordRequest request, ISender sender) =>
        {
            var result = await sender.Send(new ResetPasswordCommand(request));
            return result.ToHttpResult();
        })
        .WithSummary("Forgot Password Reset")
        .WithTags("Authentication"); ;
        #endregion

        #region RESET PASSWORD 
        app.MapPut("reset-password/{UserId}", async (Guid UserId, ResetPassword request, ISender sender) =>
        {
            var result = await sender.Send(new PasswordResetCommand(request, UserId));
            return result.ToHttpResult();
        })
        .RequireAuthorization()
        .WithSummary("Reset Password")
        .WithTags("Authentication");
        #endregion
    }
}
