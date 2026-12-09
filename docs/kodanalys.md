# Kodanalys av CityBike

Verktyg: .NET:s inbyggda kodanalys (Roslyn analyzers) med utökad regelnivå och kodstilsregler från `.editorconfig`. Inställningarna ligger i `Directory.Build.props` i repots rot och gäller därför för alla projekt, både lokalt och i CI:

    dotnet build CityBike.slnx --configuration Release --no-incremental

Justeringar av enskilda regler (till exempel avstängningar för testprojekten) görs i `.editorconfig`.

## Före

Antal varningar: 42 i provkörningen 2026-12-04 (commit `9964435`), 44 totalt.

Provkörningen gav 42 varningar fördelade på fyra regler: CA1707 (36), CA1051 (4), CA1822 (1) och CA1861 (1). När `main` hämtades in tillkom två varningar till: CA1861 i testkoden från #27 och CA1852 i `BookingEndpointTests.cs` från #25. Det ger totalt 44 varningar och sex fynd.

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

## Åtgärdade

- Regel-id: CA1051
- Var: `tests/CityBike.Tests/TripServiceTestBase.cs`
- Vad som ändrades: De fyra synliga instansfälten är nu get-only properties.

- Regel-id: CA1861
- Var: `src/CityBike.Api/Endpoints/AdminEndpoints.cs`
- Vad som ändrades: Arrayen är flyttad till ett `private static readonly`-fält, så att den inte skapas vid varje anrop (#27).

- Regel-id: CA1852
- Var: `tests/CityBike.Api.Tests/BookingEndpointTests.cs`
- Vad som ändrades: Testklassen `FailedUnlockClient` är nu `sealed` (#30).

## Undertryckta eller planerade

- Regel-id: CA1707
- Var: `tests/`, avstängd i `.editorconfig`
- Skäl: Testnamnen följer medvetet konventionen Metod_Scenario_Förväntat. Regeln är avsedd för publika API:er.

- Regel-id: CA1861
- Var: `tests/`, avstängd i `.editorconfig`
- Skäl: I ett test körs raden en gång per testkörning, så vinsten är försumbar, och en inline-array i `Assert.Equal` visar tydligast det förväntade värdet. Regeln gäller fortfarande i `src/`.

- Regel-id: CA1822
- Var: `src/CityBike.Core/PriceCalculator.cs`, undertryckt med `[SuppressMessage]`
- Skäl: Klassen registreras i DI och injiceras i `TripService`, så metoden ska vara en instansmetod.

Inga ytterligare åtgärder är planerade.

## Efter

Antal varningar: 0

Slutlig körning 2026-12-08 på den färdiga kodbasen, commit `9ab82dd`: 0 varningar, 0 fel. Testsviten: total: 77, failed: 0, succeeded: 77, skipped: 0.

## Beroenden

Resultat av dotnet list package --vulnerable: Inga sårbara paket i `CityBike.Core` eller `CityBike.Api` (körd 2026-12-09).

    dotnet list src/CityBike.Core package --vulnerable
    dotnet list src/CityBike.Api package --vulnerable
