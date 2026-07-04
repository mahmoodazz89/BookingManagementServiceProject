using BookingManagementServiceProject.Exception;
using Microsoft.EntityFrameworkCore.Storage;
using System.Net;
using System.Text.Json;

namespace BookingManagementServiceProject.Middleware
{
    public class ExceptionHandlingMiddleware
    {
        private readonly RequestDelegate _next;
        public ExceptionHandlingMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (ApiException ex)
            {
                context.Response.ContentType = "application/json";
                context.Response.StatusCode = ex.StatusCode;
                await context.Response.WriteAsync(JsonSerializer.Serialize(new { Message = ex.Message }));
            }
            catch (System.Exception ex)
            {
                context.Response.ContentType = "application/json";
                context.Response.StatusCode = (int)HttpStatusCode.BadRequest;
                var response = new { Message = ex.Message };
                await context.Response.WriteAsync(System.Text.Json.JsonSerializer.Serialize(new { Message = ex.Message }));
            }
        }
    }
}
