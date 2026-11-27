using ProductService.Core.Exceptions;

namespace ProductService.Core.Entities;

public sealed class Product
{
    private Product()
    {
    }

    public Product(string name, string? description, decimal price, Guid categoryId)
    {
        Id = Guid.NewGuid();
        CreatedAtUtc = DateTime.UtcNow;
        IsActive = true;
        UpdateDetails(name, description, price, categoryId);
        UpdatedAtUtc = null;
    }

    public Guid Id { get; private set; }
    public string Name { get; private set; } = null!;
    public string? Description { get; private set; }
    public decimal Price { get; private set; }
    public Guid CategoryId { get; private set; }
    public bool IsActive { get; private set; }
    public DateTime CreatedAtUtc { get; private set; }
    public DateTime? UpdatedAtUtc { get; private set; }

    public void UpdateDetails(string name, string? description, decimal price, Guid categoryId)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new DomainValidationException("Product name is required.");
        }

        if (name.Length > 200)
        {
            throw new DomainValidationException("Product name cannot exceed 200 characters.");
        }

        if (price <= 0)
        {
            throw new DomainValidationException("Product price must be greater than zero.");
        }

        if (categoryId == Guid.Empty)
        {
            throw new DomainValidationException("CategoryId is required.");
        }

        Name = name.Trim();
        Description = description;
        Price = price;
        CategoryId = categoryId;
        UpdatedAtUtc = DateTime.UtcNow;
    }

    public void Deactivate()
    {
        IsActive = false;
        UpdatedAtUtc = DateTime.UtcNow;
    }
}
