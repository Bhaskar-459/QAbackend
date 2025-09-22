using Microsoft.AspNetCore.Mvc.Filters;

public class ResultFilter : Attribute, IResultFilter
{
    public void OnResultExecuting(ResultExecutingContext context)
    {
    }

    public void OnResultExecuted(ResultExecutedContext context)
    {
        Console.WriteLine($"Response Status Code: {context.HttpContext.Response.StatusCode}");
        Console.WriteLine($"Response Body  : {context.HttpContext.Response.Body}");
    }
}