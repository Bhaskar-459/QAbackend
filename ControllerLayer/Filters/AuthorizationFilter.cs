using Microsoft.AspNetCore.Mvc.Filters;
using Shared.Enums;

public class AuthorizationFilter : Attribute, IAuthorizationFilter
{
    private readonly UserRole[] _role;
    public AuthorizationFilter(UserRole[] role)
    {
        _role = role;
    }
    public void OnAuthorization(AuthorizationFilterContext context)
    {
        var role = context.HttpContext.Request.Headers["Role"].FirstOrDefault();
        foreach (var r in _role)
        {
            // Console.WriteLine($"Checking role: {r}");
            // Console.WriteLine($"User role from header: {role}");
            if (r.ToString() == role)
            {
                // Console.WriteLine($"Access granted for role: {role}");
                // Console.WriteLine(r.ToString());
                return;
            }
        }
        context.HttpContext.Response.StatusCode = StatusCodes.Status403Forbidden;
        context.Result = new Microsoft.AspNetCore.Mvc.JsonResult("Forbidden: You don't have access to this resource");
        return;
    }
}