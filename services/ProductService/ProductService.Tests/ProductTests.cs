using ProductService.Core.Entities;
using ProductService.Core.Exceptions;

namespace ProductService.Tests;

public sealed class ProductTests
{
    [Fact]
    public void NewProduct_GeneratesIdAndDefaultsToActive()
    {
        var product = new Product("Keyboard", "Mechanical keyboard", 99.99m, Guid.NewGuid());

        Assert.NotEqual(Guid.Empty, product.Id);
        Assert.True(product.IsActive);
        Assert.NotEqual(default, product.CreatedAtUtc);
        Assert.Null(product.UpdatedAtUtc);
    }

    [Theory]
    [InlineData("", 10)]
    [InlineData("Product", 0)]
    [InlineData("Product", -1)]
    public void NewProduct_RejectsInvalidValues(string name, decimal price)
    {
        Assert.Throws<DomainValidationException>(() =>
            new Product(name, null, price, Guid.NewGuid()));
    }

    [Fact]
    public void Deactivate_SoftDeletesProduct()
    {
        var product = new Product("Keyboard", null, 99.99m, Guid.NewGuid());

        product.Deactivate();

        Assert.False(product.IsActive);
        Assert.NotNull(product.UpdatedAtUtc);
    }
}
