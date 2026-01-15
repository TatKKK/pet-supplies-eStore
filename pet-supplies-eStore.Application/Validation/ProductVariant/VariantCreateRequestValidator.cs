using FluentValidation;
using pet_supplies_eStore.Application.Models.ProductVariant;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pet_supplies_eStore.Application.Validation.ProductVariant
{

    public class VariantCreateRequestValidator : AbstractValidator<ProductVariantCreateRequest>
    {
        public VariantCreateRequestValidator()
        {
            RuleFor(x => x.Price)
                .GreaterThan(0).WithMessage("Price must be greater than zero.");

            RuleFor(x => x.StockQuantity)
                .GreaterThanOrEqualTo(0);

            RuleFor(x => x.WeightGrams)
                .GreaterThan(0)
                .When(x => x.WeightGrams.HasValue);

            RuleFor(x => x.PackSizeLabel)
                .MaximumLength(50);

            RuleFor(x => x.Flavor)
                .MaximumLength(50);

            RuleFor(x => x.Sku)
                .MaximumLength(64);

            // Nullable Enum Validation
            // IsInEnum() automatically passes if the property is null.
            // It only fails if the property has a value that isn't in the Enum definition.
            RuleFor(x => x.LifeStage)
                .IsInEnum().WithMessage("Invalid Life Stage.");

            RuleFor(x => x.BreedSize)
                .IsInEnum().WithMessage("Invalid Breed Size.");

            // Complex Logic: Ensure variant is distinct in some way
            RuleFor(x => x)
                .Must(v => v.WeightGrams.HasValue ||
                           !string.IsNullOrWhiteSpace(v.PackSizeLabel) ||
                           !string.IsNullOrWhiteSpace(v.Flavor))
                .WithMessage("A variant must have at least a Weight, Pack Size, or Flavor defined.");
        }
    }

}
