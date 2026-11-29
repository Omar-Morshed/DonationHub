using FluentValidation;

namespace DonationHub.Application.Features.Auth.Register;

public class RegisterCommandValidator : AbstractValidator<RegisterCommand>
{
    public RegisterCommandValidator()
    {
        RuleFor(x => x.UserInfo.FullName)
            .NotEmpty();
        RuleFor(x => x.UserInfo.Email)
            .NotEmpty();
        RuleFor(x => x.UserInfo.Password)
            .NotEmpty();
    }
}
