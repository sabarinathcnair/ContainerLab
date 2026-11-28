using CategoryService.Core.Entities;
using CategoryService.Core.Interfaces;
using CategoryService.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CategoryService.Infrastructure.Repositories;

public sealed class CategoryRepository(CategoryDbContext dbContext) : ICategoryRepository
{
    public async Task<IReadOnlyList<Category>> GetAsync(
        bool? isActive,
        string? search,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        var query = dbContext.Categories.AsNoTracking().AsQueryable();

        if (isActive.HasValue)
        {
            query = query.Where(category => category.IsActive == isActive.Value);
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            var normalizedSearch = search.Trim();
            query = query.Where(category => category.Name.Contains(normalizedSearch));
        }

        return await query
            .OrderBy(category => category.Name)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);
    }

    public Task<Category?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        dbContext.Categories.SingleOrDefaultAsync(category => category.Id == id, cancellationToken);

    public Task<bool> ExistsByNameAsync(
        string name,
        Guid? excludingId = null,
        CancellationToken cancellationToken = default)
    {
        var normalizedName = name.Trim();
        var query = dbContext.Categories.Where(category => category.Name == normalizedName);

        if (excludingId.HasValue)
        {
            query = query.Where(category => category.Id != excludingId.Value);
        }

        return query.AnyAsync(cancellationToken);
    }

    public Task AddAsync(Category category, CancellationToken cancellationToken = default) =>
        dbContext.Categories.AddAsync(category, cancellationToken).AsTask();

    public Task SaveChangesAsync(CancellationToken cancellationToken = default) =>
        dbContext.SaveChangesAsync(cancellationToken);
}
