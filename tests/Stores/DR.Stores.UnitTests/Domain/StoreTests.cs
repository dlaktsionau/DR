using DR.Stores.Domain.Entities;
using DR.Stores.Domain.Enums;
using Xunit;

namespace DR.Stores.UnitTests.Domain;

public sealed class StoreTests
{
    [Fact]
    public void Create_WithValidData_ShouldCreateStore()
    {
        var store = Store.Create("Dobre Rzeczy", "dobre-rzeczy");

        Assert.NotEqual(Guid.Empty, store.Id);
        Assert.Equal("Dobre Rzeczy", store.Name);
        Assert.Equal("dobre-rzeczy", store.Slug);
        Assert.Equal(StoreStatus.Pending, store.Status);
        Assert.Equal(store.CreatedAtUtc, store.UpdatedAtUtc);
        Assert.Equal(TimeSpan.Zero, store.CreatedAtUtc.Offset);
    }

    [Fact]
    public void Create_ShouldNormalizeSlugAndName()
    {
        var store = Store.Create(
            "  Dobre Rzeczy  ",
            "  DOBRE-RZECZY  ");

        Assert.Equal("Dobre Rzeczy", store.Name);
        Assert.Equal("dobre-rzeczy", store.Slug);
    }

    [Fact]
    public void Create_ShouldGenerateUniqueIds()
    {
        var first = Store.Create("First Store", "first-store");
        var second = Store.Create("Second Store", "second-store");

        Assert.NotEqual(first.Id, second.Id);
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData(null)]
    public void Create_WithInvalidName_ShouldThrow(string? name)
    {
        Assert.ThrowsAny<ArgumentException>(() =>
            Store.Create(name!, "valid-store"));
    }

    [Fact]
    public void Create_WithNameTooLong_ShouldThrow()
    {
        var name = new string('a', 201);

        Assert.Throws<ArgumentException>(() =>
            Store.Create(name, "valid-store"));
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("ab")]
    [InlineData("-shop")]
    [InlineData("shop-")]
    [InlineData("my_shop")]
    [InlineData("my shop")]
    [InlineData("shop.pl")]
    [InlineData("магазин")]
    [InlineData("shop@123")]
    public void Create_WithInvalidSlug_ShouldThrow(string slug)
    {
        Assert.Throws<ArgumentException>(() =>
            Store.Create("Test Store", slug));
    }

    [Fact]
    public void Create_WithSlugTooLong_ShouldThrow()
    {
        var slug = new string('a', 64);

        Assert.Throws<ArgumentException>(() =>
            Store.Create("Test Store", slug));
    }

    [Theory]
    [InlineData("abc")]
    [InlineData("shop-123")]
    [InlineData("123-shop")]
    [InlineData("my--shop")]
    public void Create_WithValidSlug_ShouldSucceed(string slug)
    {
        var store = Store.Create("Test Store", slug);

        Assert.Equal(slug, store.Slug);
    }

    [Fact]
    public void Create_WithMaximumSlugLength_ShouldSucceed()
    {
        var slug = new string('a', 63);

        var store = Store.Create("Test Store", slug);

        Assert.Equal(slug, store.Slug);
    }
}