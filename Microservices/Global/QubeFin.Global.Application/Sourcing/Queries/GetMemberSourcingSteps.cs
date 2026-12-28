using FluentResults;
using FluentValidation;
using MediatR;
using QubeFin.Core.Results;
using QubeFin.Global.Application.Sourcing.Models;
using QubeFin.Global.Persistence.Repositories;

namespace QubeFin.Global.Application.Sourcing.Queries;

#region --- QUERY ---
// The seven steps of Business Sourcing for one member, each Not started, Pending or Completed.
public record GetMemberSourcingStepsQuery(Guid MemberId) : IRequest<Result<SourcingStepsResponse>>;
#endregion

#region --- VALIDATION ---
public class GetMemberSourcingStepsQueryValidator : AbstractValidator<GetMemberSourcingStepsQuery>
{
    public GetMemberSourcingStepsQueryValidator()
    {
        RuleFor(v => v.MemberId).NotEmpty().WithMessage("Member Id is required.");
    }
}
#endregion

#region --- HANDLER ---
internal sealed class GetMemberSourcingStepsQueryHandler(ISourcingRepository repository)
    : IRequestHandler<GetMemberSourcingStepsQuery, Result<SourcingStepsResponse>>
{
    public async Task<Result<SourcingStepsResponse>> Handle(GetMemberSourcingStepsQuery request, CancellationToken cancellationToken)
    {
        var flags = await repository.GetStepFlagsAsync([request.MemberId], cancellationToken);
        if (flags.Count == 0) return new RecordNotFoundError("Member not found");
        return Result.Ok(SourcingSteps.Build(flags[0]));
    }
}
#endregion
