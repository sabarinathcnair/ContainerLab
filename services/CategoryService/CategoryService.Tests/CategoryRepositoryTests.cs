using CategoryService.Core.Entities;
using CategoryService.Infrastructure.Persistence;
using CategoryService.Infrastructure.Repositories;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace CategoryService.Tests;

public sealed class CategoryRepositoryTests : IAsyncLifetime
{
    private SqliteConnection _connection = null!;
    private CategoryDbContext _context = null!;
    private CategoryRepository _repository = null!;

    public async Task InitializeAsync()
    {
        _connection = new SqliteConnection("DataSource=:memory:");
        await _connection.OpenAsync();
        var options = new DbContextOptionsBuilder<CategoryDbContext>()
            .UseSqlite(_connection)
            .Options;
        _context = new CategoryDbContext(options);
        await _context.Database.EnsureCreatedAsync();
        _repository = new CategoryRepository(_context);
    }

    public async Task DisposeAsync()
    {
        await _context.DisposeAsync();
        await _connection.DisposeAsync();
    }

    [Fact]
    public async Task AddAndGetById_ReturnsCategory()
    {
        var category = new Category("Books");
        await _repository.AddAsync(category);
        await _repository.SaveChangesAsync();

        var result = await _repository.GetByIdAsync(category.Id);

        Assert.NotNull(result);
        Assert.Equal(category.Id, result.Id);
    }

    [Fact]
    public async Task ExistsByName_IsCaseInsensitiveAndSupportsExclusion()
    {
        var category = new Category("Books");
        await _repository.AddAsync(category);
        await _repository.SaveChangesAsync();

        Assert.True(await _repository.ExistsByNameAsync("books"));
        Assert.False(await _repository.ExistsByNameAsync("books", category.Id));
    }

    [Fact]
    public async Task Get_DefaultActiveFilter_ExcludesInactiveCategories()
    {
        var active = new Category("Books");
        var inactive = new Category("Games");
        inactive.Deactivate();
        await _repository.AddAsync(active);
        await _repository.AddAsync(inactive);
        await _repository.SaveChangesAsync();

        var results = await _repository.GetAsync(true, null, 1, 20);

        var result = Assert.Single(results);
        Assert.Equal(active.Id, result.Id);
    }

    [Fact]
    public async Task UpdateAndSoftDelete_PersistsChanges()
    {
        var category = new Category("Books");
        await _repository.AddAsync(category);
        await _repository.SaveChangesAsync();

        category.UpdateDetails("Reading", "Updated");
        await _repository.SaveChangesAsync();
        category.Deactivate();
        await _repository.SaveChangesAsync();

        var result = await _repository.GetByIdAsync(category.Id);
        Assert.NotNull(result);
        Assert.Equal("Reading", result.Name);
        Assert.False(result.IsActive);
        Assert.NotNull(result.UpdatedAtUtc);
    }
}
