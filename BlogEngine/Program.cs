using Auth0.AspNetCore.Authentication;
using BlogEngine.Client.Interfaces;
using BlogEngine.Client.Services;
using BlogEngine.ClientEndpoints;
using BlogEngine.Components;
using BlogEngine.Data;
using BlogEngine.Data.SeedData;
using BlogEngine.Domain.Models;
using BlogEngine.Identity;
using BlogEngine.Middleware;
using BlogEngine.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using MudBlazor;
using MudBlazor.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents()
    .AddInteractiveWebAssemblyComponents();

builder.Services.AddDbContext<ApplicationDbContext>(options => 
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")
       ));

// Add Identity services
builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
{
    options.SignIn.RequireConfirmedAccount = false;
    options.Password.RequireDigit = false;
    options.Password.RequiredLength = 6;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireUppercase = false;
    options.Password.RequireLowercase = false;
})
.AddEntityFrameworkStores<ApplicationDbContext>()
.AddDefaultTokenProviders();

builder.Services.AddHttpContextAccessor();
builder.Services.AddTransient<IBlogDataService, BlogDataServiceDbAccess>();
builder.Services.AddScoped<UserService>();
builder.Services.AddMudServices();
builder.Services.AddMudMarkdownServices();
builder.Services.AddScoped<AuthenticationStateProvider, PersistingServerAuthenticationStateProvider>();
builder.Services.AddScoped<DarkModeService>();

builder.Services
    .AddAuth0WebAppAuthentication(options => 
    { 
        options.Domain = builder.Configuration["Auth0:Authority"] ?? "";
        options.ClientId = builder.Configuration["Auth0:ClientId"] ?? "";
        options.Scope = "openid profile email"; // Add email scope
    });

builder.Services.AddRateLimiter(options =>
{
    options.AddFixedWindowLimiter("api", options =>
    {
        options.PermitLimit = 100;
        options.Window = TimeSpan.FromMinutes(1);
    });
});

var app = builder.Build();

//Seed data during startup if db is empty   
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var context = services.GetRequiredService<ApplicationDbContext>();
    await DatabaseSeeder.SeedDatabase(context);
    
    // Ensure default roles exist
    var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
    string[] roles = { "Admin", "User", "Editor" };
    foreach (var role in roles)
    {
        if (!await roleManager.RoleExistsAsync(role))
        {
            await roleManager.CreateAsync(new IdentityRole(role));
        }
    }
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseWebAssemblyDebugging();
}
else
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseAntiforgery();
app.UseAuthentication();
app.UseAuthorization();

app.UseUserSync();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode()
    .AddInteractiveWebAssemblyRenderMode()
    .AddAdditionalAssemblies(typeof(BlogEngine.Client.Program).Assembly);

await app.MapBlogPostApi();
await app.MapCategoryApi();
await app.MapTagApi();

app.MapGet("Account/Login", async (HttpContext context, string returnUrl = "/") =>
{
    var authenticationProperties = new LoginAuthenticationPropertiesBuilder()
         .WithRedirectUri(returnUrl)
         .Build();
    await context.ChallengeAsync(Auth0Constants.AuthenticationScheme, authenticationProperties);
}).RequireRateLimiting("api");

app.MapGet("authentication/logout", async (HttpContext context) =>
{
    var authenticationProperties = new LogoutAuthenticationPropertiesBuilder()
         .WithRedirectUri("/")
         .Build();
    await context.SignOutAsync(Auth0Constants.AuthenticationScheme, authenticationProperties);
    await context.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
}).RequireRateLimiting("api");

/*
Endpoint below is used to programatically assign the Admin role to a logged in user. (Recommended for Local Dev Only)
Usage:
    1. Set up and start your local dev database container
    2. Create and run your initial migration
    3. Set up your Auth0 integration
    4. Uncomment the endpoint below
    5. Start the application
    6. Login, creating a new user with Auth0 if needed
    7. While logged in, visit the endpoint https://localhost:7194/setup/make-me-admin
    8. Stop the application, comment or delete the endpoint below
    9. Restart and confirm that a logged in user is able to see the Admin sidebar and pages, and an unauthenticated user cannot

    I HIGHLY RECOMMEND YOU DO NOT USE THIS ENDPOINT IN THE PRODUCTION ENVIRONMENT.
    Instead, connect to your production database directly and insert a new record to the AspNetUsers table mapping the desired user to the desired rol

 */

//app.MapGet("/setup/make-me-admin", async (HttpContext context, UserManager<ApplicationUser> userManager) =>
//{
//    if (!context.User.Identity?.IsAuthenticated ?? true)
//    {
//        return Results.Unauthorized();
//    }

//    var email = context.User.FindFirst(System.Security.Claims.ClaimTypes.Email)?.Value
//             ?? context.User.FindFirst("email")?.Value;

//    if (string.IsNullOrEmpty(email))
//    {
//        return Results.BadRequest("Email claim not found");
//    }

//    var user = await userManager.FindByEmailAsync(email);
//    if (user == null)
//    {
//        return Results.NotFound("User not found");
//    }

//    var result = await userManager.AddToRoleAsync(user, "Admin");

//    if (result.Succeeded)
//    {
//        return Results.Ok($"User {email} has been added to Admin role. Please log out and log back in.");
//    }

//    return Results.BadRequest(result.Errors.Select(e => e.Description));
//});

app.Run();
