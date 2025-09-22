using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace ControllerLayer.Middlewares;

public class AdminAuthenticationMiddleware
{
    private readonly RequestDelegate _next;

    public AdminAuthenticationMiddleware(RequestDelegate next)
    {
        _next = next;
    }


    public async Task InvokeAsync(HttpContext context)
    {
        if (!context.Request.Path.StartsWithSegments("/api/auth")  && (context.Request.Path != "/api/QAThread" || context.Request.Method != "GET"))
        {
            var token = context.Request.Headers["token"].FirstOrDefault();
            if (string.IsNullOrEmpty(token))
            {
                throw new UnauthorizedAccessException("Token is missing");
            }

            var handler = new JwtSecurityTokenHandler();
            try
            {
                var jwtToken = handler.ReadJwtToken(token);
                var role = jwtToken.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Role)?.Value;
                var id = jwtToken.Claims.FirstOrDefault(c => c.Type == JwtRegisteredClaimNames.Sub)?.Value;
                context.Request.Headers["Role"] = role;
                context.Request.Headers["Id"] = id;
                Console.WriteLine($"Role from token: {role}, Id from token: {id}");
            }
            catch
            {
                context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                await context.Response.WriteAsync("Unauthorized: Invalid token");
                return;
            }
        }
    

        // Call the next middleware in the pipeline
        await _next(context);
    }
}
