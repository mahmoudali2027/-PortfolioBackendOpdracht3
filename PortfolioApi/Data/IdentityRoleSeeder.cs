using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using PortfolioApi.Models;

namespace PortfolioApi.Data;

public static class IdentityRoleSeeder
{
    public static async Task SeedAsync(IServiceProvider services)
    {
        // Opent een werkomgeving voor de database en Identity-services.
        using var scope = services.CreateScope();

        // RoleManager beheert de rollen. De DI-container levert deze service.
        var roleManager = scope.ServiceProvider
            .GetRequiredService<RoleManager<IdentityRole>>();

        string[] roles = { "Gast", "Editor", "Admin" };

        // Maakt elke rol alleen aan als deze nog ontbreekt.
        foreach (var role in roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                await roleManager.CreateAsync(
                    new IdentityRole(role));
            }
        }



        // UserManager zoekt gebruikers op en koppelt hen aan rollen.
        var userManager = scope.ServiceProvider
            .GetRequiredService<UserManager<User>>();

        // Geeft bestaande lokale testaccounts hun rol als die nog ontbreekt.
        var editor = await userManager.FindByEmailAsync("editor@example.com");

        if (editor != null && !await userManager.IsInRoleAsync(editor, "Editor"))
        {
            await userManager.AddToRoleAsync(editor, "Editor");
        }

var editor2 = await userManager.FindByEmailAsync("mahmoudaliii.nl@gmail.com");

if (editor2 != null && !await userManager.IsInRoleAsync(editor2, "Editor"))
{
    await userManager.AddToRoleAsync(editor2, "Editor");
}

        var admin = await userManager.FindByEmailAsync("mahmoud.nl@gmail.com");

if (admin != null && !await userManager.IsInRoleAsync(admin, "Admin"))
{
    await userManager.AddToRoleAsync(admin, "Admin");
}

var admin2 = await userManager.FindByEmailAsync("admin2@example.com");

if (admin2 != null && !await userManager.IsInRoleAsync(admin2, "Admin"))
{
    await userManager.AddToRoleAsync(admin2, "Admin");
}
var admin3 = await userManager.FindByEmailAsync("mahmoudalii.nl@gmail.com");

if (admin3 != null && !await userManager.IsInRoleAsync(admin3, "Admin"))
{
    await userManager.AddToRoleAsync(admin3, "Admin");
}

    }

    // Docker maakt alleen rolnamen aan; rechten worden apart via --assign-role toegekend.
    public static async Task EnsureRolesAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<PortfolioDbContext>();
        if (!db.Database.IsNpgsql())
        {
            throw new InvalidOperationException("Rolbeheer is uitsluitend toegestaan voor PostgreSQL.");
        }

        var roleManager = scope.ServiceProvider
            .GetRequiredService<RoleManager<IdentityRole>>();

        string[] roles = { "Gast", "Editor", "Admin" };

        // Maakt alleen ontbrekende rollen aan, zonder gebruikers rechten te geven.
        foreach (var role in roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                var result = await roleManager.CreateAsync(new IdentityRole(role));
                if (!result.Succeeded)
                {
                    var errors = string.Join("; ", result.Errors.Select(error => $"{error.Code}: {error.Description}"));
                    throw new InvalidOperationException($"Rol {role} kon niet worden gemaakt: {errors}");
                }
            }
        }
    }

    public static async Task<int> AssignRoleAsync(IServiceProvider services, string? email, string? role)
    {
        // De beheerder kiest bewust een bestaand account en een toegestane rol.
        if ((role != "Admin" && role != "Editor") || string.IsNullOrWhiteSpace(email) ||
            !new EmailAddressAttribute().IsValid(email))
        {
            Console.Error.WriteLine("Gebruik: --assign-role Admin|Editor --email bestaand@voorbeeld.nl");
            return 1;
        }

        using var scope = services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<PortfolioDbContext>();
        if (!db.Database.IsNpgsql())
        {
            throw new InvalidOperationException("Rolbeheer is uitsluitend toegestaan voor PostgreSQL.");
        }

        var userManager = scope.ServiceProvider
            .GetRequiredService<UserManager<User>>();
        var roleManager = scope.ServiceProvider
            .GetRequiredService<RoleManager<IdentityRole>>();

        var user = await userManager.FindByEmailAsync(email.Trim());
        if (user == null)
        {
            Console.Error.WriteLine("Account niet gevonden in PostgreSQL. Registreer het eerst via de Docker-website.");
            return 1;
        }

        if (!await roleManager.RoleExistsAsync(role))
        {
            Console.Error.WriteLine("Rol ontbreekt. Start eerst de Compose-API om de rolnamen aan te maken.");
            return 1;
        }

        // Voegt de gekozen rol alleen toe als de gebruiker die nog niet heeft.
        if (!await userManager.IsInRoleAsync(user, role))
        {
            var result = await userManager.AddToRoleAsync(user, role);
            if (!result.Succeeded)
            {
                foreach (var error in result.Errors)
                {
                    Console.Error.WriteLine($"Roltoekenning mislukt: {error.Code}: {error.Description}");
                }
                return 1;
            }

            Console.WriteLine($"Rol {role} toegevoegd. Log op de website uit en opnieuw in voor nieuwe cookie-rechten.");
            return 0;
        }

        Console.WriteLine($"Het account heeft de rol {role} al. Er is niets gewijzigd.");
        return 0;
    }
}
