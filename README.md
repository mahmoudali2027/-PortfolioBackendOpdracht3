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
3. Voer `dotnet ef database update --context PortfolioDbContext` uit om de database aan te maken.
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



# WPFW Portfolio – React en ASP.NET Core API - opdrcht 5

Dit project is mijn individuele portfolio voor WPFW, Opdracht 5: **React en de backend koppelen**.

De applicatie bestaat uit een React-frontend, een ASP.NET Core Minimal API en een SQL Server-database. Mijn oorspronkelijke HTML/CSS-portfolio is omgezet naar React. Projecten en blogposts worden via de API uit de database opgehaald.

## 1. Technologieën

- React en Vite
- React Router
- ASP.NET Core 10 Minimal API
- Entity Framework Core
- ASP.NET Core Identity
- Microsoft SQL Server
- xUnit voor backendtests

## 2. Projectstructuur

```text
PortfolioBackendPractice/
├── PortfolioApi/          ASP.NET Core backend
├── PortfolioApi.Tests/    Backendtests
├── frontend/              React frontend
└── README.md
```

## 3. Vereisten

Om de applicatie lokaal te starten, heb je nodig:

- .NET 10 SDK
- Node.js en npm
- SQL Server
- Git

## 4. Database configureren

De backend gebruikt SQL Server en Entity Framework Core.

De lokale ontwikkelomgeving gebruikt de database `PortfolioPracticeDb`.

Controleer de connection string in de configuratie van `PortfolioApi` en zorg dat deze verwijst naar jouw eigen SQL Server.

De connection string kan bijvoorbeeld met .NET User Secrets worden ingesteld:

```powershell
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "<eigen-connection-string>" --project PortfolioApi
```

Gebruik hierbij de connection-stringnaam die daadwerkelijk in `Program.cs` wordt gelezen.

Pas daarna de bestaande EF Core-migraties toe:

```powershell
dotnet ef database update --project PortfolioApi --context PortfolioDbContext
```

Voer de migraties uit tegen de juiste ontwikkel-database. Gebruik niet de testdatabase als gewone applicatiedatabase.

Bewaar wachtwoorden en geheime connection strings niet in Git.

## 5. Backend starten

Open een terminal in de hoofdmap van het project:

```powershell
dotnet run --project PortfolioApi
```

De API is lokaal beschikbaar op:

- http://localhost:5258
- http://localhost:5258/swagger

Swagger is beschikbaar in de ontwikkelomgeving.

## 6. Frontend starten

Open een tweede terminal:

```powershell
cd frontend
npm install
npm run dev
```

Open de React-applicatie via:

http://localhost:5173

De Vite-proxy stuurt verzoeken naar `/api`, `/auth` en `/identity` door naar de ASP.NET Core API op poort 5258.

Op Windows PowerShell kan `npm.cmd` worden gebruikt als het uitvoeren van `npm` door het scriptbeleid wordt geblokkeerd.

## 7. Functionaliteit

### Publieke pagina's

Bezoekers kunnen zonder inloggen:

- De introductie en het portfolio bekijken.
- Projecten bekijken en filteren.
- De detailpagina van een project openen.
- Blogposts bekijken.
- De detailpagina van een blogpost openen.
- De contactpagina openen.

De projecten en blogposts komen uit SQL Server via de backend-API.

### Registratie en inloggen

Gebruikers kunnen zich registreren via de React-applicatie.

Nieuwe accounts krijgen standaard de rol `Gast`.

Inloggen gebeurt via ASP.NET Core Identity met cookie-authenticatie.

Bij het opnieuw laden van de React-applicatie wordt via `GET /auth/me` gecontroleerd of de gebruiker nog is ingelogd.

Met Uitloggen wordt de sessie beëindigd.

### Gebruikersrollen

| Rol | Projecten en blogposts lezen | Toevoegen, wijzigen en verwijderen |
|-----|------------------------------|-----------------------------------|
| Gast | Ja | Nee |
| Editor | Ja | Ja |
| Admin | Ja | Ja |

De frontend gebruikt de gebruikersrol om beheerknoppen te tonen of te verbergen.

De backend controleert de bevoegdheden onafhankelijk van de frontend.

Voor schrijfacties is de autorisatiepolicy `CanEditContent` vereist.

### CRUD

Voor projecten en blogposts zijn de volgende acties beschikbaar:

- `GET` – Gegevens ophalen.
- `POST` – Een nieuw item toevoegen.
- `PUT` – Een bestaand item wijzigen.
- `DELETE` – Een item verwijderen.

Voor het verwijderen wordt eerst om bevestiging gevraagd.

Na het opslaan worden de actuele gegevens opnieuw opgehaald via de API.

## 8. API-endpoints

| Methode | Endpoint | Toegang |
|---------|----------|---------|
| GET | `/api/projects` | Openbaar |
| GET | `/api/projects/{id}` | Openbaar |
| POST | `/api/projects` | Editor / Admin |
| PUT | `/api/projects/{id}` | Editor / Admin |
| DELETE | `/api/projects/{id}` | Editor / Admin |
| GET | `/api/blogposts` | Openbaar |
| GET | `/api/blogposts/{id}` | Openbaar |
| POST | `/api/blogposts` | Editor / Admin |
| PUT | `/api/blogposts/{id}` | Editor / Admin |
| DELETE | `/api/blogposts/{id}` | Editor / Admin |
| POST | `/auth/register` | Openbaar |
| POST | `/identity/login?useCookies=true` | Openbaar |
| GET | `/auth/me` | Ingelogde gebruiker |
| POST | `/auth/logout` | Ingelogde gebruiker |

## 9. Authenticatie en beveiliging

De applicatie gebruikt cookie-authenticatie van ASP.NET Core Identity.

De React-applicatie gebruikt `credentials: "include"` bij verzoeken waarvoor de authenticatiecookie nodig is.

Wachtwoorden worden niet opgeslagen in localStorage.

De backend gebruikt autorisatie om schrijfacties te beveiligen.

Een niet-ingelogde gebruiker kan bij toegang tot een beveiligde route een HTTP 401-response krijgen.

Een ingelogde Gast zonder schrijfrechten kan bij een beveiligde schrijfactie een HTTP 403-response krijgen.

Bij cookie-authenticatie is bescherming tegen CSRF belangrijk. Het verbergen van knoppen in React vervangt geen beveiliging in de backend. Controleer daarom de CSRF-maatregelen voordat de applicatie publiek wordt gepubliceerd.

## 10. Testgebruikers en rollen

Bij registratie krijgt een nieuwe gebruiker de rol Gast.

In de lokale ontwikkelomgeving kunnen Editor- en Admin-rollen worden toegewezen via de bestaande `IdentityRoleSeeder`.

De seeder wordt vanuit de backend tijdens het opstarten in de ontwikkelomgeving aangeroepen.

Om een Editor- of Admin-account te gebruiken:

1. Registreer een testaccount.
2. Configureer de roltoewijzing in de ontwikkelomgeving.
3. Start de backend opnieuw zodat de seeder wordt uitgevoerd.
4. Log opnieuw in om de gebruikersrol te controleren.

De applicatie toont de actuele rollen in de React-interface.

Er worden geen echte wachtwoorden of geheime tokens in deze README opgenomen.

## 11. Frontend-build

De productiebuild van React kan worden gecontroleerd met:

```powershell
cd frontend
npm run build
```

De gebouwde bestanden worden geplaatst in de map `frontend/dist`.

## 12. Backendtests

Voer de tests uit vanuit de hoofdmap:

```powershell
dotnet test
```

De backend bevat xUnit-tests voor de API-functionaliteit.

Bij de uitgevoerde controle voor Opdracht 5 zijn alle 18 tests geslaagd.

De backend moet zo nodig eerst worden gestopt om te voorkomen dat `PortfolioApi.exe` tijdens het bouwen vergrendeld is.

## 13. Architectuur

```text
React Frontend
      |
      | HTTP GET / POST / PUT / DELETE
      v
ASP.NET Core Minimal API
      |
      | Identity en autorisatie
      | Entity Framework Core
      v
SQL Server
PortfolioPracticeDb
```

React verstuurt HTTP-verzoeken naar de API.

De API verwerkt de verzoeken en haalt de gegevens op uit SQL Server of slaat wijzigingen op.

ASP.NET Core Identity herkent de gebruiker via de authenticatiecookie.

Voor POST, PUT en DELETE controleert de API of de gebruiker de rol Editor of Admin heeft.

## 14. Repository

Dit project bevat zowel de React-frontend als de ASP.NET Core-backend in één repository.

De oorspronkelijke statische HTML/CSS-portfoliosite staat in een afzonderlijke repository.

## 15. Contactformulier

De contactpagina bevat client-side formuliervalidatie.

Het formulier is een demonstratie en verstuurt geen echte e-mail.

## Opdracht 6 - Gescheiden Docker Compose-omgeving

De lokale Opdracht 5-omgeving blijft SQL Server gebruiken. Alleen Compose kiest
PostgreSQL 17 via `Database__Provider=PostgreSql`. De API, modellen, Identity en
React gebruiken dezelfde bestaande routes en services.

| Omgeving | Database | Context | Migrations |
| --- | --- | --- | --- |
| Lokaal | Bestaande SQL Server-configuratie | `PortfolioDbContext` | Bestaande bestanden in `PortfolioApi/Migrations` |
| Opdracht 6 Compose | Eigen PostgreSQL-database `portfolio_opdracht6` | `PostgreSqlPortfolioDbContext` | `PortfolioApi/Migrations/PostgreSql` |

### Starten met PowerShell 7

Voer vanuit de hoofdmap uit:

```powershell
.\Start-Opdracht6.ps1
```

Het script maakt bij de eerste start een willekeurig wachtwoord in
`.secrets/postgres_password`. Dit bestand is uitgesloten van Git en wordt als
Docker secret aan de database en API gekoppeld. Het wachtwoord staat niet in de
Compose-configuratie of image. Bewaar dit bestand zolang je de databasevolume
gebruikt. Een nieuw secretbestand verandert het wachtwoord van een bestaande
PostgreSQL-database niet.

De drie services zijn `frontend`, `api` en `db`:

- Frontend: http://localhost:8086
- API: http://localhost:5260/api/projects
- PostgreSQL gebruikt intern `db:5432` en is lokaal voor pgAdmin bereikbaar op `127.0.0.1:5433`.

De frontend gebruikt één Nginx-template met `API_ORIGIN`. Compose stelt die in op `http://api:8080`; Azure gebruikt de interne HTTPS-hostnaam van de API. De bestaande routes en Vite-proxy blijven behouden.

### Eigen gegevens en Identity

PostgreSQL heeft een eigen database. Bestaande SQL Server-gegevens en accounts
worden niet gekopieerd of gewijzigd. Bij de start past alleen de PostgreSQL-context
zijn eigen migrations toe en maakt `EnsureRolesAsync` ontbrekende rolnamen aan.

#### Lokale ontwikkelaccounts via de bestaande seeder

De lokale `compose.yaml` gebruikt twee expliciete instellingen:

```yaml
ASPNETCORE_ENVIRONMENT: Development
Identity__SeedDevelopmentUsers: "true"
```

Alleen als beide voorwaarden gelden, wordt ook de bestaande
`IdentityRoleSeeder.SeedAsync` aangeroepen voor PostgreSQL. Die zoekt bestaande
accounts via `FindByEmailAsync` en voegt Admin of Editor alleen toe als die rol
nog ontbreekt. De seeder maakt geen gebruikersaccounts aan.

1. Registreer het account eerst via http://localhost:8086.
2. Zet het gewenste e-mailadres bij de bestaande Admin- of Editor-code in
   `PortfolioApi/Data/IdentityRoleSeeder.cs`.
3. Bouw en start alleen de API opnieuw vanuit de projectmap:

```powershell
docker compose up -d --build api
```

4. Log uit en opnieuw in om ook de rollen in je cookie te vernieuwen.

De PostgreSQL-volume en bestaande gegevens blijven bij deze opdracht behouden.
Bij iedere API-start wordt de seeder opnieuw gecontroleerd. Verwijderen van een
e-mailadres uit de code verwijdert geen eerder toegekende rol.

Azure en andere Production-omgevingen gebruiken `Production` en laten
`Identity__SeedDevelopmentUsers` weg of zetten die op `false`. De lokale Compose
is geen Azure-configuratie. In Production of Staging worden vaste e-mailadressen
nooit automatisch bevoegd gemaakt, ook niet als de optie per ongeluk `true` is.
PostgreSQL zonder optie geeft evenmin automatisch rechten. De bestaande lokale
SQL Server-Development-logica van Opdracht 5 blijft ongewijzigd.

De expliciete `AssignRoleAsync`-opdracht blijft beschikbaar, onafhankelijk van
de ontwikkelseeder:

#### Bewust Admin of Editor toekennen

1. Registreer eerst een account op http://localhost:8086. Het begint als Gast.
2. Voer als beheerder vanuit de projectmap een van deze opdrachten uit.
   Vervang het voorbeeldadres door het bestaande PostgreSQL-account:

```powershell
docker compose exec -T api dotnet PortfolioApi.dll --assign-role Admin --email "jouw-account@example.com"
docker compose exec -T api dotnet PortfolioApi.dll --assign-role Editor --email "ander-account@example.com"
```

Deze expliciete opdracht gebruikt Identity `UserManager`, controleert fouten en
werkt uitsluitend met PostgreSQL. Een onbekend account of ongeldige rol geeft
exitcode 1. Een herhaalde toekenning verandert niets. Bestaande rollen, waaronder
Gast, blijven behouden. De opdracht maakt geen accounts, start geen webserver en
voert geen migrations of vaste e-mailtoekenningen uit. Er is geen publieke
HTTP-route voor dit beheer; toegang tot Docker is vereist.

3. Log op de website uit en opnieuw in. De nieuwe cookie bevat dan de rol voor
   beschermde API-routes. Alleen de pagina verversen vernieuwt die cookie niet.
   `/auth/me` leest de actuele rollen uit de database en kan daardoor de nieuwe
   rol al tonen terwijl een oude cookie nog geen bewerkrechten heeft.

Na codewijzigingen eerst de API-image bijwerken:

```powershell
docker compose up -d --build api
```

De accountnamen en gegevens van Opdracht 5 in SQL Server worden niet overgezet.
Gebruik voor Docker een apart geregistreerd account; hetzelfde e-mailadres mag,
maar het blijft een andere gebruiker in een andere database.

De PostgreSQL-volume `postgres_data` bewaart de database. De volume `api_keys`
bewaart de Data Protection-sleutels voor cookies. Deze omgeving gebruikt een
eigen cookienaam om de lokale SQL Server-login en Docker-login te scheiden.

```powershell
docker compose ps
docker compose logs --tail 60 api
Invoke-RestMethod http://localhost:8086/api/projects
Invoke-RestMethod http://localhost:8086/api/blogposts
```

Stoppen en opnieuw starten met behoud van gegevens:

```powershell
docker compose down
docker compose up -d --wait
```

`docker compose down -v` verwijdert de volumes en dus de PostgreSQL-gegevens.
Gebruik dat niet als je de gegevens wilt bewaren.

### Nieuwe migrations maken

Kies altijd expliciet de context. SQL Server-migrations en PostgreSQL-migrations
horen bij hun eigen provider. Na een gedeelde modelwijziging heeft elke provider
een eigen migration nodig.

```powershell
# SQL Server - alleen de migration genereren
dotnet ef migrations add NaamVanWijziging --project PortfolioApi --context PortfolioDbContext --output-dir Migrations

# PostgreSQL - alleen de migration genereren
dotnet ef migrations add NaamVanWijziging --project PortfolioApi --context PostgreSqlPortfolioDbContext --output-dir Migrations/PostgreSql
```

Voor de lokale SQL Server-omgeving blijft `ConnectionStrings:PortfolioDb` de
configuratiesleutel. Compose gebruikt afzonderlijke PostgreSQL-instellingen en
past nooit automatisch SQL Server-migrations toe. De oude SQL Server-migrations
zijn behouden. De datumvelden voor projecten en blogposts gebruiken in PostgreSQL
een timestamp zonder tijdzone, passend bij de bestaande SQL Server datetime2-
betekenis. De API accepteert daarbij ook de bestaande JSON-datums met een Z.

## Opdracht 6 publicatie volgens het lesvoorbeeld

De voorbereide workflow heeft één keten: `verify` (18 SQL Server-tests en React-build) → `publish` (twee ACR-images) → `deploy` (bestaande Container Apps bijwerken).
Publiceren staat standaard uit en vereist zowel repository-variable `ENABLE_AZURE_DEPLOYMENT=true` als een handmatige run vanaf `main`.
De bestaande losse Azure-pushworkflow is hierin opgenomen. Zie [Azure-plan en stappen](docs/AZURE_STAPPEN.md).
Dit document bewijst geen uitgevoerde Azure-deployment. Alleen ACR is tot nu toe bevestigd; de overige resources en twee versies moeten nog worden uitgevoerd en aangetoond.

React haalt voor iedere schrijfactie `/api/security/csrf` op en stuurt `X-CSRF-TOKEN` mee.
Minimal API valideert dat token via een endpointfilter. Login, rollen en de bestaande routes blijven werken.
In Production zijn sessie- en antiforgery-cookies Secure en HttpOnly. Voor lokaal HTTP gebruikt Development SameAsRequest.
De 18 bestaande testscenario's blijven gelijk; hun client bereidt vóór schrijfacties hetzelfde CSRF-token voor als React.

```mermaid
flowchart LR
  Browser[Browser] -->|HTTPS| Web[Azure frontend container Nginx]
  Web -->|HTTPS interne ingress| API[Azure API container Minimal API]
  API -->|TLS| DB[(Beheerde PostgreSQL)]
  Verify[GitHub verify] --> Publish[Build en push images]
  Publish --> ACR[Azure Container Registry]
  Publish --> Deploy[Update Container Apps]
  ACR -. image pull .-> Web
  ACR -. image pull .-> API
```

Deze architectuur is het doel voor Azure, niet een bevestiging dat die resources al draaien.
De frontendproxy houdt de browser op één origin; de beheerde database bewaart gegevens onafhankelijk van nieuwe app-images.
Er is geen nieuwe applicatiemigration toegevoegd en bestaande SQL Server- en PostgreSQL-migrations blijven behouden.
