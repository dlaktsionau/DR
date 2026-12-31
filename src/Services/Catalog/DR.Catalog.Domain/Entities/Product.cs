namespace DR.Catalog.Domain.Entities;

public sealed class Product
{
    public Guid Id { get; private set; }

    public string Name { get; private set; } = null!;

    public string? Description { get; private set; }

    public DateTimeOffset CreatedAtUtc { get; private set; }

    private Product()
    {
        // Required by EF Core
    }

    public Product(string name, string? description = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);

        name = name.Trim();

        if (name.Length > 200)
            throw new ArgumentException("Product name is too long.");

        if (description?.Length > 4000)
            throw new ArgumentException("Description is too long.");

        Id = Guid.CreateVersion7();
        Name = name;
        Description = description;
        CreatedAtUtc = DateTimeOffset.UtcNow;
    }
}