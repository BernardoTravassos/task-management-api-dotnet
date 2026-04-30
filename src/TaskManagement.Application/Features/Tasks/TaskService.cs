using Microsoft.Extensions.Logging;
using TaskManagement.Application.Common.Mappings;
using TaskManagement.Application.DTOs;
using TaskManagement.Domain.Entities;
using TaskManagement.Domain.Exceptions;
using TaskManagement.Domain.Interfaces;

namespace TaskManagement.Application.Features.Tasks;

public interface ITaskService
{
    Task<TaskDto> CreateAsync(CreateTaskRequest request, Guid userId, CancellationToken cancellationToken = default);
    Task<PagedResult<TaskDto>> GetAllAsync(TaskListRequest request, Guid userId, CancellationToken cancellationToken = default);
    Task<TaskDto> GetByIdAsync(Guid taskId, Guid userId, CancellationToken cancellationToken = default);
    Task<TaskDto> UpdateAsync(Guid taskId, UpdateTaskRequest request, Guid userId, CancellationToken cancellationToken = default);
    Task DeleteAsync(Guid taskId, Guid userId, CancellationToken cancellationToken = default);
}

public class TaskService(
    IUnitOfWork unitOfWork,
    ILogger<TaskService> logger) : ITaskService
{
    public async Task<TaskDto> CreateAsync(CreateTaskRequest request, Guid userId, CancellationToken cancellationToken = default)
    {
        logger.LogInformation("Creating task for user {UserId}", userId);

        var task = TaskItem.Create(
            request.Title,
            request.Description,
            request.Priority,
            request.DueDate,
            userId);

        await unitOfWork.Tasks.AddAsync(task, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        logger.LogInformation("Task {TaskId} created for user {UserId}", task.Id, userId);
        return task.ToDto();
    }

    public async Task<PagedResult<TaskDto>> GetAllAsync(TaskListRequest request, Guid userId, CancellationToken cancellationToken = default)
    {
        logger.LogInformation("Fetching tasks for user {UserId}, page {Page}", userId, request.PageNumber);

        var (items, totalCount) = await unitOfWork.Tasks.GetPagedByUserIdAsync(
            userId,
            request.PageNumber,
            request.PageSize,
            request.Status,
            cancellationToken);

        var dtos = items.Select(t => t.ToDto());
        return dtos.ToPagedResult(totalCount, request.PageNumber, request.PageSize);
    }

    public async Task<TaskDto> GetByIdAsync(Guid taskId, Guid userId, CancellationToken cancellationToken = default)
    {
        var task = await GetTaskOrThrowAsync(taskId, userId, cancellationToken);
        return task.ToDto();
    }

    public async Task<TaskDto> UpdateAsync(Guid taskId, UpdateTaskRequest request, Guid userId, CancellationToken cancellationToken = default)
    {
        logger.LogInformation("Updating task {TaskId} for user {UserId}", taskId, userId);

        var task = await GetTaskOrThrowAsync(taskId, userId, cancellationToken);

        task.Update(request.Title, request.Description, request.Priority, request.DueDate);

        if (task.Status != request.Status)
            task.ChangeStatus(request.Status);

        unitOfWork.Tasks.Update(task);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        logger.LogInformation("Task {TaskId} updated successfully", taskId);
        return task.ToDto();
    }

    public async Task DeleteAsync(Guid taskId, Guid userId, CancellationToken cancellationToken = default)
    {
        logger.LogInformation("Deleting task {TaskId} for user {UserId}", taskId, userId);

        var task = await GetTaskOrThrowAsync(taskId, userId, cancellationToken);

        unitOfWork.Tasks.Delete(task);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        logger.LogInformation("Task {TaskId} deleted successfully", taskId);
    }

    private async Task<TaskItem> GetTaskOrThrowAsync(Guid taskId, Guid userId, CancellationToken cancellationToken)
    {
        return await unitOfWork.Tasks.GetByIdAndUserIdAsync(taskId, userId, cancellationToken)
            ?? throw new NotFoundException(nameof(TaskItem), taskId);
    }
}
