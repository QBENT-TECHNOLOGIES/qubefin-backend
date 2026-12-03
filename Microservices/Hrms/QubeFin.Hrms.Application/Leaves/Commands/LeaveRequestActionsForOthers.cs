using FluentResults;
using FluentValidation;
using MediatR;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using QubeFin.Persistence;
using System.Data;
namespace QubeFin.Hrms.Application.Leaves.Commands;

#region --- COMMAND --
public record LeaveRequestActionForOthersCommand(Guid LeaveRequestId, bool IsApproved, bool IsRejected, Guid CurrentUserId, string Remarks) : IRequest<Result<string>>;
#endregion

#region --- VALIDATOR ---
public class LeaveRequestActionForOthersCommandValidator : AbstractValidator<LeaveRequestActionForOthersCommand>
{
    public LeaveRequestActionForOthersCommandValidator()
    {
        RuleFor(v => v.LeaveRequestId).NotNull().WithMessage("Leave Request Id is required.");
        RuleFor(v => v.Remarks).NotEmpty().WithMessage("Remarks is required.");
    }
}
#endregion

#region --- HANDLER ---
internal sealed class LeaveRequestActionForOthersCommandHandler(QubeFinDataContext context) : IRequestHandler<LeaveRequestActionForOthersCommand, Result<string>>
{
    public async Task<Result<string>> Handle(LeaveRequestActionForOthersCommand request, CancellationToken cancellationToken)
    {
        try
        {
            using (var cmd = context.Database.GetDbConnection().CreateCommand())
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "[Hrms].[USP_LeaveRequestForceAction]";

                cmd.Parameters.Add(new SqlParameter("@p_LeaveRequestId", SqlDbType.UniqueIdentifier) { Value = request.LeaveRequestId });
                cmd.Parameters.Add(new SqlParameter("@p_IsApproved", SqlDbType.Bit) { Value = request.IsApproved });
                cmd.Parameters.Add(new SqlParameter("@p_IsRejected", SqlDbType.Bit) { Value = request.IsRejected });
                cmd.Parameters.Add(new SqlParameter("@p_CurrentUserId", SqlDbType.UniqueIdentifier) { Value = request.CurrentUserId });
                cmd.Parameters.Add(new SqlParameter("@p_Remarks", SqlDbType.VarChar) { Value = request.Remarks });

                if (cmd.Connection.State != ConnectionState.Open)
                    await cmd.Connection.OpenAsync(cancellationToken);

                await cmd.ExecuteNonQueryAsync(cancellationToken);
            }

            return Result.Ok($"The leave request has been {(request.IsApproved ? "approved" : request.IsRejected ? "rejected" : "recommended")} successfully.");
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