using System.Text.Json.Serialization;
using FormateurAI.Auth;
using FormateurAI.Data;
using FormateurAI.Services;
using Microsoft.EntityFrameworkCore;

// (TokenService issues signed auth tokens for the Users-table login system)

var builder = WebApplication.CreateBuilder(new WebApplicationOptions
{
    Args = args,
    // Resolve wwwroot (the bundled Angular app) relative to the binaries, not the
    // current working directory — so static files serve regardless of how it's launched.
    ContentRootPath = AppContext.BaseDirectory,
});

// Local, git-ignored overrides for secrets (e.g. Anam / OpenAI API keys).
builder.Configuration.AddJsonFile("appsettings.Local.json", optional: true, reloadOnChange: true);

// Honor the hosting platform's assigned port (Render/Railway/etc. set PORT).
var port = Environment.GetEnvironmentVariable("PORT");
if (!string.IsNullOrWhiteSpace(port))
    builder.WebHost.UseUrls($"http://0.0.0.0:{port}");

const string CorsPolicy = "AngularClient";

// ---------------- Services ----------------
builder.Services.AddControllers().AddJsonOptions(o =>
{
    o.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
    o.JsonSerializerOptions.DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull;
});

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new() { Title = "Formateur AI API", Version = "v1" });
});

// SQLite database (file app.db in the project directory).
var connectionString = builder.Configuration.GetConnectionString("Default") ?? "Data Source=app.db";
builder.Services.AddDbContext<AppDbContext>(options => options.UseSqlite(connectionString));

// AI provider integration (Anam.ai + OpenAI) via a typed HttpClient.
builder.Services.AddHttpClient<IAiService, AiService>();

// Auth token issuer + Bearer-token authentication (Users-table login system).
builder.Services.AddSingleton<TokenService>();
builder.Services
    .AddAuthentication(TokenAuthenticationHandler.SchemeName)
    .AddScheme<Microsoft.AspNetCore.Authentication.AuthenticationSchemeOptions, TokenAuthenticationHandler>(
        TokenAuthenticationHandler.SchemeName, null);
builder.Services.AddAuthorization();

// CORS so the Angular app can call the API.
builder.Services.AddCors(options =>
{
    options.AddPolicy(CorsPolicy, policy =>
        policy.AllowAnyOrigin()
            .AllowAnyHeader()
            .AllowAnyMethod());
});

var app = builder.Build();

// ---------------- Seed database ----------------
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await SeedData.InitializeAsync(db);
}

// ---------------- HTTP pipeline ----------------
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Formateur AI API v1");
        c.RoutePrefix = "swagger";
    });
}

// Serve the bundled Angular SPA from wwwroot (single-service deployment).
// No HTTPS redirect: the host (Render/etc.) terminates TLS at its proxy, and
// in dev a 307 to HTTPS would strip CORS headers.
app.UseDefaultFiles();
app.UseStaticFiles();

app.UseCors(CorsPolicy);
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

// SPA fallback: any non-API route serves index.html so Angular routing works
// on refresh / deep links (e.g. /sessions).
app.MapFallbackToFile("index.html");

app.Run();
