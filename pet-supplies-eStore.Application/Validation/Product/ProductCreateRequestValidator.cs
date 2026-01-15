using FluentValidation;
using pet_supplies_eStore.Application.Models.Product;
using pet_supplies_eStore.Application.Validation.ProductVariant;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pet_supplies_eStore.Application.Validation.Product
{
    public class ProductCreateRequestValidator : AbstractValidator<ProductCreateRequest>
    {
        public ProductCreateRequestValidator()
        {
            RuleFor(x => x.BrandId).NotEmpty();
            RuleFor(x => x.CategoryId).NotEmpty();

            // Enum Validation
            RuleFor(x => x.TargetSpecies)
                .IsInEnum()
                .WithMessage("Invalid Target Species selected.");

            // Translations
            RuleFor(x => x.Translations.En.Name).NotEmpty().MaximumLength(200);
            RuleFor(x => x.Translations.Ka.Name).NotEmpty().MaximumLength(200);

            // Variants Collection
            RuleFor(x => x.Variants)
                .NotEmpty().WithMessage("At least one variant is required.");

            RuleForEach(x => x.Variants)
                .SetValidator(new VariantCreateRequestValidator());

        }
    }
}
