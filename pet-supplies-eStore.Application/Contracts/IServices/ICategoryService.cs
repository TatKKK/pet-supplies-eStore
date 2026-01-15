using pet_supplies_eStore.Application.Models.Category;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pet_supplies_eStore.Application.Contracts.IServices
{
    public interface ICategoryService
    {
        Task<CategoryDto> CreateAsync(CategoryCreateRequest request, CancellationToken ct = default);
        Task<CategoryDto> UpdateAsync(Guid id, CategoryUpdateRequest request, CancellationToken ct = default);
        Task<CategoryDto?> GetByIdAsync(Guid id, string culture, CancellationToken ct = default);
        Task<IReadOnlyList<CategoryTreeDto>> GetTreeAsync(string culture, CancellationToken ct = default);
        Task<IReadOnlyList<CategoryDto>> GetAllFlatAsync(string culture, CancellationToken ct = default);
        Task<CategoryDto?> GetBySlugAsync(string slug, string culture, CancellationToken ct = default);
        Task DeleteAsync(Guid id, CancellationToken ct = default);
    }
}
