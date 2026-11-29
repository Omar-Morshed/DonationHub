using DonationHub.Application.Features.Auth.DTOs;
using DonationHub.Application.Interfaces;
using DonationHub.Domain.Abstractions;
using DonationHub.Domain.Errors;
using MediatR;

namespace DonationHub.Application.Features.Auth.GetCurrentUser;

public class GetCurrentUserQueryHandler : IRequestHandler<GetCurrentUserQuery, Result<UserProfileDTO?>>
{
    private readonly IAuthService _authService;

    public GetCurrentUserQueryHandler(IAuthService authService)
    {
        this._authService = authService;

    }
    public async Task<Result<UserProfileDTO?>> Handle(GetCurrentUserQuery request, CancellationToken cancellationToken)
    {
        var userProfileDto = await _authService.GetCurrentUserAsync(request.UserId);
        if (userProfileDto is null)
            return UserErrors.NotFound(request.UserId);
        return userProfileDto;
    }

}
