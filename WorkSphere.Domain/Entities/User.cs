using WorkSphere.Domain.Common;

namespace WorkSphere.Domain.Entities;

public class User : BaseEntity
{
    public string FirstName { get; private set; }

    public string LastName { get; private set; }

    public string Email { get; private set; }

    public bool IsActive { get; private set; }

    public User(
        string firstName,
        string lastName,
        string email)
    {
        ValidateRequired(nameof(firstName), firstName);
        ValidateRequired(nameof(lastName), lastName);
        ValidateRequired(nameof(email), email);
        
        FirstName = firstName.Trim();
        LastName = lastName.Trim();
        Email = email.Trim().ToLowerInvariant();
        IsActive = true;
    }

    public void UpdateName(string firstName, string lastName)
    {
        ValidateRequired(nameof(firstName), firstName);
        ValidateRequired(nameof(lastName), lastName);

        FirstName = firstName.Trim();
        LastName = lastName.Trim();

        Touch();
    }

    public void UpdateEmail(string email)
    {
        ValidateRequired(nameof(email), email);

        Email = email.Trim().ToLowerInvariant();

        Touch();
    }

    public void Activate()
    {
        if (IsActive) return;

        IsActive = true;
        Touch();
    }

    public void Deactivate()
    {
        if (!IsActive) return;

        IsActive = false;
        Touch();
    }
}