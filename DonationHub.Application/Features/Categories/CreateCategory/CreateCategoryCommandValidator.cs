using FluentValidation;

namespace DonationHub.Application.Features.Categories.CreateCategory;

public class CreateCategoryCommandValidator : AbstractValidator<CreateCategoryCommand>
{
    public CreateCategoryCommandValidator()
    {
        RuleFor(x => x.NameAr)
            .NotEmpty()
            .MaximumLength(100);

        RuleFor(x => x.NameEn)
            .NotEmpty()
            .MaximumLength(100);

        RuleFor(x => x.DescriptionAr)
            .MaximumLength(400);

        RuleFor(x => x.DescriptionEn)
            .MaximumLength(400);
    }
}
