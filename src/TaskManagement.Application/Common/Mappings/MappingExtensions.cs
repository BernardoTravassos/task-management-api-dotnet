using TaskManagement.Application.DTOs;
using TaskManagement.Domain.Entities;
using TaskManagement.Domain.Enums;

namespace TaskManagement.Application.Common.Mappings;

public static class MappingExtensions
{
    public static UserDto ToDto(this User user) =>
        new(user.Id, user.FirstName, user.LastName, user.Email, user.FullName);

    public static TaskDto ToDto(this TaskItem task) =>
        new(
            task.Id,
            task.Title,
            task.Description,
            task.Status,
            task.Status.ToDisplayString(),
            task.Priority,
            task.Priority.ToDisplayString(),
            task.DueDate,
            task.DueDate.HasValue && task.DueDate.Value < DateTime.UtcNow && task.Status == TaskItemStatus.Pending,
            task.CreatedAt,
            task.UpdatedAt);

    public static PagedResult<T> ToPagedResult<T>(
        this IEnumerable<T> items,
        int totalCount,
        int pageNumber,
        int pageSize)
    {
        var totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);
        return new PagedResult<T>(
            items,
            totalCount,
            pageNumber,
            pageSize,
            totalPages,
            pageNumber > 1,
            pageNumber < totalPages);
    }

    private static string ToDisplayString(this TaskItemStatus status) => status switch
    {
        TaskItemStatus.Pending => "Pending",
        TaskItemStatus.InProgress => "In Progress",
        TaskItemStatus.Completed => "Completed",
        TaskItemStatus.Cancelled => "Cancelled",
        _ => status.ToString()
    };

    private static string ToDisplayString(this TaskItemPriority priority) => priority switch
    {
        TaskItemPriority.Low => "Low",
        TaskItemPriority.Medium => "Medium",
        TaskItemPriority.High => "High",
        TaskItemPriority.Critical => "Critical",
        _ => priority.ToString()
    };
}
