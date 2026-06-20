using System.Net;
using OnlineBookStore.Exceptions;

namespace OnlineBookStore.Middleware
{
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
            catch (Exception ex)
            {
                await HandleExceptionAsync(context, ex);
            }
        }

        private static Task HandleExceptionAsync(
            HttpContext context,
            Exception exception)
        {
            context.Response.ContentType = "application/json";

            int statusCode = (int)HttpStatusCode.InternalServerError;

            switch (exception)
            {
                case NotFoundException:
                    statusCode = (int)HttpStatusCode.NotFound;
                    break;

                case UnauthorizedException:
                    statusCode = (int)HttpStatusCode.Unauthorized;
                    break;

                case ValidationException:
                    statusCode = (int)HttpStatusCode.BadRequest;
                    break;
            }

            context.Response.StatusCode = statusCode;

            var result = new
            {
                StatusCode = statusCode,
                Message = exception.Message,
                InnerException = exception.InnerException?.Message
            };

            return context.Response.WriteAsJsonAsync(result);
        }
    }
}