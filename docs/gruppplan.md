# Gruppplan för CityBike Backend

## Grupp

- `@danielaldemir79`
- `@fexell`
- `@AigennA`
- `@jennykhranovska`

Arbetet delas jämnt. Varje medlem ska bidra med kod eller tester, göra egna commits, öppna minst en pull request och granska minst en pull request från någon annan.

## Leverans

Projektet ska vara klart senast torsdag 10 december. Leveransen består av länken till gruppens Git-repo och en kort testplan.

Planeringen finns på följande platser:

- [Issues](https://github.com/danielaldemir79/citybike-backend/issues)
- [Projecttavla](https://github.com/users/danielaldemir79/projects/6)
- [Milstolpe för inlämningen](https://github.com/danielaldemir79/citybike-backend/milestone/1)

## Arbetsflöde

- Ingen pushar direkt till `main`.
- Varje uppgift ska ha en Issue och en egen branch.
- En person arbetar åt gången med en viss fil eller ett tydligt filområde.
- En pull request ska vara avgränsad till en Issue.
- Valfri tillgänglig gruppmedlem, utom författaren, får göra review.
- Minst ett godkännande och grön CI krävs före merge.
- Författaren ansvarar för att reviewkommentarer är lösta.
- Branchen tas bort efter merge.

Varje person har högst en uppgift i `In Progress` samtidigt.

## Områden att fördela

### Prissättning

Filer:

- `src/CityBike.Api/Endpoints/PriceEndpoints.cs`
- `src/CityBike.Core/PriceCalculator.cs`
- `tests/CityBike.Tests/PriceCalculatorTests.cs`
- `tests/CityBike.Api.Tests/PriceEndpointTests.cs`

Målet är tydlig prisvalidering och tester av normala värden, gränser och felaktig indata.

### Cyklar

Filer:

- `src/CityBike.Api/Endpoints/BikeEndpoints.cs`
- `src/CityBike.Api/Repositories/InMemoryBikeRepository.cs`
- `tests/CityBike.Api.Tests/BikeEndpointTests.cs`

Målet är tydliga svar för kända och okända cyklar samt verifiering av JSON-innehållet.

### Bokning

Filer:

- `src/CityBike.Api/Endpoints/BookingEndpoints.cs`
- `src/CityBike.Core/BookingService.cs`
- `tests/CityBike.Tests/BookingServiceTests.cs`
- en ny fil för integrationstester av bokningsendpointen

Målet är en endpoint som använder den befintliga bokningslogiken och har både Moq- och integrationstester.

### Administration och säkerhet

Filer:

- `src/CityBike.Api/Endpoints/AdminEndpoints.cs`
- `src/CityBike.Api/appsettings.json`
- `tests/CityBike.Api.Tests/AdminEndpointTests.cs`

Målet är att skydda administratörsfunktionen, testa rätt och fel nyckel samt beskriva relevanta GDPR-risker.

Områdena tilldelas på projektmötet. Namnen ovan är filägarskap under pågående arbete, inte permanenta roller.

## Så undviker vi merge conflicts

1. Uppdatera `main` innan en branch skapas.
2. Tilldela Issuen innan en fil ändras.
3. Undvik att två personer ändrar samma fil samtidigt.
4. Öppna en draft pull request tidigt så att arbetet syns.
5. Hämta in senaste `main` före slutlig review.
6. Håll pull requests små och kopplade till en Issue.
7. Samordna ändringar i gemensamma filer som `Program.cs`, projektfiler och README.

## Git-kommandon

Starta en uppgift:

```powershell
git switch main
git pull
git switch -c feature/kort-namn
```

Före pull request:

```powershell
git fetch origin
git merge origin/main
dotnet test CityBike.slnx
git push -u origin feature/kort-namn
```

## Tidsplan

### Måndag 7 december

- Gemensam genomgång av krav, struktur och Issues.
- Alla klonar repot och kör bygg samt tester lokalt.
- Fyra huvudområden tilldelas.
- Brancher skapas och draft pull requests öppnas.

### Tisdag 8 december

- Utveckling och tester inom respektive område.
- Pull requests hålls uppdaterade.
- Första reviews genomförs så snart en PR är redo.

### Onsdag 9 december

- Återstående reviews och merge.
- Hela testsviten körs.
- Statisk kodanalys genomförs och dokumenteras.
- Testplan och README färdigställs.
- En ny klon används för att prova instruktionerna.

### Torsdag 10 december

- Endast felrättningar, ingen ny funktionalitet.
- Slutlig testkörning och kontroll av CI.
- Kontroll av commits, pull requests och reviews för alla medlemmar.
- Repolänk och testplan lämnas in.

## Definition of done

En Issue är klar när:

- acceptanskriterierna är uppfyllda,
- relevanta tester finns och är gröna,
- hela testsviten fortfarande går igenom,
- pull requesten är granskad och godkänd,
- CI är grön,
- dokumentation är uppdaterad vid behov.
