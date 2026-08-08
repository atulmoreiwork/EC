using Azure.Storage.Blobs;
using EC.Application.Interfaces;
using EC.Application.Interfaces.Repositories;
using EC.Application.Interfaces.Services;
using EC.Infrastructure.Configuration;
using EC.Infrastructure.Identity;
using EC.Infrastructure.Persistence.Contexts;
using EC.Infrastructure.Repositories;
using EC.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace EC.Infrastructure.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.Configure<JwtSettings>(
            configuration.GetSection("JwtSettings"));

        services.AddDbContext<ApplicationDbContext>(options =>
        {
            options.UseSqlServer(
                configuration.GetConnectionString("DefaultConnection"));
        });

        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IRoleRepository, RoleRepository>();
        services.AddScoped<IRefreshTokenRepository, RefreshTokenRepository>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped<IJwtService, JwtService>();
        services.AddScoped<IPasswordHasher, PasswordHasher>();
        services.AddScoped<ICategoryRepository, CategoryRepository>();
        services.Configure<AzureStorageSettings>(
         configuration.GetSection("AzureStorage"));

        services.AddSingleton<BlobServiceClient>(sp =>
        {
            var settings = sp
                .GetRequiredService<
                    IOptions<AzureStorageSettings>>()
                .Value;

            return new BlobServiceClient(
                settings.ConnectionString);
        });

        services.AddScoped<
            IBlobStorageService,
            AzureBlobStorageService>();
        return services;
    }
}
