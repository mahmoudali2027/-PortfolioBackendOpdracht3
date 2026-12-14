using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;
using PortfolioApi.Models;

namespace PortfolioApi.Endpoints;

// De JSON voor registratie bevat een e-mailadres en wachtwoord.
public record PortfolioRegisterRequest (string Email, string Password);

public static class AuthEndpoints
{
    // Program.cs roept deze methode aan om de registratieroute toe te voegen.
    public static void MapAuthEndpoints(this WebApplication app)
    {
        var auth = app.MapGroup("/auth")
            .AddEndpointFilter(SecurityEndpoints.ValidateCsrfAsync);

        // Verwerkt POST /auth/register. ASP.NET Core vult request uit de JSON en levert UserManager via DI.
        auth.MapPost("/register", async (
            PortfolioRegisterRequest request,
            UserManager<User> userManager) =>
        {
            // Wijst een ongeldig e-mailadres of leeg wachtwoord af met HTTP 400.
            if (string.IsNullOrWhiteSpace(request.Email) ||
                !new EmailAddressAttribute().IsValid(request.Email) ||
                string.IsNullOrWhiteSpace(request.Password))
            {
                return Results.BadRequest(
                    "Vul een geldig e-mailadres en wachtwoord in.");
            }

            // Maakt het gebruikersobject met het e-mailadres als gebruikersnaam.
            var user = new User
            {
                UserName = request.Email,
                Email = request.Email
            };

            // Identity controleert het wachtwoord, maakt de hash en slaat de gebruiker op.
            var result = await userManager.CreateAsync(
                user, request.Password);

            // Stuurt de fouten van Identity terug als het aanmaken mislukt.
            if (!result.Succeeded)
            {
                return Results.BadRequest(
                    result.Errors.Select(e => e.Description));
            }

            // Koppelt de nieuwe gebruiker aan de bestaande rol Gast.
            var roleResult = await userManager.AddToRoleAsync(
                user, "Gast");

            if (!roleResult.Succeeded)
            {
                // Probeert de gebruiker te verwijderen als het toekennen van Gast mislukt.
                await userManager.DeleteAsync(user);

                return Results.Problem(
                    "De Gast-rol kon niet worden toegevoegd.");
            }

            // Bevestigt dat de gebruiker is geregistreerd met de rol Gast.
            return Results.Ok(
                "Gebruiker geregistreerd met de rol Gast.");
        });
    }
}
