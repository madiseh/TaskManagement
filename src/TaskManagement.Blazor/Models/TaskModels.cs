using System.ComponentModel.DataAnnotations;

namespace TaskManagement.Blazor.Models;

public enum TaskPriority
{
    Low = 1,
    Medium = 2,
    High = 3,
    Critical = 4
}

public sealed record TaskModel(
    Guid Id,
    string Title,
    string? Description,
    DateTime DueDate,
    TaskPriority Priority,
    bool IsCompleted,
    DateTime CreatedAt);

public sealed class TaskInputModel
{
    [Required]
    [StringLength(150)]
    public string Title { get; set; } = string.Empty;

    [StringLength(2000)]
    public string? Description { get; set; }

    [Required]
    public DateTime DueDate { get; set; } = DateTime.Today;

    [EnumDataType(typeof(TaskPriority))]
    public TaskPriority Priority { get; set; } = TaskPriority.Medium;
}

public sealed class ApiResult<T>
{
    public bool Succeeded { get; set; }

    public T? Value { get; set; }

    public string? Error { get; set; }

    public Dictionary<string, string[]>? ValidationErrors { get; set; }
}
