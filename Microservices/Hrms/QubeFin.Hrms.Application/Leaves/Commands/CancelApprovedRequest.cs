using FluentResults;
using FluentValidation;
using MediatR;
using QubeFin.Core.Results;
using QubeFin.Hrms.Persistence.Repositories;

namespace QubeFin.Hrms.Application.Leaves.Commands;

#region --- COMMAND ---
public record CancelApprovedRequestCommand(Guid Id, Guid UserId) : IRequest<Result<string>>;
#endregion

#region --- VALIDATION ---
public class CancelApprovedRequestCommandValidator : AbstractValidator<CancelApprovedRequestCommand>
{
    public CancelApprovedRequestCommandValidator()
    {
        RuleFor(v => v.Id).NotEmpty().WithMessage("Leave Request Id is required.");
    }
}
#endregion

#region --- HANDLER ---
internal sealed class CancelApprovedRequestCommandHandler(ILeaveRepository leaveRepository) : IRequestHandler<CancelApprovedRequestCommand, Result<string>>
{
    public async Task<Result<string>> Handle(CancelApprovedRequestCommand request, CancellationToken cancellationToken)
    {
        var message = await leaveRepository.CancelApprovedAsync(request.Id, request.UserId);
        if (!string.IsNullOrEmpty(message))
        {
            return new ValidationError(message);
        }

        return Result.Ok("Leave Request cancelled successfully");
    }
}
#endregion
