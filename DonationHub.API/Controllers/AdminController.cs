using Asp.Versioning;
using DonationHub.API.Extensions;
using DonationHub.Application.Features.Admin.CreateStaff;
using DonationHub.Application.Features.Admin.DTOs;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DonationHub.API.Controllers;

[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
public class AdminController : ApiControllerBase
{
    private readonly ISender _sender;

    public AdminController(ISender sender)
    {
        this._sender = sender;
    }

    [Authorize(Roles = "Admin")]
    [HttpPost("Staff")]
    public async Task<IActionResult> StaffAsync(CreateStaffRequestDTO requestDTO)
    {
        var result = await _sender.Send(new CreateStaffCommand(requestDTO));
        if (!result.IsSuccess)
            return ProblemFrom(result.Error);
        // return result.ToProblemDetails();
        return Ok();
    }
}
