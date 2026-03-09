namespace JWT.Web.Models;
public record ApiResult(bool Succeeded, string? Message = null)
{
    public static ApiResult Success(string? message = null) => new(true, message);
    public static ApiResult Failure(string message) => new(false, message);
}
public record ApiResult<T>(bool Succeeded, T? Data, string? Message = null)
{
    public static ApiResult<T> Success(T data, string? message = null) => new(true, data, message);
    public static ApiResult<T> Failure(string message) => new(false, default, message);
}