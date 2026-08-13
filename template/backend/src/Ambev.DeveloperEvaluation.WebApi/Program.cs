using Ambev.DeveloperEvaluation.Application;
using Ambev.DeveloperEvaluation.Common.HealthChecks;
using Ambev.DeveloperEvaluation.Common.Logging;
using Ambev.DeveloperEvaluation.Common.Security;
using Ambev.DeveloperEvaluation.Common.Validation;
using Ambev.DeveloperEvaluation.IoC;
using Ambev.DeveloperEvaluation.ORM;
using Ambev.DeveloperEvaluation.WebApi.Common;
using Ambev.DeveloperEvaluation.WebApi.Middleware;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Serilog;

namespace Ambev.DeveloperEvaluation.WebApi;

public class Program
{
    public static void Main(string[] args)
    {
        try
        {
            Log.Information("Starting web application");

            WebApplicationBuilder builder = WebApplication.CreateBuilder(args);
            builder.AddDefaultLogging();

            builder.Services.AddControllers()
                .ConfigureApiBehaviorOptions(options =>
                {
                    options.InvalidModelStateResponseFactory = context =>
                    {
                        var errors = context.ModelState
                            .Where(entry => entry.Value?.Errors.Count > 0)
                            .SelectMany(entry => entry.Value!.Errors.Select(error => new ErrorDetail
                            {
                                Field = entry.Key,
                                Message = string.IsNullOrWhiteSpace(error.ErrorMessage)
                                    ? "The supplied value is invalid"
                                    : error.ErrorMessage
                            }))
                            .ToArray();
                        return new BadRequestObjectResult(new ErrorResponse
                        {
                            Type = "ValidationError",
                            Error = "Invalid input data",
                            Detail = "One or more model-binding or validation errors occurred",
                            Errors = errors
                        });
                    };
                });
            builder.Services.AddEndpointsApiExplorer();

            builder.AddBasicHealthChecks();
            builder.Services.AddSwaggerGen();

            builder.Services.AddDbContext<DefaultContext>(options =>
                options.UseNpgsql(
                    builder.Configuration.GetConnectionString("DefaultConnection"),
                    b => b.MigrationsAssembly("Ambev.DeveloperEvaluation.ORM")
                )
            );

            builder.Services.AddJwtAuthentication(builder.Configuration);

            builder.RegisterDependencies();

            builder.Services.AddAutoMapper(_ => { }, typeof(Program).Assembly, typeof(ApplicationLayer).Assembly);

            builder.Services.AddMediatR(cfg =>
            {
                cfg.RegisterServicesFromAssemblies(
                    typeof(ApplicationLayer).Assembly,
                    typeof(Program).Assembly
                );
            });

            builder.Services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));

            var app = builder.Build();
            app.UseMiddleware<ValidationExceptionMiddleware>();
            app.UseStatusCodePages(async statusContext =>
            {
                var response = statusContext.HttpContext.Response;
                var (type, error, detail) = response.StatusCode switch
                {
                    StatusCodes.Status401Unauthorized => ("AuthenticationError", "Authentication required", "Valid authentication credentials are required"),
                    StatusCodes.Status403Forbidden => ("AuthorizationError", "Access forbidden", "You do not have permission to access this resource"),
                    StatusCodes.Status404NotFound => ("ResourceNotFound", "Resource not found", "The requested resource could not be found"),
                    StatusCodes.Status405MethodNotAllowed => ("MethodNotAllowed", "Method not allowed", "The requested HTTP method is not supported for this resource"),
                    _ => ("HttpError", "The request could not be completed", $"The server returned HTTP {response.StatusCode}")
                };
                await response.WriteAsJsonAsync(new ErrorResponse
                {
                    Type = type,
                    Error = error,
                    Detail = detail
                });
            });

            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            app.UseAuthentication();
            app.UseAuthorization();

            app.UseBasicHealthChecks();

            app.MapControllers();

            app.Run();
        }
        catch (Exception ex)
        {
            Log.Fatal(ex, "Application terminated unexpectedly");
        }
        finally
        {
            Log.CloseAndFlush();
        }
    }
}
