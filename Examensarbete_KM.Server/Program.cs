using examensarbete_km.application.Interfaces;
using examensarbete_km.application.Services;
using examensarbete_km.application.Validators;
using examensarbete_km.infrastructure;
using examensarbete_km.infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.OpenApi;
using Scalar.AspNetCore;
using System.Text;


var builder = WebApplication.CreateBuilder(args);

// FETCH CONFIGURATIONS
var keyString = builder.Configuration["Jwt:Key"];
if (string.IsNullOrEmpty(keyString) && builder.Environment.IsDevelopment())
{
    keyString = "temporary-development-fallback-nGpHnYC1gjin7N";
    Console.WriteLine("----JWT: Använder FALLBACK-nyckel (User Secrets hittades inte)----");
}
else
{
    Console.WriteLine("---- JWT: Använder nyckel från CONFIGURATION/SECRETS ----");
}

var issuer = builder.Configuration["Jwt:Issuer"] ?? "BerryGoIssuer";
var audience = builder.Configuration["Jwt:Audience"] ?? "BerryGoAudience";

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ??
    throw new InvalidOperationException("Connection string 'BerryContext' not found");


// REGISTER SERVICES
builder.Services.AddControllers();
builder.Services.AddOpenApi("openapi", options =>
{
    // Configure the OpenAPI document generated for the API
    options.AddDocumentTransformer ((document, _, _) =>
    {
        document.Info.Title = "BerryGo API-Dokumentation";
        document.Info.Version = "v1";

        // Instructs Scalar to expect a JWT token in the 'Authorization' header using the Bearer format.
        var scheme = new OpenApiSecurityScheme
        {
            Type = SecuritySchemeType.Http,
            Name = "Authorization",
            In = ParameterLocation.Header,
            Scheme = "bearer",
            BearerFormat = "JWT"
        };

        // This makes "BearerAuth" available as an option in Scalar
        document.Components ??= new OpenApiComponents();
        document.AddComponent("BearerAuth", scheme);

        // Define a rule that says "this specific scheme is required in Scalar."
        var requirement = new OpenApiSecurityRequirement
        {
            [new OpenApiSecuritySchemeReference("BearerAuth", document)] = []
        };

        // Tells Scalar that EVERY endpoint in the API requires the "BearerAuth" token
        document.Security ??= [];
        document.Security.Add(requirement);

        return Task.CompletedTask;
    });
});

// Authentication and authorization 
var signingKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(keyString!));

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options => {
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = signingKey,

        ValidateIssuer = true,
        ValidIssuer = issuer,

        ValidateAudience = true,
        ValidAudience = audience,

        ValidateLifetime = true,
        ClockSkew = TimeSpan.Zero
    };
});

builder.Services.AddAuthorization();

// Database 
builder.Services.AddDbContext<BerryContext>(options => options.UseSqlServer(connectionString));
builder.Services.AddCors(options => {
    options.AddPolicy("AllowFrontend", policy =>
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
builder.Services.AddScoped<ITokenService, TokenService>();
builder.Services.AddScoped<IUserService, UserService>();

// Validators
builder.Services.AddScoped<IUserValidator, UserValidator>();
builder.Services.AddScoped<IBerryValidator, BerryValidator>();

var app = builder.Build();

app.UseDefaultFiles();
app.MapStaticAssets();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference(options => { 
        options.WithOpenApiRoutePattern("/openapi/openapi.json");
        options.Title = "BerryGo API-Dokumentation";
        options.Layout = ScalarLayout.Modern;
        options.Theme = ScalarTheme.BluePlanet;
        options.DarkMode = true;
    });
}

app.UseHttpsRedirection();

app.UseCors("AllowFrontend");

app.UseAuthentication();

app.UseAuthorization();

app.MapControllers();

app.MapFallbackToFile("/index.html");

app.Run();
