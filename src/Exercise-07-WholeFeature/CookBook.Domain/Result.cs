namespace CookBook.Domain;

public class Result
{
    public bool IsSuccess { get; }
    public bool IsFailure => !IsSuccess;

    public Error Error => IsFailure
        ? field!
        : throw new InvalidOperationException("The error of a success result can not be accessed.");

    internal Result(bool isSuccess, Error? error)
    {
        IsSuccess = isSuccess;
        Error = error;
    }

    public static Result Success() => new(true, null);
    public static Result Failure(Error error) => new(false, error);
    public static Result<T> Success<T>(T value) => new(true, value, null);
    public static Result<T> Failure<T>(Error error) => new(false, default, error);
}

public class Result<T> : Result
{
    public T Value => IsSuccess
        ? field!
        : throw new InvalidOperationException("The value of a failure result can not be accessed.");

    internal Result(bool isSuccess, T? value, Error? error) : base(isSuccess, error)
    {
        Value = value;
    }
}
