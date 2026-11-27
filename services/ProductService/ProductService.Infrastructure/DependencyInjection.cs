using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using ProductService.Core.Interfaces;
using ProductService.Infrastructure.Persistence;
using ProductService.Infrastructure.Repositories;
using ProductService.Infrastructure.Services;

namespace ProductService.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("ProductDatabase") ?? "Data Source=products.db";
        services.AddDbContext<ProductDbContext>(options => options.UseSqlite(connectionString));
        services.AddScoped<IProductRepository, ProductRepository>();

        var categoryBaseUrl = configuration["CategoryService:BaseUrl"];
        services.AddHttpClient<ICategoryServiceClient, CategoryServiceClient>(client =>
        {
            if (!string.IsNullOrWhiteSpace(categoryBaseUrl))
            {
                client.BaseAddress = new Uri(categoryBaseUrl, UriKind.Absolute);
            }
        });

        return services;
    }
}
