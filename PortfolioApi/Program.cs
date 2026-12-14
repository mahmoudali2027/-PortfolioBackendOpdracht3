using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.DataProtection;
using Npgsql;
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

// Zonder expliciete keuze blijft de bestaande lokale SQL Server-configuratie actief.
var databaseProvider = builder.Configuration["Database:Provider"] ?? "SqlServer";
var usePostgreSql = databaseProvider.Equals("PostgreSql", StringComparison.OrdinalIgnoreCase);
var applyPostgreSqlMigrations = usePostgreSql &&
    builder.Configuration.GetValue<bool>("Database:ApplyMigrations");

if (usePostgreSql)
{
    var azureConnection = builder.Configuration.GetConnectionString("PortfolioPostgreSql");
    var postgres = builder.Configuration.GetSection("Database:PostgreSql");
    string postgresConnection;
    if (!string.IsNullOrWhiteSpace(azureConnection))
    {
        // Azure levert deze verbinding via een secret, niet via een bestand in de image.
        var azureSettings = new NpgsqlConnectionStringBuilder(azureConnection);
        if (!builder.Environment.IsDevelopment() && azureSettings.SslMode != SslMode.VerifyFull)
            throw new InvalidOperationException("Use SSL Mode=VerifyFull for the hosted PostgreSQL connection.");
        postgresConnection = azureSettings.ConnectionString;
    }
    else
    {
        var passwordFile = postgres["PasswordFile"]
            ?? throw new InvalidOperationException("Configure Database:PostgreSql:PasswordFile for Docker.");
        var password = File.ReadAllText(passwordFile).TrimEnd('\r', '\n');
        if (string.IsNullOrWhiteSpace(password))
            throw new InvalidOperationException("The PostgreSQL password file is empty.");

        var connection = new NpgsqlConnectionStringBuilder
        {
            Host = postgres["Host"] ?? "db",
            Port = postgres.GetValue("Port", 5432),
            Database = postgres["Database"] ?? "portfolio_opdracht6",
            Username = postgres["Username"] ?? "portfolio",
            Password = password
        };

        postgresConnection = connection.ConnectionString;
    }

    builder.Services.AddDbContext<PortfolioDbContext, PostgreSqlPortfolioDbContext>(options =>
        options.UseNpgsql(postgresConnection, settings => settings.SetPostgresVersion(17, 0)));

    // De twee lokale omgevingen krijgen een eigen cookie en Docker bewaart de sleutels in een volume.
    builder.Services.ConfigureApplicationCookie(options => options.Cookie.Name = ".Portfolio.Opdracht6");
    var keyPath = builder.Configuration["DataProtection:KeyPath"];
    if (!string.IsNullOrWhiteSpace(keyPath))
    {
        builder.Services.AddDataProtection()
            .PersistKeysToFileSystem(new DirectoryInfo(keyPath))
            .SetApplicationName("PortfolioApi.Opdracht6");
    }
}
else if (databaseProvider.Equals("SqlServer", StringComparison.OrdinalIgnoreCase))
{
    builder.Services.AddDbContext<PortfolioDbContext>(options =>
        options.UseSqlServer(builder.Configuration.GetConnectionString("PortfolioDb")));
}
else
{
    throw new InvalidOperationException("Database:Provider must be SqlServer or PostgreSql.");
}


        builder.Services
    // Registreert Identity voor gebruikers, inloggen en wachtwoordbeheer.
    .AddIdentityApiEndpoints<User>()
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<PortfolioDbContext>();

// De browser kan de Identity-cookie niet uitlezen. Production stuurt haar alleen via HTTPS.
var securePolicy = builder.Environment.IsDevelopment()
    ? CookieSecurePolicy.SameAsRequest : CookieSecurePolicy.Always;
builder.Services.ConfigureApplicationCookie(options =>
{
    options.Cookie.HttpOnly = true;
    options.Cookie.SameSite = SameSiteMode.Lax;
    options.Cookie.SecurePolicy = securePolicy;
});
builder.Services.AddAntiforgery(options =>
{
    options.HeaderName = "X-CSRF-TOKEN";
    options.Cookie.Name = ".Portfolio.Antiforgery";
    options.Cookie.HttpOnly = true;
    options.Cookie.SameSite = SameSiteMode.Lax;
    options.Cookie.SecurePolicy = securePolicy;
});

builder.Services.AddAuthentication();
// De policy geeft Editor of Admin toegang tot het wijzigen van inhoud.
builder.Services.AddAuthorizationBuilder()
    .AddPolicy("CanEditContent", policy =>
        policy.RequireRole("Editor", "Admin"));



// Levert de services via dependency injection aan de endpoints.
builder.Services.AddScoped<IProjectService, ProjectService>();
builder.Services.AddScoped<IBlogpostService, BlogpostService>();

var app = builder.Build();

// Een expliciete beheeropdracht start geen webserver en voert geen migrations of seeder uit.
if (args.Any(argument => argument == "--assign-role" || argument.StartsWith("--assign-role=")))
{
    if (!usePostgreSql)
    {
        Console.Error.WriteLine("Deze opdracht is uitsluitend voor de PostgreSQL-omgeving van Opdracht 6.");
        Environment.ExitCode = 1;
        return;
    }

    Environment.ExitCode = await IdentityRoleSeeder.AssignRoleAsync(
        app.Services, builder.Configuration["email"], builder.Configuration["assign-role"]);
    return;
}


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
app.MapGroup("/identity")
    .AddEndpointFilter(SecurityEndpoints.ValidateCsrfAsync)
    .MapIdentityApi<User>();

// Sluit de routes voor projecten, blogposts en registratie aan.
app.MapSecurityEndpoints();
app.MapProjectEndpoints();
app.MapBlogpostEndpoints();
app.MapAuthEndpoints();
app.MapCurrentUserEndpoints();
app.MapLogoutEndpoints();
// Alleen de expliciet ingeschakelde PostgreSQL-omgeving wordt automatisch opgebouwd.
if (applyPostgreSqlMigrations)
{
    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<PortfolioDbContext>();
    await db.Database.MigrateAsync();
}

if (usePostgreSql)
{
    await IdentityRoleSeeder.EnsureRolesAsync(app.Services);

    // Alleen expliciet ingeschakelde lokale Development gebruikt de bestaande e-mailtoekenningen.
    if (app.Environment.IsDevelopment() &&
        app.Configuration.GetValue<bool>("Identity:SeedDevelopmentUsers"))
    {
        await IdentityRoleSeeder.SeedAsync(app.Services);
    }
}
else if (app.Environment.IsDevelopment())
{
    // Behoudt de bestaande SQL Server-seeder voor de lokale Opdracht 5-omgeving.
    await IdentityRoleSeeder.SeedAsync(app.Services);
}

app.Run();
// Maakt Program bereikbaar voor WebApplicationFactory in de tests.
    public partial class Program { }
