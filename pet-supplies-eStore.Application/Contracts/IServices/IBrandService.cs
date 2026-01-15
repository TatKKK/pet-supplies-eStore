using pet_supplies_eStore.Application.Models.Brand;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pet_supplies_eStore.Application.Contracts.IServices
{
    public interface IBrandService
    {
        Task<BrandDto> CreateAsync(BrandCreateRequest request, CancellationToken ct = default);
        Task<BrandDto> UpdateAsync(Guid id, BrandUpdateRequest request, CancellationToken ct = default);
        Task<IReadOnlyList<BrandDto>> GetAllActiveAsync(CancellationToken ct = default);
        Task<BrandDto?> GetByIdAsync(Guid id, CancellationToken ct = default);

        Task DeactivateAsync(Guid id, CancellationToken ct = default);
        Task SoftDeleteAsync(Guid id, string? deletedBy = null, CancellationToken ct = default);

    }
}
