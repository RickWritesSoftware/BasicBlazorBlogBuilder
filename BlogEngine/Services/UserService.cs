using BlogEngine.Data;
using BlogEngine.Domain.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Security.Claims;

namespace BlogEngine.Services;

public class UserService
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly RoleManager<IdentityRole> _roleManager;
    private readonly ILogger<UserService> _logger;

    public UserService(
        ApplicationDbContext context,
        UserManager<ApplicationUser> userManager,
        RoleManager<IdentityRole> roleManager,
        ILogger<UserService> logger)
    {
        _context = context;
        _userManager = userManager;
        _roleManager = roleManager;
        _logger = logger;
    }

    public async Task<ApplicationUser?> EnsureUserExistsAsync(ClaimsPrincipal principal)
    {
        if (!principal.Identity?.IsAuthenticated ?? true)
        {
            _logger.LogDebug("User is not authenticated");
            return null;
        }

        // Get Auth0 user identifier
        var auth0UserId = principal.FindFirst(ClaimTypes.NameIdentifier)?.Value
                       ?? principal.FindFirst("sub")?.Value;
        var email = principal.FindFirst(ClaimTypes.Email)?.Value
                 ?? principal.FindFirst("email")?.Value;
        var name = principal.FindFirst(ClaimTypes.Name)?.Value
                ?? principal.FindFirst("name")?.Value;

        _logger.LogInformation("Processing user - Auth0ID: {Auth0UserId}, Email: {Email}, Name: {Name}", 
            auth0UserId, email, name);

        if (string.IsNullOrEmpty(auth0UserId) || string.IsNullOrEmpty(email))
        {
            _logger.LogWarning("Missing required claims - Auth0ID or Email is null");
            return null;
        }

        // Check if user exists by Auth0 ID in the database
        var userLogin = await _context.UserLogins
            .FirstOrDefaultAsync(ul => ul.LoginProvider == "Auth0" && ul.ProviderKey == auth0UserId);

        ApplicationUser? user = null;
        if (userLogin != null)
        {
            _logger.LogInformation("Found existing Auth0 login for user ID: {UserId}", userLogin.UserId);
            user = await _userManager.FindByIdAsync(userLogin.UserId);
        }

        if (user == null)
        {
            _logger.LogInformation("Creating new user for email: {Email}", email);
            
            // Create new user
            user = new ApplicationUser
            {
                UserName = email,
                Email = email,
                EmailConfirmed = true // Auth0 handles email verification
            };

            var result = await _userManager.CreateAsync(user);
            if (!result.Succeeded)
            {
                _logger.LogError("Failed to create user: {Errors}", 
                    string.Join(", ", result.Errors.Select(e => $"{e.Code}: {e.Description}")));
                return null;
            }

            _logger.LogInformation("User created successfully with ID: {UserId}", user.Id);

            // Link Auth0 login
            var loginResult = await _userManager.AddLoginAsync(user, new UserLoginInfo("Auth0", auth0UserId, "Auth0"));
            if (!loginResult.Succeeded)
            {
                _logger.LogError("Failed to link Auth0 login: {Errors}", 
                    string.Join(", ", loginResult.Errors.Select(e => $"{e.Code}: {e.Description}")));
            }
            else
            {
                _logger.LogInformation("Auth0 login linked successfully");
            }

            // Optionally assign default role
            if (await _roleManager.RoleExistsAsync("User"))
            {
                var roleResult = await _userManager.AddToRoleAsync(user, "User");
                if (roleResult.Succeeded)
                {
                    _logger.LogInformation("User role assigned successfully");
                }
                else
                {
                    _logger.LogError("Failed to assign User role: {Errors}", 
                        string.Join(", ", roleResult.Errors.Select(e => $"{e.Code}: {e.Description}")));
                }
            }
        }
        else
        {
            _logger.LogInformation("Returning existing user with ID: {UserId}", user.Id);
        }

        return user;
    }

    public async Task<List<Claim>> GetUserClaimsAsync(ApplicationUser user)
    {
        var claims = new List<Claim>();

        // Add user ID claim
        claims.Add(new Claim(ClaimTypes.NameIdentifier, user.Id));
        claims.Add(new Claim(ClaimTypes.Email, user.Email ?? string.Empty));
        claims.Add(new Claim(ClaimTypes.Name, user.UserName ?? string.Empty));

        // Get roles
        var roles = await _userManager.GetRolesAsync(user);
        claims.AddRange(roles.Select(role => new Claim(ClaimTypes.Role, role)));

        // Get additional claims from UserManager
        var userClaims = await _userManager.GetClaimsAsync(user);
        claims.AddRange(userClaims);

        return claims;
    }
}