namespace WorknestV2.Web.Dtos;

/// <summary>
/// Base result type for operations
/// </summary>
public class Result
{
    public bool IsSuccess { get; set; }
    public string Error { get; set; }

    public static Result Success() => new() { IsSuccess = true };
    public static Result Failure(string error) => new() { IsSuccess = false, Error = error };
}

/// <summary>
/// Generic result type for operations that return data
/// </summary>
public class Result<T>
{
    public bool IsSuccess { get; set; }
    public string Error { get; set; }
    public T Data { get; set; }

    public static Result<T> Success(T data) => new() { IsSuccess = true, Data = data };
    public static Result<T> Failure(string error) => new() { IsSuccess = false, Error = error };
}
