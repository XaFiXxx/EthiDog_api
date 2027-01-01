
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using EthiDog.Api.Data;
using EthiDog.Api.Services;

var builder = WebApplication.CreateBuilder(args);

// PostgreSQL + Entity Framework Core
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(
        builder.Configuration.GetConnectionString("DefaultConnection")
    )
);

// ASP.NET Core Identity
builder.Services
    .AddIdentityCore<IdentityUser>(options =>
    {
        options.Password.RequiredLength = 12;
        options.Password.RequireDigit = true;
        options.Password.RequireUppercase = true;
        options.Password.RequireLowercase = true;
        options.Password.RequireNonAlphanumeric = true;

        options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);
        options.Lockout.MaxFailedAccessAttempts = 5;

        options.User.RequireUniqueEmail = true;
    })
    .AddRoles<IdentityRole>()
    .AddSignInManager()
    .AddEntityFrameworkStores<AppDbContext>();

// Authentification avec cookies Identity
builder.Services
    .AddAuthentication(IdentityConstants.ApplicationScheme)
    .AddIdentityCookies();

// Configuration du cookie
builder.Services.ConfigureApplicationCookie(options =>
{
    options.Cookie.Name = "EthiDog.Auth";
    options.Cookie.HttpOnly = true;
    options.Cookie.SameSite = SameSiteMode.Lax;
    options.Cookie.SecurePolicy = CookieSecurePolicy.Always;

    options.ExpireTimeSpan = TimeSpan.FromHours(8);
    options.SlidingExpiration = true;

    // Retourner 401 plutôt qu'une redirection vers une page de connexion
    options.Events.OnRedirectToLogin = context =>
    {
        context.Response.StatusCode = StatusCodes.Status401Unauthorized;
        return Task.CompletedTask;
    };

    // Retourner 403 si l'utilisateur n'a pas les permissions
    options.Events.OnRedirectToAccessDenied = context =>
    {
        context.Response.StatusCode = StatusCodes.Status403Forbidden;
        return Task.CompletedTask;
    };
});

// CORS pour React Admin
builder.Services.AddCors(options =>
{
    options.AddPolicy("AdminFrontend", policy =>
    {
        policy
            .WithOrigins("http://localhost:5173")
            .AllowAnyHeader()
            .AllowAnyMethod()
            .AllowCredentials();
    });
});

// Controllers
builder.Services.AddControllersWithViews();

// OpenAPI
builder.Services.AddOpenApi();

// Services
builder.Services.AddScoped<AuthService>();
builder.Services.AddScoped<BreedGroupService>();
builder.Services.AddScoped<BreedSectionService>();
builder.Services.AddScoped<DogBreedService>();
builder.Services.AddScoped<BreedCharacteristicsService>();
builder.Services.AddScoped<BreedImageService>();
builder.Services.AddScoped<ImageService>();
builder.Services.AddScoped<QuestionService>();
builder.Services.AddScoped<OptionService>();

builder.Services.AddAntiforgery(options =>
{
    options.HeaderName = "X-CSRF-TOKEN";
});

var app = builder.Build();

// Création du compte administrateur en développement uniquement
if (app.Environment.IsDevelopment())
{
    using var scope = app.Services.CreateScope();

    await DbSeeder.SeedAdminAsync(
        scope.ServiceProvider,
        app.Configuration
    );

    app.MapOpenApi();
}

// Middleware
app.UseHttpsRedirection();

app.UseCors("AdminFrontend");

app.UseStaticFiles();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
