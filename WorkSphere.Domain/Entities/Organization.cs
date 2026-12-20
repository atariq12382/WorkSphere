using WorkSphere.Domain.Common;

namespace WorkSphere.Domain.Entities;

public class Organization : BaseEntity
{
    public string Name { get; private set; }

    public string Slug { get; private set; }

    public Organization(string name)
    {
        ValidateRequired(nameof(name), name);

        Name = name.Trim();
        Slug = GenerateSlug(Name);
    }
    
    private static string GenerateSlug(string name)
    {
        return name.ToLowerInvariant().Replace(" ", "-");
    }

    public void Rename(string name)
    {
        ValidateRequired(nameof(name), name);

        Name = name.Trim();
        Slug = GenerateSlug(Name);

        Touch();
    }
}