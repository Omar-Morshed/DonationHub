using FluentValidation;

namespace DonationHub.Application.Features.Auth.Logout;

public class LogoutCommandValidator : AbstractValidator<LogoutCommand>
{
    public LogoutCommandValidator()
    {
        RuleFor(x => x.RawToken)
            .NotEmpty();
    }
}
