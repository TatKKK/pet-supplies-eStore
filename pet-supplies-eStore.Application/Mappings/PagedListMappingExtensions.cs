using AutoMapper;
using pet_supplies_eStore.Application.Common;

namespace pet_supplies_eStore.Application.Mappings
{
    public static class PagedListMappingExtensions
    {
        public static PagedList<TDest> MapPaged<TSource, TDest>(
            this IMapper mapper,
            PagedList<TSource> page,
            string culture)
        {
            var mapped = page.Items
                .Select(x => mapper.Map<TDest>(x, opt => opt.Items["culture"] = culture))
                .ToList();

            return new PagedList<TDest>(mapped, page.TotalCount, page.PageNumber, page.PageSize);
        }
    }
}
