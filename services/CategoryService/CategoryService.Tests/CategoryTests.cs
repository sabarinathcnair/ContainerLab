using CategoryService.Core.Entities;
using CategoryService.Core.Exceptions;
using Xunit;

namespace CategoryService.Tests;

public sealed class CategoryTests
{
    [Fact]
    public void Create_WithValidDetails_GeneratesActiveCategory()
    {
        var before = DateTime.UtcNow;
        var category = new Category("Books", "Printed books");
        var after = DateTime.UtcNow;

        Assert.NotEqual(Guid.Empty, category.Id);
        Assert.Equal("Books", category.Name);
        Assert.True(category.IsActive);
        Assert.InRange(category.CreatedAtUtc, before, after);
        Assert.Null(category.UpdatedAtUtc);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_WithMissingName_Throws(string name)
    {
        Assert.Throws<CategoryValidationException>(() => new Category(name));
    }

    [Fact]
    public void Create_WithLongName_Throws()
    {
        Assert.Throws<CategoryValidationException>(() => new Category(new string('x', 101)));
    }

    [Fact]
    public void UpdateDetails_ChangesDetailsAndTimestamp()
    {
        var category = new Category("Books");

        category.UpdateDetails("Games", "Board games");

        Assert.Equal("Games", category.Name);
        Assert.Equal("Board games", category.Description);
        Assert.NotNull(category.UpdatedAtUtc);
    }

    [Fact]
    public void Deactivate_PerformsSoftDelete()
    {
        var category = new Category("Books");

        category.Deactivate();

        Assert.False(category.IsActive);
        Assert.NotNull(category.UpdatedAtUtc);
    }
}
