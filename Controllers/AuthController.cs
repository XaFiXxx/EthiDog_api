
using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using PawRespect.Api.Dtos.Auth;
using PawRespect.Api.Services;

namespace PawRespect.Api.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController(
    AuthService authService,
    UserManager<IdentityUser> userManager,
    IAntiforgery antiforgery
) : ControllerBase
{
    // GET /api/auth/csrf
    [HttpGet("csrf")]
    [AllowAnonymous]
    public IActionResult GetCsrfToken()
    {
        var tokens = antiforgery.GetAndStoreTokens(HttpContext);

        Response.Headers.CacheControl = "no-store";

        return Ok(new
        {
            token = tokens.RequestToken
        });
    }

    // POST /api/auth/login
    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<IActionResult> Login([FromBody] LoginDto dto)
    {
        if (!await IsCsrfValidAsync())
            return BadRequest(new { message = "Jeton CSRF invalide." });

        var success = await authService.LoginAsync(
            dto.Email,
            dto.Password
        );

        if (!success)
            return Unauthorized(new
            {
                message = "Identifiants invalides."
            });

        return Ok(new
        {
            message = "Connexion réussie."
        });
    }

    // POST /api/auth/logout
    [HttpPost("logout")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Logout()
    {
        if (!await IsCsrfValidAsync())
            return BadRequest(new { message = "Jeton CSRF invalide." });

        await authService.LogoutAsync();

        return Ok(new
        {
            message = "Déconnexion réussie."
        });
    }

    // GET /api/auth/me
    [HttpGet("me")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Me()
    {
        var user = await userManager.GetUserAsync(User);

        if (user is null)
            return Unauthorized();

        return Ok(new
        {
            email = user.Email,
            role = "Admin"
        });
    }

    private async Task<bool> IsCsrfValidAsync()
    {
        try
        {
            await antiforgery.ValidateRequestAsync(HttpContext);
            return true;
        }
        catch (AntiforgeryValidationException)
        {
            return false;
        }
    }
}