using System.Text.Json;

namespace PriceComparisonAPI.Middlewares;

public class ExceptionMiddleware
{
    private readonly RequestDelegate _next;

    public ExceptionMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception)
        {
            context.Response.StatusCode = 500;

            context.Response.ContentType = "application/json";

            var response = new
            {
                Message = "Something went wrong."
            };

            await context.Response.WriteAsync(
                JsonSerializer.Serialize(response));
        }
    }
}