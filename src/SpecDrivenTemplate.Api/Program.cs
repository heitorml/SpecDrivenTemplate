using Microsoft.EntityFrameworkCore;
using SpecDrivenTemplate.Api.Auth;
using SpecDrivenTemplate.Api.Endpoints;
using SpecDrivenTemplate.Api.Middleware;
using SpecDrivenTemplate.Application;
using SpecDrivenTemplate.Application.Abstractions;
using SpecDrivenTemplate.Infrastructure;
using SpecDrivenTemplate.Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddOAuth2Authentication(builder.Configuration, builder.Environment);
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<ICurrentUser, CurrentUser>();
builder.Services.AddOpenApi();

// Health checks de dependência (Postgres + Redis quando habilitado).
var health = builder.Services.AddHealthChecks();
var postgres = builder.Configuration.GetConnectionString("Postgres");
if (!string.IsNullOrWhiteSpace(postgres))
    health.AddNpgSql(postgres, name: "postgres", tags: ["ready"]);
var redis = builder.Configuration.GetConnectionString("Redis");
var cacheEnabled = builder.Configuration.GetValue("Cache:Enabled", true);
if (cacheEnabled && !string.IsNullOrWhiteSpace(redis))
    health.AddRedis(redis, name: "redis", tags: ["ready"]);

var app = builder.Build();

// Banco: aplica migrations se existirem; sem migration ainda (template recém-gerado),
// cria o schema direto para você conseguir rodar e depois gerar a Initial.
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    if (db.Database.GetMigrations().Any())
        await db.Database.MigrateAsync();
    else
        await db.Database.EnsureCreatedAsync();
}

app.UseMiddleware<ExceptionMiddleware>();
app.UseAuthentication();
app.UseAuthorization();

if (app.Environment.IsDevelopment())
    app.MapOpenApi(); // GET /openapi/v1.json

app.MapHealthChecks("/health/live", new() { Predicate = _ => false });
app.MapHealthChecks("/health/ready", new() { Predicate = check => check.Tags.Contains("ready") });

app.MapOrderEndpoints();
app.MapCustomerEndpoints();

var authOptions = app.Configuration.GetSection(AuthOptions.Section).Get<AuthOptions>() ?? new AuthOptions();
if (app.Environment.IsDevelopment() && authOptions.DevTokensEnabled)
    app.MapDevTokenEndpoint();

app.Run();

// Visível para testes de integração (WebApplicationFactory) quando você adicioná-los.
public partial class Program;
