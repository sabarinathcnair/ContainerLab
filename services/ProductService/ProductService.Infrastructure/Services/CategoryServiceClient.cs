using System.Net;
using System.Net.Http.Json;
using ProductService.Core.Interfaces;

namespace ProductService.Infrastructure.Services;

public sealed class CategoryServiceClient(HttpClient httpClient) : ICategoryServiceClient
{
    public async Task<bool> IsCategoryActiveAsync(Guid categoryId, CancellationToken cancellationToken = default)
    {
        if (httpClient.BaseAddress is null)
        {
            return true;
        }

        using var response = await httpClient.GetAsync($"api/categories/{categoryId}", cancellationToken);
        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            return false;
        }

        response.EnsureSuccessStatusCode();
        var category = await response.Content.ReadFromJsonAsync<CategoryResponse>(cancellationToken);
        return category?.IsActive == true;
    }

    private sealed record CategoryResponse(bool IsActive);
}
