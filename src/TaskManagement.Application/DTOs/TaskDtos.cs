using TaskManagement.Domain.Enums;

namespace TaskManagement.Application.DTOs;

public sealed record TaskDto(Guid Id, string Title, string? Description, DateTime DueDate, TaskPriority Priority, bool IsCompleted, DateTime CreatedAt);
public sealed record CreateTaskDto(string Title, string? Description, DateTime DueDate, TaskPriority Priority);
public sealed record UpdateTaskDto(string Title, string? Description, DateTime DueDate, TaskPriority Priority);
