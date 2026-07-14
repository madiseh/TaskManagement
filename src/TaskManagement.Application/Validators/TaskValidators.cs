using FluentValidation;
using TaskManagement.Application.DTOs;
using TaskManagement.Application.Features.Tasks;

namespace TaskManagement.Application.Validators;

internal static class Rules {
    public static void Apply<T>(IRuleBuilderInitial<T, string> title) => title.NotEmpty().MaximumLength(150);
}
public sealed class CreateTaskCommandValidator: AbstractValidator<CreateTaskCommand> {
    public CreateTaskCommandValidator() {
        Rules.Apply(RuleFor(x => x.Task.Title));
        RuleFor(x => x.Task.Description).MaximumLength(2000);
        RuleFor(x => x.Task.DueDate).Must(x => x.Date>= DateTime.UtcNow.Date).WithMessage("Due date must be today or later.");
        RuleFor(x => x.Task.Priority).IsInEnum();
    }
}
public sealed class UpdateTaskCommandValidator: AbstractValidator<UpdateTaskCommand> {
    public UpdateTaskCommandValidator() {
        RuleFor(x => x.Id).NotEmpty();
        Rules.Apply(RuleFor(x => x.Task.Title));
        RuleFor(x => x.Task.Description).MaximumLength(2000);
        RuleFor(x => x.Task.DueDate).Must(x => x.Date>= DateTime.UtcNow.Date).WithMessage("Due date must be today or later.");
        RuleFor(x => x.Task.Priority).IsInEnum();
    }
}
public sealed class DeleteTaskCommandValidator: AbstractValidator<DeleteTaskCommand> {
    public DeleteTaskCommandValidator() => RuleFor(x => x.Id).NotEmpty();
}
public sealed class CompleteTaskCommandValidator: AbstractValidator<CompleteTaskCommand> {
    public CompleteTaskCommandValidator() => RuleFor(x => x.Id).NotEmpty();
}
public sealed class GetTaskByIdQueryValidator: AbstractValidator<GetTaskByIdQuery> {
    public GetTaskByIdQueryValidator() => RuleFor(x => x.Id).NotEmpty();
}
