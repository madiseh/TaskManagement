using FluentValidation;
using MediatR;
using TaskManagement.Application.Results;

namespace TaskManagement.Application.Behaviors;

public sealed class ValidationBehavior<TRequest, TResponse>(IEnumerable<IValidator<TRequest>> validators) : IPipelineBehavior<TRequest, TResponse> where TRequest: notnull {
    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken ct) {
        var failures = (await Task.WhenAll(validators.Select(v => v.ValidateAsync(request, ct)))).SelectMany(x => x.Errors).Where(x => x is not null).ToArray();
        if (failures.Length == 0) return await next();
        var errors = failures.GroupBy(x => x.PropertyName).ToDictionary(g => g.Key, g => g.Select(x => x.ErrorMessage).Distinct().ToArray());
        var type = typeof(TResponse);
        object result = type == typeof(Result) ? Result.Failure("Validation failed.") : type.GetMethod("Invalid")!.Invoke(null, [errors])!;
        return (TResponse)result;
    }
}
