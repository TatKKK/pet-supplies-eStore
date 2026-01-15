using AutoMapper;
using pet_supplies_eStore.Application.Contracts.IServices;
using pet_supplies_eStore.Application.Contracts.Persistence;
using pet_supplies_eStore.Application.Exceptions;
using pet_supplies_eStore.Application.Mappings;
using pet_supplies_eStore.Application.Models.Category;
using pet_supplies_eStore.Domain.Entities;
using System.Globalization;
using System.Text.RegularExpressions;

namespace pet_supplies_eStore.Application.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly IUnitOfWork _uow;
        private readonly IMapper _mapper;

        public CategoryService(IUnitOfWork uow, IMapper mapper)
        {
            _uow = uow ?? throw new ArgumentNullException(nameof(uow));
            _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
        }

        public async Task<CategoryDto> CreateAsync(CategoryCreateRequest request, CancellationToken ct = default)
        {
            var repo = _uow.Repository<ICategoryRepository>();
            var slug = MappingHelpers.Slugify(request.Slug);
            var existing = await repo.GetBySlugAsync(slug, ct);
            if (existing != null)
            {
                throw new InvalidOperationException($"The slug '{slug}' is already in use.");
            }

            var category = new Category
            {
                Slug = slug,
                Code = request.Code.Trim().ToUpperInvariant(),
                ParentId = request.ParentId,
                TargetSpecies = request.TargetSpecies,
                DisplayOrder = request.DisplayOrder,
                IsActive = request.IsActive
            };

            MappingHelpers.UpsertCategoryTranslation(category, "en", request.Translations.En);
            MappingHelpers.UpsertCategoryTranslation(category, "ka", request.Translations.Ka);

            await repo.AddAsync(category, ct);
            await _uow.SaveChangesAsync(ct);

            return _mapper.Map<CategoryDto>(category, opt => opt.Items["culture"] = "en");
        }

        public async Task<CategoryDto> UpdateAsync(Guid id, CategoryUpdateRequest request, CancellationToken ct = default)
        {
            var repo = _uow.Repository<ICategoryRepository>();
            var category = await repo.GetByIdAsync(id, ct);

            if (category == null)
                throw new KeyNotFoundException($"Category with ID {id} not found.");

            category.Slug = MappingHelpers.Slugify(request.Slug);
            category.Code = request.Code.Trim().ToUpperInvariant();
            category.ParentId = request.ParentId;
            category.DisplayOrder = request.DisplayOrder;
            category.IsActive = request.IsActive;

            MappingHelpers.UpsertCategoryTranslation(category, "en", request.Translations.En);
            MappingHelpers.UpsertCategoryTranslation(category, "ka", request.Translations.Ka);

            repo.Update(category);
            await _uow.SaveChangesAsync(ct);

            return _mapper.Map<CategoryDto>(category, opt => opt.Items["culture"] = "en");
        }

        public async Task DeleteAsync(Guid id, CancellationToken ct = default)
        {
            var repo = _uow.Repository<ICategoryRepository>();
            var category = await repo.GetByIdAsync(id, ct);

            if (category == null)
                throw new KeyNotFoundException($"Category {id} not found.");

            repo.Remove(category);
            await _uow.SaveChangesAsync(ct);
        }

        public async Task<CategoryDto?> GetByIdAsync(Guid id, string culture, CancellationToken ct = default)
        {
            var repo = _uow.Repository<ICategoryRepository>();

            culture = MappingHelpers.NormalizeCulture(culture);

            var category = await repo.GetByIdAsync(id, ct);

            return category == null
                ? null
                : _mapper.Map<CategoryDto>(category, opt => opt.Items["culture"] = culture);
        }

        public async Task<IReadOnlyList<CategoryTreeDto>> GetTreeAsync(string culture, CancellationToken ct = default)
        {
            var repo = _uow.Repository<ICategoryRepository>();
            culture = MappingHelpers.NormalizeCulture(culture);

            var allCategories = await repo.GetAllFlatAsync(ct);

            var rootCategories = allCategories
               .Where(c => c.ParentId == null)
               .OrderBy(c => c.DisplayOrder);

            return rootCategories
                .Select(c => _mapper.Map<CategoryTreeDto>(c, opt => opt.Items["culture"] = culture))
                .ToList();
        }

        public async Task<IReadOnlyList<CategoryDto>> GetAllFlatAsync(string culture, CancellationToken ct = default)
        {
            var repo = _uow.Repository<ICategoryRepository>();
            culture = MappingHelpers.NormalizeCulture(culture);

            var categories = await repo.GetAllFlatAsync(ct);
            return categories.Select(c => _mapper.Map<CategoryDto>(c, opt => opt.Items["culture"] = culture)).ToList();

        }

        public async Task<CategoryDto?> GetBySlugAsync(string slug, string culture, CancellationToken ct = default)
        {
            var repo = _uow.Repository<ICategoryRepository>();
            culture = MappingHelpers.NormalizeCulture(culture);

            var category = await repo.GetBySlugAsync(slug, ct);
            return category == null
                ? null
                : _mapper.Map<CategoryDto>(category, opt => opt.Items["culture"] = culture);

        }


    }
}
