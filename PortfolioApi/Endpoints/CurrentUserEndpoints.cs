using Microsoft.AspNetCore.Identity;
using PortfolioApi.Models;

namespace PortfolioApi.Endpoints;

public static class CurrentUserEndpoints
{
    public static void MapCurrentUserEndpoints(this WebApplication app)
    {
        var auth = app.MapGroup("/auth");

        auth.MapGet("/me", async (
            HttpContext context,
            UserManager<User> userManager) =>
        {
            var user = await userManager.GetUserAsync(context.User);

            if (user is null)
            {
                return Results.Unauthorized();
            }

            var roles = await userManager.GetRolesAsync(user);

            return Results.Ok(new
            {
                email = user.Email,
                roles = roles
            });
        })
        .RequireAuthorization();
    }
}