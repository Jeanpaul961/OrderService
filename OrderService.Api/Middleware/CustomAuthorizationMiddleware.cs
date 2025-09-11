using System.Net;
using System.Text.Json;
using System.Security.Claims;

namespace OrderService.API.Middleware;

public class CustomAuthorizationMiddleware
{
    private readonly RequestDelegate _next;

    public CustomAuthorizationMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task Invoke(HttpContext context)
    {
        await _next(context);

        // Handle forbidden responses
        if (context.Response.StatusCode == (int)HttpStatusCode.Forbidden)
        {
            context.Response.ContentType = "application/json";

            // Detect user role if authenticated
            var userRole = context.User?.FindFirst(ClaimTypes.Role)?.Value ?? "Unauthenticated";

            var required = "Admin"; // 👈 you could extend this logic if you add more policies later

            var response = new
            {
                message = $"This endpoint requires {required} role, but you are {userRole}",
                data = (object?)null,
                errorCode = 1
            };

            var json = JsonSerializer.Serialize(response);
            await context.Response.WriteAsync(json);
        }
    }
}
