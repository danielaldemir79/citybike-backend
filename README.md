# CityBike Backend

Grupparbete i kursen Test, verifiering och certifiering. Projektet innehåller CityBikes backend, domänlogik, enhets- och integrationstester samt dokumentation av testning och statisk kodanalys.

## Planering

- [Issues](https://github.com/danielaldemir79/citybike-backend/issues)
- [Projecttavla](https://github.com/users/danielaldemir79/projects/6)
- [Milstolpe för inlämningen](https://github.com/danielaldemir79/citybike-backend/milestone/1)

## Teknik

- .NET 10
- ASP.NET Core Minimal API
- xUnit
- Moq
- GitHub Actions

## Förutsättningar

- .NET 10 SDK
- Git

Ingen databas, driftsättning eller extern tjänst behövs. API:t använder ett repository i minnet och alla NuGet-paket hämtas av `dotnet restore`.

Kontrollera installationen:

```powershell
dotnet --version
git --version
```

## Klona och bygg

```powershell
git clone https://github.com/danielaldemir79/citybike-backend.git
Set-Location citybike-backend
dotnet restore CityBike.slnx
dotnet build CityBike.slnx
```

Ett lyckat bygge ska avslutas med 0 varningar och 0 fel.

## Kör testerna

Kör hela testsviten från repots rot:

```powershell
dotnet test CityBike.slnx --configuration Release
```

Kör endast enhets- och mocktester:

```powershell
dotnet test tests\CityBike.Tests\CityBike.Tests.csproj
```

Kör endast integrationstester:

```powershell
dotnet test tests\CityBike.Api.Tests\CityBike.Api.Tests.csproj
```

Testkörningen är godkänd när samtliga tester har status `succeeded` och antalet `failed` är 0.

## Starta API:t

Öppna en terminal i repots rot och kör:

```powershell
dotnet run --project src\CityBike.Api --urls http://localhost:5161
```

Låt terminalen vara öppen. API:t körs nu på `http://localhost:5161`.

Öppna en andra PowerShell-terminal och kontrollera API:t:

```powershell
Invoke-RestMethod "http://localhost:5161/api/price?seconds=61"
Invoke-RestMethod "http://localhost:5161/api/bikes/1"
Invoke-RestMethod "http://localhost:5161/api/admin/customers" -Headers @{ "X-Api-Key" = "test-admin-key" }
Invoke-RestMethod -Method Post "http://localhost:5161/api/bookings/1"
```

Prisfrågan ska ge priset 15 kr. Cykelfrågan ska returnera cykelns uppgifter och administratörsfrågan ska ge ett godkänt svar. Bokningsfrågan ska svara att cykeln har låsts upp.

Stoppa API:t med `Ctrl+C` i den första terminalen.

`test-admin-key` är en avsiktlig lokal testnyckel och inte en riktig hemlighet. Den får inte ersättas med en verklig nyckel i repot.

## Underlag för bedömning

- Domänlogiken finns i `src/CityBike.Core`.
- TripService och reglerna T1 till T6 finns i `src/CityBike.Core/Trips`, med tester i `tests/CityBike.Tests` och dokumenterade fynd i `docs/fynd.md`.
- API-endpoints finns i `src/CityBike.Api`.
- Enhets- och Moq-tester finns i `tests/CityBike.Tests`.
- Integrationstester mot Web API finns i `tests/CityBike.Api.Tests`.
- Testplan och resultat från statisk kodanalys finns i `docs`.
- Brancher, pull requests och reviews visas i repots historik på GitHub.

## Projektstruktur

```text
src/
  CityBike.Core/       domänklasser och interface
  CityBike.Api/        API, endpoints och repository
tests/
  CityBike.Tests/      enhets- och mocktester
  CityBike.Api.Tests/  integrationstester mot testserver
docs/
  00-systembeskrivning.md
  fynd.md
  gruppplan.md
  statisk-analys.md
  teamregler.md
  testplan.md
```

## Arbetssätt

1. Välj och tilldela en Issue.
2. Skapa en branch från uppdaterad `main`.
3. Gör en avgränsad ändring med tester.
4. Öppna en pull request tidigt.
5. En tillgänglig gruppmedlem som inte är författare granskar.
6. Pull requesten får mergas först efter godkänd review och grön CI.

Ingen pushar direkt till `main`.

Brancher namnges exempelvis:

```text
feature/booking-endpoint
test/booking-integration
docs/testplan
chore/static-analysis
fix/kort-beskrivning
```

## Dokumentation

- [Systembeskrivning](docs/00-systembeskrivning.md)
- [Gruppplan](docs/gruppplan.md)
- [Teamregler](docs/teamregler.md)
- [Testplan](docs/testplan.md)
- [Fynd](docs/fynd.md)
- [Statisk kodanalys](docs/statisk-analys.md)
