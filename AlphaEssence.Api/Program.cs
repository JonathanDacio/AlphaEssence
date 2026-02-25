using System.Text;
using AlphaEssence.Domain.Entities;
using AlphaEssence.Infrastructure;
using AlphaEssence.Infrastructure.Persistence;
using AlphaEssence.Infrastructure.Persistence.Seed;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// ====================
// Infrastructure (DbContext, Identity, Repositories, Services)
// ====================
builder.Services.AddInfrastructure(builder.Configuration);

// ====================
// JWT Authentication
// ====================
var jwtSecret = builder.Configuration["JwtSettings:Secret"]!;
var jwtIssuer = builder.Configuration["JwtSettings:Issuer"]!;
var jwtAudience = builder.Configuration["JwtSettings:Audience"]!;
var key = Encoding.UTF8.GetBytes(jwtSecret);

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
        ValidIssuer = jwtIssuer,
        ValidAudience = jwtAudience,
        IssuerSigningKey = new SymmetricSecurityKey(key)
    };
});

builder.Services.AddAuthorization();

// ====================
// Controllers + OpenAPI
// ====================
builder.Services.AddControllers();
// builder.Services.AddOpenApi();

// ====================
// CORS
// ====================
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
        policy.AllowAnyOrigin()
              .AllowAnyHeader()
              .AllowAnyMethod());
});

var app = builder.Build();

// ====================
// Seed Admin User + Roles
// ====================
await DatabaseSeeder.EnsureSeededAsync(app.Services);

// ====================
// Middleware Pipeline
// ====================
// app.MapOpenApi();

if (app.Environment.IsDevelopment())
{
    app.MapScalarApiReference(options =>
    {
        options.WithTitle("AlphaEssence API")
               .WithTheme(ScalarTheme.DeepSpace)
               .WithDefaultHttpClient(ScalarTarget.CSharp, ScalarClient.HttpClient);
    });
}

app.UseCors("AllowAll");
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.MapGet("/", () => Results.Ok(new { name = "AlphaEssence.Api", status = "ok", docs = "/scalar/v1" }))
   .ExcludeFromDescription();

app.MapGet("/swagger", () => Results.Redirect("/scalar/v1"))
   .ExcludeFromDescription();

app.Run();
