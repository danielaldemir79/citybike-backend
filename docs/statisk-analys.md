# Statisk kodanalys

## Verktyg och kommando
.NET:s inbyggda kodanalys (Roslyn analyzers) med utökad regelnivå och kodstilsregler från `.editorconfig`:

    dotnet build CityBike.slnx --configuration Release --no-incremental -p:AnalysisLevel=latest-recommended -p:EnforceCodeStyleInBuild=true

## Datum och commit
Provkörning 2026-12-04, commit `xxxxxxx`. Slutlig körning på den färdiga kodbasen görs före inlämningen och uppdateras här.

## Fynd

| Fynd | Fil | Bedömning | Åtgärd |
|---|---|---|---|
| CA1707: understreck i metodnamn (36 st) | Testprojekten | Testnamnen följer konventionen Metod_Scenario_Förväntat medvetet. Regeln är avsedd för publika API:er. | Avstängd för `tests/` i `.editorconfig`. |
| CA1051: synliga instansfält (4 st) | `tests/CityBike.Tests/TripServiceTestBase.cs` | Giltigt fynd. Fält bör inte exponeras direkt. | Åtgärdat: fälten är nu get-only properties. |
| CA1822: metod kan vara static (1 st) | `src/CityBike.Core/PriceCalculator.cs` | Tekniskt korrekt, men klassen registreras i DI och injiceras i `TripService`. | Undertryckt med `[SuppressMessage]` och motivering. |
| CA1861: konstant array som argument (1 st) | `src/CityBike.Api/Endpoints/AdminEndpoints.cs` | Giltigt fynd. Arrayen skapades vid varje anrop. | Åtgärdat i #27: flyttad till `private static readonly`-fält. |
| CA1861: konstant array som argument (1 st) | `tests/CityBike.Api.Tests/AdminEndpointTests.cs` | Prestandaregel. I ett test körs raden en gång per testkörning, så vinsten är försumbar, och en inline-array i `Assert.Equal` visar tydligast det förväntade värdet. | Avstängd för `tests/` i `.editorconfig`. Regeln gäller fortfarande i `src/`. |

## Sammanfattning
Provkörningen gav 42 varningar fördelade på fyra regler (fem fynd). Två fynd åtgärdades i koden: CA1051 i testbasen och CA1861 i `AdminEndpoints.cs`. Tre fynd motiverades och lämnades: CA1707 och CA1861 är avstängda för testprojekten eftersom de inte tillför något där, och CA1822 är undertryckt i `PriceCalculator` eftersom klassen används via dependency injection. Efter åtgärderna ger bygget 0 varningar och 0 fel, och hela testsviten är grön.
