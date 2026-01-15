using AutoMapper;
using pet_supplies_eStore.Application.Models.Enums;
using pet_supplies_eStore.Application.Models.Product;
using pet_supplies_eStore.Domain.Common.Enums;
using pet_supplies_eStore.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pet_supplies_eStore.Application.Mappings
{
    public static class MappingHelpers
    {
        private const string DefaultCulture = "en";

        public static string GetCulture(ResolutionContext ctx)
        {
            if (ctx.Items != null && ctx.Items.TryGetValue("culture", out var value)
            && value is string cultureStr && !string.IsNullOrWhiteSpace(cultureStr))
            {
                return NormalizeCulture(cultureStr);
            }
            return DefaultCulture;
        }

        public static string NormalizeCulture(string culture)
        {
            culture = culture.Trim().ToLowerInvariant();
            if (culture.StartsWith("ka")) return "ka";
            if (culture.StartsWith("en")) return "en";
            return DefaultCulture;
        }

        public static string Slugify(string source)
            => source.Trim().ToLowerInvariant().Replace(' ', '-');

        // --- Translation Helpers ---

        public static string GetCategoryName(Category category, string culture)
        {
            var hit = category.Translations.FirstOrDefault(t => t.Culture == culture)?.Name;
            if (!string.IsNullOrWhiteSpace(hit)) return hit;

            return category.Translations.FirstOrDefault(t => t.Culture == DefaultCulture)?.Name
                   ?? category.Translations.FirstOrDefault()?.Name
                   ?? category.Code;
        }

        public static string GetProductName(Product product, string culture)
        {
            var hit = product.Translations.FirstOrDefault(t => t.Culture == culture)?.Name;
            if (!string.IsNullOrWhiteSpace(hit)) return hit;

            return product.Translations.FirstOrDefault(t => t.Culture == DefaultCulture)?.Name
                   ?? product.Translations.FirstOrDefault()?.Name
                   ?? product.Slug;
        }

        public static string? GetProductShortDescription(Product product, string culture)
        {
            var hit = product.Translations.FirstOrDefault(t => t.Culture == culture)?.ShortDescription;
            if (!string.IsNullOrWhiteSpace(hit)) return hit;

            return product.Translations.FirstOrDefault(t => t.Culture == DefaultCulture)?.ShortDescription
                   ?? product.Translations.FirstOrDefault()?.ShortDescription;
        }

        public static string? GetProductDescription(Product product, string culture)
        {
            var hit = product.Translations.FirstOrDefault(t => t.Culture == culture)?.Description;
            if (!string.IsNullOrWhiteSpace(hit)) return hit;

            return product.Translations.FirstOrDefault(t => t.Culture == DefaultCulture)?.Description
                   ?? product.Translations.FirstOrDefault()?.Description;
        }

        // --- Upsert Helpers ---

        public static void UpsertCategoryTranslation(Category category, string culture, string name)
        {
            culture = NormalizeCulture(culture);
            var existing = category.Translations.FirstOrDefault(x => x.Culture == culture);
            if (existing is null)
            {
                category.Translations.Add(new CategoryTranslation
                {
                    CategoryId = category.Id,
                    Culture = culture,
                    Name = name.Trim()
                });
                return;
            }
            existing.Name = name.Trim();
        }

        public static void UpsertProductTranslation(Product product, string culture, ProductTextRequest text)
        {
            culture = NormalizeCulture(culture);
            var existing = product.Translations.FirstOrDefault(x => x.Culture == culture);
            if (existing is null)
            {
                product.Translations.Add(new ProductTranslation
                {
                    ProductId = product.Id,
                    Culture = culture,
                    Name = text.Name.Trim(),
                    ShortDescription = text.ShortDescription,
                    Description = text.Description
                });
                return;
            }
            existing.Name = text.Name.Trim();
            existing.ShortDescription = text.ShortDescription;
            existing.Description = text.Description;
        }

        // --- Enum Localization ---


        public static LocalizedEnumDto ToLocalizedEnum<TEnum>(TEnum value, string culture)
            where TEnum : struct, Enum
        {
            var code = value.ToString();
            return new LocalizedEnumDto
            {
                Code = code,
                Label = GetLocalizedLabel(typeof(TEnum).Name, code, culture)
            };
        }

        private static string GetLocalizedLabel(string enumName, string code, string culture)
        {
            if (culture != "ka") return code; // Default to Code if not Georgian

            return (enumName, code) switch
            {
                // TargetSpecies
                (nameof(TargetSpecies), nameof(TargetSpecies.Dog)) => "ძაღლი",
                (nameof(TargetSpecies), nameof(TargetSpecies.Cat)) => "კატა",
                (nameof(TargetSpecies), nameof(TargetSpecies.DogAndCat)) => "კატა და ძაღლი",
                (nameof(TargetSpecies), nameof(TargetSpecies.Bird)) => "ფრინველი",
                (nameof(TargetSpecies), nameof(TargetSpecies.SmallAnimal)) => "მღრღნელები",
                (nameof(TargetSpecies), nameof(TargetSpecies.Fish)) => "თევზი",
                (nameof(TargetSpecies), nameof(TargetSpecies.All)) => "ყველა",

                // LifeStage
                (nameof(LifeStage), nameof(LifeStage.Junior)) => "ლეკვი",
                (nameof(LifeStage), nameof(LifeStage.Adult)) => "ზრდასრული",
                (nameof(LifeStage), nameof(LifeStage.Senior)) => "ხანდაზმული",
                (nameof(LifeStage), nameof(LifeStage.AllStages)) => "ყველა ასაკის",

                // BreedSize
                (nameof(BreedSize), nameof(BreedSize.XSmall)) => "პატარა",
                (nameof(BreedSize), nameof(BreedSize.Small)) => "პატარა",
                (nameof(BreedSize), nameof(BreedSize.Medium)) => "საშუალო",
                (nameof(BreedSize), nameof(BreedSize.Large)) => "დიდი",
                (nameof(BreedSize), nameof(BreedSize.Giant)) => "გიგანტი",
                (nameof(BreedSize), nameof(BreedSize.AllBreeds)) => "ყველა ზომის",

                _ => code // Fallback
            };
        }
    }
}
