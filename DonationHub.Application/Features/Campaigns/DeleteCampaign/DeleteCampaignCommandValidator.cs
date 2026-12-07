using FluentValidation;

namespace DonationHub.Application.Features.Campaigns.DeleteCampaign;

public class DeleteCampaignCommandValidator : AbstractValidator<DeleteCampaignCommand>
{
    public DeleteCampaignCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty();
    }
}
