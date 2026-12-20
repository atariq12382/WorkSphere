namespace WorkSphere.Domain.Common;

public abstract class BaseEntity
{
    public Guid Id { get; private set; }

    public DateTimeOffset CreatedAt { get; private set; }

    public DateTimeOffset UpdatedAt { get; private set; }

    protected BaseEntity()
    {
        var now = DateTimeOffset.UtcNow;

        Id = Guid.NewGuid();
        CreatedAt = now;
        UpdatedAt = now;
    }

    protected void Touch()
    {
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    protected static void ValidateRequired(
        string parameterName,
        string? parameterValue)
    {
        if (string.IsNullOrWhiteSpace(parameterValue))
        {
            throw new ArgumentException(
                $"{parameterName} cannot be null or empty",
                parameterName);
        }
    }

    protected static void ValidateRequired(
        string parameterName,
        Guid parameterValue)
    {
        if (parameterValue == Guid.Empty)
        {
            throw new ArgumentException(
                $"{parameterName} cannot be empty",
                parameterName);
        }
    }
}