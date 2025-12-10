using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Scalar.AspNetCore;
using System.Text;
using TaskApiV3.Data;

var builder = WebApplication.CreateBuilder(args);

// =======================
// CORS — UNA SOLA POLÍTICA
// =======================
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", p =>
        p.WithOrigins("http://localhost:3000", "https://localhost:3000")
         .AllowAnyHeader()
         .AllowAnyMethod()
         .AllowCredentials()
    );
});

// =======================
// EF Core
// =======================
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite("Data Source=app.db"));

// =======================
// Controllers / JSON
// =======================
builder.Services.AddControllers()
    .AddJsonOptions(o =>
    {
        o.JsonSerializerOptions.ReferenceHandler =
            System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;
    });

// =======================
// JWT AUTH
// =======================
var key = builder.Configuration["Jwt:Key"]!;
var keyBytes = Encoding.UTF8.GetBytes(key);
var signingKey = new SymmetricSecurityKey(keyBytes);

builder.Services.AddSingleton<SecurityKey>(signingKey);

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = signingKey,
            ValidateIssuer = false,
            ValidateAudience = false,
            ValidateLifetime = true
        };
        options.RequireHttpsMetadata = false;
        options.SaveToken = true;
    });

builder.Services.AddAuthorization();

// =======================
// OpenAPI + Scalar
// =======================
builder.Services.AddOpenApi();

var app = builder.Build();

// =======================
// ORDER IS IMPORTANT
// =======================

app.UseCors("AllowFrontend");  // 👈 SOLO UNA VEZ

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.MapOpenApi();
app.MapScalarApiReference();

app.Run();
