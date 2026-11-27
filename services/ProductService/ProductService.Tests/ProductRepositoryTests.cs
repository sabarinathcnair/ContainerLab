using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using ProductService.Core.Entities;
using ProductService.Infrastructure.Persistence;
using ProductService.Infrastructure.Repositories;

namespace ProductService.Tests;

public sealed class ProductRepositoryTests
{
    [Fact]
    public async Task GetAllAsync_ExcludesInactiveProducts()
    {
        await using var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();
        await using var dbContext = CreateDbContext(connection);
        await dbContext.Database.EnsureCreatedAsync();
        var repository = new ProductRepository(dbContext);
        var activeProduct = new Product("Active", null, 10, Guid.NewGuid());
        var inactiveProduct = new Product("Inactive", null, 20, Guid.NewGuid());
        inactiveProduct.Deactivate();

        await repository.AddAsync(activeProduct);
        await repository.AddAsync(inactiveProduct);
        await repository.SaveChangesAsync();

        var products = await repository.GetAllAsync();

        var product = Assert.Single(products);
        Assert.Equal(activeProduct.Id, product.Id);
    }

    private static ProductDbContext CreateDbContext(SqliteConnection connection) =>
        new(new DbContextOptionsBuilder<ProductDbContext>()
            .UseSqlite(connection)
            .Options);
}
