using FluentResults;
using FluentValidation;
using MediatR;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using QubeFin.Persistence;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace QubeFin.Hrms.Application.LeavePrayers.Commands;

#region --- COMMAND --
public record LeavePrayerActionsForOthersCommand(Guid LeavePrayerId, bool IsApproved, bool IsRejected, string Remarks, Guid CurrentUserId) : IRequest<Result<string>>;
#endregion

#region --- VALIDATOR ---
public class LeavePrayerActionsForOthersCommandValidator : AbstractValidator<LeavePrayerActionsForOthersCommand>
{
    public LeavePrayerActionsForOthersCommandValidator()
    {
        RuleFor(v => v.LeavePrayerId).NotNull().WithMessage("Leave Prayer Id is required.");
        RuleFor(v => v.Remarks).NotEmpty().WithMessage("Remarks is required.");
    }
}
#endregion

#region --- HANDLER ---
internal sealed class LeavePrayerActionsForOthersCommandHandler(QubeFinDataContext context) : IRequestHandler<LeavePrayerActionsForOthersCommand, Result<string>>
{
    public async Task<Result<string>> Handle(LeavePrayerActionsForOthersCommand request, CancellationToken cancellationToken)
    {
        try
        {
            using (var cmd = context.Database.GetDbConnection().CreateCommand())
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "[Hrms].[USP_LeavePrayerForceAction]";

                cmd.Parameters.Add(new SqlParameter("@p_LeavePrayerId", SqlDbType.UniqueIdentifier) { Value = request.LeavePrayerId });
                cmd.Parameters.Add(new SqlParameter("@p_IsApproved", SqlDbType.Bit) { Value = request.IsApproved });
                cmd.Parameters.Add(new SqlParameter("@p_IsRejected", SqlDbType.Bit) { Value = request.IsRejected });
                cmd.Parameters.Add(new SqlParameter("@p_CurrentUserId", SqlDbType.UniqueIdentifier) { Value = request.CurrentUserId });
                cmd.Parameters.Add(new SqlParameter("@p_Remarks", SqlDbType.VarChar) { Value = request.Remarks });

                if (cmd.Connection.State != ConnectionState.Open)
                    await cmd.Connection.OpenAsync(cancellationToken);

                await cmd.ExecuteNonQueryAsync(cancellationToken);
            }

            return Result.Ok($"The leave prayer request has been {(request.IsApproved ? "approved" : request.IsRejected ? "rejected" : "recommended")} successfully.");
        }
        catch (SqlException ex)
        {
            return Result.Fail(
                string.IsNullOrWhiteSpace(ex.Message)
                    ? $"Failed to {(request.IsApproved ? "approve" : request.IsRejected ? "reject" : "recommend")}. Please try again later."
                    : ex.Message
            );
        }
    }
}
#endregion
