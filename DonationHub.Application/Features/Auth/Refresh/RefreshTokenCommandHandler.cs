using DonationHub.Application.Features.Auth.DTOs;
using DonationHub.Application.Interfaces;
using DonationHub.Domain.Abstractions;
using MediatR;

namespace DonationHub.Application.Features.Auth.Refresh;

public class RefreshTokenCommandHandler : IRequestHandler<RefreshTokenCommand, Result<AuthResponseDTO?>>
{
    private readonly IAuthService _authService;

    public RefreshTokenCommandHandler(IAuthService authService)
    {
        this._authService = authService;
    }

    public async Task<Result<AuthResponseDTO?>> Handle(RefreshTokenCommand request, CancellationToken cancellationToken)
    {
        if (request.RefreshToken is null)
            return null;
        var newRawToken = await _authService.RefreshTokenAsync(request.RefreshToken, cancellationToken);
        return newRawToken;
    }

}
