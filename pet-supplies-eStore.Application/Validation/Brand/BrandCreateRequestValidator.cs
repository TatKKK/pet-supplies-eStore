using FluentValidation;
using pet_supplies_eStore.Application.Models.Brand;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pet_supplies_eStore.Application.Validation.Brand
{
    public class BrandCreateRequestValidator : AbstractValidator<BrandCreateRequest>
    {
        public BrandCreateRequestValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Brand name is required.")
                .MaximumLength(100).WithMessage("Brand name cannot exceed 100 characters.");

            RuleFor(x => x.Country)
                .MaximumLength(100)
                .When(x => !string.IsNullOrWhiteSpace(x.Country))
                .Matches(@"^[\p{L}\s\-]*$")
                .WithMessage("Country name contains invalid characters.");

            RuleFor(x => x.Website)
                .MaximumLength(200)
                .Must(BeAValidUrl)
                .When(x => !string.IsNullOrWhiteSpace(x.Website))
                .WithMessage("Website must be a valid URL (http or https).");
        }

        private static bool BeAValidUrl(string? website)
        {
            return Uri.TryCreate(website, UriKind.Absolute, out var uriResult)
                   && (uriResult.Scheme == Uri.UriSchemeHttp || uriResult.Scheme == Uri.UriSchemeHttps);
        }
    }

}
