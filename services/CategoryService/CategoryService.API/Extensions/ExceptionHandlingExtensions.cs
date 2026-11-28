using CategoryService.Core.Exceptions;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CategoryService.API.Extensions;

public static class ExceptionHandlingExtensions
{
    public static IApplicationBuilder UseCategoryExceptionHandling(this IApplicationBuilder app)
    {
        return app.UseExceptionHandler(errorApp => errorApp.Run(async context =>
        {
            var exception = context.Features.Get<IExceptionHandlerFeature>()?.Error;
            var (statusCode, title) = exception switch
            {
                CategoryValidationException => (StatusCodes.Status400BadRequest, "Category validation failed"),
                DuplicateCategoryNameException => (StatusCodes.Status409Conflict, "Category name already exists"),
                DbUpdateException => (StatusCodes.Status409Conflict, "Category could not be persisted"),
                _ => (StatusCodes.Status500InternalServerError, "An unexpected error occurred")
            };

            context.Response.StatusCode = statusCode;
            context.Response.ContentType = "application/problem+json";
            await context.Response.WriteAsJsonAsync(new ProblemDetails
            {
                Status = statusCode,
                Title = title,
                Detail = statusCode == StatusCodes.Status500InternalServerError ? null : exception?.Message
            });
        }));
    }
}
