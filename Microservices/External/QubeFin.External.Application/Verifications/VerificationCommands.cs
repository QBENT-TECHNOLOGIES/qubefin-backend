using FluentResults;
using FluentValidation;
using MediatR;

namespace QubeFin.External.Application.Verifications;

#region --- VOTER ID ---
public record VerifyVoterIdCommand(Guid UserId, VoterIdVerifyRequest Request) : IRequest<Result<VerificationResponse>>;

public class VerifyVoterIdCommandValidator : AbstractValidator<VerifyVoterIdCommand>
{
    public VerifyVoterIdCommandValidator()
    {
        RuleFor(v => v.UserId).NotEmpty().WithMessage("User Id is required.");
        RuleFor(v => v.Request.EpicNumber).NotEmpty().WithMessage("Voter ID (EPIC) number is required.")
            .Matches("^[A-Za-z]{3}[0-9]{7}$").WithMessage("Voter ID (EPIC) number is not valid.");
        RuleFor(v => v.Request.Name).MaximumLength(200).WithMessage("Name can be at most 200 characters.");
        RuleFor(v => v.Request).Must(r => VerificationLinks.IsValid(r.LinkedType, r.LinkedId))
            .WithMessage(VerificationLinks.Message);
    }
}

internal sealed class VerifyVoterIdCommandHandler(IVerificationService service) : IRequestHandler<VerifyVoterIdCommand, Result<VerificationResponse>>
{
    public Task<Result<VerificationResponse>> Handle(VerifyVoterIdCommand command, CancellationToken cancellationToken) =>
        service.VerifyVoterIdAsync(command.Request, command.UserId, cancellationToken);
}
#endregion

#region --- BANK ACCOUNT ---
public record VerifyBankAccountCommand(Guid UserId, BankAccountVerifyRequest Request) : IRequest<Result<VerificationResponse>>;

public class VerifyBankAccountCommandValidator : AbstractValidator<VerifyBankAccountCommand>
{
    public VerifyBankAccountCommandValidator()
    {
        RuleFor(v => v.UserId).NotEmpty().WithMessage("User Id is required.");
        RuleFor(v => v.Request.Name).NotEmpty().WithMessage("Account holder name is required.")
            .MaximumLength(200).WithMessage("Name can be at most 200 characters.");

        When(v => v.Request.Mode == BankVerificationMode.Instant, () =>
        {
            RuleFor(v => v.Request.BankAccount).NotEmpty().WithMessage("Bank account number is required.")
                .Matches("^[0-9]{9,18}$").WithMessage("Bank account number must be 9 to 18 digits.");
            RuleFor(v => v.Request.Ifsc).NotEmpty().WithMessage("IFSC is required.")
                .Matches("^[A-Za-z]{4}0[A-Za-z0-9]{6}$").WithMessage("IFSC is not valid.");
            RuleFor(v => v.Request.Phone).Matches("^[0-9]{10}$").WithMessage("Phone must be 10 digits.")
                .When(v => !string.IsNullOrWhiteSpace(v.Request.Phone));
        });

        When(v => v.Request.Mode == BankVerificationMode.UpiLink, () =>
        {
            RuleFor(v => v.Request.RedirectUrl)
                .Must(u => Uri.TryCreate(u, UriKind.Absolute, out var uri) && (uri.Scheme == Uri.UriSchemeHttps || uri.Scheme == Uri.UriSchemeHttp))
                .WithMessage("Redirect URL must be a valid http or https address.")
                .When(v => !string.IsNullOrWhiteSpace(v.Request.RedirectUrl));
        });
        RuleFor(v => v.Request).Must(r => VerificationLinks.IsValid(r.LinkedType, r.LinkedId))
            .WithMessage(VerificationLinks.Message);
    }
}

internal sealed class VerifyBankAccountCommandHandler(IVerificationService service) : IRequestHandler<VerifyBankAccountCommand, Result<VerificationResponse>>
{
    public Task<Result<VerificationResponse>> Handle(VerifyBankAccountCommand command, CancellationToken cancellationToken) =>
        service.VerifyBankAccountAsync(command.Request, command.UserId, cancellationToken);
}
#endregion

#region --- GET ---
public record GetVerificationQuery(Guid UserId, Guid Id) : IRequest<Result<VerificationResponse>>;

public class GetVerificationQueryValidator : AbstractValidator<GetVerificationQuery>
{
    public GetVerificationQueryValidator()
    {
        RuleFor(v => v.UserId).NotEmpty().WithMessage("User Id is required.");
        RuleFor(v => v.Id).NotEmpty().WithMessage("Verification Id is required.");
    }
}

internal sealed class GetVerificationQueryHandler(IVerificationService service) : IRequestHandler<GetVerificationQuery, Result<VerificationResponse>>
{
    public Task<Result<VerificationResponse>> Handle(GetVerificationQuery query, CancellationToken cancellationToken) =>
        service.GetAsync(query.Id, query.UserId, cancellationToken);
}
#endregion

#region --- WEBHOOK ---
public record RecordWebhookCommand(string Body) : IRequest;

internal sealed class RecordWebhookCommandHandler(IVerificationService service) : IRequestHandler<RecordWebhookCommand>
{
    public Task Handle(RecordWebhookCommand command, CancellationToken cancellationToken) =>
        service.RecordWebhookAsync(command.Body, cancellationToken);
}
#endregion
