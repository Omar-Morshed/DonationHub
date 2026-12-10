using Asp.Versioning;
using DonationHub.Application.Features.Campaigns.CreateCampaign;
using DonationHub.Application.Features.Campaigns.DeleteCampaign;
using DonationHub.Application.Features.Campaigns.DTOs;
using DonationHub.Application.Features.Campaigns.GetActiveCampaigns;
using DonationHub.Application.Features.Campaigns.GetCampaignById;
using DonationHub.Application.Features.Campaigns.GetSuccessStories;
using DonationHub.Application.Features.Campaigns.UpdateCampaign;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DonationHub.API.Controllers;

[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
public class CampaignsController(ISender _sender) : ApiControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetActiveCampaignsAsync(CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new GetActiveCampaignsQuery(), cancellationToken);
        if (!result.IsSuccess)
            return ProblemFrom(result.Error);
        return Ok(result.Data);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetCampaignByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new GetCampaignByIdQuery(id), cancellationToken);
        if (!result.IsSuccess)
            return ProblemFrom(result.Error);
        return Ok(result.Data);
    }

    [HttpGet("success-stories")]
    public async Task<IActionResult> GetSuccessStoriesAsync(CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new GetSuccessStoriesQuery(), cancellationToken);
        if (!result.IsSuccess)
            return ProblemFrom(result.Error);
        return Ok(result.Data);
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<IActionResult> PostAsync(CreateCampaignCommand request, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(request, cancellationToken);
        if (!result.IsSuccess)
            return ProblemFrom(result.Error);

        return CreatedAtAction(
            actionName: nameof(GetCampaignByIdAsync),
            routeValues: new { id = result.Data?.Id },
            value: result.Data
        );
    }

    [Authorize(Roles = "Admin")]
    [HttpPut("{id:guid}")]
    public async Task<IActionResult> PutAsync(
        Guid id,
        UpdateCampaignRequestDto body,
        CancellationToken cancellationToken)
    {
        var command = new UpdateCampaignCommand(
            Id: id,
            TitleAr: body.TitleAr,
            TitleEn: body.TitleEn,
            DescriptionAr: body.DescriptionAr,
            DescriptionEn: body.DescriptionEn,
            GoalAmount: body.GoalAmount,
            EndDate: body.EndDate,
            CategoryId: body.CategoryId,
            RowVersion: body.RowVersion
        );

        var result = await _sender.Send(command, cancellationToken);
        if (!result.IsSuccess)
            return ProblemFrom(result.Error);
        return Ok(result.Data);
    }

    [Authorize(Roles = "Admin")]
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new DeleteCampaignCommand(id), cancellationToken);
        if (!result.IsSuccess)
            return ProblemFrom(result.Error);

        return NoContent();
    }

}
