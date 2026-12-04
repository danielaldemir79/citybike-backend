# Fynd

## F1: Sluttid före starttid ger exception i stället för InvalidTrip

Regel: T6
Hittat av: fexell
Allvar: Medel
Status: öppen

## F2: Resan sparas som avslutad trots misslyckad betalning

Regel: T5
Hittat av: fexell
Allvar: Hög
Status: öppen

## F3: Felaktig prisberäkning vid 60,5 sekunder

Regel: T3
Hittat av: jenny
Allvar: Medel
Status: öppen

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
Felet har dokumenterats. `TripService.cs` lämnas oförändrad under fyndfasen. Testet ska vara överhoppat med hänvisning till F3 tills felet har åtgärdats.
