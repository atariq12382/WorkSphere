using WorkSphere.Domain.Common;

namespace WorkSphere.Domain.Entities;

public class Project : BaseEntity
{
    public Guid OrganizationId { get; private set; }

    public string Name { get; private set; }

    public string? Description { get; private set; }

    public bool IsArchived { get; private set; }

    public Project(
        string name,
        string? description,
        Guid organizationId)
    {
        ValidateRequired(nameof(name), name);
        ValidateRequired(nameof(organizationId), organizationId);

        OrganizationId = organizationId;
        Name = name.Trim();
        Description = description?.Trim();
        IsArchived = false;
    }

    public void UpdateName(string name)
    {
        ValidateRequired(nameof(name), name);

        Name = name.Trim();

        Touch();
    }

    public void UpdateDescription(string? description)
    {
        Description = string.IsNullOrWhiteSpace(description)
            ? null
            : description.Trim();

        Touch();
    }

    public void Archive()
    {
        if (IsArchived) return;

        IsArchived = true;
        Touch();
    }

    public void Unarchive()
    {
        if (!IsArchived) return;

        IsArchived = false;
        Touch();
    }
}