namespace WorknestV2.ApiService.Shared.Results;

/// <summary>
/// Result without a value - indicates success or failure
/// </summary>
public abstract record Result
{
    public bool IsSuccess { get; }
    public string? ErrorMessage { get; }

    protected Result(bool isSuccess, string? errorMessage = null)
    {
        IsSuccess = isSuccess;
        ErrorMessage = errorMessage;
    }

    public static Result Success() => new SuccessResult();
    public static Result Failure(string error) => new FailureResult(error);
}

/// <summary>
/// Success result with no return value
/// </summary>
public sealed record SuccessResult : Result
{
    public SuccessResult() : base(true)
    {
    }
}

/// <summary>
/// Failure result with error message
/// </summary>
public sealed record FailureResult : Result
{
    public FailureResult(string error) : base(false, error)
    {
    }
}


