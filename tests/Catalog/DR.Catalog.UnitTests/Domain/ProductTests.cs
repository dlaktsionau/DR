using DR.Catalog.Domain.Entities;
using Xunit;

namespace DR.Catalog.UnitTests.Domain;

public sealed class ProductTests
{
    [Fact]
    public void Constructor_WithValidData_CreatesProduct()
    {
        var product = new Product("LEGO City", "Building toy");

        Assert.NotEqual(Guid.Empty, product.Id);
        Assert.Equal("LEGO City", product.Name);
        Assert.Equal("Building toy", product.Description);
        Assert.Equal(TimeSpan.Zero, product.CreatedAtUtc.Offset);
    }

    [Fact]
    public void Constructor_TrimsName()
    {
        var product = new Product("  LEGO City  ");

        Assert.Equal("LEGO City", product.Name);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Constructor_WithInvalidName_Throws(string? name)
    {
        Assert.ThrowsAny<ArgumentException>(
            () => new Product(name!));
    }

    [Fact]
    public void Constructor_WithTooLongName_Throws()
    {
        var name = new string('A', 201);

        Assert.Throws<ArgumentException>(
            () => new Product(name));
    }

    [Fact]
    public void Constructor_WithTooLongDescription_Throws()
    {
        var description = new string('A', 4001);

        Assert.Throws<ArgumentException>(
            () => new Product("LEGO", description));
    }

    [Fact]
    public void Constructor_WithMaximumAllowedLength_Succeeds()
    {
        var product = new Product(
            new string('A', 200),
            new string('B', 4000));

        Assert.Equal(200, product.Name.Length);
        Assert.Equal(4000, product.Description!.Length);
    }

    [Fact]
    public void Constructor_WithoutDescription_Succeeds()
    {
        var product = new Product("LEGO");

        Assert.Null(product.Description);
    }
}