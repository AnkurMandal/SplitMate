using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using SplitMate.Api.Data;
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
builder.Services.AddScoped<ICurrentUser, HeaderCurrentUser>();
builder.Services.AddScoped<GroupAccess>();
builder.Services.AddScoped<GroupService>();
builder.Services.AddScoped<InvitationService>();
builder.Services.AddScoped<ExpenseService>();
builder.Services.AddScoped<SettlementService>();
builder.Services.AddScoped<SummaryService>();

// Enums travel as text ("Rent"), and numbers are refused so an unknown category cannot get in.
builder.Services.AddControllers().AddJsonOptions(options =>
    options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter(allowIntegerValues: false)));

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo { Title = "SplitMate API", Version = "v1" });
    options.IncludeXmlComments(Path.Combine(AppContext.BaseDirectory, "SplitMate.Api.xml"));

    // Adds the Authorize button, which sends the temporary X-User-Id header.
    var userIdScheme = new OpenApiSecurityScheme
    {
        Name = HeaderCurrentUser.HeaderName,
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.ApiKey,
        Description = "Temporary until JWT login: enter a user id. Demo users: 1 Asha, 2 Ravi, 3 Meera.",
        Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "UserId" }
    };
    options.AddSecurityDefinition("UserId", userIdScheme);
    options.AddSecurityRequirement(new OpenApiSecurityRequirement { [userIdScheme] = [] });
});

var app = builder.Build();

// First in the pipeline, so it catches errors from everything after it.
app.UseMiddleware<ExceptionMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();

    using var scope = app.Services.CreateScope();
    await DemoUsers.AddIfEmptyAsync(scope.ServiceProvider.GetRequiredService<AppDbContext>());
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
