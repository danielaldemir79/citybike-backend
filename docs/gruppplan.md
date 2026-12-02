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

## Kursmoment och repo

De fyra övningarna i lektion 6 görs inte på samma plats:

- Moment 1, kodanalys och kodtäckning, görs individuellt i `citybike-code`.
- Moment 2, branch, pull request och konfliktlösning, görs parvis i ett tillfälligt `citybike-par`.
- Projektstarten i slutet av moment 2 samt moment 3 och 4 görs i detta grupprepo.

Gruppen delar alltså inte upp de fyra övningarna mellan sig. Alla deltar i gruppmomenten, men TripService-reglerna delas mellan medlemmarna.

## TripService-arbete att fördela

### Gemensam grund

En person lägger först in lärarens åtta startfiler, den gemensamma testbasen och grunden till `docs/fynd.md`. Startkoden ska kopieras utan att de avsiktliga felen rättas.

Detta måste vara granskat och mergat innan övriga börjar skriva TripService-tester.

### T1 och T2

- Okänd resa ger `TripNotFound` utan betalning.
- Redan avslutad resa ger `AlreadyEnded` utan betalning.

### T3

- Priset följer P1 till P3.
- Gränsvärdena 0, 59, 60, 61 och 1080 sekunder testas.
- Minst ett tidsvärde med en del av en sekund testas.

### T4 och T5

- Lyckad betalning avslutar och sparar resan samt debiterar exakt en gång.
- Misslyckad betalning lämnar resan oavslutad så att den kan provas igen.

### T6 och integration

- Sluttid före starttid ger `InvalidTrip` utan betalning.
- Integrationstest kopplar ihop riktig `TripService`, `InMemoryTripRepository` och `PriceCalculator`.
- Betalning och klocka ersätts av små testimplementationer.

Om ett korrekt test visar ett fel ska felet först dokumenteras i `docs/fynd.md`. Testet får hoppas över med hänvisning till fyndet så att `main` förblir grön. Felen rättas i nästa steg, efter att alla regler har testats.

Övriga områden som pris, cyklar, bokningsendpoint och administration finns kvar på projektets backlogg. TripService, testplanen och kursens sex bedömningspunkter prioriteras först.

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
- TripService-startkoden och testbasen läggs in först.
- Reglerna T1 till T6 fördelas mellan medlemmarna.
- Brancher skapas och draft pull requests öppnas.

### Tisdag 8 december

- Tester skrivs för T1 till T6 och integrationsflödet.
- Röda tester kontrolleras mot reglerna och dokumenteras som fynd.
- Pull requests hålls uppdaterade.
- Första reviews genomförs så snart en PR är redo.

### Onsdag 9 december

- Dokumenterade TripService-fynd rättas och testerna aktiveras igen.
- Återstående reviews och merge genomförs.
- Hela testsviten körs.
- Statisk kodanalys genomförs och dokumenteras.
- Testplanens åtta rubriker och README färdigställs.
- En ny klon används för att prova instruktionerna.

### Torsdag 10 december

- Endast felrättningar, ingen ny funktionalitet.
- Slutlig testkörning och kontroll av CI.
- Kontroll av commits, pull requests och reviews för alla medlemmar.
- Repolänk och testplan lämnas in.
- Gruppen håller en presentation på cirka tio minuter där alla medverkar.
- Minst två opponeringsfrågor och en möjlig följdfråga är förberedda.
- Varje medlem lämnar sin egen skriftliga reflektion på ungefär en halv sida för VG.

## Muntlig redovisning och VG

Presentationen ska:

- förklara teststrategin och varför testnivåerna valdes,
- visa hur kodgranskning och statisk kodanalys användes,
- reflektera över hur GDPR och CE påverkade tekniska val,
- koppla ihop testmetoder, kodstruktur och regelverk på en djupare nivå.

Opponeringen ska innehålla minst två konkreta frågor om den andra gruppens val. För VG-nivå bör frågorna koppla ihop testmetoder, kodstruktur och regelverk, och gruppen ska lyssna på svaret och ställa en relevant följdfråga.

Den individuella reflektionen är personlig och lämnas in av var och en senast vid redovisningen. Den ska vara ungefär en halv sida och beskriva den egna insatsen, viktiga val, lärdomar och hur testmetoder, kodstruktur och regelverk hänger ihop.

## Definition of done

En Issue är klar när:

- acceptanskriterierna är uppfyllda,
- relevanta tester finns och är gröna,
- hela testsviten fortfarande går igenom,
- pull requesten är granskad och godkänd,
- CI är grön,
- dokumentation är uppdaterad vid behov.
