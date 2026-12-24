using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using SplitMate.Api.Data;
using SplitMate.Api.Entities;
using SplitMate.Api.Middleware;
using SplitMate.Api.Repositories;
using SplitMate.Api.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IGroupRepository, GroupRepository>();
builder.Services.AddScoped<IInvitationRepository, InvitationRepository>();
builder.Services.AddScoped<IExpenseRepository, ExpenseRepository>();
builder.Services.AddScoped<ISettlementRepository, SettlementRepository>();

builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<ICurrentUser, JwtCurrentUser>();
builder.Services.AddScoped<GroupAccess>();
builder.Services.AddScoped<AuthService>();
builder.Services.AddScoped<GroupService>();
builder.Services.AddScoped<InvitationService>();
builder.Services.AddScoped<ExpenseService>();
builder.Services.AddScoped<BalanceService>();
builder.Services.AddScoped<SettlementService>();
builder.Services.AddScoped<SummaryService>();

var jwtSettings = builder.Configuration.GetSection("Jwt").Get<JwtSettings>() ?? new JwtSettings();
builder.Services.AddSingleton(jwtSettings);
builder.Services.AddSingleton<TokenService>();
builder.Services.AddSingleton<IPasswordHasher<User>, PasswordHasher<User>>();

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(options =>
{
    // Keep claim names as they are in the token ("sub"), instead of .NET's long XML names.
    options.MapInboundClaims = false;

    // The signature and expiry date are always checked too.
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidIssuer = jwtSettings.Issuer,
        ValidAudience = jwtSettings.Audience,
        IssuerSigningKey = jwtSettings.GetSigningKey(),
        ValidAlgorithms = [SecurityAlgorithms.HmacSha256]
    };
});
builder.Services.AddAuthorization();

// With UseStatusCodePages below, gives empty error responses (such as 401 for a missing token) the same JSON shape as the rest.
builder.Services.AddProblemDetails();

// Enums travel as text ("Rent"), and numbers are refused so an unknown category cannot get in.
builder.Services.AddControllers().AddJsonOptions(options =>
    options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter(allowIntegerValues: false)));

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo { Title = "SplitMate API", Version = "v1" });
    options.IncludeXmlComments(Path.Combine(AppContext.BaseDirectory, "SplitMate.Api.xml"));

    // Adds the Authorize button, which sends the token as "Authorization: Bearer <token>".
    var bearerScheme = new OpenApiSecurityScheme
    {
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        Description = "Paste the token from register or login (without the word Bearer).",
        Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" }
    };
    options.AddSecurityDefinition("Bearer", bearerScheme);
    options.AddSecurityRequirement(new OpenApiSecurityRequirement { [bearerScheme] = [] });
});

var app = builder.Build();

// Stop at startup with a clear message, instead of failing on the first login.
if (jwtSettings.Key.Length < 32)
    throw new InvalidOperationException("Jwt:Key is missing or shorter than 32 characters. Run scripts/set-jwt-key.ps1 once.");

// First in the pipeline, so it catches errors from everything after it.
app.UseMiddleware<ExceptionMiddleware>();
app.UseStatusCodePages();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthentication(); // Who are you? Reads the token.
app.UseAuthorization();  // Are you allowed? Needs the answer from the line above.

// Every endpoint needs a token unless it says [AllowAnonymous], so a new one cannot be left open by mistake.
app.MapControllers().RequireAuthorization();

app.Run();

// Makes the Program class public, so the tests can start the API.
public partial class Program;
