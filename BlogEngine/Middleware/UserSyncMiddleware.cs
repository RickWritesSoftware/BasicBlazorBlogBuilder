using BlogEngine.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using System.Security.Claims;

namespace BlogEngine.Middleware;

public class UserSyncMiddleware
{
    private readonly RequestDelegate _next;

    public UserSyncMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context, UserService userService)
    {
        if (context.User.Identity?.IsAuthenticated == true)
        {
            // Check if we've already added role claims to the user
            var hasRoleClaims = context.User.Claims.Any(c => c.Type == ClaimTypes.Role);
            
            if (!hasRoleClaims)
            {
                var user = await userService.EnsureUserExistsAsync(context.User);
                
                if (user != null)
                {
                    // Get additional claims from database (including roles)
                    var additionalClaims = await userService.GetUserClaimsAsync(user);
                    
                    // Create a new identity with all existing claims
                    var existingClaims = context.User.Claims.ToList();
                    
                    // Add new claims that don't already exist
                    var existingClaimPairs = existingClaims
                        .Select(c => new { c.Type, c.Value })
                        .ToHashSet();
                    
                    var newClaims = additionalClaims
                        .Where(c => !existingClaimPairs.Contains(new { c.Type, c.Value }))
                        .ToList();
                    
                    if (newClaims.Any())
                    {
                        // Combine all claims
                        var allClaims = existingClaims.Concat(newClaims).ToList();
                        
                        // Create new identity with all claims
                        var identity = new ClaimsIdentity(
                            allClaims,
                            context.User.Identity.AuthenticationType,
                            ClaimTypes.Name,
                            ClaimTypes.Role);
                        
                        // Create new principal
                        var principal = new ClaimsPrincipal(identity);
                        
                        // Re-sign the user with the updated claims in the cookie
                        await context.SignInAsync(
                            CookieAuthenticationDefaults.AuthenticationScheme,
                            principal);
                        
                        // Update the current context
                        context.User = principal;
                    }
                }
            }
        }

        await _next(context);
    }
}

public static class UserSyncMiddlewareExtensions
{
    public static IApplicationBuilder UseUserSync(this IApplicationBuilder builder)
    {
        return builder.UseMiddleware<UserSyncMiddleware>();
    }
}