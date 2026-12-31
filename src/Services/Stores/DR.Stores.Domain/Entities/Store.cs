using System.Text.RegularExpressions;
using DR.Stores.Domain.Enums;

namespace DR.Stores.Domain.Entities;

public sealed class Store
{
    public Guid Id { get; private set; }

    public string Name { get; private set; } = null!;

    public string Slug { get; private set; } = null!;

    public StoreStatus Status { get; private set; }

    public DateTimeOffset CreatedAtUtc { get; private set; }

    public DateTimeOffset UpdatedAtUtc { get; private set; }

    private Store()
    {
    }

    public static Store Create(string name, string slug)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentException.ThrowIfNullOrWhiteSpace(slug);

        name = name.Trim();
        slug = slug.Trim().ToLowerInvariant();

        if (name.Length > 200)
        {
            throw new ArgumentException(
                "Store name must not exceed 200 characters.",
                nameof(name));
        }

        if (slug.Length is < 3 or > 63 ||
            !Regex.IsMatch(slug, @"\A[a-z0-9](?:[a-z0-9-]*[a-z0-9])?\z"))
        {
            throw new ArgumentException(
                "Store slug must be a valid DNS label between 3 and 63 characters.",
                nameof(slug));
        }

        var now = DateTimeOffset.UtcNow;

        return new Store
        {
            Id = Guid.CreateVersion7(),
            Name = name,
            Slug = slug,
            Status = StoreStatus.Pending,
            CreatedAtUtc = now,
            UpdatedAtUtc = now
        };
    }
}