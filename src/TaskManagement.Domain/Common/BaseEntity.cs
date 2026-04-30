namespace TaskManagement.Domain.Common;

public abstract class BaseEntity
{
    public Guid Id { get; protected set; }
}

public abstract class BaseAuditableEntity : BaseEntity
{
    public DateTime CreatedAt { get; protected set; }
    public DateTime? UpdatedAt { get; protected set; }
}
