using FluentResults;
using FluentValidation;
using MediatR;
using QubeFin.External.Application.Verifications;
using QubeFin.Global.Application.Members.Commands;
using QubeFin.Global.Persistence.Repositories;

namespace QubeFin.Global.Application.Members.Queries;

#region --- QUERY ---
// The member's saved Voter ID verification (the Cashfree result stored when it was verified), or null when there is none.
public record GetMemberVoterVerificationQuery(Guid MemberId) : IRequest<Result<MemberVoterIdResponse?>>;
#endregion

#region --- VALIDATION ---
public class GetMemberVoterVerificationQueryValidator : AbstractValidator<GetMemberVoterVerificationQuery>
{
    public GetMemberVoterVerificationQueryValidator()
    {
        RuleFor(v => v.MemberId).NotEmpty().WithMessage("Member Id is required.");
    }
}
#endregion

#region --- HANDLER ---
internal sealed class GetMemberVoterVerificationQueryHandler(IMemberRepository memberRepository, IVerificationService verificationService)
    : IRequestHandler<GetMemberVoterVerificationQuery, Result<MemberVoterIdResponse?>>
{
    public async Task<Result<MemberVoterIdResponse?>> Handle(GetMemberVoterVerificationQuery request, CancellationToken cancellationToken)
    {
        var verification = await verificationService.GetLatestValidLinkedAsync("Member", request.MemberId, "VoterId", cancellationToken);
        if (verification is null) return Result.Ok<MemberVoterIdResponse?>(null);

        var member = await memberRepository.GetMemberEntityAsync(request.MemberId, cancellationToken);
        var nameMatches = VerifyMemberVoterIdCommandHandler.SameName(member?.FullName, verification.ResultName);
        return Result.Ok<MemberVoterIdResponse?>(new MemberVoterIdResponse(verification, nameMatches, true, false));
    }
}
#endregion
