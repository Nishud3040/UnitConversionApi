using Asp.Versioning;
using Scalar.AspNetCore;
using UnitConversion.API.Extensions;
using UnitConversion.API.Middleware;

var builder = WebApplication.CreateBuilder(args);

// ── Services ───────────────────────────────────────────────────────────────────

builder.Services.AddControllers();

// API Versioning
builder.Services.AddApiVersioning(options =>
{
    options.DefaultApiVersion = new ApiVersion(1, 0);
    options.AssumeDefaultVersionWhenUnspecified = true;
    options.ReportApiVersions = true;
})
.AddApiExplorer(options =>
{
    options.GroupNameFormat           = "'v'VVV";
    options.SubstituteApiVersionInUrl = true;
});

// Application services
builder.Services.AddUnitConversionServices();

// OpenAPI
builder.Services.AddOpenApi(options =>
{
    options.AddDocumentTransformer((document, context, _) =>
    {
        document.Info.Title       = "Unit Conversion API";
        document.Info.Version     = "v1";
        document.Info.Description =
            "A RESTful API for converting numerical values between different units of measurement. " +
            "Supports Length, Temperature, Weight/Mass, Area, Volume, Speed, Pressure, and Energy.";
        document.Info.Contact = new()
        {
            Name = "Unit Conversion API"
        };
        return Task.CompletedTask;
    });
});

// CORS — permissive for local development; tighten in production via appsettings
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        var origins = builder.Configuration
                             .GetSection("Cors:AllowedOrigins")
                             .Get<string[]>() ?? ["*"];

        if (origins.Contains("*"))
            policy.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod();
        else
            policy.WithOrigins(origins).AllowAnyHeader().AllowAnyMethod();
    });
});

// ── Build ──────────────────────────────────────────────────────────────────────

var app = builder.Build();

// ── Middleware pipeline ────────────────────────────────────────────────────────

app.UseMiddleware<GlobalExceptionMiddleware>();

app.UseCors();

if (app.Environment.IsDevelopment())
{
    // Scalar provides a modern, interactive OpenAPI UI at /scalar
    app.MapOpenApi();
    app.MapScalarApiReference(options =>
    {
        options.Title           = "Unit Conversion API";
        options.Theme           = ScalarTheme.DeepSpace;
        options.DefaultHttpClient = new(ScalarTarget.CSharp, ScalarClient.HttpClient);
    });
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

// Health-check endpoint — useful for container orchestration
app.MapGet("/health", () => Results.Ok(new { status = "healthy", timestamp = DateTime.UtcNow }))
   .WithTags("Health")
   .ExcludeFromDescription();

app.Run();

// Make Program accessible to integration tests
public partial class Program { }
