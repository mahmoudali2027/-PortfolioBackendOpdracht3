# Azure inrichting volgens MovieLab

Dit is een voorbereidingsplan. Alleen ACR is bevestigd. Er zijn geen nieuwe Azure-resources aangemaakt of deployments uitgevoerd.
Maak niets aan zonder vooraf de kostenraming en toestemming te controleren.

## 1 Eenmalige resources na goedkeuring

Gebruik de bestaande ACR `wpfwportfolio2026` met loginserver `wpfwportfolio2026-dah2hdfshcefb4h3.azurecr.io`.
Controleer de bestaande resource group; maak geen tweede registry aan.

| Onderdeel | Plan, nog niet uitgevoerd |
| --- | --- |
| Resource group | Bestaande geschikte groep gebruiken of na goedkeuring één groep voor deze opdracht |
| Container Apps Environment | Consumption, beide apps in dezelfde omgeving |
| API Container App | Interne ingress, poort 8080, single revision, maximaal één replica |
| Frontend Container App | Publieke HTTPS-ingress, poort 80, single revision, maximaal één replica |
| Azure Database for PostgreSQL Flexible Server | PostgreSQL 17 indien beschikbaar, klein passende Burstable-configuratie, eigen lege database |

Controleer abonnement, regio, SKU, opslag, back-upkosten, eventuele loggingkosten en de portalraming vóór aanmaken.
Geen vast bedrag of gratis gebruik is gegarandeerd. Container Apps kan naar nul schalen; de database heeft een eigen kostenmodel.
De lokale PostgreSQL 17-volume blijft op de laptop en wordt niet naar Azure verplaatst.

## 2 Database en API-configuratie

Het lokale schema en de bestaande migrations zijn klaar. Genereer geen nieuwe InitialCreate.
De nieuwe Azure-database moet eenmalig dezelfde bestaande PostgreSQL-migrations krijgen, zoals MovieLab toestaat.
Voer dat pas uit na Azure-goedkeuring, met `PostgreSqlPortfolioDbContext` en uitsluitend de nieuwe Azure-testdatabase.
Bewaar de beheerverbinding buiten Git en buiten screenshots/logs. Geef de backend een databaseaccount voor deze database.

| API-instelling | Configuratie |
| --- | --- |
| `ASPNETCORE_ENVIRONMENT` | `Production` |
| `Database__Provider` | `PostgreSql` |
| `Database__ApplyMigrations` | `false` |
| `Identity__SeedDevelopmentUsers` | `false` |
| `ConnectionStrings__PortfolioPostgreSql` | Azure secret-reference; volledige verbinding met TLS `SSL Mode=VerifyFull` |
| `ASPNETCORE_FORWARDEDHEADERS_ENABLED` | `true`, alleen achter de afgeschermde interne Azure-ingress zoals in MovieLab |

Laat Allow insecure connections bij beide ingresses uit. Beperk databasefirewallregels tot vertrouwde beheer-IP's en de uitgaande API-adressen.
De API is intern bereikbaar; de browser gebruikt alleen de publieke frontend. Nginx benadert de API via HTTPS.
Geef beide apps een managed identity met passende image-pullrechten op de bestaande ACR en koppel die identity aan de registryverbinding.
Controleer eerst de registry-permissiemodus; het MovieLab-voorbeeld gebruikt `AcrPull` bij RBAC Registry Permissions.

## 3 GitHub-koppeling

Eén workflow `.github/workflows/ci.yml` bevat `verify`, `publish` en `deploy`.
De bestaande werkende ACR-tokenlogin blijft voor image-push behouden; de Azure-appupdate gebruikt OIDC zoals MovieLab.
Maak environment `azure` en configureer de federated credential voor precies deze repository en dit environment.
Geef de deployment-identiteit Contributor op alleen de resource group van deze opdracht.
Controleer de actuele issuer, audience en subject; kopieer geen federated subject van een andere repository.

Environment-variables (geen wachtwoorden): `AZURE_CLIENT_ID`, `AZURE_TENANT_ID`, `AZURE_SUBSCRIPTION_ID`, `RESOURCE_GROUP`, `API_APP`, `WEB_APP`.
Repository-secrets blijven `CI_SQLSERVER_PASSWORD`, `ACR_USERNAME`, `ACR_PASSWORD`. Zet geen waarden in de README.
De Azure-databaseverbinding staat als runtime-secret in de API Container App. De workflow leest haar niet.

Laat repository-variable `ENABLE_AZURE_DEPLOYMENT` weg of op `false` tot de inrichting is gecontroleerd en publiceren is goedgekeurd.
Pas daarna op `true` zetten. Publiceren gebeurt alleen via een handmatige run vanaf `main`, na succesvolle `verify`.
Gewone pushes en pull requests voeren alleen tests en de frontendbuild uit. Een mislukte controle blokkeert publish en deploy.
De workflow maakt geen resource groups, apps of databases aan en voert geen Azure-migrations uit.

## 4 Eerste en tweede publicatie

Na toestemming, commit en push: Actions > Portfolio CI en CD > Run workflow > main.
Controleer alle drie jobs en open de HTTPS-website uit de workflow-summary.
Registreer een nieuw account (Gast); gebruik de bestaande vertrouwde `--assign-role`-opdracht voor een Editor of Admin.
Log na rolwijziging opnieuw in. Controleer projecten én blogposts, details, CRUD, registratie, login, logout, 401/403 en CSRF.
Een ingelogde schrijver zonder geldig CSRF-token krijgt 400. Een directe React-detailroute moet na verversen werken.

Maak in versie 1 een herkenbaar item en noteer het ID. Bewaar run-URL, commit en screenshots.
Wijzig daarna een kleine zichtbare tekst en publiceer versie 2 via dezelfde workflow.
Toon dat de tekst is gewijzigd en dat hetzelfde item met hetzelfde ID nog bestaat. Twee pushes van dezelfde commit zijn geen twee versies.
Nieuwe login na een update mag; lokale Data Protection-sleutels blijven in het bestaande volume, Azure kan zonder extra opslag opnieuw inloggen vereisen.

## 5 Bewijs en afronding

Bewaar lokale Compose-voor/na-beelden, twee echte deployment-runs met commits, de live URL en representatieve online controles.
Werk het architectuurschema en de PDF bij. Rapporteer AI-hulp, feedback en uren eerlijk in Boulder.
Controleer het Azure-verbruik tot het feedbackgesprek. Verwijder geen resources of gegevens zonder toestemming.

Bronnen: MovieLab_Les11_12, de slides les 11/12 en de Opdracht 6-rubric.
