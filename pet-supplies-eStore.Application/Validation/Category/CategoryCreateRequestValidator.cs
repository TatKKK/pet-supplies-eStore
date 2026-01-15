using FluentValidation;
using pet_supplies_eStore.Application.Models.Category;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pet_supplies_eStore.Application.Validation.Category
{
    public class CategoryCreateRequestValidator : AbstractValidator<CategoryCreateRequest>
    {
        public CategoryCreateRequestValidator()
        {
            RuleFor(x => x.Slug)
                .NotEmpty().WithMessage("Slug is required.")
                .MaximumLength(100)
                .Matches(@"^[a-z0-9\-]+$").WithMessage("Slug may only contain lowercase letters, digits and hyphens.");

            RuleFor(x => x.Code)
                .NotEmpty().WithMessage("Code is required.")
                .MaximumLength(50)
                .Matches(@"^[A-Z0-9_]+$").WithMessage("Code may only contain uppercase letters, digits and underscores.");

            // Enum Validation
            RuleFor(x => x.TargetSpecies)
                .IsInEnum()
                .WithMessage("Invalid Target Species selected.");

            RuleFor(x => x.DisplayOrder)
                .GreaterThanOrEqualTo(0);

            RuleFor(x => x.Translations.En)
                .NotEmpty().MaximumLength(100);

            RuleFor(x => x.Translations.Ka)
                .NotEmpty().MaximumLength(100);
        }
    }
}
