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

        var admin = await userManager.FindByEmailAsync("admin@gmail.com");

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
}  




    