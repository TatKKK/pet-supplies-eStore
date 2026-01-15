using AutoMapper;
using pet_supplies_eStore.Application.Models.Category;
using pet_supplies_eStore.Domain.Common.Enums;
using pet_supplies_eStore.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pet_supplies_eStore.Application.Mappings
{
    public sealed class CategoryProfile : Profile
    {
        public CategoryProfile()
        {
            CreateMap<CategoryCreateRequest, Category>()
                .ConstructUsing((src, ctx) =>
                {
                    var slug = string.IsNullOrWhiteSpace(src.Slug)
                        ? MappingHelpers.Slugify(src.Translations.En)
                        : src.Slug;

                    var code = string.IsNullOrWhiteSpace(src.Code)
                        ? src.Translations.En.Trim().ToUpperInvariant().Replace(" ", "_")
                        : src.Code;

                    return new Category(
                        slug: slug,
                        code: code,
                        targetSpecies: (TargetSpecies)src.TargetSpecies,
                        parentId: src.ParentId,
                        displayOrder: src.DisplayOrder
                    )
                    {
                        IsActive = src.IsActive
                    };
                })
                .AfterMap((src, dest) =>
                {
                    MappingHelpers.UpsertCategoryTranslation(dest, "en", src.Translations.En);
                    MappingHelpers.UpsertCategoryTranslation(dest, "ka", src.Translations.Ka);
                });

            // Category -> CategoryDto
            CreateMap<Category, CategoryDto>()
                .ForMember(d => d.Name, o => o.MapFrom((src, dest, _, ctx) => MappingHelpers.GetCategoryName(src, MappingHelpers.GetCulture(ctx))))
                .ForMember(d => d.Species, o => o.MapFrom((src, dest, _, ctx) =>
                MappingHelpers.ToLocalizedEnum(src.TargetSpecies, MappingHelpers.GetCulture(ctx))))
                .ForMember(d => d.ParentId, o => o.MapFrom(s => s.ParentId));

            // Category -> CategoryTreeDto
            CreateMap<Category, CategoryTreeDto>()
                .ForMember(d => d.Name, o => o.MapFrom((src, dest, _, ctx) =>
                    MappingHelpers.GetCategoryName(src, MappingHelpers.GetCulture(ctx))))
                .ForMember(d => d.PetTypeLabel, o => o.MapFrom((src, dest, _, ctx) =>
                    MappingHelpers.ToLocalizedEnum(src.TargetSpecies, MappingHelpers.GetCulture(ctx))))
                .ForMember(d => d.Children, o => o.MapFrom((src, dest, _, ctx) =>
                    src.Children
                        .OrderBy(c => c.DisplayOrder)
                        .ThenBy(c => MappingHelpers.GetCategoryName(c, MappingHelpers.GetCulture(ctx)))
                        .ToList()));
        }
    }
}

