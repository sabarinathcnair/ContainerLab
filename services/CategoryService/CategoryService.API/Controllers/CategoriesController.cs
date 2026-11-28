using CategoryService.API.DTOs.Requests;
using CategoryService.API.DTOs.Responses;
using CategoryService.Core.Entities;
using CategoryService.Core.Exceptions;
using CategoryService.Core.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace CategoryService.API.Controllers;

[ApiController]
[Route("api/categories")]
public sealed class CategoriesController(ICategoryRepository repository) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<CategoryResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<CategoryResponse>>> GetAll(
        [FromQuery] bool? isActive,
        [FromQuery] string? search,
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        if (pageNumber < 1 || pageSize is < 1 or > 100)
        {
            return BadRequest("pageNumber must be at least 1 and pageSize must be between 1 and 100.");
        }

        var categories = await repository.GetAsync(
            isActive ?? true, search, pageNumber, pageSize, cancellationToken);

        return Ok(categories.Select(Map).ToList());
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(CategoryResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<CategoryResponse>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var category = await repository.GetByIdAsync(id, cancellationToken);
        return category is null ? NotFound() : Ok(Map(category));
    }

    [HttpGet("{id:guid}/validate")]
    [ProducesResponseType(typeof(CategoryValidationResponse), StatusCodes.Status200OK)]
    public async Task<ActionResult<CategoryValidationResponse>> Validate(Guid id, CancellationToken cancellationToken)
    {
        var category = await repository.GetByIdAsync(id, cancellationToken);
        var exists = category is not null;
        var isActive = category?.IsActive ?? false;
        return Ok(new CategoryValidationResponse(id, exists, isActive, exists && isActive));
    }

    [HttpPost]
    [ProducesResponseType(typeof(CategoryResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<CategoryResponse>> Create(
        CreateCategoryRequest request,
        CancellationToken cancellationToken)
    {
        if (await repository.ExistsByNameAsync(request.Name, cancellationToken: cancellationToken))
        {
            throw new DuplicateCategoryNameException(request.Name);
        }

        var category = new Category(request.Name, request.Description);
        await repository.AddAsync(category, cancellationToken);
        await repository.SaveChangesAsync(cancellationToken);

        return CreatedAtAction(nameof(GetById), new { id = category.Id }, Map(category));
    }

    [HttpPut("{id:guid}")]
    [ProducesResponseType(typeof(CategoryResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<CategoryResponse>> Update(
        Guid id,
        UpdateCategoryRequest request,
        CancellationToken cancellationToken)
    {
        var category = await repository.GetByIdAsync(id, cancellationToken);
        if (category is null)
        {
            return NotFound();
        }

        if (await repository.ExistsByNameAsync(request.Name, id, cancellationToken))
        {
            throw new DuplicateCategoryNameException(request.Name);
        }

        category.UpdateDetails(request.Name, request.Description);
        await repository.SaveChangesAsync(cancellationToken);
        return Ok(Map(category));
    }

    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        var category = await repository.GetByIdAsync(id, cancellationToken);
        if (category is null)
        {
            return NotFound();
        }

        category.Deactivate();
        await repository.SaveChangesAsync(cancellationToken);
        return NoContent();
    }

    private static CategoryResponse Map(Category category) => new(
        category.Id,
        category.Name,
        category.Description,
        category.IsActive,
        category.CreatedAtUtc,
        category.UpdatedAtUtc);
}
