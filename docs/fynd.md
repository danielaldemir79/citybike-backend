# Fynd

## T3-01: Felaktig prisberäkning vid 60,5 sekunder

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
Felet har dokumenterats. `TripService.cs` lämnas oförändrad under fyndfasen. Testet ska markeras som överhoppat med hänvisning till detta fynd tills felet har åtgärdats.
