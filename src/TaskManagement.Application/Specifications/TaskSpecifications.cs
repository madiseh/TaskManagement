using TaskManagement.Application.Interfaces;
using TaskManagement.Domain.Entities;

namespace TaskManagement.Application.Specifications;

public sealed class TaskStatusSpecification: ISpecification<TaskItem> {
    public TaskStatusSpecification(bool completed) => Criteria = x => x.IsCompleted == completed;
    public System.Linq.Expressions.Expression<Func<TaskItem, bool>>? Criteria {
        get;
    }
    public Func<IQueryable<TaskItem>, IOrderedQueryable<TaskItem>>? OrderBy => q => q.OrderBy(x => x.DueDate);
}
public sealed class AllTasksSpecification: ISpecification<TaskItem> {
    public System.Linq.Expressions.Expression<Func<TaskItem, bool>>? Criteria => null;
    public Func<IQueryable<TaskItem>, IOrderedQueryable<TaskItem>>? OrderBy => q => q.OrderBy(x => x.IsCompleted).ThenBy(x => x.DueDate);
}
