using Microsoft.AspNetCore.Identity;
using pet_supplies_eStore.Application.Contracts.Identity;
using pet_supplies_eStore.Application.Models.Identity;
using pet_supplies_eStore.Domain.Identity;
using pet_supplies_eStore.Infrastructure.Identity.Jwt;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pet_supplies_eStore.Infrastructure.Identity.Services
{
    public class IdentityService : IIdentityService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly IJwtTokenFactory _jwtTokenFactory;

        public IdentityService(
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager,
            IJwtTokenFactory jwtTokenFactory)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _jwtTokenFactory = jwtTokenFactory;
        }

        public async Task<AuthResult> RegisterAsync(RegisterRequest request, CancellationToken ct = default)
        {
            var user = new ApplicationUser
            {
                Id = Guid.NewGuid(),
                UserName = request.Email,
                Email = request.Email,
                EmailConfirmed = true
            };

            var result = await _userManager.CreateAsync(user, request.Password);
            if (!result.Succeeded)
            {
                return AuthResult.Failed(result.Errors.Select(e => e.Description));
            }

            // Default role e.g. Customer
            await _userManager.AddToRoleAsync(user, Roles.Customer);

            var token = await _jwtTokenFactory.CreateTokenAsync(user);
            return AuthResult.Success(token);
        }

        public async Task<AuthResult> LoginAsync(LoginRequest request, CancellationToken ct = default)
        {
            var user = await _userManager.FindByEmailAsync(request.Email);
            if (user == null)
                return AuthResult.Failed("Invalid credentials");

            var check = await _signInManager.CheckPasswordSignInAsync(user, request.Password, false);
            if (!check.Succeeded)
                return AuthResult.Failed("Invalid credentials");

            var token = await _jwtTokenFactory.CreateTokenAsync(user);
            return AuthResult.Success(token);
        }

        public Task LogoutAsync(CancellationToken ct = default)
        {
            return _signInManager.SignOutAsync();
        }

        public async Task<bool> IsInRoleAsync(Guid userId, string role, CancellationToken ct = default)
        {
            var user = await _userManager.FindByIdAsync(userId.ToString());
            if (user is null) return false;
            return await _userManager.IsInRoleAsync(user, role);
        }
    }
}
