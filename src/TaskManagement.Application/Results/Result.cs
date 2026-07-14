namespace TaskManagement.Application.Results;

public class Result
{
    protected Result(
        bool succeeded,
        string? error,
        IReadOnlyDictionary<string, string[]>? validationErrors = null)
    {
        Succeeded = succeeded;
        Error = error;
        ValidationErrors = validationErrors;
    }

    public bool Succeeded { get; }

    public string? Error { get; }

    public IReadOnlyDictionary<string, string[]>? ValidationErrors { get; }

    public static Result Success() => new(true, null);

    public static Result Failure(string error) => new(false, error);
}

public sealed class Result<T> : Result
{
    private Result(
        bool succeeded,
        T? value,
        string? error,
        IReadOnlyDictionary<string, string[]>? validationErrors = null)
        : base(succeeded, error, validationErrors)
    {
        Value = value;
    }

    public T? Value { get; }

    public static Result<T> Success(T value) => new(true, value, null);

    public new static Result<T> Failure(string error) => new(false, default, error);

    public static Result<T> Invalid(IReadOnlyDictionary<string, string[]> errors)
        => new(false, default, "Validation failed.", errors);
}
