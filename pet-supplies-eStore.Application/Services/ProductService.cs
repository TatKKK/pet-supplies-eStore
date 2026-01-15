using AutoMapper;
using FluentValidation;
using pet_supplies_eStore.Application.Common;
using pet_supplies_eStore.Application.Contracts.IServices;
using pet_supplies_eStore.Application.Contracts.Persistence;
using pet_supplies_eStore.Application.Mappings;
using pet_supplies_eStore.Application.Models;
using pet_supplies_eStore.Application.Models.Product;
using pet_supplies_eStore.Application.Models.ProductVariant;
using pet_supplies_eStore.Domain.Entities;

namespace pet_supplies_eStore.Application.Services
{
    public sealed class ProductService : IProductService
    {
        private readonly IUnitOfWork _uow;
        private readonly IMapper _mapper;
        private readonly IValidator<ProductCreateRequest> _validator;

        public ProductService(
            IUnitOfWork unitOfWork,
            IMapper mapper,
            IValidator<ProductCreateRequest> validator)
        {
            _uow = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
            _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
            _validator = validator ?? throw new ArgumentNullException(nameof(validator));
        }

        // =========================================================
        // READ (Queries)
        // =========================================================

        public async Task<PagedList<ProductListItemDto>> SearchAsync(
            ProductSearchQuery query,
            string culture,
            CancellationToken ct = default)
        {
            culture = MappingHelpers.NormalizeCulture(culture);

            var productRepo = _uow.Repository<IProductRepository>();

            var page = query.Page <= 0 ? 1 : query.Page;
            var size = query.Size <= 0 ? 20 : query.Size;

            var paged = await productRepo.GetPagedReponseAsync(page, size, ct);

            var dtos = _mapper.Map<List<ProductListItemDto>>(paged.Items, opt =>
                opt.Items["culture"] = culture);

            return new PagedList<ProductListItemDto>(
                dtos, paged.TotalCount, paged.PageNumber, paged.PageSize);
        }

        public async Task<ProductDetailsDto?> GetByIdAsync(
            Guid id,
            string culture,
            CancellationToken ct = default)
        {
            culture = MappingHelpers.NormalizeCulture(culture);
            var product = await _uow.Repo<Product>().GetByIdAsync(id, ct);
            if (product is null) return null;

            return _mapper.Map<ProductDetailsDto>(product, opt =>
                opt.Items["culture"] = culture);
        }

        public async Task<PagedList<ProductListItemDto>> GetByCategorySlugAsync(
            string slug,
            int pageNumber,
            int pageSize,
            string culture,
            CancellationToken ct = default)
        {
            culture = MappingHelpers.NormalizeCulture(culture);

            var productsPage = await _uow.Repository<IProductRepository>()
                .GetByCategorySlugAsync(slug, pageNumber, pageSize, ct);

            return _mapper.MapPaged<Product, ProductListItemDto>(productsPage, culture);
        }

        public async Task<PagedList<ProductListItemDto>> GetByCategoryIdAsync(
            Guid categoryId,
            int pageNumber,
            int pageSize,
            string culture,
            CancellationToken ct = default)
        {
            culture = MappingHelpers.NormalizeCulture(culture);

            var productsPage = await _uow.Repository<IProductRepository>()
                .GetByCategoryIdAsync(categoryId, pageNumber, pageSize, ct);

            return _mapper.MapPaged<Product, ProductListItemDto>(productsPage, culture);
        }

        public async Task<PagedList<ProductListItemDto>> GetByBrandIdAsync(
            Guid brandId,
            int pageNumber,
            int pageSize,
            string culture,
            CancellationToken ct = default)
        {
            culture = MappingHelpers.NormalizeCulture(culture);

            var productsPage = await _uow.Repository<IProductRepository>()
                .GetByBrandIdAsync(brandId, pageNumber, pageSize, ct);

            return _mapper.MapPaged<Product, ProductListItemDto>(productsPage, culture);
        }

        public async Task<IReadOnlyList<ProductListItemDto>> GetLatestAsync(
            int count,
            string culture,
            CancellationToken ct = default)
        {
            culture = MappingHelpers.NormalizeCulture(culture);

            var latest = await _uow.Repository<IProductRepository>()
                .GetLatestAsync(count, ct);

            return latest
                .Select(p => _mapper.Map<ProductListItemDto>(p, opt => opt.Items["culture"] = culture))
                .ToList();
        }

        public async Task<PagedList<ProductListItemDto>> GetDiscountedAsync(
            int page,
            int size,
            string culture,
            CancellationToken ct = default)
        {
            culture = MappingHelpers.NormalizeCulture(culture);

            var productsPage = await _uow.Repository<IProductRepository>()
                .GetDiscountedAsync(page, size, ct);

            return _mapper.MapPaged<Product, ProductListItemDto>(productsPage, culture);
        }

        // =========================================================
        // WRITE (Commands)
        // =========================================================

        public async Task<ProductDetailsDto> CreateAsync(
            ProductCreateRequest request,
            string culture,
            CancellationToken ct = default)
        {
            await _validator.ValidateAndThrowAsync(request, ct);
            culture = MappingHelpers.NormalizeCulture(culture);

            var brand = await _uow.Repository<IBrandRepository>()
                .GetByIdAsync(request.BrandId, ct)
                ?? throw new InvalidOperationException($"Brand {request.BrandId} not found.");

            var category = await _uow.Repository<ICategoryRepository>()
                .GetByIdAsync(request.CategoryId, ct)
                ?? throw new InvalidOperationException($"Category {request.CategoryId} not found.");

            var productRepo = _uow.Repository<IProductRepository>();

            var productSlug = await ResolveSlugForCreateAsync(request, productRepo, ct);
            var productCode = await ResolveCodeForCreateAsync(request, brand.Name ?? "BRD", productRepo, ct);

            var product = new Product
            {
                Slug = productSlug,
                ProductCode = productCode,
                BrandId = request.BrandId,
                CategoryId = request.CategoryId,
                TargetSpecies = request.TargetSpecies,
                Brand = brand,
                Category = category,
            };

            MappingHelpers.UpsertProductTranslation(product, "en", request.Translations.En);
            MappingHelpers.UpsertProductTranslation(product, "ka", request.Translations.Ka);

            AddVariantsFromCreate(product, request);
            SetImages(product, request);

            await productRepo.AddAsync(product, ct);
            await _uow.SaveChangesAsync(ct);

            return _mapper.Map<ProductDetailsDto>(product, opt => opt.Items["culture"] = culture);
        }

        public async Task<ProductDetailsDto> UpdateAsync(
            Guid id,
            ProductUpdateRequest request,
            CancellationToken ct = default)
        {
            var productRepo = _uow.Repository<IProductRepository>();
            var product = await productRepo.GetByIdAsync(id, ct)
                ?? throw new InvalidOperationException($"Product {id} not found.");

            if (product.BrandId != request.BrandId)
            {
                var brand = await _uow.Repository<IBrandRepository>()
                    .GetByIdAsync(request.BrandId, ct)
                    ?? throw new InvalidOperationException($"Brand {request.BrandId} not found.");

                product.BrandId = request.BrandId;
                product.Brand = brand;
            }

            if (product.CategoryId != request.CategoryId)
            {
                var category = await _uow.Repository<ICategoryRepository>()
                    .GetByIdAsync(request.CategoryId, ct)
                    ?? throw new InvalidOperationException($"Category {request.CategoryId} not found.");

                product.CategoryId = request.CategoryId;
                product.Category = category;
            }

            product.TargetSpecies = request.TargetSpecies;
            product.IsActive = request.IsActive;

            if (!string.IsNullOrWhiteSpace(request.Slug))
            {
                var normalized = MappingHelpers.Slugify(request.Slug);

                if (product.Slug != normalized)
                {
                    if (!await productRepo.IsSlugUniqueAsync(normalized, ct))
                        throw new InvalidOperationException($"The slug '{normalized}' is already in use.");

                    product.Slug = normalized;
                }
            }

            await _uow.SaveChangesAsync(ct);

            return _mapper.Map<ProductDetailsDto>(product, opt => opt.Items["culture"] = "en");
        }

        public async Task<ProductDetailsDto?> UpdateTranslationsAsync(
            Guid productId,
            ProductTranslationsRequest translations,
            string culture,
            CancellationToken ct = default)
        {
            culture = MappingHelpers.NormalizeCulture(culture);

            var productRepo = _uow.Repository<IProductRepository>();
            var product = await productRepo.GetByIdAsync(productId, ct);
            if (product is null) return null;

            MappingHelpers.UpsertProductTranslation(product, "en", translations.En);
            MappingHelpers.UpsertProductTranslation(product, "ka", translations.Ka);

            productRepo.Update(product);
            await _uow.SaveChangesAsync(ct);

            return _mapper.Map<ProductDetailsDto>(product, opt => opt.Items["culture"] = culture);
        }

        // -------------------------
        // Variant commands
        // -------------------------

        public async Task<ProductVariantDto> AddVariants(
            Guid productId,
            ProductVariantCreateRequest request,
            CancellationToken ct = default)
        {
            var product = await _uow.Repository<IProductRepository>()
                .GetByIdAsync(productId, ct)
                ?? throw new InvalidOperationException("Product not found");

            product.AddVariant(
                price: request.Price,
                stock: request.StockQuantity,
                weightGrams: request.WeightGrams,
                flavor: request.Flavor,
                packSizeLabel: request.PackSizeLabel);

            var created = product.Variants.Last();

            created.OldPrice = request.OldPrice;
            created.LifeStage = request.LifeStage;
            created.BreedSize = request.BreedSize;

            await _uow.SaveChangesAsync(ct);

            return _mapper.Map<ProductVariantDto>(created);
        }

        public async Task ChangeVariantStockAsync(
            Guid variantId,
            int newQuantity,
            CancellationToken ct = default)
        {
            var variant = await _uow.Repo<ProductVariant>()
                .GetByIdAsync(variantId, ct)
                ?? throw new InvalidOperationException($"Variant {variantId} not found.");

            variant.ChangeStock(newQuantity);

            await _uow.SaveChangesAsync(ct);
        }

        public async Task SoftDeleteVariantAsync(
            Guid variantId,
            string? deletedBy = null,
            CancellationToken ct = default)
        {
            var variant = await _uow.Repo<ProductVariant>()
                .GetByIdAsync(variantId, ct)
                ?? throw new InvalidOperationException($"Variant {variantId} not found.");

            variant.IsActive = false;

            await _uow.SaveChangesAsync(ct);
        }

        // =========================================================
        // PRIVATE HELPERS
        // =========================================================

        private static void AddVariantsFromCreate(Product product, ProductCreateRequest request)
        {
            if (request.Variants is null) return;

            foreach (var variantRequest in request.Variants)
            {
                product.AddVariant(
                    price: variantRequest.Price,
                    stock: variantRequest.StockQuantity,
                    weightGrams: variantRequest.WeightGrams,
                    flavor: variantRequest.Flavor,
                    packSizeLabel: variantRequest.PackSizeLabel
                );

                var created = product.Variants.Last();
                created.OldPrice = variantRequest.OldPrice;
                created.LifeStage = variantRequest.LifeStage;
                created.BreedSize = variantRequest.BreedSize;
            }
        }

        private static void SetImages(Product product, ProductCreateRequest request)
        {
            if (request.Images == null || !request.Images.Any()) return;

            var anyMainRequested = request.Images.Any(i => i.IsMain);
            var index = 0;

            foreach (var img in request.Images)
            {
                var displayOrder = img.DisplayOrder != 0 ? img.DisplayOrder : index;

                var imageEntity = new ProductImage
                {
                    ProductId = product.Id,
                    Url = img.Url,
                    AltText = img.AltText,
                    DisplayOrder = displayOrder,
                    IsMain = false
                };

                product.Images.Add(imageEntity);
                index++;
            }

            if (anyMainRequested)
            {
                var mainDto = request.Images.First(i => i.IsMain);
                var match = product.Images.FirstOrDefault(x => x.Url == mainDto.Url);
                if (match != null) match.IsMain = true;
            }
            else
            {
                product.Images.First().IsMain = true;
            }
        }

        private async Task<string> ResolveSlugForCreateAsync(
            ProductCreateRequest request,
            IProductRepository productRepo,
            CancellationToken ct)
        {
            var baseName = request.Translations.En.Name;
            var slug = MappingHelpers.Slugify(baseName);

            if (!await productRepo.IsSlugUniqueAsync(slug, ct))
            {
                return $"{slug}-{Guid.NewGuid():N}".Substring(0, slug.Length + 1 + 6);
            }

            return slug;
        }

        private async Task<string> ResolveCodeForCreateAsync(
            ProductCreateRequest request,
            string brandName,
            IProductRepository productRepo,
            CancellationToken ct)
        {
            return await GenerateProductCodeAsync(brandName, request.Translations.En.Name, productRepo, ct);
        }

        private async Task<string> GenerateProductCodeAsync(
            string brandName,
            string productName,
            IProductRepository repo,
            CancellationToken ct)
        {
            static string SafeSubstring(string s) =>
                new string((s ?? "XXX").Where(char.IsLetterOrDigit).Take(3).ToArray()).ToUpperInvariant();

            var prefix = $"{SafeSubstring(brandName)}-{SafeSubstring(productName)}";

            if (await repo.IsCodeUniqueAsync(prefix, ct))
                return prefix;

            return $"{prefix}-{Guid.NewGuid():N}".Substring(0, prefix.Length + 1 + 4);
        }
    }
}
