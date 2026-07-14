using AutoMapper;
using MediatR;
using TaskManagement.Application.DTOs;
using TaskManagement.Application.Interfaces;
using TaskManagement.Application.Results;
using TaskManagement.Application.Specifications;
using TaskManagement.Domain.Entities;

namespace TaskManagement.Application.Features.Tasks;

public sealed class CreateTaskHandler(IGenericRepository<TaskItem> repo, IMapper mapper) : IRequestHandler<CreateTaskCommand, Result<TaskDto>> {
    public async Task<Result<TaskDto>> Handle(CreateTaskCommand r, CancellationToken ct) {
        var e = TaskItem.Create(r.Task.Title, r.Task.Description, r.Task.DueDate, r.Task.Priority);
        await repo.AddAsync(e, ct);
        await repo.SaveChangesAsync(ct);
        return Result<TaskDto>.Success(mapper.Map<TaskDto>(e));
    }
}
public sealed class UpdateTaskHandler(IGenericRepository<TaskItem> repo, IMapper mapper) : IRequestHandler<UpdateTaskCommand, Result<TaskDto>> {
    public async Task<Result<TaskDto>> Handle(UpdateTaskCommand r, CancellationToken ct) {
        var e = await repo.GetByIdAsync(r.Id, ct);
        if (e is null) return Result<TaskDto>.Failure("Task not found.");
        e.Update(r.Task.Title, r.Task.Description, r.Task.DueDate);
        e.ChangePriority(r.Task.Priority);
        repo.Update(e);
        await repo.SaveChangesAsync(ct);
        return Result<TaskDto>.Success(mapper.Map<TaskDto>(e));
    }
}
public sealed class DeleteTaskHandler(IGenericRepository<TaskItem> repo) : IRequestHandler<DeleteTaskCommand, Result> {
    public async Task<Result> Handle(DeleteTaskCommand r, CancellationToken ct) {
        var e = await repo.GetByIdAsync(r.Id, ct);
        if (e is null) return Result.Failure("Task not found.");
        repo.Delete(e);
        await repo.SaveChangesAsync(ct);
        return Result.Success();
    }
}
public sealed class CompleteTaskHandler(IGenericRepository<TaskItem> repo, IMapper mapper) : IRequestHandler<CompleteTaskCommand, Result<TaskDto>> {
    public async Task<Result<TaskDto>> Handle(CompleteTaskCommand r, CancellationToken ct) {
        var e = await repo.GetByIdAsync(r.Id, ct);
        if (e is null) return Result<TaskDto>.Failure("Task not found.");
        if (r.IsCompleted)e.MarkCompleted();
        else e.MarkPending();
        repo.Update(e);
        await repo.SaveChangesAsync(ct);
        return Result<TaskDto>.Success(mapper.Map<TaskDto>(e));
    }
}
public sealed class GetTaskByIdHandler(IGenericRepository<TaskItem> repo, IMapper mapper) : IRequestHandler<GetTaskByIdQuery, Result<TaskDto>> {
    public async Task<Result<TaskDto>> Handle(GetTaskByIdQuery r, CancellationToken ct) {
        var e = await repo.GetByIdAsync(r.Id, ct);
        return e is null ? Result<TaskDto>.Failure("Task not found.") : Result<TaskDto>.Success(mapper.Map<TaskDto>(e));
    }
}
public sealed class GetTasksHandler(IGenericRepository<TaskItem> repo, IMapper mapper) : IRequestHandler<GetTasksQuery, Result<IReadOnlyList<TaskDto>>> {
    public async Task<Result<IReadOnlyList<TaskDto>>> Handle(GetTasksQuery r, CancellationToken ct) => Result<IReadOnlyList<TaskDto>>.Success(mapper.Map<IReadOnlyList<TaskDto>>(await repo.ListAsync(new AllTasksSpecification(), ct)));
}
public sealed class GetCompletedTasksHandler(IGenericRepository<TaskItem> repo, IMapper mapper) : IRequestHandler<GetCompletedTasksQuery, Result<IReadOnlyList<TaskDto>>> {
    public async Task<Result<IReadOnlyList<TaskDto>>> Handle(GetCompletedTasksQuery r, CancellationToken ct) => Result<IReadOnlyList<TaskDto>>.Success(mapper.Map<IReadOnlyList<TaskDto>>(await repo.ListAsync(new TaskStatusSpecification(true), ct)));
}
public sealed class GetPendingTasksHandler(IGenericRepository<TaskItem> repo, IMapper mapper) : IRequestHandler<GetPendingTasksQuery, Result<IReadOnlyList<TaskDto>>> {
    public async Task<Result<IReadOnlyList<TaskDto>>> Handle(GetPendingTasksQuery r, CancellationToken ct) => Result<IReadOnlyList<TaskDto>>.Success(mapper.Map<IReadOnlyList<TaskDto>>(await repo.ListAsync(new TaskStatusSpecification(false), ct)));
}
