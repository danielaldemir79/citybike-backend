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

## Kör testerna

Kör hela testsviten:

```powershell
dotnet test CityBike.slnx
```

Kör endast enhets- och mocktester:

```powershell
dotnet test tests\CityBike.Tests
```

Kör endast integrationstester:

```powershell
dotnet test tests\CityBike.Api.Tests
```

## Starta API:t

```powershell
dotnet run --project src\CityBike.Api
```

Adressen visas i terminalen när API:t har startat. Exempel på endpoints:

```text
GET /api/price?seconds=61
GET /api/bikes/1
GET /api/admin/customers
```

Administratörsendpointen använder testhuvudet:

```text
X-Api-Key: test-admin-key
```

Nyckeln är endast avsedd för kursens lokala testmiljö.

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
  gruppplan.md
  testplan.md
  statisk-analys.md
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
- [Testplan](docs/testplan.md)
- [Statisk kodanalys](docs/statisk-analys.md)
