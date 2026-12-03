# Fynd

## F1 – T6: Sluttid före starttid hanteras inte
- **Regel:** T6, sluttid före starttid ska ge `InvalidTrip` utan betalning.
- **Förväntat:** `EndTrip` returnerar `InvalidTrip`, ingen debitering, resan sparas inte.
- **Faktiskt:** `PriceCalculator.Calculate` kastar `ArgumentOutOfRangeException`.
- **Test:** `TripServiceT6Tests` (överhoppade tills felet rättas i #18).

## F2 – T5: Resan avslutas trots misslyckad betalning
- **Regel:** T5, misslyckad betalning ska lämna resan oavslutad så att den kan provas igen.
- **Förväntat:** Första försöket ger `PaymentFailed` och resan är oavslutad. Ett nytt försök med lyckad betalning ger `Completed`.
- **Faktiskt:** `TripService` sätter `EndedAtUtc` och sparar resan *före* betalningen. Det nya försöket ger därför `AlreadyEnded`.
- **Test:** `TripServiceIntegrationTests.EndTrip_PaymentFailsThenRetrySucceeds_CompletesOnSecondAttempt` (överhoppat tills felet rättas i #18).
