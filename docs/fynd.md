# Fynd

## F1: Sluttid före starttid ger exception i stället för InvalidTrip

Regel: T6
Hittat av: fexell
Allvar: Medel
Status: åtgärdad

**Orsak:**
När sluttiden låg före starttiden blev restiden negativ, och `PriceCalculator.Calculate` kastade `ArgumentOutOfRangeException`.

**Åtgärd:**
`TripService.EndTrip` kontrollerar nu att sluttiden inte ligger före starttiden innan priset beräknas. Då returneras `InvalidTrip` utan att resan sparas eller kunden debiteras.

**Verifiering:**
`Skip` är borttaget från båda testerna i `TripServiceT6Tests.cs`, och de är gröna. Ett gränsvärdestest för −0,5 sekunder är tillagt, eftersom `Math.Ceiling` annars skulle avrunda den tiden till 0 sekunder och resan skulle debiteras.

## F2: Resan sparas som avslutad trots misslyckad betalning

Regel: T5
Hittat av: fexell
Allvar: Hög
Status: åtgärdad och verifierad lokalt, inte mergad

**Före rättning:** Vid misslyckad betalning sparades resan som avslutad, och ett nytt försök gav `AlreadyEnded` i stället för `Completed`.

**Åtgärd:** Betalningen genomförs innan resan ändras och sparas. Vid misslyckad betalning returneras `PaymentFailed` utan att resan ändras.

**Verifiering:** De tre tidigare överhoppade enhets- och integrationstesterna passerar. De kontrollerar att resan förblir oavslutad och att ett nytt betalningsförsök kan lyckas.

**Testkörning:** `dotnet test CityBike.slnx --configuration Release --no-restore` gav 76 tester: 74 godkända, 0 misslyckade och 2 överhoppade (F1).

## F3: Felaktig prisberäkning vid 60,5 sekunder

Regel: T3
Hittat av: jenny
Allvar: Medel
Status: åtgärdad och verifierad

**Issue:** #15 – TripService T3

**Test:** `EndTrip_After60Point5Seconds_ShouldCost15`

**Beskrivning:**
När en cykelresa varar i 60,5 sekunder beräknar systemet ett för lågt pris. Enligt regeln om varje påbörjad minut ska priset vara 15,00 kr.

**Förväntat resultat:** 15,00 kr

**Faktiskt resultat:** 12,50 kr

**Orsak:**
I `TripService.cs` omvandlas restiden till `int`, vilket gör att 60,5 sekunder kapas till 60 sekunder innan priset beräknas.

**Testresultat:** FAILED – `Assert.Equal()` visade Expected: 15, Actual: 12.50.

**Åtgärd:**

Felet har åtgärdats inom Issue #18. I `TripService.cs` ersattes omvandlingen av restiden till `int` med `Math.Ceiling()`, så att påbörjade sekunder avrundas uppåt innan priset beräknas.

Testet `EndTrip_After60Point5Seconds_ShouldCost15` aktiverades genom att `Skip` togs bort.

**Verifiering:**

- Före rättningen: FAILED – Expected: 15, Actual: 12.50.
- Efter rättningen: PASSED – 1 test lyckades, 0 misslyckades, 0 överhoppades.
- Hela testsviten kördes i Release-läge: 74 tester totalt, 69 lyckades, 0 misslyckades och 5 överhoppades.

**Status:** Felet F3 är rättat och testet T3 är grönt utan `Skip`.
