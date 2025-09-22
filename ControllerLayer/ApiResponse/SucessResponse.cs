namespace ControllerLayer.ApiResponse;
public partial class ApiResponse<T>
{
    public static ApiResponse<T> CreateSuccess(T data, string message = "Success", int statusCode = 200)
    {
        return new ApiResponse<T>
        {
            Success = true,
            Message = message,
            StatusCode = statusCode,
            Data = data
        };
    }
}