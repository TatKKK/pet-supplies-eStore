using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using pet_supplies_eStore.Application.Contracts.Identity;
using pet_supplies_eStore.Application.Models.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pet_supplies_eStore.Infrastructure.Identity.Services
{
    public class RoleService : IRoleService
    {
        private readonly RoleManager<ApplicationRole> _roleManager;
        private readonly UserManager<ApplicationUser> _userManager;

        public RoleService(
            RoleManager<ApplicationRole> roleManager,
            UserManager<ApplicationUser> userManager)
        {
            _roleManager = roleManager;
            _userManager = userManager;
        }

        public async Task<IReadOnlyList<RoleDto>> GetAllAsync(CancellationToken ct = default)
        {
            return await _roleManager.Roles
                .AsNoTracking()
                .OrderBy(r => r.Name)
                .Select(r => new RoleDto
                {
                    Id = r.Id,
                    Name = r.Name!,
                    IsDeleted = r.IsDeleted,
                    CreatedAt = r.CreatedAt,
                    UpdatedAt = r.UpdatedAt
                })
                .ToListAsync(ct);
        }

        public async Task<RoleDto?> GetByIdAsync(Guid id, CancellationToken ct = default)
        {
            var role = await _roleManager.Roles
                .AsNoTracking()
                .FirstOrDefaultAsync(r => r.Id == id, ct);

            if (role is null)
                return null;

            return MapToDto(role);
        }

        public async Task<RoleDto> CreateAsync(RoleCreateRequest request, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(request.Name))
                throw new ArgumentException("Role name is required.", nameof(request));

            if (await _roleManager.RoleExistsAsync(request.Name))
                throw new InvalidOperationException($"Role '{request.Name}' already exists.");

            var role = new ApplicationRole
            {
                Id = Guid.NewGuid(),
                Name = request.Name,
                NormalizedName = request.Name.ToUpperInvariant(),
                CreatedAt = DateTime.UtcNow,
                IsDeleted = false
            };

            var result = await _roleManager.CreateAsync(role);
            if (!result.Succeeded)
            {
                var errors = string.Join("; ", result.Errors.Select(e => e.Description));
                throw new InvalidOperationException($"Failed to create role: {errors}");
            }

            return MapToDto(role);
        }

        public async Task<RoleDto> UpdateAsync(Guid id, RoleUpdateRequest request, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(request.Name))
                throw new ArgumentException("Role name is required.", nameof(request));

            var role = await _roleManager.FindByIdAsync(id.ToString());
            if (role is null)
                throw new KeyNotFoundException("Role not found.");

            // Optional: check for duplicate name
            var existing = await _roleManager.FindByNameAsync(request.Name);
            if (existing is not null && existing.Id != id)
                throw new InvalidOperationException($"Another role with name '{request.Name}' already exists.");

            role.Name = request.Name;
            role.NormalizedName = request.Name.ToUpperInvariant();
            role.UpdatedAt = DateTime.UtcNow;

            var result = await _roleManager.UpdateAsync(role);
            if (!result.Succeeded)
            {
                var errors = string.Join("; ", result.Errors.Select(e => e.Description));
                throw new InvalidOperationException($"Failed to update role: {errors}");
            }

            return MapToDto(role);
        }

        public async Task DeleteAsync(Guid id, CancellationToken ct = default)
        {
            var role = await _roleManager.FindByIdAsync(id.ToString());
            if (role is null)
                return; // nothing to do

            // Soft delete
            role.IsDeleted = true;
            role.DeletedAt = DateTime.UtcNow;

            var result = await _roleManager.UpdateAsync(role);
            if (!result.Succeeded)
            {
                var errors = string.Join("; ", result.Errors.Select(e => e.Description));
                throw new InvalidOperationException($"Failed to delete role: {errors}");
            }
        }

        public async Task AssignToUserAsync(RoleAssignRequest request, CancellationToken ct = default)
        {
            var user = await _userManager.FindByIdAsync(request.UserId.ToString());
            if (user is null)
                throw new KeyNotFoundException("User not found.");

            if (!await _roleManager.RoleExistsAsync(request.RoleName))
                throw new KeyNotFoundException($"Role '{request.RoleName}' does not exist.");

            if (await _userManager.IsInRoleAsync(user, request.RoleName))
                return; // already assigned

            var result = await _userManager.AddToRoleAsync(user, request.RoleName);
            if (!result.Succeeded)
            {
                var errors = string.Join("; ", result.Errors.Select(e => e.Description));
                throw new InvalidOperationException($"Failed to assign role: {errors}");
            }
        }

        public async Task RemoveFromUserAsync(RoleAssignRequest request, CancellationToken ct = default)
        {
            var user = await _userManager.FindByIdAsync(request.UserId.ToString());
            if (user is null)
                throw new KeyNotFoundException("User not found.");

            if (!await _userManager.IsInRoleAsync(user, request.RoleName))
                return; // nothing to remove

            var result = await _userManager.RemoveFromRoleAsync(user, request.RoleName);
            if (!result.Succeeded)
            {
                var errors = string.Join("; ", result.Errors.Select(e => e.Description));
                throw new InvalidOperationException($"Failed to remove role: {errors}");
            }
        }

        private static RoleDto MapToDto(ApplicationRole role)
        {
            return new RoleDto
            {
                Id = role.Id,
                Name = role.Name!,
                IsDeleted = role.IsDeleted,
                CreatedAt = role.CreatedAt,
                UpdatedAt = role.UpdatedAt
            };
        }
    }
}
