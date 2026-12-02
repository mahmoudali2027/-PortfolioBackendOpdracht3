# Portfolio Backend – Opdracht 3

## Over het project

Voor deze opdracht heb ik een backend gemaakt voor mijn portfolio met C# en .NET 10. Ik gebruik een Minimal API om projecten en blogposts toe te voegen, te bekijken, aan te passen en te verwijderen. De gegevens worden opgeslagen in SQL Server.

## Gebruikte technieken

- C# en .NET 10
- ASP.NET Core Minimal API
- Entity Framework Core
- SQL Server
- Swagger

## Projectstructuur

De code staat in de map `PortfolioApi`.

- `Models`: de gegevens van projecten en blogposts.
- `DTOs`: de gegevens die de API ontvangt en terugstuurt.
- `Endpoints`: de GET-, POST-, PUT- en DELETE-routes.
- `Services`: de code voor het ophalen en opslaan van gegevens.
- `Data`: de DbContext voor de database.
- `Migrations`: de bestanden om de database aan te maken.
- `Program.cs`: hier worden de services en endpoints ingesteld.

## API-routes

Voor projecten gebruik ik `/api/projects` en voor blogposts `/api/blogposts`.

Beide hebben vijf routes: GET alles, GET op id, POST, PUT en DELETE.

## Zelf starten

Je hebt .NET 10 en SQL Server nodig.

1. Open een terminal in de map `PortfolioApi`.
2. Stel in `appsettings.Development.json` je eigen SQL Server-verbinding in.
3. Voer `dotnet ef database update` uit om de database aan te maken.
4. Start de API met `dotnet run`.
5. Open het adres uit de terminal met `/swagger` erachter.

## Testen

Ik heb de routes getest met Swagger. Ik heb projecten en blogposts toegevoegd, opgehaald, aangepast en verwijderd. Ook heb ik gecontroleerd of de gegevens na een herstart nog in de database staan.

## Opdracht 4 – Authenticatie, autorisatie en testen

Voor deze opdracht heb ik de portfolio-API uitgebreid met gebruikersaccounts, rollen en automatische tests. Bezoekers kunnen projecten en blogposts bekijken. Voor toevoegen, wijzigen en verwijderen is een account met de rol Editor of Admin nodig.

### Authenticatie en registratie

Ik gebruik ASP.NET Core Identity voor gebruikersbeheer en inloggen. Mijn gebruikersmodel `User` erft van `IdentityUser`. Identity beheert onder andere het e-mailadres en de wachtwoordhash.

In `AuthEndpoints.cs` staat mijn eigen registratie-endpoint, `POST /auth/register`. Het ontvangt een e-mailadres en wachtwoord. Na controle van de invoer maakt `UserManager<User>` de gebruiker aan en geeft het account de rol Gast.

Inloggen gebeurt via `POST /identity/login?useCookies=true`. Na een geslaagde login krijgt de client een authenticatiecookie. Die wordt bij volgende verzoeken meegestuurd om de gebruiker te herkennen.

### Rollen en de policy CanEditContent

`IdentityRoleSeeder.cs` maakt de rollen Gast, Editor en Admin aan als ze nog ontbreken. Vooraf ingestelde lokale testaccounts krijgen de rol Editor of Admin als die accounts al bestaan. De seeder wordt in Development bij het starten aangeroepen.

| Gebruiker | Projecten en blogposts bekijken | Toevoegen, wijzigen en verwijderen |
| --- | --- | --- |
| Zonder login | Ja | Nee |
| Gast | Ja | Nee |
| Editor | Ja | Ja |
| Admin | Ja | Ja |

In `Program.cs` staat de policy:

```csharp
.AddPolicy("CanEditContent", policy =>
    policy.RequireRole("Editor", "Admin"));
```

Deze policy gebruikt rollen. Een gebruiker moet Editor of Admin zijn. De POST-, PUT- en DELETE-endpoints gebruiken dezelfde regel:

```csharp
.RequireAuthorization("CanEditContent")
```

Dit laat ASP.NET Core de toegang controleren voordat het endpoint wordt uitgevoerd. Rollen toekennen gebeurt met `UserManager.AddToRoleAsync`. Door de toegangsregel één naam te geven, kan ik deze voor projecten en blogposts op één plek aanpassen.

### Database en migrations

`PortfolioDbContext` erft nu van `IdentityDbContext<User>`. Daardoor beheert dezelfde context de tabellen Projects, Blogposts en de Identity-tabellen.

De migration `AddIdentity` voegt onder andere deze tabellen toe:

- `AspNetUsers` voor gebruikers en hun wachtwoordhash.
- `AspNetRoles` voor de rollen.
- `AspNetUserRoles` voor de koppeling tussen gebruikers en rollen.

Voor de normale API gebruik ik PortfolioPracticeDb. De automatische tests gebruiken de aparte SQL Server-database PortfolioPracticeTestDb. De tests controleren ook de naam van de gebruikte database.

### Automatische tests

Het project `PortfolioApi.Tests` verwijst naar `PortfolioApi` en bevat 18 tests met xUnit. Met `WebApplicationFactory<Program>` wordt de API in een testomgeving gestart. Een `HttpClient` verstuurt echte HTTP-verzoeken naar deze testserver. De databaseverbinding wordt ingesteld op PortfolioPracticeTestDb.

De tests controleren registratie, cookie-login, toegang zonder login, toegang als Gast en toegestane acties als Editor of Admin. Ze testen ook het toevoegen, ophalen, wijzigen en verwijderen van projecten en blogposts.

Daarbij worden deze HTTP-statuscodes gecontroleerd:

| Statuscode | Betekenis |
| --- | --- |
| 200 | Verzoek geslaagd |
| 201 | Record aangemaakt |
| 204 | Wijzigen of verwijderen geslaagd |
| 401 | Geldige login nodig |
| 403 | Ingelogd, maar onvoldoende rechten |
| 404 | Record niet gevonden |

De tests volgen Arrange, Act en Assert. Eerst worden de benodigde gegevens en gebruiker voorbereid. Daarna wordt het verzoek uitgevoerd. Tot slot controleren assertions het verwachte resultaat.

Zorg vóór het testen dat de lokale SQL Server bereikbaar is en de bestaande migrations ook op PortfolioPracticeTestDb zijn toegepast. De verbindingsinstelling voor de tests staat in `UnitTest1.cs`. De tests voegen gegevens toe aan die testdatabase en wijzigen en verwijderen daar testrecords.

Voer vanuit de hoofdmap van het project uit:

```powershell
dotnet test PortfolioApi.Tests/PortfolioApi.Tests.csproj
```
