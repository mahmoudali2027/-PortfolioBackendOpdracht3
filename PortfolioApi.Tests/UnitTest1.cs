using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using PortfolioApi.Data;
using PortfolioApi.Models;

namespace PortfolioApi.Tests;

public class UnitTest1
{
    private const string TestPassword = "TestUser123!";

    // CI levert een eigen verbinding. Lokaal blijft de bestaande Windows-verbinding de standaard.
    private static readonly string TestConnectionString =
        Environment.GetEnvironmentVariable("TEST_SQLSERVER_CONNECTION_STRING")
        ?? "Server=localhost;Database=PortfolioPracticeTestDb;Trusted_Connection=True;TrustServerCertificate=True;";

    // Start de API in een testomgeving met de testdatabase.
    private static WebApplicationFactory<Program> CreateTestApp()
    {
        return new WebApplicationFactory<Program>()
            .WithWebHostBuilder(builder =>
            {
                // Overschrijft de databaseverbinding voor deze testapplicatie.
                builder.ConfigureAppConfiguration((context, config) =>
                {
                    config.AddInMemoryCollection(new Dictionary<string, string?>
                    {
                        ["ConnectionStrings:PortfolioDb"] = TestConnectionString
                    });
                });

                builder.ConfigureTestServices(services =>
                {
                    // Vervangt de DbContext-instellingen door de verbinding met de testdatabase.
                    services.RemoveAll<DbContextOptions<PortfolioDbContext>>();
                    services.AddDbContext<PortfolioDbContext>(options =>
                        options.UseSqlServer(TestConnectionString));
                });
            });
    }

    // Maakt een HTTP-client en controleert of de API de testdatabase gebruikt.
    private static HttpClient CreateTestClient(WebApplicationFactory<Program> app)
    {
        var client = app.CreateClient();

        using var scope = app.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<PortfolioDbContext>();
        Assert.Equal("PortfolioPracticeTestDb", db.Database.GetDbConnection().Database);

        return client;
    }

    // Net als React vraagt de testclient voor een schrijfactie een actueel token op.
    private static async Task PrepareCsrfAsync(HttpClient client)
    {
        var security = await client.GetFromJsonAsync<JsonElement>("/api/security/csrf");
        client.DefaultRequestHeaders.Remove("X-CSRF-TOKEN");
        client.DefaultRequestHeaders.Add("X-CSRF-TOKEN", security.GetProperty("token").GetString());
    }

    // Voorbeeldgegevens voor een project in de tests.
    private static object Project(string title) => new
    {
        titel = title,
        beschrijving = "Automatische xUnit test",
        categorie = "Test",
        gitHubUrl = "https://github.com/example/test",
        datum = "2026-11-25T12:00:00"
    };

    // Voorbeeldgegevens voor een blogbericht in de tests.
    private static object Blogpost(string title) => new
    {
        titel = title,
        inhoud = "Automatische xUnit test",
        publicatiedatum = "2026-11-25T12:00:00"
    };

    private static async Task<(string Email, string Password)>
        // Registreert een Gast met een uniek e-mailadres.
        RegisterGastAsync(HttpClient client)
    {
        var email = $"gast_{Guid.NewGuid():N}@example.com";

        await PrepareCsrfAsync(client);

        var response = await client.PostAsJsonAsync(
            "/auth/register",
            new { email, password = TestPassword });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        return (email, TestPassword);
    }

    // Logt in met cookies. De client stuurt de cookie bij volgende verzoeken mee.
    private static async Task LoginAsync(
        HttpClient client, string email, string password)
    {
        await PrepareCsrfAsync(client);
        var response = await client.PostAsJsonAsync(
            "/identity/login?useCookies=true",
            new { email, password });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    private static async Task<
        (WebApplicationFactory<Program> App, HttpClient Client)>
        // Maakt een testgebruiker, geeft de gewenste rol en logt daarna in.
        LoginAsAsync(string role)
    {
        var app = CreateTestApp();
        var client = CreateTestClient(app);

        var (email, password) = await RegisterGastAsync(client);

        using (var scope = app.Services.CreateScope())
        {
            var userManager = scope.ServiceProvider
                .GetRequiredService<UserManager<User>>();

            var user = await userManager.FindByEmailAsync(email);

            Assert.NotNull(user);

            var result = await userManager.AddToRoleAsync(user, role);

            Assert.True(result.Succeeded);
        }

        await LoginAsync(client, email, password);

        return (app, client);
    }

    // Voegt testinhoud toe en leest de nieuwe Id uit de response of Location-header.
    private static async Task<int> CreateAsync(
        HttpClient client, string route, object data)
    {
        await PrepareCsrfAsync(client);
        var response = await client.PostAsJsonAsync(route, data);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        var json = await response.Content.ReadAsStringAsync();

        if (!string.IsNullOrWhiteSpace(json))
        {
            using var document = JsonDocument.Parse(json);

            foreach (var property in
                document.RootElement.EnumerateObject())
            {
                if (property.Name.Equals(
                    "id", StringComparison.OrdinalIgnoreCase))
                {
                    return property.Value.GetInt32();
                }
            }
        }

        var location = response.Headers.Location?.ToString();

        if (!string.IsNullOrWhiteSpace(location))
        {
            var lastPart = location.TrimEnd('/').Split('/').Last();

            if (int.TryParse(lastPart, out var id))
            {
                return id;
            }
        }

        throw new Exception(
            "POST 201 Created döndürdü, ancak ID bulunamadı.");
    }

    // xUnit voert deze methode uit als een afzonderlijke test.
    [Fact]
    public async Task GetAllProjects_Returns200OK()
    {
        // Arrange
        await using var app = CreateTestApp();
        var client = CreateTestClient(app);

        // Act
        var response = await client.GetAsync("/api/projects");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    // xUnit voert deze methode uit als een afzonderlijke test.
    [Fact]
    public async Task GetAllBlogposts_Returns200OK()
    {
        // Arrange
        await using var app = CreateTestApp();
        var client = CreateTestClient(app);

        // Act
        var response = await client.GetAsync("/api/blogposts");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    // xUnit voert deze methode uit als een afzonderlijke test.
    [Fact]
    public async Task GetProjectById_Returns404_WhenNotFound()
    {
        // Arrange
        await using var app = CreateTestApp();
        var client = CreateTestClient(app);

        // Act
        var response = await client.GetAsync(
            "/api/projects/999999999");

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    // xUnit voert deze methode uit als een afzonderlijke test.
    [Fact]
    public async Task GetBlogpostById_Returns404_WhenNotFound()
    {
        // Arrange
        await using var app = CreateTestApp();
        var client = CreateTestClient(app);

        // Act
        var response = await client.GetAsync(
            "/api/blogposts/999999999");

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    // xUnit voert deze methode uit als een afzonderlijke test.
    [Fact]
    public async Task CreateProject_WithoutLogin_Returns401()
    {
        // Arrange
        await using var app = CreateTestApp();
        var client = CreateTestClient(app);

        // Act
        await PrepareCsrfAsync(client);
        var response = await client.PostAsJsonAsync(
            "/api/projects", Project("Unauthorized Project"));

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    // xUnit voert deze methode uit als een afzonderlijke test.
    [Fact]
    public async Task CreateBlogpost_WithoutLogin_Returns401()
    {
        // Arrange
        await using var app = CreateTestApp();
        var client = CreateTestClient(app);

        // Act
        await PrepareCsrfAsync(client);
        var response = await client.PostAsJsonAsync(
            "/api/blogposts", Blogpost("Unauthorized Blogpost"));

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    // xUnit voert deze methode uit als een afzonderlijke test.
    [Fact]
    public async Task CreateProject_AsGast_Returns403()
    {
        // Arrange
        await using var app = CreateTestApp();
        var client = CreateTestClient(app);

        var (email, password) = await RegisterGastAsync(client);
        await LoginAsync(client, email, password);

        // Act
        await PrepareCsrfAsync(client);
        var response = await client.PostAsJsonAsync(
            "/api/projects", Project("Gast Project"));

        // Assert
        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    // xUnit voert deze methode uit als een afzonderlijke test.
    [Fact]
    public async Task CreateBlogpost_AsGast_Returns403()
    {
        // Arrange
        await using var app = CreateTestApp();
        var client = CreateTestClient(app);

        var (email, password) = await RegisterGastAsync(client);
        await LoginAsync(client, email, password);

        // Act
        await PrepareCsrfAsync(client);
        var response = await client.PostAsJsonAsync(
            "/api/blogposts", Blogpost("Gast Blogpost"));

        // Assert
        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    // xUnit voert deze methode uit als een afzonderlijke test.
    [Fact]
    public async Task RegisterUser_Returns200OK()
    {
        // Arrange
        await using var app = CreateTestApp();
        var client = CreateTestClient(app);

        var email = $"register_{Guid.NewGuid():N}@example.com";

        // Act
        await PrepareCsrfAsync(client);
        var response = await client.PostAsJsonAsync(
            "/auth/register",
            new { email, password = TestPassword });

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        using var scope = app.Services.CreateScope();

        var userManager = scope.ServiceProvider
            .GetRequiredService<UserManager<User>>();

        var user = await userManager.FindByEmailAsync(email);

        Assert.NotNull(user);
        Assert.True(await userManager.IsInRoleAsync(user, "Gast"));
    }

    // xUnit voert deze methode uit als een afzonderlijke test.
    [Fact]
    public async Task LoginUser_Returns200OK()
    {
        // Arrange
        await using var app = CreateTestApp();
        var client = CreateTestClient(app);

        var (email, password) = await RegisterGastAsync(client);

        // Act
        await PrepareCsrfAsync(client);
        var response = await client.PostAsJsonAsync(
            "/identity/login?useCookies=true",
            new { email, password });

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    // xUnit voert deze methode uit als een afzonderlijke test.
    [Fact]
    public async Task CreateProject_AsEditor_Returns201()
    {
        // Arrange
        var (app, client) = await LoginAsAsync("Editor");

        await using (app)
        {
            // Act
            await PrepareCsrfAsync(client);
            var response = await client.PostAsJsonAsync(
                "/api/projects", Project("Editor Project"));

            // Assert
            Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        }
    }

    // xUnit voert deze methode uit als een afzonderlijke test.
    [Fact]
    public async Task CreateBlogpost_AsAdmin_Returns201()
    {
        // Arrange
        var (app, client) = await LoginAsAsync("Admin");

        await using (app)
        {
            // Act
            await PrepareCsrfAsync(client);
            var response = await client.PostAsJsonAsync(
                "/api/blogposts", Blogpost("Admin Blogpost"));

            // Assert
            Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        }
    }

    // xUnit voert deze methode uit als een afzonderlijke test.
    [Fact]
    public async Task GetProjectById_Returns200OK()
    {
        // Arrange
        var (app, client) = await LoginAsAsync("Editor");

        await using (app)
        {
            var id = await CreateAsync(
                client, "/api/projects", Project("GET Project"));

            // Act
            var response = await client.GetAsync(
                $"/api/projects/{id}");

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }
    }

    // xUnit voert deze methode uit als een afzonderlijke test.
    [Fact]
    public async Task GetBlogpostById_Returns200OK()
    {
        // Arrange
        var (app, client) = await LoginAsAsync("Admin");

        await using (app)
        {
            var id = await CreateAsync(
                client, "/api/blogposts", Blogpost("GET Blogpost"));

            // Act
            var response = await client.GetAsync(
                $"/api/blogposts/{id}");

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }
    }

    // xUnit voert deze methode uit als een afzonderlijke test.
    [Fact]
    public async Task UpdateProject_AsEditor_Returns204()
    {
        // Arrange
        var (app, client) = await LoginAsAsync("Editor");

        await using (app)
        {
            var id = await CreateAsync(
                client, "/api/projects", Project("Voor update"));

            // Act
            await PrepareCsrfAsync(client);
            var response = await client.PutAsJsonAsync(
                $"/api/projects/{id}", Project("Na update"));

            // Assert
            Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);

            var getResponse = await client.GetAsync(
                $"/api/projects/{id}");

            Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);

            var updatedProject = await getResponse.Content
                .ReadFromJsonAsync<JsonElement>();

            Assert.Equal(
                "Na update",
                updatedProject.GetProperty("titel").GetString());
        }
    }

    // xUnit voert deze methode uit als een afzonderlijke test.
    [Fact]
    public async Task UpdateBlogpost_AsAdmin_Returns204()
    {
        // Arrange
        var (app, client) = await LoginAsAsync("Admin");

        await using (app)
        {
            var id = await CreateAsync(
                client, "/api/blogposts", Blogpost("Voor update"));

            // Act
            await PrepareCsrfAsync(client);
            var response = await client.PutAsJsonAsync(
                $"/api/blogposts/{id}", Blogpost("Na update"));

            // Assert
            Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);

            var getResponse = await client.GetAsync(
                $"/api/blogposts/{id}");

            Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);

            var updatedBlogpost = await getResponse.Content
                .ReadFromJsonAsync<JsonElement>();

            Assert.Equal(
                "Na update",
                updatedBlogpost.GetProperty("titel").GetString());
        }
    }

    // xUnit voert deze methode uit als een afzonderlijke test.
    [Fact]
    public async Task DeleteProject_AsEditor_Returns204()
    {
        // Arrange
        var (app, client) = await LoginAsAsync("Editor");

        await using (app)
        {
            var id = await CreateAsync(
                client, "/api/projects", Project("Delete Project"));

            // Act
            await PrepareCsrfAsync(client);
            var response = await client.DeleteAsync(
                $"/api/projects/{id}");

            // Assert
            Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);

            var getResponse = await client.GetAsync(
                $"/api/projects/{id}");

            Assert.Equal(HttpStatusCode.NotFound, getResponse.StatusCode);
        }
    }

    // xUnit voert deze methode uit als een afzonderlijke test.
    [Fact]
    public async Task DeleteBlogpost_AsAdmin_Returns204()
    {
        // Arrange
        var (app, client) = await LoginAsAsync("Admin");

        await using (app)
        {
            var id = await CreateAsync(
                client, "/api/blogposts", Blogpost("Delete Blogpost"));

            // Act
            await PrepareCsrfAsync(client);
            var response = await client.DeleteAsync(
                $"/api/blogposts/{id}");

            // Assert
            Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);

            var getResponse = await client.GetAsync(
                $"/api/blogposts/{id}");

            Assert.Equal(HttpStatusCode.NotFound, getResponse.StatusCode);
        }
    }
}

