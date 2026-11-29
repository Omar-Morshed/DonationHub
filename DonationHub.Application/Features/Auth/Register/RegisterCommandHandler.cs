using DonationHub.Application.Interfaces;
using DonationHub.Domain.Abstractions;
using MediatR;

namespace DonationHub.Application.Features.Auth.Register;

public class RegisterCommandHandler : IRequestHandler<RegisterCommand, Result>
{
    private readonly IAuthService _authService;

    public RegisterCommandHandler(IAuthService authService)
    {
        _authService = authService;
    }

    public async Task<Result> Handle(RegisterCommand request, CancellationToken cancellationToken)
    {
        var user = await _authService.RegisterAsync(request: request.UserInfo, cancellationToken);
        //! idk how to do this rn
        return Result.Failure(new Error("Auth.Register", null, ErrorType.Failure));
    }

}
