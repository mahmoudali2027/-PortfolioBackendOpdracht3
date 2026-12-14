using Microsoft.AspNetCore.Identity;
using PortfolioApi.Models;

namespace PortfolioApi.Endpoints;

public static class LogoutEndpoints
{
    public static void MapLogoutEndpoints(this WebApplication app)
    {
        app.MapPost("/auth/logout", async (
            SignInManager<User> signInManager) =>
        {
            await signInManager.SignOutAsync();

            return Results.Ok(new
            {
                message = "Uitloggen gelukt."
            });
        })
        .RequireAuthorization()
        .AddEndpointFilter(SecurityEndpoints.ValidateCsrfAsync);
    }
}