using CategoryService.Core.Interfaces;
using CategoryService.Infrastructure.Persistence;
using CategoryService.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace CategoryService.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddCategoryInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("CategoryDatabase")
            ?? throw new InvalidOperationException("Connection string 'CategoryDatabase' was not configured.");

        services.AddDbContext<CategoryDbContext>(options => options.UseSqlite(connectionString));
        services.AddScoped<ICategoryRepository, CategoryRepository>();

        return services;
    }
}
