using Application.Exceptions;
using ASPKnjizara.API.ExceptionLogging;
using ASPKnjizara.DataAccess;
using Domain;
using FluentValidation;

namespace ASPKnjizara.API.Middlewares
{
    public class GlobalExceptionHandlerMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly IExceptionLogger _logger;

        public GlobalExceptionHandlerMiddleware(RequestDelegate next, IExceptionLogger logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task Invoke(HttpContext httpContext)
        {
            try
            {
                await _next(httpContext);
            }
            catch (Exception ex)
            {
                httpContext.Response.ContentType = "application/json";

                if (ex is ValidationException e)
                {
                    httpContext.Response.StatusCode = 422;
                    var errors = e.Errors.Select(x => new
                    {
                        error = x.ErrorMessage,
                        property = x.PropertyName
                    });
                    await httpContext.Response.WriteAsJsonAsync(errors);
                    return;
                }

                if (ex is UnauthorizedUseCaseException)
                {
                    httpContext.Response.StatusCode = 403;
                    return;
                }

                if (ex is EntityNotFoundException entityEx)
                {
                    httpContext.Response.StatusCode = 404;
                    await httpContext.Response.WriteAsJsonAsync(new { message = entityEx.Message });
                    return;
                }

                httpContext.Response.StatusCode = 500;
                var id = _logger.Log(ex);

                try
                {
                    var dbContext = httpContext.RequestServices.GetRequiredService<ASPContext>();
                    dbContext.AuditLogs.Add(new AuditLog
                    {
                        UserId = 0,
                        UserEmail = "system",
                        UseCaseId = "unhandled-exception",
                        UseCaseName = "Unhandled Exception",
                        ExecutedAt = DateTime.UtcNow,
                        IsAuthorized = true,
                        IsSuccessful = false,
                        ExceptionType = ex.GetType().Name,
                        ExceptionMessage = $"[{id}] {ex.Message}"
                    });
                    dbContext.SaveChanges();
                }
                catch { }

                await httpContext.Response.WriteAsJsonAsync(new
                {
                    message = $"Doslo je do greske. Obratite se administratoru sa ovim id: {id}."
                });
            }
        }
    }
}
