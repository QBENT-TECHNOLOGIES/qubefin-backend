using FluentResults;
using FluentValidation;
using MediatR;
using QubeFin.Global.Application.Members.Commands;
using QubeFin.Global.Application.Sourcing.Models;
using QubeFin.Global.Application.Sourcing.Queries;

namespace QubeFin.Global.Application.Members.Queries;

#region --- QUERY ---
// Everything steps 1 to 3 of Business Sourcing show, in one call: the member, mobile and Aadhaar status, the Voter ID with its saved
// verification result, and the status of the steps.
public record GetMemberKycDetailsQuery(Guid MemberId) : IRequest<Result<MemberKycDetailsResponse>>;

public record MemberKycDetailsResponse(
    MemberKycStatusResponse Kyc,
    MemberVoterIdResponse? VoterVerification,
    List<SourcingStepResponse> Steps);
#endregion

#region --- VALIDATION ---
public class GetMemberKycDetailsQueryValidator : AbstractValidator<GetMemberKycDetailsQuery>
{
    public GetMemberKycDetailsQueryValidator()
    {
        RuleFor(v => v.MemberId).NotEmpty().WithMessage("Member Id is required.");
    }
}
#endregion

#region --- HANDLER ---
internal sealed class GetMemberKycDetailsQueryHandler(ISender sender)
    : IRequestHandler<GetMemberKycDetailsQuery, Result<MemberKycDetailsResponse>>
{
    public async Task<Result<MemberKycDetailsResponse>> Handle(GetMemberKycDetailsQuery request, CancellationToken cancellationToken)
    {
        var kyc = await sender.Send(new GetMemberKycStatusQuery(request.MemberId), cancellationToken);
        if (kyc.IsFailed) return Result.Fail<MemberKycDetailsResponse>(kyc.Errors);

        var voter = await sender.Send(new GetMemberVoterVerificationQuery(request.MemberId), cancellationToken);
        if (voter.IsFailed) return Result.Fail<MemberKycDetailsResponse>(voter.Errors);

        var steps = await sender.Send(new GetMemberSourcingStepsQuery(request.MemberId), cancellationToken);
        if (steps.IsFailed) return Result.Fail<MemberKycDetailsResponse>(steps.Errors);

        return Result.Ok(new MemberKycDetailsResponse(kyc.Value, voter.Value, steps.Value.Steps.Where(s => s.Sequence <= 3).ToList()));
    }
}
#endregion
