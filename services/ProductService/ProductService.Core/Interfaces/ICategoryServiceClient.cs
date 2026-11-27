namespace ProductService.Core.Interfaces;

public interface ICategoryServiceClient
{
    Task<bool> IsCategoryActiveAsync(Guid categoryId, CancellationToken cancellationToken = default);
}
