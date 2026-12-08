# Statisk kodanalys

## Verktyg och kommando
.NET:s inbyggda kodanalys (Roslyn analyzers) med utökad regelnivå och kodstilsregler från `.editorconfig`. Inställningarna ligger i `Directory.Build.props` i repots rot och gäller därför för alla projekt, både lokalt och i CI:

    dotnet build CityBike.slnx --configuration Release --no-incremental

Justeringar av enskilda regler (till exempel avstängningar för testprojekten) görs i `.editorconfig`.

## Datum och commit
- Provkörning 2026-12-04, commit `9964435`.
- Slutlig körning 2026-12-08 på den färdiga kodbasen, commit `9ab82dd`: 0 varningar, 0 fel. Testsviten: total: 77, failed: 0, succeeded: 77, skipped: 0.

## Fynd

| Fynd | Antal | Fil | Bedömning | Åtgärd |
|---|---|---|---|---|
| CA1707: understreck i metodnamn | 36 | Testprojekten | Testnamnen följer konventionen Metod_Scenario_Förväntat medvetet. Regeln är avsedd för publika API:er. | Avstängd för `tests/` i `.editorconfig`. |
| CA1051: synliga instansfält | 4 | `tests/CityBike.Tests/TripServiceTestBase.cs` | Giltigt fynd. Fält bör inte exponeras direkt. | Åtgärdat: fälten är nu get-only properties. |
| CA1822: metod kan vara static | 1 | `src/CityBike.Core/PriceCalculator.cs` | Tekniskt korrekt, men klassen registreras i DI och injiceras i `TripService`. | Undertryckt med `[SuppressMessage]` och motivering. |
| CA1861: konstant array som argument | 1 | `src/CityBike.Api/Endpoints/AdminEndpoints.cs` | Giltigt fynd. Arrayen skapades vid varje anrop. | Åtgärdat i #27: flyttad till `private static readonly`-fält. |
| **Summa provkörning** | **42** | | | |
| CA1861: konstant array som argument | 1 | `tests/CityBike.Api.Tests/AdminEndpointTests.cs` | Tillkom med #27 efter provkörningen. Prestandaregel. I ett test körs raden en gång per testkörning, så vinsten är försumbar, och en inline-array i `Assert.Equal` visar tydligast det förväntade värdet. | Avstängd för `tests/` i `.editorconfig`. Regeln gäller fortfarande i `src/`. |
| CA1852: typ kan förseglas | 1 | `tests/CityBike.Api.Tests/BookingEndpointTests.cs` | Tillkom med #25 efter provkörningen. Giltigt fynd. Testklassen `FailedUnlockClient` ärvs inte och kan vara `sealed`. | Åtgärdat i #30: klassen är nu `sealed`. |
| **Summa totalt** | **44** | | | |

## Sammanfattning
Provkörningen gav 42 varningar fördelade på fyra regler: CA1707 (36), CA1051 (4), CA1822 (1) och CA1861 (1). När `main` hämtades in tillkom två varningar till: CA1861 i testkoden från #27 och CA1852 i `BookingEndpointTests.cs` från #25. Det ger totalt 44 varningar och sex fynd. Tre fynd åtgärdades i koden: CA1051 i testbasen, CA1861 i `AdminEndpoints.cs` och CA1852 i `BookingEndpointTests.cs`. Tre fynd motiverades och lämnades: CA1707 och CA1861 är avstängda för testprojekten eftersom de inte tillför något där, och CA1822 är undertryckt i `PriceCalculator` eftersom klassen används via dependency injection. Efter åtgärderna ger bygget 0 varningar och 0 fel, och hela testsviten är grön.
