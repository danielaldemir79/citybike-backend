# Statisk kodanalys

## Verktyg och kommando

Fyll i vilket verktyg som användes och det exakta kommandot.

## Datum och commit

Fyll i datum och commit-hash för analysen.

## Fynd

| Fynd | Fil | Bedömning | Åtgärd |
|---|---|---|---|
| CA1707: understreck i metodnamn (36 st) | Testprojekten | Testnamnen följer konventionen Metod_Scenario_Förväntat medvetet. Regeln är avsedd för publika API:er. | Avstängd för `tests/` i `.editorconfig`. |
| CA1051: synliga instansfält (4 st) | `tests/CityBike.Tests/TripServiceTestBase.cs` | Giltigt fynd. Fält bör inte exponeras direkt. | Åtgärdat: fälten är nu get-only properties. |
| CA1822: metod kan vara static (1 st) | `src/CityBike.Core/PriceCalculator.cs` | Tekniskt korrekt, men klassen registreras i DI och injiceras i `TripService`. | Undertryckt med `[SuppressMessage]` och motivering. |
| CA1861: konstant array som argument (1 st) | `src/CityBike.Api/Endpoints/AdminEndpoints.cs` | Giltigt fynd. Arrayen skapades vid varje anrop. | Åtgärdat i #27: flyttad till `private static readonly`-fält. |
| CA1861: konstant array som argument (1 st) | `tests/CityBike.Api.Tests/AdminEndpointTests.cs` | Prestandaregel. I ett test körs raden en gång per testkörning, så vinsten är försumbar, och en inline-array i `Assert.Equal` visar tydligast det förväntade värdet. | Avstängd för `tests/` i `.editorconfig`. Regeln gäller fortfarande i `src/`. |

## Sammanfattning

Beskriv vilka fynd som rättades och motivera de fynd som eventuellt lämnades utan åtgärd.
