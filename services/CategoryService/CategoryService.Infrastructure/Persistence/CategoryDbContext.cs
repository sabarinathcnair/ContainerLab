using CategoryService.Core.Entities;
using Microsoft.EntityFrameworkCore;

namespace CategoryService.Infrastructure.Persistence;

public sealed class CategoryDbContext(DbContextOptions<CategoryDbContext> options) : DbContext(options)
{
    public DbSet<Category> Categories => Set<Category>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(CategoryDbContext).Assembly);
    }
}
