using TaskManagement.Domain.Enums;

namespace TaskManagement.Domain.Entities;

public sealed class TaskItem {
    private TaskItem() {
    }
    private TaskItem(string title, string? description, DateTime dueDate, TaskPriority priority) {
        Id = Guid.NewGuid();
        CreatedAt = DateTime.UtcNow;
        Update(title, description, dueDate);
        ChangePriority(priority);
    }
    public Guid Id {
        get;
        private set;
    }
    public string Title {
        get;
        private set;
    }
     = string.Empty;
    public string? Description {
        get;
        private set;
    }
    public DateTime DueDate {
        get;
        private set;
    }
    public TaskPriority Priority {
        get;
        private set;
    }
    public bool IsCompleted {
        get;
        private set;
    }
    public DateTime CreatedAt {
        get;
        private set;
    }
    public static TaskItem Create(string title, string? description, DateTime dueDate, TaskPriority priority) => new(title, description, dueDate, priority);
    public void Update(string title, string? description, DateTime dueDate) {
        if (string.IsNullOrWhiteSpace(title)) throw new ArgumentException("Title is required.", nameof(title));
        Title = title.Trim();
        Description = string.IsNullOrWhiteSpace(description) ? null: description.Trim();
        DueDate = dueDate;
    }
    public void ChangePriority(TaskPriority priority) {
        if (!Enum.IsDefined(priority)) throw new ArgumentOutOfRangeException(nameof(priority));
        Priority = priority;
    }
    public void MarkCompleted() => IsCompleted = true;
    public void MarkPending() => IsCompleted = false;
}
