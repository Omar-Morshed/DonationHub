// UpdateCategoryCommandValidator.cs
using FluentValidation;

namespace DonationHub.Application.Features.Categories.UpdateCategory;

public sealed class UpdateCategoryCommandValidator : AbstractValidator<UpdateCategoryCommand>
{
    public UpdateCategoryCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty();

        RuleFor(x => x.CategoryRequestDto.NameAr)
            .NotEmpty()
            .MaximumLength(100);

        RuleFor(x => x.CategoryRequestDto.NameEn)
            .NotEmpty()
            .MaximumLength(100);

        RuleFor(x => x.CategoryRequestDto.DescriptionAr)
            .MaximumLength(400);

        RuleFor(x => x.CategoryRequestDto.DescriptionEn)
            .MaximumLength(400);
    }
}