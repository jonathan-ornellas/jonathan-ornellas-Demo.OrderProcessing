namespace Demo.OrderProcessing.Domain.Common;

public class Result
{
    public bool IsSuccess { get; }
    public string? Error { get; }
    public ResultType Type { get; }

    protected Result(bool isSuccess, string? error, ResultType type)
    {
        IsSuccess = isSuccess;
        Error = error;
        Type = type;
    }

    public static Result Success() => new(true, null, ResultType.Success);
    public static Result Failure(string error, ResultType type = ResultType.BadRequest) => new(false, error, type);
    public static Result Conflict(string error) => new(false, error, ResultType.Conflict);
    public static Result NotFound(string error) => new(false, error, ResultType.NotFound);
}

public class Result<T> : Result
{
    public T? Value { get; }

    private Result(T? value, bool isSuccess, string? error, ResultType type)
        : base(isSuccess, error, type)
    {
        Value = value;
    }

    public static Result<T> Success(T value) => new(value, true, null, ResultType.Success);
    public new static Result<T> Failure(string error, ResultType type = ResultType.BadRequest) => new(default, false, error, type);
    public new static Result<T> Conflict(string error) => new(default, false, error, ResultType.Conflict);
    public new static Result<T> NotFound(string error) => new(default, false, error, ResultType.NotFound);
}

public enum ResultType
{
    Success,
    BadRequest,
    NotFound,
    Conflict
}
