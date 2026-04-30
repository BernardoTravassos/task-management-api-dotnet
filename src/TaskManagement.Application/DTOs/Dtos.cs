using TaskManagement.Domain.Enums;

namespace TaskManagement.Application.DTOs;

// Auth DTOs
public record RegisterRequest(
    string FirstName,
    string LastName,
    string Email,
    string Password);

public record LoginRequest(
    string Email,
    string Password);

public record AuthResponse(
    string AccessToken,
    string TokenType,
    DateTime ExpiresAt,
    UserDto User);

public record UserDto(
    Guid Id,
    string FirstName,
    string LastName,
    string Email,
    string FullName);

// Task DTOs
public record CreateTaskRequest(
    string Title,
    string? Description,
    TaskItemPriority Priority,
    DateTime? DueDate);

public record UpdateTaskRequest(
    string Title,
    string? Description,
    TaskItemPriority Priority,
    TaskItemStatus Status,
    DateTime? DueDate);

public record TaskDto(
    Guid Id,
    string Title,
    string? Description,
    TaskItemStatus Status,
    string StatusDisplay,
    TaskItemPriority Priority,
    string PriorityDisplay,
    DateTime? DueDate,
    bool IsOverdue,
    DateTime CreatedAt,
    DateTime? UpdatedAt);

public record TaskListRequest(
    int PageNumber = 1,
    int PageSize = 10,
    TaskItemStatus? Status = null);

public record PagedResult<T>(
    IEnumerable<T> Items,
    int TotalCount,
    int PageNumber,
    int PageSize,
    int TotalPages,
    bool HasPreviousPage,
    bool HasNextPage);
