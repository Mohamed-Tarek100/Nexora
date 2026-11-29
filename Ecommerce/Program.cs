
using Ecommerce.Api;
using Ecommerce.Application;
using Ecommerce.Infrastructure;
using Hangfire;
using HangfireBasicAuthenticationFilter;

namespace Ecommerce
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddPresentation(builder.Configuration)
                           .AddApplication()
                           .AddInfrastructure(builder.Configuration);

            builder.Services.AddControllers();

            // OpenAPI Document
            builder.Services.AddOpenApi();

            var app = builder.Build();

            // OpenAPI JSON
            app.MapOpenApi();

            // Swagger UI
            app.UseSwaggerUI(options =>
            {
                options.SwaggerEndpoint(
                    "/openapi/v1.json",
                    "Ecommerce API v1"
                );
            });

            app.UseHangfireDashboard("/jobs", new DashboardOptions
            {
            });

            app.UseHttpsRedirection();
            app.UseCors("AllowFrontend");
            app.UseCors("AllowFrontendTest");

            app.UseAuthentication();
            app.UseAuthorization();

            app.MapControllers();

            app.MapGet("/test", () => "Production API is working");
            app.Run();
        }
    }
}
