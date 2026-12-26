namespace Examples.Domain;

public sealed record Error(string Code, string Message);

public class Result
{
    private readonly Error? _error;

    protected Result(Error? error) => _error = error;

    public bool IsSuccess => _error is null;
    public bool IsFailure => !IsSuccess;
    public Error Error => _error ?? throw new InvalidOperationException("A success has no error.");

    public static Result Success() => new(null);
    public static Result Failure(string code, string message) => new(new Error(code, message));
}

public class Result<T> : Result
{
    private readonly T? _value;

    private Result(T? value, Error? error) : base(error) => _value = value;

    public T Value => IsSuccess ? _value! : throw new InvalidOperationException("A failure has no value.");

    public static Result<T> Success(T value) => new(value, null);
    public new static Result<T> Failure(string code, string message) => new(default, new Error(code, message));
}
