using Microsoft.AspNetCore.Mvc;
using System.Text;
using System.Text.Json;

namespace StockApi.Configuration
{
    public class CustomErrorMiddleware
    {
        private readonly RequestDelegate _next;

        public CustomErrorMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            var originalBodyStream = context.Response.Body;
            using var memoryStream = new MemoryStream();
            context.Response.Body = memoryStream;

            try
            {
                await _next(context);

                if (context.Response.StatusCode == StatusCodes.Status204NoContent)
                {
                    context.Response.StatusCode = StatusCodes.Status400BadRequest;
                    context.Response.ContentType = "application/problem+json";

                    var problemDetails = new ValidationProblemDetails(new Dictionary<string, string[]>
                    {
                        { "message", new[] { "Registro não encontrado" } }
                    })
                    {
                        Type = "https://tools.ietf.org/html/rfc9110#section-15.5.1",
                        Title = "One or more validation errors occurred.",
                        Status = StatusCodes.Status400BadRequest,
                        Instance = context.TraceIdentifier,
                        Extensions = { ["traceId"] = context.TraceIdentifier }
                    };

                    var response = JsonSerializer.Serialize(problemDetails, new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase });
                    var responseBytes = Encoding.UTF8.GetBytes(response);
                    await originalBodyStream.WriteAsync(responseBytes, 0, responseBytes.Length);
                }
                else
                {
                    memoryStream.Seek(0, SeekOrigin.Begin);
                    await memoryStream.CopyToAsync(originalBodyStream);
                }
            }
            catch (Exception ex)
            {
                if (ex.Message.Contains("The database operation was expected to affect 1 row(s), but actually affected 0 row(s);"))
                {
                    context.Response.StatusCode = StatusCodes.Status400BadRequest;
                    context.Response.ContentType = "application/problem+json";

                    var problemDetails = new ValidationProblemDetails(new Dictionary<string, string[]>
                    {
                        { "message", new[] { "Registro não encontrado." } }
                    })
                    {
                        Type = "https://tools.ietf.org/html/rfc9110#section-15.5.1",
                        Title = "One or more validation errors occurred.",
                        Status = StatusCodes.Status400BadRequest,
                        Instance = context.TraceIdentifier,
                        Extensions = { ["traceId"] = context.TraceIdentifier }
                    };

                    var response = JsonSerializer.Serialize(problemDetails, new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase });
                    var responseBytes = Encoding.UTF8.GetBytes(response);
                    await originalBodyStream.WriteAsync(responseBytes, 0, responseBytes.Length);
                }
                else
                {
                    context.Response.StatusCode = StatusCodes.Status500InternalServerError;
                    context.Response.ContentType = "application/json";
                    var errorResponse = JsonSerializer.Serialize(new
                    {
                        message = "Erro interno",
                        details = ex.Message
                    });
                    var errorBytes = Encoding.UTF8.GetBytes(errorResponse);
                    await originalBodyStream.WriteAsync(errorBytes, 0, errorBytes.Length);
                }
            }
            finally
            {
                context.Response.Body = originalBodyStream;
            }
        }
    }
}
