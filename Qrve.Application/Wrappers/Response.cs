namespace Qrve.Application.Wrappers;
public class Response<T>
{
    public bool IsSuccess { get; set; }
    public string? Message { get; set; }
    public int StatusCode { get; set; }
    public T? Data { get; set; }

    public static Response<T> Success(T? data, string? message = null, int statusCode = 200)
    {
        return new Response<T>
        {
            IsSuccess = true,
            Data = data,
            Message = message,
            StatusCode = statusCode
        };
    }

    public static Response<T> Fail(string message, int statusCode = 400)
    {
        return new Response<T>
        {
            IsSuccess = false,
            Data = default,
            Message = message,
            StatusCode = statusCode
        };
    }
}

public class Response
{
    public bool IsSuccess { get; set; }
    public string? Message { get; set; }
    public int StatusCode { get; set; }

    public static Response Success(string? message = null, int statusCode = 200)
    {
        return new Response
        {
            IsSuccess = true,
            Message = message,
            StatusCode = statusCode
        };
    }

    public static Response Fail(string message, int statusCode = 400)
    {
        return new Response
        {
            IsSuccess = false,
            Message = message,
            StatusCode = statusCode
        };
    }
}