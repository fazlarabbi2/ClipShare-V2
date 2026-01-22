namespace ClipShare.ViewModels;

public class ApiResponse
{
    public ApiResponse()
    {
    }

    public ApiResponse(int statusCode, string title = null, string message = null, object result = null)
    {
        StatusCode = statusCode;
        Title = title ?? GetDefaultTitile(statusCode);
        Message = message ?? GetDefaultMessage(statusCode);
        Result = result;

        if (statusCode is 200 or 201)
            IsSuccess = true;
        else
            IsSuccess = false;
    }

    public int StatusCode { get; set; }
    public string Title { get; set; }
    public string Message { get; set; }
    public object Result { get; set; }
    public bool IsSuccess { get; set; }

    private string GetDefaultTitile(int statusCode)
    {
        return statusCode switch
        {
            200 => "Success",
            201 => "Created",
            400 => "Bad Request",
            401 => "Unauthorized",
            403 => "Forbidden",
            404 => "Not Found",
            500 => "Internal Server Error",
            _ => "Error"
        };
    }

    private string GetDefaultMessage(int statusCode)
    {
        return statusCode switch
        {
            200 => "Success",
            201 => "Created",
            400 => "Bad Request",
            401 => "Unauthorized",
            403 => "Forbidden",
            404 => "Not Found",
            500 => "Internal Server Error",
            _ => "Error"
        };
    }
}