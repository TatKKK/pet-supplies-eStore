using AutoMapper;
using FluentValidation;
using pet_supplies_eStore.Application.Contracts.IServices;
using pet_supplies_eStore.Application.Contracts.Persistence;
using pet_supplies_eStore.Application.Models.Brand;
using pet_supplies_eStore.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pet_supplies_eStore.Application.Services
{
    public class BrandService : IBrandService
    {
        private readonly IUnitOfWork _uow;
        private readonly IMapper _mapper;
        private readonly IValidator<BrandCreateRequest> _validator;

        public BrandService(IUnitOfWork uow, IMapper mapper, IValidator<BrandCreateRequest> validator)
        {
            _uow = uow;
            _mapper = mapper;
            _validator = validator;
        }

        public async Task<BrandDto> CreateAsync(BrandCreateRequest request, CancellationToken ct)
        {
            var validationResult = await _validator.ValidateAsync(request, ct);
            if (!validationResult.IsValid)
                throw new ValidationException(validationResult.Errors);

            var brandRepo = _uow.Repository<IBrandRepository>();
            if (await brandRepo.ExistsByNameAsync(request.Name, ct))
            {
                throw new Exception($"Brand with name '{request.Name}' already exists.");

            }
            var entity = _mapper.Map<Brand>(request);
            await brandRepo.AddAsync(entity, ct);

            await _uow.SaveChangesAsync(ct);
            return _mapper.Map<BrandDto>(entity);
        }


        public async Task<BrandDto> UpdateAsync(Guid id, BrandUpdateRequest request, CancellationToken ct = default)
        {
            var repo = _uow.Repository<IBrandRepository>();
            var brand = await repo.GetByIdAsync(id, ct)
                        ?? throw new InvalidOperationException($"Brand {id} not found.");

            brand.Name = request.Name.Trim();
            brand.Country = request.Country?.Trim();
            brand.Website = request.Website?.Trim();

            repo.Update(brand);
            await _uow.SaveChangesAsync(ct);

            return _mapper.Map<BrandDto>(brand);
        }
        public async Task<IReadOnlyList<BrandDto>> GetAllActiveAsync(CancellationToken ct = default)
        {
            var brandRepo = _uow.Repository<IBrandRepository>();
            var entities = await brandRepo.GetAllActiveAsync(ct);
            return _mapper.Map<IReadOnlyList<BrandDto>>(entities);
        }
        public async Task<BrandDto?> GetByIdAsync(Guid id, CancellationToken ct = default)
        {
            var brandRepo = _uow.Repository<IBrandRepository>();
            var entity = await brandRepo.GetByIdAsync(id, ct);
            if (entity == null)
                return null;
            return _mapper.Map<BrandDto>(entity);
        }

        public async Task DeactivateAsync(Guid id, CancellationToken ct = default)
        {
            var repo = _uow.Repo<Brand>();
            var brand = await repo.GetByIdAsync(id, ct)
                        ?? throw new InvalidOperationException($"Brand {id} not found.");

            brand.Deactivate();
            repo.Update(brand);
            await _uow.SaveChangesAsync(ct);
        }

        public async Task SoftDeleteAsync(Guid id, string? deletedBy = null, CancellationToken ct = default)
        {
            var repo = _uow.Repository<IBrandRepository>();
            var brand = await repo.GetByIdAsync(id, ct)
                        ?? throw new InvalidOperationException($"Brand {id} not found.");

            repo.Remove(brand);
            await _uow.SaveChangesAsync(ct);
        }


    }
}
