# Fynd

## F1 – T6: Sluttid före starttid hanteras inte
- **Regel:** T6, sluttid före starttid ska ge `InvalidTrip` utan betalning.
- **Förväntat:** `EndTrip` returnerar `InvalidTrip`, ingen debitering, resan sparas inte.
- **Faktiskt:** `PriceCalculator.Calculate` kastar `ArgumentOutOfRangeException`.
- **Test:** `TripServiceT6Tests` (överhoppade tills felet rättas i #18).