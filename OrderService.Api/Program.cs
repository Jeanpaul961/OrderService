using Microsoft.EntityFrameworkCore;
using OrderService.Business.Services;
using OrderService.Domain.Repositories;
using OrderService.Persistence;
using OrderService.Persistence.Repositories;
using Dapper;
using Serilog;
using Swashbuckle.AspNetCore.Annotations;

var builder = WebApplication.CreateBuilder(args);

// --- Serilog setup ---
Log.Logger = new LoggerConfiguration()
    .ReadFrom.Configuration(builder.Configuration)
    .Enrich.FromLogContext()
    .Enrich.WithMachineName()
    .Enrich.WithCorrelationId()
    .WriteTo.Console()
    .WriteTo.File("Logs/log-.txt", rollingInterval: RollingInterval.Day)
    .CreateLogger();

builder.Host.UseSerilog();




// --- Database: EF Core with PostgreSQL ---
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("Default")));

// --- Dapper: Npgsql connection factory ---
builder.Services.AddSingleton<DapperContext>();

// --- Repositories & Unit of Work ---
builder.Services.AddScoped<IOrderRepository, OrderRepository>();
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

// --- Business Services ---
builder.Services.AddScoped<OrderAppService>();

// --- API / Swagger ---
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.EnableAnnotations(); // 👈 enable support for [SwaggerOperation], [SwaggerResponse]
});

builder.Services.AddScoped<IOrderItemRepository, OrderItemRepository>();
builder.Services.AddScoped<OrderItemAppService>();


// Enable snake_case → PascalCase mapping
Dapper.DefaultTypeMap.MatchNamesWithUnderscores = true;

Log.Information("🚀 OrderService API starting up...");

var app = builder.Build();


// 🔹 Serilog request logging middleware

app.UseSerilogRequestLogging();


// 🔹 Swagger (enabled in development only)
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "OrderService API v1");
       // c.RoutePrefix = string.Empty; // Swagger at http://localhost:5000/
    });
}


app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();


app.Run();