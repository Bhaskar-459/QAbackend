namespace ControllerLayer.ApiResponse;
public partial class ApiResponse<T>
{
    public static ApiResponse<T> CreateError(List<string> errors, string message = "Error", int statusCode = 400)
    {
        return new ApiResponse<T>
        {
            Success = false,
            Message = message,
            StatusCode = statusCode,
            Data = default,
            Errors = errors
        };
    }
}