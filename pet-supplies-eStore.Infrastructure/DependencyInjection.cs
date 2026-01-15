using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options; // Add this using directive
using pet_supplies_eStore.Application.Contracts.Persistence;
using pet_supplies_eStore.Application.Models.Identity;
using pet_supplies_eStore.Infrastructure.Identity;
using pet_supplies_eStore.Infrastructure.Identity.Jwt;
using pet_supplies_eStore.Infrastructure.Persistence.Context;
using pet_supplies_eStore.Infrastructure.Persistence.Interceptors;
using pet_supplies_eStore.Infrastructure.Repositories;


namespace pet_supplies_eStore.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration config)
        {
            // ---------- Interceptors ----------
            services.AddSingleton<AuditingSaveChangesInterceptor>();
            services.AddSingleton(TimeProvider.System);
            services.AddHttpContextAccessor();

            // ---------- DbContext ----------
            services.AddDbContext<StoreDbContext>((serviceProvider, options) =>
            {
                options.UseSqlServer(
                    config.GetConnectionString("Default"),
                    sql => sql.MigrationsAssembly(typeof(StoreDbContext).Assembly.FullName)
                );

                options.AddInterceptors(serviceProvider.GetRequiredService<AuditingSaveChangesInterceptor>());
            });

            // ---------- Identity ----------
            services
                .AddIdentity<ApplicationUser, ApplicationRole>(options =>
                {
                    options.Password.RequiredLength = 8;
                    options.Password.RequireNonAlphanumeric = false;
                    options.User.RequireUniqueEmail = true;
                })
                .AddEntityFrameworkStores<StoreDbContext>()
                .AddDefaultTokenProviders();

            // ---------- JWT ----------
            services.Configure<JwtSettings>(options => config.GetSection("Jwt"));
            services.AddScoped<IJwtTokenFactory, JwtTokenFactory>();

            // ---------- Repositories + UoW ----------
            services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
            // Custom read/query repo
            services.AddScoped<IProductRepository, ProductRepository>();
            services.AddScoped<IBrandRepository, BrandRepository>();
            services.AddScoped<ICategoryRepository, CategoryRepository>();
            services.AddScoped<IProductVariantRepository, ProductVariantRepository>();

            services.AddScoped<IUnitOfWork, UnitOfWork>();

            return services;
        }
    }

}
