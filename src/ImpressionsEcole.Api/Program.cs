using System.Text.Json.Serialization;
using System.Threading.RateLimiting;
using ImpressionsEcole.Api.Endpoints;
using ImpressionsEcole.Api.Services;
using ImpressionsEcole.Application;
using ImpressionsEcole.Application.Abstractions;
using ImpressionsEcole.Infrastructure;
using ImpressionsEcole.Infrastructure.Persistence;
using ImpressionsEcole.Infrastructure.Security;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Render fournit le port dans la variable PORT.
if (Environment.GetEnvironmentVariable("PORT") is { } port)
    builder.WebHost.UseUrls($"http://0.0.0.0:{port}");

var origineFront = builder.Configuration["Front:Origine"] ?? "http://localhost:5173";
var jwt = builder.Configuration.GetSection(JwtOptions.Section).Get<JwtOptions>() ?? new JwtOptions();
if (jwt.Cle.Length < 32) throw new InvalidOperationException("Jwt:Cle doit faire au moins 32 caractères.");

builder.Services.AddOpenApi(o => o.AddDocumentTransformer<OpenApiBearer>());
builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<ICurrentUser, CurrentUser>();
builder.Services.AddExceptionHandler<GestionErreurs>();
builder.Services.ConfigureHttpJsonOptions(o =>
{
    o.SerializerOptions.Converters.Add(new JsonStringEnumConverter());
    // Le dHash est un entier 64 bits : le navigateur l'envoie en texte, car un nombre JavaScript
    // perd sa précision au-delà de 2^53.
    o.SerializerOptions.NumberHandling = JsonNumberHandling.AllowReadingFromString;
});

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(o =>
    {
        o.MapInboundClaims = false;
        o.TokenValidationParameters = new TokenValidationParameters
        {
            ValidIssuer = jwt.Emetteur,
            ValidAudience = jwt.Emetteur,
            IssuerSigningKey = jwt.CleSignature(),
            RoleClaimType = System.Security.Claims.ClaimTypes.Role
        };
    });
builder.Services.AddAuthorizationBuilder()
    .AddPolicy("Imprimeur", p => p.RequireRole("Imprimeur"));

builder.Services.AddCors(o => o.AddDefaultPolicy(p => p.WithOrigins(origineFront).AllowAnyHeader().AllowAnyMethod()));

// Limite les essais de PIN : 10 par minute et par adresse IP.
builder.Services.AddRateLimiter(o => o.AddPolicy("connexion", ctx =>
    RateLimitPartition.GetFixedWindowLimiter(ctx.Connection.RemoteIpAddress?.ToString() ?? "?",
        _ => new FixedWindowRateLimiterOptions { PermitLimit = 10, Window = TimeSpan.FromMinutes(1) })));

var app = builder.Build();

app.UseExceptionHandler(_ => { });
app.UseCors();
app.UseRateLimiter();
app.UseAuthentication();
app.UseAuthorization();

// Appelée par cron-job.org pour garder l'API éveillée, et par Render pour la santé.
app.MapGet("/sante", () => Results.Ok("ok")).AllowAnonymous();
app.MapAuth();
app.MapDemandes(origineFront);
app.MapAdmin();

// Documentation des endpoints : /openapi/v1.json et l'interface Scalar sur /scalar.
// En production, activer avec Docs__Activer=true (à laisser désactivé une fois en service).
if (app.Environment.IsDevelopment() || app.Configuration.GetValue<bool>("Docs:Activer"))
{
    app.MapOpenApi().AllowAnonymous();
    app.MapScalarApiReference(o => o.WithTitle("Impressions École — API")).AllowAnonymous();
}

// Une seule instance : on applique les migrations et les données de départ au démarrage.
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await db.Database.MigrateAsync();
    await DbSeeder.Seed(db,
        app.Configuration["Admin:Nom"] ?? "Imprimeur",
        app.Configuration["Admin:Telephone"] ?? throw new InvalidOperationException("Admin:Telephone manquant."),
        DateTimeOffset.UtcNow);
}

app.Run();
