using CategoryService.Core.Exceptions;

namespace CategoryService.Core.Entities;

public sealed class Category
{
    private const int MaxNameLength = 100;

    private Category()
    {
    }

    public Category(string name, string? description = null)
    {
        Id = Guid.NewGuid();
        Name = ValidateName(name);
        Description = description;
        IsActive = true;
        CreatedAtUtc = DateTime.UtcNow;
    }

    public Guid Id { get; private set; }
    public string Name { get; private set; } = null!;
    public string? Description { get; private set; }
    public bool IsActive { get; private set; }
    public DateTime CreatedAtUtc { get; private set; }
    public DateTime? UpdatedAtUtc { get; private set; }

    public void UpdateDetails(string name, string? description)
    {
        Name = ValidateName(name);
        Description = description;
        UpdatedAtUtc = DateTime.UtcNow;
    }

    public void Deactivate()
    {
        if (IsActive)
        {
            IsActive = false;
            UpdatedAtUtc = DateTime.UtcNow;
        }
    }

    private static string ValidateName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new CategoryValidationException("Category name is required.");
        }

        var normalizedName = name.Trim();
        if (normalizedName.Length > MaxNameLength)
        {
            throw new CategoryValidationException($"Category name cannot exceed {MaxNameLength} characters.");
        }

        return normalizedName;
    }
}
