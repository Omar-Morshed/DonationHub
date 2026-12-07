using FluentValidation;

namespace DonationHub.Application.Features.Campaigns.CreateCampaign;

public class CreateCampaignCommandValidator : AbstractValidator<CreateCampaignCommand>
{
    public CreateCampaignCommandValidator()
    {
        RuleFor(x => x.TitleAr)
            .NotEmpty()
            .MaximumLength(200);

        RuleFor(x => x.TitleEn)
            .NotEmpty()
            .MaximumLength(200);

        RuleFor(x => x.DescriptionAr)
            .NotEmpty()
            .MaximumLength(2000);

        RuleFor(x => x.DescriptionEn)
            .NotEmpty()
            .MaximumLength(2000);

        RuleFor(x => x.GoalAmount)
            .GreaterThan(0);

        RuleFor(x => x.EndDate)
            .NotEmpty();

        RuleFor(x => x.CategoryId)
            .NotEmpty();
    }
}
