using examensarbete_km.application.Interfaces;
using examensarbete_km.application.Profiles;
using examensarbete_km.application.Services;
using examensarbete_km.application.Validators;
using examensarbete_km.infrastructure;
using examensarbete_km.infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi("openapi", options =>
{
    options.AddDocumentTransformer((document, context, cancellationToken) =>
    {
        document.Info.Title = "BerryGo API-Dokumentation";
        document.Info.Version = "v1";
        return Task.CompletedTask;
    });
});


// Database configuration
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ??
    throw new InvalidOperationException("Connection string 'BerryContext' not found");

builder.Services.AddDbContext<BerryContext>(options
    => options.UseSqlServer(connectionString));

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend",
        policy =>
        {
            policy.WithOrigins("https://localhost:64713") // Frontends URL
                  .AllowAnyHeader()
                  .AllowAnyMethod();
        });
});

// Automapper
builder.Services.AddAutoMapper(cfg => { }, AppDomain.CurrentDomain.GetAssemblies());

// Repositories
builder.Services.AddScoped<IBerryRepository, BerryRepository>();
builder.Services.AddScoped<IUserRepository, UserRepository>();

// Services
builder.Services.AddScoped<IBerryService, BerryService>();
builder.Services.AddScoped<IUserService, UserService>();

//Validators
builder.Services.AddScoped<IUserValidator, UserValidator>();
builder.Services.AddScoped<IBerryValidator, BerryValidator>();

var app = builder.Build();

app.UseDefaultFiles();
app.MapStaticAssets();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference(options =>
    {
        options
        .WithOpenApiRoutePattern("/openapi/openapi.json")
        .WithTitle("BerryGo API-Dokumentation")
        .WithTheme(ScalarTheme.BluePlanet);
    });
}

    app.UseHttpsRedirection();

app.UseCors("AllowFrontend");

app.UseAuthorization();

app.MapControllers();

app.MapFallbackToFile("/index.html");

app.Run();
