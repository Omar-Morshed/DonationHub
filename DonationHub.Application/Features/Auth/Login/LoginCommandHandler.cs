using DonationHub.Application.Features.Auth.DTOs;
using DonationHub.Application.Interfaces;
using DonationHub.Domain.Abstractions;
using MediatR;

namespace DonationHub.Application.Features.Auth.Login;

public class LoginCommandHandler : IRequestHandler<LoginCommand, Result<AuthResponseDTO?>>
{
    private readonly IAuthService _authService;

    public LoginCommandHandler(IAuthService authService)
    {
        _authService = authService;
    }

    public async Task<Result<AuthResponseDTO?>> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        var result = await _authService.LoginAsync(request.UserInfo, cancellationToken);
        if (result is null)
            return new Error("Auth.Login", "Error while logging in", ErrorType.Failure);

        return result;
    }

}
