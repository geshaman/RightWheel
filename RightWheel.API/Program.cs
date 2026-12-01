using Microsoft.EntityFrameworkCore;
using RightWheel.API.BackgroundJobs;
using RightWheel.Application.Repositories;
using RightWheel.Application.Services;
using RightWheel.Infrastructure;
using RightWheel.Infrastructure.Repositories;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(
            new JsonStringEnumConverter()
        );
    });

builder.Services.AddDbContext<AppDbContext>(options => options.UseNpgsql(
    builder.Configuration.GetConnectionString("DefaultConnection")
));
builder.Services.AddScoped<IOrderRepository, OrderRepository>();
builder.Services.AddScoped<IOrderService, OrderService>();
builder.Services.AddHostedService<OrderExpirationService>(); builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    var applied = await db.Database.GetAppliedMigrationsAsync();
    var pending = await db.Database.GetPendingMigrationsAsync();
    Console.WriteLine("APPLIED: " + string.Join(", ", applied));
    Console.WriteLine("PENDING: " + string.Join(", ", pending));
    await db.Database.MigrateAsync();
}

app.MapGet("/health", async (AppDbContext db) =>
{
    var ok = await db.Database.CanConnectAsync();
    return ok ? Results.Ok(new { status = "ok" }) : Results.StatusCode(503);
});

app.MapControllers();

app.Run();
