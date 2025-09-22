namespace ControllerLayer.Extensions;

using ControllerLayer.Middlewares;
public static class MiddlewareExtensions
{
    public static IApplicationBuilder UseAdminAuthentication(this IApplicationBuilder builder)
    {
        return builder.UseMiddleware<AdminAuthenticationMiddleware>();
    }
}


public static class ExceptionHandlingMiddlewareExtensions
    {
        public static IApplicationBuilder UseExceptionHandlingMiddleware(this IApplicationBuilder builder)
        {
            return builder.UseMiddleware<ExceptionHandlingMiddleware>();
        }
    }
