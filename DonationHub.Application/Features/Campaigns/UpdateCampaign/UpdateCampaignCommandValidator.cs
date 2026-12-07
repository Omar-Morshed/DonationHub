using FluentValidation;

namespace DonationHub.Application.Features.Campaigns.UpdateCampaign;

public class UpdateCampaignCommandValidator : AbstractValidator<UpdateCampaignCommand>
{
    public UpdateCampaignCommandValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
        RuleFor(x => x.TitleAr).NotEmpty().MaximumLength(200);
        RuleFor(x => x.TitleEn).NotEmpty().MaximumLength(200);
        RuleFor(x => x.DescriptionAr).NotEmpty().MaximumLength(2000);
        RuleFor(x => x.DescriptionEn).NotEmpty().MaximumLength(2000);
        RuleFor(x => x.GoalAmount).GreaterThan(0);
        RuleFor(x => x.EndDate).NotEmpty();
        RuleFor(x => x.CategoryId).NotEmpty();
        RuleFor(x => x.RowVersion).NotEmpty()
            .Must(v => v is { Length: 8 })
            .WithMessage("RowVersion must be the 8-byte value returned by the API.");
    }
}
