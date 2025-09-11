using Dapper;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using OrderService.Business.Services;
using OrderService.Domain.Repositories;
using OrderService.Persistence;
using OrderService.Persistence.Repositories;
using Serilog;
using Swashbuckle.AspNetCore.Annotations;
using System.Security.Claims;
using System.Text;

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

// --- Week 2: JWT Authentication ---
var jwtSection = builder.Configuration.GetSection("Jwt");

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = jwtSection["Issuer"],
        ValidAudience = jwtSection["Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSection["Key"]!))
    };

    // ✅ Custom error responses for 401 + 403
    options.Events = new JwtBearerEvents
    {
        OnForbidden = async context =>
        {
            context.Response.StatusCode = StatusCodes.Status403Forbidden;
            context.Response.ContentType = "application/json";

            var role = context.HttpContext.User?.FindFirst(ClaimTypes.Role)?.Value ?? "Unauthenticated";

            var response = new
            {
                message = $"This endpoint requires Admin role, but you are {role}",
                data = (object?)null,
                errorCode = 1
            };

            await context.Response.WriteAsync(System.Text.Json.JsonSerializer.Serialize(response));
        },
        OnChallenge = async context =>
        {
            context.HandleResponse(); // prevent default HTML/plaintext
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            context.Response.ContentType = "application/json";

            var response = new
            {
                message = "Authentication required. Please log in.",
                data = (object?)null,
                errorCode = 1
            };

            await context.Response.WriteAsync(System.Text.Json.JsonSerializer.Serialize(response));
        }
    };
});

// --- Authorization Policies ---
builder.Services.AddAuthorization(options =>
{
    // Admin-only endpoints
    options.AddPolicy("AdminOnly", policy =>
        policy.RequireRole("Admin"));

    // Endpoints for both Admin and Client
    options.AddPolicy("AdminOrClient", policy =>
        policy.RequireRole("Admin", "Client"));
});


// --- Database: EF Core with PostgreSQL ---
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("Default")));

// --- Dapper: Npgsql connection factory ---
builder.Services.AddSingleton<DapperContext>();

// --- Repositories & Unit of Work ---
builder.Services.AddScoped<IOrderRepository, OrderRepository>();
builder.Services.AddScoped<IOrderItemRepository, OrderItemRepository>();
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

// --- Business Services ---
builder.Services.AddScoped<OrderAppService>();
builder.Services.AddScoped<OrderItemAppService>();
builder.Services.AddScoped<ILoginRepository, LoginRepository>();
builder.Services.AddScoped<AuthService>();

// Repositories
builder.Services.AddScoped<IInventoryItemRepository, InventoryItemRepository>();
builder.Services.AddScoped<IStockRepository, StockRepository>();

// Services
builder.Services.AddScoped<InventoryAppService>();
builder.Services.AddScoped<StockAppService>();





// --- API / Swagger ---
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.EnableAnnotations(); // support [SwaggerOperation], [SwaggerResponse]

    // ✅ Add JWT security definition for Swagger Authorize button
    c.AddSecurityDefinition("Bearer", new Microsoft.OpenApi.Models.OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = Microsoft.OpenApi.Models.SecuritySchemeType.ApiKey,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = Microsoft.OpenApi.Models.ParameterLocation.Header,
        Description = "Enter 'Bearer' [space] and then your token.\n\nExample: \"Bearer eyJhbGciOiJI...\""
    });

    c.AddSecurityRequirement(new Microsoft.OpenApi.Models.OpenApiSecurityRequirement
    {
        {
            new Microsoft.OpenApi.Models.OpenApiSecurityScheme
            {
                Reference = new Microsoft.OpenApi.Models.OpenApiReference
                {
                    Type = Microsoft.OpenApi.Models.ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            new string[] {}
        }
    });
});

// Enable snake_case → PascalCase mapping for Dapper
Dapper.DefaultTypeMap.MatchNamesWithUnderscores = true;

Log.Information("🚀 OrderService API starting up...");

var app = builder.Build();

// --- Middlewares ---

// ✅ Global error handler (catches all unhandled exceptions)
app.UseMiddleware<OrderService.API.Middleware.ErrorHandlingMiddleware>();

// ✅ Serilog request logging
app.UseSerilogRequestLogging();

// ✅ Swagger (enabled in development only)
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "OrderService API v1");
        // c.RoutePrefix = string.Empty; // uncomment if you want Swagger at root "/"
    });
}

app.UseHttpsRedirection();

// ✅ IMPORTANT: Authentication BEFORE Authorization
app.UseAuthentication();
app.UseAuthorization();

app.UseMiddleware<OrderService.API.Middleware.CustomAuthorizationMiddleware>();

app.MapControllers();

app.Run();
