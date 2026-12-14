using Microsoft.AspNetCore.Antiforgery;

namespace PortfolioApi.Endpoints;

public static class SecurityEndpoints
{
    public static void MapSecurityEndpoints(this WebApplication app)
    {
        // React haalt voor iedere schrijfactie een token op dat bij de huidige gebruiker hoort.
        app.MapGet("/api/security/csrf", (HttpContext context, IAntiforgery antiforgery) =>
        {
            context.Response.Headers.CacheControl = "no-store";
            return Results.Ok(new { token = antiforgery.GetAndStoreTokens(context).RequestToken });
        });
    }

    // Bij Minimal API vervangt dit filter het MVC-antiforgeryfilter uit MovieLab.
    public static async ValueTask<object?> ValidateCsrfAsync(
        EndpointFilterInvocationContext context, EndpointFilterDelegate next)
    {
        var method = context.HttpContext.Request.Method;
        if (!HttpMethods.IsGet(method) && !HttpMethods.IsHead(method) && !HttpMethods.IsOptions(method))
        {
            var antiforgery = context.HttpContext.RequestServices.GetRequiredService<IAntiforgery>();
            try
            {
                await antiforgery.ValidateRequestAsync(context.HttpContext);
            }
            catch (AntiforgeryValidationException)
            {
                return Results.BadRequest(new { message = "Ongeldig of ontbrekend CSRF-token." });
            }
        }
        return await next(context);
    }
}
