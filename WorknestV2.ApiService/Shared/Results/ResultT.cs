namespace WorknestV2.ApiService.Shared.Results;

/// <summary>
/// Generic result that returns a value on success
/// </summary>
public abstract record Result<T>
{
    public bool IsSuccess { get; }
    public T? Data { get; }
    public string? ErrorMessage { get; }

    protected Result(bool isSuccess, T? data = default, string? errorMessage = null)
    {
        IsSuccess = isSuccess;
        Data = data;
        ErrorMessage = errorMessage;
    }

    public static Result<T> Success(T data) => new SuccessResult<T>(data);
    public static Result<T> Failure(string error) => new FailureResult<T>(error);
}

/// <summary>
/// Success result with a value
/// </summary>
public sealed record SuccessResult<T> : Result<T>
{
    public SuccessResult(T data) : base(true, data)
    {
    }
}

/// <summary>
/// Failure result with error message
/// </summary>
public sealed record FailureResult<T> : Result<T>
{
    public FailureResult(string error) : base(false, default, error)
    {
    }
}

