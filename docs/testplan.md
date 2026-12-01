# Testplan för CityBike Backend

## Omfattning

Testplanen omfattar domänlogiken och API-endpoints i CityBikes backend. Kundapp, riktig SQL Server, externa betaltjänster och fysisk styrenhet ingår inte i denna leverans.

## Testnivåer

### Enhetstester

Enhetstester används för prissättning, bokningsregler och validering. Externa beroenden till repository och upplåsningsklient ersätts med Moq.

### Integrationstester

Integrationstester startar API:t med `WebApplicationFactory` och anropar endpoints genom en riktig HTTP-stack i samma process. Testerna omfattar routing, dependency injection, statuskoder och JSON-svar.

## Viktiga testområden

- Prisreglerna P1 till P3.
- Bokning av tillgänglig, bokad, okänd och urladdad cykel.
- Skydd av administratörsfunktioner.
- Felaktig indata och relevanta gränsvärden.

## GDPR

Administratörsfunktioner ska neka obehöriga anrop. Kunduppgifter ska inte lämnas ut utan rätt behörighet och känsliga uppgifter ska inte skrivas till loggar.

## CE och produktsäkerhet

Backendens upplåsningsflöde påverkar styrenheten och det elektroniska låset. Tester ska visa att en cykel inte låses upp när reglerna nekar bokningen. Testning av fysisk styrenhet, radio och batterisäkerhet kräver en separat testrigg och ingår inte här.

## Bevis

Testresultat från CI, pull request-historik och dokumenterad statisk kodanalys sparas i repot och på GitHub.
