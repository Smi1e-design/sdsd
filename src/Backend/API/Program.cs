using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Maza.API.Catalog.Persistence;
using Maza.API.Catalog.Services;
using Maza.Application;
using Maza.Infrastructure.Configuration;
using InfrastructureRegistration = Maza.Infrastructure.DependencyInjection.DependencyInjection;
using Serilog;

var builder = WebApplication.CreateBuilder(args);
var dataProtectionPath = Path.GetFullPath(Path.Combine(builder.Environment.ContentRootPath, "..", "..", "..", ".data-protection-keys"));
var catalogDatabasePath = Path.Combine(builder.Environment.ContentRootPath, "App_Data", "restaurant-catalog.db");

builder.Host.UseSerilog((context, configuration) =>
    configuration
        .ReadFrom.Configuration(context.Configuration)
        .WriteTo.Console());

builder.Services.AddApplication();
InfrastructureRegistration.AddInfrastructure(builder.Services, builder.Configuration);

builder.Services.AddProblemDetails();
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddOpenApi();
builder.Services.AddCors(options =>
{
    options.AddPolicy("MazaDevClients", policy =>
        {
            if (builder.Environment.IsDevelopment())
            {
                policy
                    .SetIsOriginAllowed(origin =>
                        Uri.TryCreate(origin, UriKind.Absolute, out var uri) &&
                        (uri.Scheme is "http" or "https") &&
                        (string.Equals(uri.Host, "localhost", StringComparison.OrdinalIgnoreCase) ||
                         string.Equals(uri.Host, "127.0.0.1", StringComparison.OrdinalIgnoreCase) ||
                         string.Equals(uri.Host, "[::1]", StringComparison.OrdinalIgnoreCase)))
                    .AllowAnyHeader()
                    .AllowAnyMethod();
                return;
            }

            policy
                .WithOrigins(
                    "https://maza.example.com")
                .AllowAnyHeader()
                .AllowAnyMethod();
        });
});
builder.Services.AddDbContext<CatalogDbContext>(options => options.UseSqlite($"Data Source={catalogDatabasePath}"));
builder.Services.AddScoped<CatalogService>();
builder.Services.AddScoped<CatalogAdminInsightsService>();
builder.Services.AddScoped<CatalogAssistantService>();
builder.Services.AddScoped<CatalogImportService>();
builder.Services.AddScoped<CatalogExportService>();
builder.Services.AddSingleton<CatalogActivityService>();
builder.Services.AddSingleton<CatalogSeedService>();
builder.Services.AddDataProtection()
    .PersistKeysToFileSystem(new DirectoryInfo(dataProtectionPath));
builder.Services.Configure<JwtOptions>(builder.Configuration.GetSection(JwtOptions.SectionName));

var jwtOptions = builder.Configuration.GetSection(JwtOptions.SectionName).Get<JwtOptions>() ?? new JwtOptions();
var signingKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtOptions.SigningKey));

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateIssuerSigningKey = true,
            ValidateLifetime = true,
            ValidIssuer = jwtOptions.Issuer,
            ValidAudience = jwtOptions.Audience,
            IssuerSigningKey = signingKey
        };
    });

builder.Services.AddAuthorizationBuilder()
    .AddPolicy("ManageAssignedVenue", policy =>
        policy.RequireAssertion(context =>
            context.User.IsInRole("VenueManager")
            || context.User.IsInRole("Admin")
            || context.User.IsInRole("SuperAdmin")));

var app = builder.Build();

await CatalogDatabaseInitializer.InitializeAsync(app.Services, app.Logger);

app.UseSerilogRequestLogging();
app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi("/openapi/{documentName}.json");
    app.MapGet("/", () => Results.Redirect("/swagger"));
    app.MapGet("/swagger", () => Results.Content("""
<!DOCTYPE html>
<html lang="en">
<head>
  <meta charset="utf-8" />
  <meta name="viewport" content="width=device-width, initial-scale=1" />
  <title>Maza API Swagger</title>
  <link rel="stylesheet" href="https://unpkg.com/swagger-ui-dist@5/swagger-ui.css" />
  <style>
    body { margin: 0; background: #0b1220; }
    .topbar { display: none; }
  </style>
</head>
<body>
  <div id="swagger-ui"></div>
  <script src="https://unpkg.com/swagger-ui-dist@5/swagger-ui-bundle.js"></script>
  <script>
    window.ui = SwaggerUIBundle({
      url: '/openapi/v1.json',
      dom_id: '#swagger-ui',
      deepLinking: true,
      displayRequestDuration: true,
      persistAuthorization: true
    });
  </script>
</body>
</html>
""", "text/html"));
}
else
{
    app.MapGet("/", () => Results.Ok(new
    {
        service = "maza-api",
        docs = "/swagger",
        openApi = "/openapi/v1.json",
        health = "/health"
    }));
}

if (!app.Environment.IsDevelopment())
{
    app.UseHttpsRedirection();
}
app.UseCors("MazaDevClients");
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.MapGet("/health", () => Results.Ok(new { status = "ok", service = "maza-api" }));

app.Run();

namespace Maza.API
{
    public partial class Program;
}
