using AutoMapper;
using pet_supplies_eStore.Application.Models.Brand;
using pet_supplies_eStore.Domain.Entities;

namespace pet_supplies_eStore.Application.Mappings
{

    public sealed class BrandProfile : Profile
    {
        public BrandProfile()
        {
            CreateMap<BrandCreateRequest, Brand>()
                .ConstructUsing(src => new Brand(
                    src.Name,
                    src.Country,
                    src.Website,
                    src.ImageUrl
                ));

            CreateMap<Brand, BrandDto>().ReverseMap();
        }
    }
}

