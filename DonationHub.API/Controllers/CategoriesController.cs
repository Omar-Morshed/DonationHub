using DonationHub.API.Extensions;
using DonationHub.Application.Features.Categories.DeleteCategory;
using DonationHub.Domain.Entities;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DonationHub.API.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public class CategoriesController : ControllerBase
{
    private readonly ISender _sender;

    public CategoriesController(ISender sender)
    {
        this._sender = sender;

    }

    [HttpGet]
    public IActionResult Get()
    {
        return Ok();
    }

    [HttpGet("{Id}")]
    public IActionResult GetById(Guid Id)
    {
        return Ok();
    }

    [Authorize(Roles = "Admin")]
    [HttpPost("{Id}")]
    public IActionResult Post(Guid Id, Category category)
    {
        return Ok();
    }

    [Authorize(Roles = "Admin")]
    [HttpPut("{Id}")]
    public IActionResult Put(Guid Id, Category category)
    {
        return Ok();
    }

    [Authorize(Roles = "Admin")]
    [HttpDelete("{Id}")]
    public async Task<IActionResult> DeleteAsync(Guid Id)
    {
        var result = await _sender.Send(new DeleteCategoryCommand(Id));
        if (!result.IsSuccess)
            return result.ToProblemDetails();
        return Ok();
    }

}
