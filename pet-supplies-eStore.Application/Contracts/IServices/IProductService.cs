using pet_supplies_eStore.Application.Common;
using pet_supplies_eStore.Application.Models;
using pet_supplies_eStore.Application.Models.Product;
using pet_supplies_eStore.Application.Models.ProductVariant;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pet_supplies_eStore.Application.Contracts.IServices
{
    public interface IProductService
    {
        Task<ProductDetailsDto> CreateAsync(ProductCreateRequest request, string culture, CancellationToken ct = default);

        Task<ProductDetailsDto> UpdateAsync(Guid id, ProductUpdateRequest request, CancellationToken ct = default);
        Task<ProductDetailsDto?> GetByIdAsync(Guid id, string culture, CancellationToken ct = default);

        Task<PagedList<ProductListItemDto>> GetByCategorySlugAsync(string slug, int page, int size, string culture, CancellationToken ct = default);
        Task<PagedList<ProductListItemDto>> GetByCategoryIdAsync(Guid categoryId, int page, int size, string culture, CancellationToken ct = default);

        Task<PagedList<ProductListItemDto>> GetByBrandIdAsync(Guid brandId, int page, int size, string culture, CancellationToken ct = default);

        Task<IReadOnlyList<ProductListItemDto>> GetLatestAsync(int count, string culture, CancellationToken ct = default);

        Task<PagedList<ProductListItemDto>> GetDiscountedAsync(int page, int size, string culture, CancellationToken ct = default);
        Task ChangeVariantStockAsync(Guid variantId, int newQuantity, CancellationToken ct = default);
        Task SoftDeleteVariantAsync(Guid variantId,string? deletedBy = null,CancellationToken ct = default);
        Task<PagedList<ProductListItemDto>> SearchAsync(ProductSearchQuery query, string culture, CancellationToken ct = default);
        Task<ProductVariantDto> AddVariants(Guid productId,ProductVariantCreateRequest request,CancellationToken ct = default);
        // Simple update translations
        Task<ProductDetailsDto?> UpdateTranslationsAsync(Guid productId, ProductTranslationsRequest translations, string culture, CancellationToken ct = default);
    }
}
