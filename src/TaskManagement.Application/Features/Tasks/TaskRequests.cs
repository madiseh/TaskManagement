using MediatR;
using TaskManagement.Application.DTOs;
using TaskManagement.Application.Results;

namespace TaskManagement.Application.Features.Tasks;

public sealed record CreateTaskCommand(CreateTaskDto Task) : IRequest<Result<TaskDto>>;
public sealed record UpdateTaskCommand(Guid Id, UpdateTaskDto Task) : IRequest<Result<TaskDto>>;
public sealed record DeleteTaskCommand(Guid Id) : IRequest<Result>;
public sealed record CompleteTaskCommand(Guid Id, bool IsCompleted = true) : IRequest<Result<TaskDto>>;
public sealed record GetTaskByIdQuery(Guid Id) : IRequest<Result<TaskDto>>;
public sealed record GetTasksQuery: IRequest<Result<IReadOnlyList<TaskDto>>>;
public sealed record GetCompletedTasksQuery: IRequest<Result<IReadOnlyList<TaskDto>>>;
public sealed record GetPendingTasksQuery: IRequest<Result<IReadOnlyList<TaskDto>>>;
