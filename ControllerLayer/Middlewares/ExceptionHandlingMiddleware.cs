namespace ControllerLayer.Middlewares;

using ControllerLayer.ApiResponse;
public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;
    public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            
            await _next(context);
        }
        catch (KeyNotFoundException ex)
        {
            ApiResponse<string> response = ApiResponse<string>.CreateError(new List<string> { ex.Message }, "Not Found", 404);
            context.Response.ContentType = "application/json";
            context.Response.StatusCode = StatusCodes.Status404NotFound;
            _logger.LogError(ex, "Key not found");
            await context.Response.WriteAsJsonAsync(response);

        }
        catch (UnauthorizedAccessException ex)
        {
            Console.WriteLine("In UnauthorizedAccessException");
            ApiResponse<string> response = ApiResponse<string>.CreateError(new List<string> { ex.Message }, "Unauthorized", 401);
            context.Response.ContentType = "application/json";
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            _logger.LogError(ex, "Unauthorized access");
            await context.Response.WriteAsJsonAsync(response);
        }
        catch (InvalidOperationException ex)
        {
            ApiResponse<string> response = ApiResponse<string>.CreateError(new List<string> { ex.Message }, "Bad Request", 400);
            context.Response.ContentType = "application/json";
            context.Response.StatusCode = StatusCodes.Status400BadRequest;
            _logger.LogError(ex, "Invalid operation");
            await context.Response.WriteAsJsonAsync(response);
        }
        catch (Exception ex)
        {
            ApiResponse<string> response = ApiResponse<string>.CreateError(new List<string> { ex.Message }, "Internal Server Error", 500);
            context.Response.ContentType = "application/json";
            context.Response.StatusCode = StatusCodes.Status500InternalServerError;
            _logger.LogError(ex, "An unexpected error occurred");
            await context.Response.WriteAsJsonAsync(response);
        }
    }
}

    
