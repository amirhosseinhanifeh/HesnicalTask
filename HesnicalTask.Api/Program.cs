using HesnicalTask.Api.Endpoints;
using HesnicalTask.Api.Endpoints.Products;
using HesnicalTask.Api.Endpoints.Reservations;
using HesnicalTask.Api.Middlewares;
using HesnicalTask.Application;
using HesnicalTask.Infrastructure;
using HesnicalTask.Infrastructure.Persistence.DbContexts;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;
//using Microsoft.AspNetCore.Diagnostics.HealthChecks;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

// =======================
// Application & Infrastructure
// =======================
builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);


// =======================
// Controllers
// =======================
builder.Services.AddControllers();

// =======================
// Health Checks
// =======================
//builder.Services.AddHealthChecks()
    //.AddCheck("self", () => Microsoft.Extensions.Diagnostics.HealthChecks.HealthCheckResult.Healthy());

    // =======================
// OpenTelemetry
// =======================
//builder.Services.AddOpenTelemetry()
//    .ConfigureResource(resource => resource
//        .AddService(builder.Environment.ApplicationName))
//    .WithTracing(tracing =>
//    {
//        tracing
//            .AddAspNetCoreInstrumentation()
//            .AddHttpClientInstrumentation();
//    })
//    .WithMetrics(metrics =>
//    {
//        metrics
//            .AddAspNetCoreInstrumentation()
//            .AddRuntimeInstrumentation();
//    });

var app = builder.Build();

await EnsureDbCreatedAsync(app);
// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}
app.UseHttpsRedirection();

//app.MapDefaultEndpoints();

app.MapProductEndpoints().
    MapReserveEndpoints().
    MapPaymentEndpoints();

app.MapControllers();

app.UseMiddleware<ExceptionHandlingMiddleware>();
// =======================
// Health Check UI Endpoint
// =======================
//app.MapHealthChecks("/health", new HealthCheckOptions
//{
//    ResponseWriter = async (context, report) =>
//    {
//        context.Response.ContentType = "application/json";

//        var result = new
//        {
//            status = report.Status.ToString(),
//            checks = report.Entries.Select(e => new
//            {
//                name = e.Key,
//                status = e.Value.Status.ToString(),
//                description = e.Value.Description
//            })
//        };

//        await context.Response.WriteAsJsonAsync(result);
//    }
//});

app.Run();

async Task EnsureDbCreatedAsync(WebApplication app)
{
    using var scope = app.Services.CreateScope();

    // همیشه فرزند (AppDbContext) را بگیر چون شامل همه جداول است
    var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

    // ساخت دیتابیس و جداول در صورت عدم وجود
    await context.Database.MigrateAsync();
}
