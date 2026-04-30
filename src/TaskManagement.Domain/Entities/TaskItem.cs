using TaskManagement.Domain.Common;
using TaskManagement.Domain.Enums;
using TaskManagement.Domain.Exceptions;

namespace TaskManagement.Domain.Entities;

public class TaskItem : BaseAuditableEntity
{
    public string Title { get; private set; } = string.Empty;
    public string? Description { get; private set; }
    public TaskItemStatus Status { get; private set; }
    public TaskItemPriority Priority { get; private set; }
    public DateTime? DueDate { get; private set; }
    public Guid UserId { get; private set; }

    public User User { get; private set; } = null!;

    private TaskItem() { }

    public static TaskItem Create(
        string title,
        string? description,
        TaskItemPriority priority,
        DateTime? dueDate,
        Guid userId)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(title);

        if (userId == Guid.Empty)
            throw new DomainException("UserId cannot be empty.");

        if (dueDate.HasValue && dueDate.Value < DateTime.UtcNow.Date)
            throw new DomainException("Due date cannot be in the past.");

        return new TaskItem
        {
            Id = Guid.NewGuid(),
            Title = title.Trim(),
            Description = description?.Trim(),
            Status = TaskItemStatus.Pending,
            Priority = priority,
            DueDate = dueDate,
            UserId = userId,
            CreatedAt = DateTime.UtcNow
        };
    }

    public void Update(
        string title,
        string? description,
        TaskItemPriority priority,
        DateTime? dueDate)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(title);

        if (dueDate.HasValue && dueDate.Value < DateTime.UtcNow.Date)
            throw new DomainException("Due date cannot be in the past.");

        Title = title.Trim();
        Description = description?.Trim();
        Priority = priority;
        DueDate = dueDate;
        UpdatedAt = DateTime.UtcNow;
    }

    public void ChangeStatus(TaskItemStatus newStatus)
    {
        if (Status == TaskItemStatus.Cancelled)
            throw new DomainException("Cannot change status of a cancelled task.");

        if (Status == TaskItemStatus.Completed && newStatus != TaskItemStatus.Cancelled)
            throw new DomainException("Completed tasks can only be cancelled.");

        Status = newStatus;
        UpdatedAt = DateTime.UtcNow;
    }
}
