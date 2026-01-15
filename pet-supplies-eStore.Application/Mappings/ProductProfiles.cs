using AutoMapper;
using pet_supplies_eStore.Application.Models.Image;
using pet_supplies_eStore.Application.Models.Product;
using pet_supplies_eStore.Application.Models.ProductVariant;
using pet_supplies_eStore.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pet_supplies_eStore.Application.Mappings
{
    public sealed class ProductProfile : Profile
    {
        public ProductProfile()
        {
            // =============================
            // Product Create -> Product
            // =============================
            CreateMap<ProductCreateRequest, Product>()
                .ConstructUsing((src, ctx) =>
                {
                    return new Product
                    {
                        Id = Guid.NewGuid(),
                        BrandId = src.BrandId,
                        CategoryId = src.CategoryId,
                        TargetSpecies = src.TargetSpecies,
                        IsActive = true,
                    };
                })
                .AfterMap((src, dest) =>
                {
                    MappingHelpers.UpsertProductTranslation(dest, "en", src.Translations.En);
                    MappingHelpers.UpsertProductTranslation(dest, "ka", src.Translations.Ka);
                })
                .ForMember(d => d.Variants, o => o.Ignore())
                .ForMember(d => d.Images, o => o.Ignore());

            // =============================
            // Product -> ProductListItemDto
            // =============================
            CreateMap<Product, ProductListItemDto>()
                .ForMember(d => d.Name, o => o.MapFrom((src, dest, _, ctx) =>
                    MappingHelpers.GetProductName(src, MappingHelpers.GetCulture(ctx))))
                .ForMember(d => d.BrandName, o => o.MapFrom(s => s.Brand.Name))
                .ForMember(d => d.CategoryName, o => o.MapFrom((src, dest, _, ctx) =>
                    MappingHelpers.GetCategoryName(src.Category, MappingHelpers.GetCulture(ctx))))
                .ForMember(d => d.Species, o => o.MapFrom((src, dest, _, ctx) =>
                    MappingHelpers.ToLocalizedEnum(src.TargetSpecies, MappingHelpers.GetCulture(ctx))))
                .ForMember(d => d.Species, o => o.MapFrom((src, dest, _, ctx) => MappingHelpers.ToLocalizedEnum(src.TargetSpecies, MappingHelpers.GetCulture(ctx))))

                .ForMember(d => d.PriceFrom, o => o.MapFrom(s =>
                    s.Variants.Any(v => v.IsActive) ? s.Variants.Where(v => v.IsActive).Min(v => v.Price) : 0m))
                .ForMember(d => d.PriceOldFrom, o => o.MapFrom(s =>
                    s.Variants.Any(v => v.IsActive && v.OldPrice.HasValue)
                        ? s.Variants.Where(v => v.IsActive && v.OldPrice.HasValue).Min(v => v.OldPrice)
                        : (decimal?)null))
                .ForMember(d => d.HasDiscount, o => o.MapFrom(s =>
                    s.Variants.Any(v => v.IsActive && v.OldPrice.HasValue && v.OldPrice.Value > v.Price)))
                .ForMember(d => d.ThumbnailUrl, o => o.MapFrom(s =>
                    s.Images
                        .OrderByDescending(i => i.IsMain)
                        .ThenBy(i => i.DisplayOrder)
                        .Select(i => i.Url)
                        .FirstOrDefault()));

            // =============================
            // Product -> ProductDetailsDto
            // =============================
            CreateMap<Product, ProductDetailsDto>()
                .ForMember(d => d.Name, o => o.MapFrom((src, dest, _, ctx) =>
                    MappingHelpers.GetProductName(src, MappingHelpers.GetCulture(ctx))))
                .ForMember(d => d.ShortDescription, o => o.MapFrom((src, dest, _, ctx) =>
                    MappingHelpers.GetProductShortDescription(src, MappingHelpers.GetCulture(ctx))))
                .ForMember(d => d.Description, o => o.MapFrom((src, dest, _, ctx) =>
                    MappingHelpers.GetProductDescription(src, MappingHelpers.GetCulture(ctx))))
                .ForMember(d => d.BrandName, o => o.MapFrom(s => s.Brand.Name))
                .ForMember(d => d.CategoryName, o => o.MapFrom((src, dest, _, ctx) =>
                    MappingHelpers.GetCategoryName(src.Category, MappingHelpers.GetCulture(ctx))))
                .ForMember(d => d.PetTypeLabel, o => o.MapFrom((src, dest, _, ctx) =>
                    MappingHelpers.ToLocalizedEnum(src.TargetSpecies, MappingHelpers.GetCulture(ctx))))
                .ForMember(d => d.ThumbnailUrl, o => o.MapFrom(s =>
                    s.Images
                        .OrderByDescending(i => i.IsMain)
                        .ThenBy(i => i.DisplayOrder)
                        .Select(i => i.Url)
                        .FirstOrDefault()))
                .ForMember(d => d.ImageUrls, o => o.MapFrom(s =>
                    s.Images
                        .OrderByDescending(i => i.IsMain)
                        .ThenBy(i => i.DisplayOrder)
                        .Select(i => i.Url)
                        .ToList()))
                .ForMember(d => d.PriceFrom, o => o.MapFrom(s =>
                    s.Variants.Any(v => v.IsActive) ? s.Variants.Where(v => v.IsActive).Min(v => v.Price) : 0m))
                .ForMember(d => d.PriceOldFrom, o => o.MapFrom(s =>
                    s.Variants.Any(v => v.IsActive && v.OldPrice.HasValue)
                        ? s.Variants.Where(v => v.IsActive && v.OldPrice.HasValue).Min(v => v.OldPrice)
                        : (decimal?)null))
                .ForMember(d => d.HasDiscount, o => o.MapFrom(s =>
                    s.Variants.Any(v => v.IsActive && v.OldPrice.HasValue && v.OldPrice.Value > v.Price)))
                .ForMember(d => d.Variants, o => o.MapFrom((src, dest, _, ctx) =>
                    src.Variants
                        .Where(v => v.IsActive)
                        .OrderBy(v => v.Price)
                        .ToList()));

            // =============================
            // Variant -> Variant DTO
            // =============================
            CreateMap<ProductVariant, ProductVariantDto>()
                .ForMember(d => d.LifeStage, o => o.MapFrom((src, dest, _, ctx)
                => src.LifeStage.HasValue ? MappingHelpers.ToLocalizedEnum(src.LifeStage.Value, MappingHelpers.GetCulture(ctx)) : null))
                .ForMember(d => d.BreedSize, o => o.MapFrom((src, dest, _, ctx) => src.BreedSize.HasValue ?
                MappingHelpers.ToLocalizedEnum(src.BreedSize.Value, MappingHelpers.GetCulture(ctx)) : null));

            CreateMap<ProductVariantCreateRequest, ProductVariant>()
                    .ConstructUsing(src =>
                        new ProductVariant(
                            Guid.Empty, // productId
                            src.Price,
                            src.StockQuantity,
                            src.WeightGrams,
                            src.PackSizeLabel,
                            src.Flavor,
                            src.LifeStage,
                            src.BreedSize,
                            src.Sku
                        ));

            // =============================
            // Images
            // =============================
            CreateMap<ProductImage, ProductImageDto>()
                .ReverseMap()
                .ForMember(d => d.Product, o => o.Ignore());
        }
    }
}
