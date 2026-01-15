using Microsoft.AspNetCore.Mvc;
using pet_supplies_eStore.Application.Common;
using pet_supplies_eStore.Application.Contracts.IServices;
using pet_supplies_eStore.Application.Models;
using pet_supplies_eStore.Application.Models.Product;
using pet_supplies_eStore.Application.Models.ProductVariant;

namespace pet_supplies_eStore.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public sealed class ProductsController : ControllerBase
    {
        private readonly IProductService _products;

        public ProductsController(IProductService products)
        {
            _products = products;
        }

        // =========================================================
        // Helper: resolve culture (query param overrides header)
        // =========================================================
        private string ResolveCulture(string? culture)
        {
            if (!string.IsNullOrWhiteSpace(culture))
                return culture;

            var header = Request.Headers.AcceptLanguage.ToString();
            if (!string.IsNullOrWhiteSpace(header))
            {
                var first = header.Split(',', StringSplitOptions.RemoveEmptyEntries)[0];
                return first.Trim();
            }

            return "en";
        }

        // =========================================================
        // READ
        // =========================================================

        // GET: api/products/search?page=1&size=20&culture=en
        [HttpGet("search")]
        [ProducesResponseType(typeof(PagedList<ProductListItemDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<PagedList<ProductListItemDto>>> Search(
            [FromQuery] ProductSearchQuery query,
            [FromQuery] string? culture,
            CancellationToken ct)
        {
            var resolvedCulture = ResolveCulture(culture);
            var result = await _products.SearchAsync(query, resolvedCulture, ct);
            return Ok(result);
        }

        // GET: api/products/{id}?culture=en
        [HttpGet("{id:guid}")]
        [ProducesResponseType(typeof(ProductDetailsDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ProductDetailsDto>> GetById(
            [FromRoute] Guid id,
            [FromQuery] string? culture,
            CancellationToken ct)
        {
            var resolvedCulture = ResolveCulture(culture);
            var result = await _products.GetByIdAsync(id, resolvedCulture, ct);

            return result is null ? NotFound() : Ok(result);
        }

        // GET: api/products/category/slug/{slug}?pageNumber=1&pageSize=20&culture=en
        [HttpGet("category/slug/{slug}")]
        [ProducesResponseType(typeof(PagedList<ProductListItemDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<PagedList<ProductListItemDto>>> GetByCategorySlug(
            [FromRoute] string slug,
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 20,
            [FromQuery] string? culture = null,
            CancellationToken ct = default)
        {
            var resolvedCulture = ResolveCulture(culture);
            var result = await _products.GetByCategorySlugAsync(slug, pageNumber, pageSize, resolvedCulture, ct);
            return Ok(result);
        }

        // GET: api/products/category/{categoryId}?pageNumber=1&pageSize=20&culture=en
        [HttpGet("category/{categoryId:guid}")]
        [ProducesResponseType(typeof(PagedList<ProductListItemDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<PagedList<ProductListItemDto>>> GetByCategoryId(
            [FromRoute] Guid categoryId,
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 20,
            [FromQuery] string? culture = null,
            CancellationToken ct = default)
        {
            var resolvedCulture = ResolveCulture(culture);
            var result = await _products.GetByCategoryIdAsync(categoryId, pageNumber, pageSize, resolvedCulture, ct);
            return Ok(result);
        }

        // GET: api/products/brand/{brandId}?pageNumber=1&pageSize=20&culture=en
        [HttpGet("brand/{brandId:guid}")]
        [ProducesResponseType(typeof(PagedList<ProductListItemDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<PagedList<ProductListItemDto>>> GetByBrandId(
            [FromRoute] Guid brandId,
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 20,
            [FromQuery] string? culture = null,
            CancellationToken ct = default)
        {
            var resolvedCulture = ResolveCulture(culture);
            var result = await _products.GetByBrandIdAsync(brandId, pageNumber, pageSize, resolvedCulture, ct);
            return Ok(result);
        }

        // GET: api/products/latest?count=12&culture=en
        [HttpGet("latest")]
        [ProducesResponseType(typeof(IReadOnlyList<ProductListItemDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<IReadOnlyList<ProductListItemDto>>> GetLatest(
            [FromQuery] int count = 12,
            [FromQuery] string? culture = null,
            CancellationToken ct = default)
        {
            var resolvedCulture = ResolveCulture(culture);
            var result = await _products.GetLatestAsync(count, resolvedCulture, ct);
            return Ok(result);
        }

        // GET: api/products/discounted?page=1&size=20&culture=en
        [HttpGet("discounted")]
        [ProducesResponseType(typeof(PagedList<ProductListItemDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<PagedList<ProductListItemDto>>> GetDiscounted(
            [FromQuery] int page = 1,
            [FromQuery] int size = 20,
            [FromQuery] string? culture = null,
            CancellationToken ct = default)
        {
            var resolvedCulture = ResolveCulture(culture);
            var result = await _products.GetDiscountedAsync(page, size, resolvedCulture, ct);
            return Ok(result);
        }

        // =========================================================
        // WRITE
        // =========================================================

        // POST: api/products?culture=en
        [HttpPost]
        [ProducesResponseType(typeof(ProductDetailsDto), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<ProductDetailsDto>> Create(
            [FromBody] ProductCreateRequest request,
            [FromQuery] string? culture,
            CancellationToken ct)
        {
            var resolvedCulture = ResolveCulture(culture);

            var created = await _products.CreateAsync(request, resolvedCulture, ct);

            // created.Id is available on dto
            return CreatedAtAction(nameof(GetById), new { id = created.Id, culture = resolvedCulture }, created);
        }

        // PUT: api/products/{id}
        [HttpPut("{id:guid}")]
        [ProducesResponseType(typeof(ProductDetailsDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<ProductDetailsDto>> Update(
            [FromRoute] Guid id,
            [FromBody] ProductUpdateRequest request,
            CancellationToken ct)
        {
            var updated = await _products.UpdateAsync(id, request, ct);
            return Ok(updated);
        }

        // PUT: api/products/{id}/translations?culture=en
        [HttpPut("{id:guid}/translations")]
        [ProducesResponseType(typeof(ProductDetailsDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ProductDetailsDto>> UpdateTranslations(
            [FromRoute] Guid id,
            [FromBody] ProductTranslationsRequest translations,
            [FromQuery] string? culture,
            CancellationToken ct)
        {
            var resolvedCulture = ResolveCulture(culture);
            var updated = await _products.UpdateTranslationsAsync(id, translations, resolvedCulture, ct);

            return updated is null ? NotFound() : Ok(updated);
        }

        // POST: api/products/{productId}/variants
        [HttpPost("{productId:guid}/variants")]
        [ProducesResponseType(typeof(ProductVariantDto), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<ProductVariantDto>> AddVariant(
            [FromRoute] Guid productId,
            [FromBody] ProductVariantCreateRequest request,
            CancellationToken ct)
        {
            var created = await _products.AddVariants(productId, request, ct);

            // If you later create GET variant endpoint, you can use CreatedAtAction.
            return StatusCode(StatusCodes.Status201Created, created);
        }

        // PATCH: api/products/variants/{variantId}/stock?quantity=10
        [HttpPatch("variants/{variantId:guid}/stock")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        public async Task<IActionResult> ChangeVariantStock(
            [FromRoute] Guid variantId,
            [FromQuery] int quantity,
            CancellationToken ct)
        {
            await _products.ChangeVariantStockAsync(variantId, quantity, ct);
            return NoContent();
        }

        // DELETE: api/products/variants/{variantId}   (soft delete)
        [HttpDelete("variants/{variantId:guid}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        public async Task<IActionResult> SoftDeleteVariant(
            [FromRoute] Guid variantId,
            CancellationToken ct)
        {
            await _products.SoftDeleteVariantAsync(variantId, deletedBy: null, ct);
            return NoContent();
        }
    }
}
