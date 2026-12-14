using PortfolioApi.DTOs.Blogposts;
using PortfolioApi.Models;
using PortfolioApi.Services;

namespace PortfolioApi.Endpoints;

public static class BlogpostEndpoints
{
    public static void MapBlogpostEndpoints(this WebApplication app)
    {
        var blogposts = app.MapGroup("/api/blogposts")
            .AddEndpointFilter(SecurityEndpoints.ValidateCsrfAsync);

        // Leest de lijst via de service en zet de modellen om naar antwoord-DTO’s.
        blogposts.MapGet("/", async (IBlogpostService service) =>
        {
            var result = await service.GetAllAsync();

            var response = result.Select(b => new BlogpostResponse
            {
                Id = b.Id,
                Titel = b.Titel,
                Inhoud = b.Inhoud,
                Publicatiedatum = b.Publicatiedatum
            }).ToList();

            return Results.Ok(response);
        });

        // Zoekt één record op. Een onbekende Id geeft HTTP 404.
        blogposts.MapGet("/{id:int}", async (int id, IBlogpostService service) =>
        {
            var blogpost = await service.GetByIdAsync(id);

            if (blogpost == null)
            {
                return Results.NotFound();
            }

            return Results.Ok(new BlogpostResponse
            {
                Id = blogpost.Id,
                Titel = blogpost.Titel,
                Inhoud = blogpost.Inhoud,
                Publicatiedatum = blogpost.Publicatiedatum
            });
        });

        // Zet de gevalideerde invoer om naar een model en laat de service het opslaan.
        blogposts.MapPost("/", async (
            CreateBlogpostRequest request,
            IBlogpostService service) =>
        {
            var blogpost = new Blogpost
            {
                Titel = request.Titel,
                Inhoud = request.Inhoud,
                Publicatiedatum = request.Publicatiedatum!.Value
            };

            var created = await service.CreateAsync(blogpost);

            var response = new BlogpostResponse
            {
                Id = created.Id,
                Titel = created.Titel,
                Inhoud = created.Inhoud,
                Publicatiedatum = created.Publicatiedatum
            };

            return Results.Created($"/api/blogposts/{created.Id}", response);
        })
// Controleert de policy uit Program.cs. Alleen Editor of Admin krijgt toegang.
.RequireAuthorization("CanEditContent");

        // Geeft de Id en nieuwe waarden aan de service om het record bij te werken.
        blogposts.MapPut("/{id:int}", async (
            int id,
            UpdateBlogpostRequest request,
            IBlogpostService service) =>
        {
            var updatedBlogpost = new Blogpost
            {
                Titel = request.Titel,
                Inhoud = request.Inhoud,
                Publicatiedatum = request.Publicatiedatum!.Value
            };

            var updated = await service.UpdateAsync(id, updatedBlogpost);

            return updated
                ? Results.NoContent()
                : Results.NotFound();
        })
// Controleert de policy uit Program.cs. Alleen Editor of Admin krijgt toegang.
.RequireAuthorization("CanEditContent");

        // Laat de service het record verwijderen.
        blogposts.MapDelete("/{id:int}", async (
            int id,
            IBlogpostService service) =>
        {
            var deleted = await service.DeleteAsync(id);

            return deleted
                ? Results.NoContent()
                : Results.NotFound();
        })
// Controleert de policy uit Program.cs. Alleen Editor of Admin krijgt toegang.
.RequireAuthorization("CanEditContent");
    }
}
