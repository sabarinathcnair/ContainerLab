using Microsoft.AspNetCore.Mvc;
using ProductService.Core.Entities;
using ProductService.Core.Exceptions;
using ProductService.Core.Interfaces;

namespace ProductService.API.Controllers;

[ApiController]
[Route("api/products")]
public sealed class ProductsController(
    IProductRepository productRepository,
    ICategoryServiceClient categoryServiceClient) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<ProductResponse>>> GetAll(CancellationToken cancellationToken)
    {
        var products = await productRepository.GetAllAsync(cancellationToken);
        return Ok(products.Select(ProductResponse.FromEntity).ToList());
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<ProductResponse>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var product = await productRepository.GetByIdAsync(id, cancellationToken);
        return product is null ? NotFound() : Ok(ProductResponse.FromEntity(product));
    }

    [HttpPost]
    public async Task<ActionResult<ProductResponse>> Create(ProductRequest request, CancellationToken cancellationToken)
    {
        if (!await categoryServiceClient.IsCategoryActiveAsync(request.CategoryId, cancellationToken))
        {
            return BadRequest("The category does not exist or is inactive.");
        }

        try
        {
            var product = new Product(request.Name, request.Description, request.Price, request.CategoryId);
            await productRepository.AddAsync(product, cancellationToken);
            await productRepository.SaveChangesAsync(cancellationToken);
            return CreatedAtAction(nameof(GetById), new { id = product.Id }, ProductResponse.FromEntity(product));
        }
        catch (DomainValidationException exception)
        {
            return BadRequest(exception.Message);
        }
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<ProductResponse>> Update(Guid id, ProductRequest request, CancellationToken cancellationToken)
    {
        var product = await productRepository.GetByIdAsync(id, cancellationToken);
        if (product is null)
        {
            return NotFound();
        }

        if (!await categoryServiceClient.IsCategoryActiveAsync(request.CategoryId, cancellationToken))
        {
            return BadRequest("The category does not exist or is inactive.");
        }

        try
        {
            product.UpdateDetails(request.Name, request.Description, request.Price, request.CategoryId);
            await productRepository.UpdateAsync(product, cancellationToken);
            await productRepository.SaveChangesAsync(cancellationToken);
            return Ok(ProductResponse.FromEntity(product));
        }
        catch (DomainValidationException exception)
        {
            return BadRequest(exception.Message);
        }
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        var product = await productRepository.GetByIdAsync(id, cancellationToken);
        if (product is null)
        {
            return NotFound();
        }

        product.Deactivate();
        await productRepository.UpdateAsync(product, cancellationToken);
        await productRepository.SaveChangesAsync(cancellationToken);
        return NoContent();
    }
}

public sealed record ProductRequest(string Name, string? Description, decimal Price, Guid CategoryId);

public sealed record ProductResponse(
    Guid Id,
    string Name,
    string? Description,
    decimal Price,
    Guid CategoryId,
    bool IsActive,
    DateTime CreatedAtUtc,
    DateTime? UpdatedAtUtc)
{
    public static ProductResponse FromEntity(Product product) => new(
        product.Id,
        product.Name,
        product.Description,
        product.Price,
        product.CategoryId,
        product.IsActive,
        product.CreatedAtUtc,
        product.UpdatedAtUtc);
}
