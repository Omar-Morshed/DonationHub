using DonationHub.Application.Interfaces;
using DonationHub.Domain.Abstractions;
using DonationHub.Domain.Errors;
using MediatR;

namespace DonationHub.Application.Features.Auth.Logout;

public class LogoutCommandHandler : IRequestHandler<LogoutCommand, Result>
{
    private readonly IAuthService _authService;

    public LogoutCommandHandler(IAuthService authService)
    {
        _authService = authService;
    }

    public async Task<Result> Handle(LogoutCommand request, CancellationToken cancellationToken)
    {
        var isLogout = await _authService.LogoutAsync(request.RawToken, cancellationToken);
        if (!isLogout)
            return Result.Failure(new Error("Auth.Logout", "Error when logout", ErrorType.Failure));
        return Result.Success();
    }

}
