using AutoMapper;
using FluentValidation;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.StaticFiles;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using pet_supplies_eStore.API.Middleware;
using pet_supplies_eStore.Application.Contracts.Persistence;
using pet_supplies_eStore.Application.Mappings;
using pet_supplies_eStore.Application.Security;
using pet_supplies_eStore.Application.Validation.Brand;
using pet_supplies_eStore.Domain.Identity;
using pet_supplies_eStore.Infrastructure;
using pet_supplies_eStore.Infrastructure.Repositories;
using System.Security.Claims;
using System.Text;
using System.Text.Json.Serialization;


namespace pet_supplies_eStore.API
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddCors(options =>
            {
                options.AddPolicy("AllowAll", policy =>
                {
                    policy.AllowAnyOrigin()
                          .AllowAnyMethod()
                          .AllowAnyHeader();
                });
            });

            builder.Services.AddProblemDetails();
            builder.Services.AddExceptionHandler<GlobalHandler>();
            builder.Services.AddControllers()
                .AddJsonOptions(o =>
                {
                    o.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
                });


            builder.Services
                .AddAuthentication("Bearer")
                .AddJwtBearer("Bearer", o =>
                {
                    o.RequireHttpsMetadata = false;
                    o.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuer = true,
                        ValidateAudience = true,
                        ValidateIssuerSigningKey = true,
                        ValidIssuer = builder.Configuration["Jwt:Issuer"],
                        ValidAudience = builder.Configuration["Jwt:Audience"],
                        IssuerSigningKey = new SymmetricSecurityKey(
                            Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]!)),
                        ClockSkew = TimeSpan.FromMinutes(1),
                        NameClaimType = ClaimTypes.Name,
                        RoleClaimType = ClaimTypes.Role
                    };
                });

            builder.Services.AddAuthorization(options =>
            {
                // Roles
                options.AddPolicy("AdminOnly", policy =>
                    policy.RequireRole(Roles.Admin));

                // Permissions
                options.AddPolicy(AppPermissions.ManageCatalog, policy =>
                    policy.RequireClaim("permission", AppPermissions.ManageCatalog));

                options.AddPolicy(AppPermissions.ManageOrders, policy =>
                    policy.RequireClaim("permission", AppPermissions.ManageOrders));

                options.AddPolicy(AppPermissions.PlaceOrder, policy =>
                    policy.RequireClaim("permission", AppPermissions.PlaceOrder));
            });




            // Swagger/OpenAPI
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen(c =>
            {
                c.SwaggerDoc("v1", new OpenApiInfo
                {
                    Title = "ZooHub API",
                    Version = "v1",
                    Description = "ZooHub Georgia backend (CRUD for catalog, orders, payments, etc.)"
                });
            });

            // App services
            builder.Services.AddInfrastructure(builder.Configuration);
            builder.Services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
            builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

            builder.Services.AddAutoMapper(typeof(BrandProfile));


            //builder.Services.AddScoped<IProductService, ProductService>();
            //builder.Services.AddScoped<IProductVariantService, ProductVariantService>();
            //builder.Services.AddScoped<IBrandService, BrandService>();
            //builder.Services.AddScoped<ICategoryService, CategoryService>();

            //builder.Services.AddFluentValidationAutoValidation();
            //builder.Services.AddFluentValidationClientsideAdapters();

            builder.Services.AddValidatorsFromAssemblyContaining<BrandCreateRequestValidator>();
            // es danarchenebsac avtomaturad daaregistrirebs tu sworad gavige

            var app = builder.Build();

            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI(c =>
                {
                    c.SwaggerEndpoint("/swagger/v1/swagger.json", "ZooHub API v1");
                    c.RoutePrefix = "swagger";
                });
            }

            var provider = new FileExtensionContentTypeProvider();
            provider.Mappings[".webp"] = "image/webp";
            app.UseHttpsRedirection();

            app.UseStaticFiles(new StaticFileOptions
            {
                ContentTypeProvider = provider
            });
            app.UseExceptionHandler();
            app.MapControllers();

            app.UseCors("AllowAll");
            app.UseAuthentication();
            app.UseAuthorization();


            app.Run();

        }
        }
    }
