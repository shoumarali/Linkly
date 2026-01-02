namespace Application.Common.Dtos;

public interface IApiResponseDto<out T>
{
    bool Success { get; }
    T Data { get; }
    string Message { get; }
    int StatusCode { get; }
}

public class ApiResponseDto <T> : IApiResponseDto<T>
{
    public bool Success { get; set; }
    public T? Data { get; set; }
    public string Message { get; set; } = string.Empty;
    public int StatusCode { get; set; }
    
    public static ApiResponseDto<T> SuccessResponse(T? data, string message = "", int statusCode = 200)
    {
        return new ApiResponseDto<T>
        {
            Success = true,
            Data = data,
            Message = message,
            StatusCode = statusCode
        };
    }
    
    public static ApiResponseDto<T> FailResponse(string? message, int statusCode = 400)
    {
        return new ApiResponseDto<T>
        {
            Success = false,
            Data = default,
            Message = message,
            StatusCode = statusCode
        };
    }
    public static ApiResponseDto<object> SuccessResponse(string message = "", int statusCode = 200)
    {
        return new ApiResponseDto<object>
        {
            Success = true,
            Data = null,
            Message = message,
            StatusCode = statusCode
        };
    }
}