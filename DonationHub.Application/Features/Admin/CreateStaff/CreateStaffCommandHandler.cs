using DonationHub.Application.Interfaces;
using DonationHub.Domain.Abstractions;
using DonationHub.Domain.Errors;
using MediatR;

namespace DonationHub.Application.Features.Admin.CreateStaff;

public class CreateStaffCommandHandler : IRequestHandler<CreateStaffCommand, Result>
{
    private readonly IAuthService _authService;

    public CreateStaffCommandHandler(IAuthService authService)
    {
        this._authService = authService;

    }
    public async Task<Result> Handle(CreateStaffCommand request, CancellationToken cancellationToken)
    {
        var createdSuccessfully = await _authService.CreateStaffAsync(request.Request);
        if (!createdSuccessfully)
            return new Error("Auth.CreateStaff", "Error while creating the staff", ErrorType.Failure);
        return Result.Success();
    }

}
