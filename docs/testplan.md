# Testplan: CityBike TripService

## Syfte och omfattning

Planen gäller modulen TripService som avslutar en resa: den hämtar resan, räknar priset och tar betalt. Vi testar reglerna T1 till T6 med enhetstester och ett integrationsflöde, samt att de befintliga pris- och bokningstesterna förblir gröna. Vi testar inte kundappen, någon riktig databas, externa betaltjänster eller den fysiska styrenheten. Startkoden innehåller avsiktliga fel som ska hittas genom tester, inte genom att läsa koden.

## Risker

| Risk | Sannolikhet | Konsekvens | Värde |
| --- | --- | --- | --- |
| Fel pris vid minutgränser gör att kunder debiteras fel | 3 | 3 | 9 |
| Dubbel debitering vid avslut av resa | 2 | 3 | 6 |
| Resa sparas som avslutad trots misslyckad betalning | 2 | 3 | 6 |
| Sluttid före starttid ger negativt pris eller krasch | 2 | 2 | 4 |
| Avslut av redan avslutad resa debiterar igen | 2 | 3 | 6 |
| Tester rättar koden i fel ordning så att fynd inte dokumenteras | 2 | 2 | 4 |
| Admin-API:et kan anropas utan giltig nyckel | 1 | 3 | 3 |

## Testnivåer och verktyg

Enhetstester skrivs i xUnit med Moq för ITripRepository, IPaymentClient och IClock, så att tid och betalning kan styras exakt. Alla TripService-testklasser ärver från den gemensamma TripServiceTestBase. Integrationstestet kopplar ihop TripService, InMemoryTripRepository och riktig PriceCalculator utan mockar, med en fast klocka och en enkel betalklient i testfilen. API-tester körs sedan tidigare med WebApplicationFactory i CityBike.Api.Tests.

## Spårbarhet

| Regel | Testfall |
| --- | --- |
| T1 Okänd resa ger TripNotFound utan betalning | TripServiceT1T2Tests och TripServiceIntegrationTests |
| T2 Redan avslutad resa ger AlreadyEnded utan betalning | TripServiceT1T2Tests och TripServiceIntegrationTests |
| T3 Priset följer P1 till P3, påbörjad minut räknas | TripServiceT3Tests med 0, 59, 60, 61 och 1080 sekunder samt sekundbråk |
| T4 Lyckad betalning ger Completed, sparas med sluttid och pris, debiteras exakt en gång | TripServiceT4T5Tests och TripServiceIntegrationTests |
| T5 Misslyckad betalning ger PaymentFailed och resan sparas inte som avslutad | TripServiceT4T5Tests och TripServiceIntegrationTests |
| T6 Sluttid före starttid ger InvalidTrip utan betalning | TripServiceT6Tests |

## Miljö och data

Testerna körs lokalt och i CI med dotnet test CityBike.slnx på .NET 10, utan databas eller nätverk. Tid styrs av en fast starttid, 9 december 2026 klockan 10:00 UTC, via IClock. Testdata är fiktiva id-nummer som resa 1, cykel 7 och kund 42. Inga riktiga personuppgifter används.

## Roller och tidplan

Reglerna fördelas enligt gruppplanen: en medlem tar T1 och T2, en tar T3, en tar T4 och T5, och en tar T6 samt integrationstestet. Startkod och testbas läggs in och mergas först. Tester skrivs tisdag 8 december, fynd rättas onsdag 9 december och torsdag 10 december är endast felrättning och slutkontroll. Varje medlem öppnar minst en pull request och granskar minst en annans.

## Regelverk

| Regel | Tekniskt val | Bevis |
| --- | --- | --- |
| GDPR, uppgiftsminimering | Endast fiktiva id-nummer i testdata, inga personuppgifter i loggar | Testfiler och kodgranskning i pull requests |
| GDPR, behörighet | Admin-endpointen kräver en API-nyckel från konfiguration och returnerar kund-id i stället för namn | AdminEndpointTests: saknad och fel nyckel ger 401, rätt nyckel ger 200 och endast kund-id |
| CE, produktsäkerhet | Cykeln låses inte upp och resan avslutas inte när reglerna nekar | Tester för T1, T2 och T6 utan betalning |
| Cyber Resilience Act | Inga hemligheter i repot, beroenden hämtas via NuGet och CI bygger från källkod | Repohistorik och grön CI-körning |

## Kriterier för klart

Alla regler T1 till T6 har tester, hela testsviten är grön i CI, varje överhoppat test pekar på ett fynd i docs/fynd.md, alla fynd är rättade och testerna aktiverade igen före inlämningen, och varje medlem syns i commit- och granskningshistoriken.

## Resultat

**Antal tester per nivå:** Testkörningen i Release-läge gav 45 enhets- och domäntester och 32 API-tester, totalt 77 godkända tester. Inga tester misslyckades eller överhoppades. I de 45 testerna ingår även integrationstestet för TripService.

**Fynd:** Tre fel hittades och samtliga tre rättades: F1 (sluttid före starttid), F2 (misslyckad betalning) och F3 (pris vid sekundbråk). Detaljer och verifiering finns i [fynd.md](fynd.md).

**Kodanalys:** Kodanalysen gav totalt 44 varningar före åtgärderna: 42 i provkörningen och två som tillkom senare. Efter rättningar och motiverade regelundantag var antalet 0. Se [kodanalys.md](kodanalys.md).

**Avvikelser från planen:** Grundläggande tester för T1-T6 fanns redan den 4 december, i stället för att skrivas den 8 december. Felen rättades den 7-8 december, tidigare än planerat den 9 december. Testningen kompletterades den 8 december, bland annat med ett gränsvärdestest för sluttid 0,5 sekunder före starttid efter fynd F1. Tidigare överhoppade tester aktiverades igen efter rättning.
