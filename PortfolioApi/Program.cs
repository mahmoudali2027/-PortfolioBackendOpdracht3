using Microsoft.EntityFrameworkCore;
using PortfolioApi.Data;
using PortfolioApi.Endpoints;
using PortfolioApi.Services;
using Microsoft.AspNetCore.Identity;
using PortfolioApi.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddValidation();

// Verbindt de API met SQL Server via PortfolioDbContext.
builder.Services.AddDbContext<PortfolioDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("PortfolioDb")));


        builder.Services
    // Registreert Identity voor gebruikers, inloggen en wachtwoordbeheer.
    .AddIdentityApiEndpoints<User>()
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<PortfolioDbContext>();

builder.Services.AddAuthentication();
// De policy geeft Editor of Admin toegang tot het wijzigen van inhoud.
builder.Services.AddAuthorizationBuilder()
    .AddPolicy("CanEditContent", policy =>
        policy.RequireRole("Editor", "Admin"));



// Levert de services via dependency injection aan de endpoints.
builder.Services.AddScoped<IProjectService, ProjectService>();
builder.Services.AddScoped<IBlogpostService, BlogpostService>();

var app = builder.Build();

// Herkent de gebruiker aan de meegestuurde inloggegevens.
app.UseAuthentication();
// Controleert of de gebruiker aan de policy van het endpoint voldoet.
app.UseAuthorization();


if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();


// Voegt de standaard Identity-routes toe, waaronder de loginroute.
app.MapGroup("/identity").MapIdentityApi<User>();

// Sluit de routes voor projecten, blogposts en registratie aan.
app.MapProjectEndpoints();
app.MapBlogpostEndpoints();
app.MapAuthEndpoints();
app.MapCurrentUserEndpoints();
app.MapLogoutEndpoints();
if (app.Environment.IsDevelopment())
{
    // Maakt ontbrekende rollen aan en geeft bestaande testaccounts hun rol.
    await IdentityRoleSeeder.SeedAsync(app.Services);
}

app.Run();
// Maakt Program bereikbaar voor WebApplicationFactory in de tests.
    public partial class Program { }
