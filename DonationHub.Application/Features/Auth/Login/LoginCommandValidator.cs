using FluentValidation;

namespace DonationHub.Application.Features.Auth.Login;

public class LoginCommandValidator : AbstractValidator<LoginCommand>
{
    public LoginCommandValidator()
    {
        RuleFor(x => x.UserInfo.Username)
            .NotEmpty();
        RuleFor(x => x.UserInfo.Password)
            .NotEmpty();
    }
}
