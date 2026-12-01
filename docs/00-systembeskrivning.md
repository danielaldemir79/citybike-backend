# CityBike: systembeskrivning

> Detta är kursens tillhandahållna systembeskrivning. Dokumentet sparas här som referens för grupparbetet.

CityBike AB är ett påhittat företag. Alla uppgifter, siffror och händelser i det här dokumentet är konstruerade för kursen, men de är realistiska. Avsnittsnumren 1 till 7 används som referenser i arbetet.

## 1. Verksamheten

CityBike AB hyr ut elcyklar i en svensk stad med cirka 170 000 invånare. Flottan består av 600 elcyklar som står på 60 stationer. Under högsäsong, maj till september (153 dagar), görs i genomsnitt 4 000 resor per dygn och en genomsnittlig resa tar 18 minuter. Kunder måste vara minst 18 år.

Företaget har 22 anställda: sex i kundtjänst, åtta tekniker i fält, fyra utvecklare, två på ekonomi och två i ledning.

## 2. Prisregler

- P1 Upplåsning kostar 10 kr.
- P2 Varje påbörjad minut kostar 2,50 kr.
- P3 Högsta pris för en resa är 250 kr, upplåsningen inräknad.
- P4 Alla priser anges i svenska kronor inklusive moms.

Exempel: En resa på 18 minuter kostar 10 + 18 × 2,50 = 55 kr. En resa på 61 sekunder räknas som två påbörjade minuter och kostar 10 + 2 × 2,50 = 15 kr. En resa på 100 minuter skulle kosta 10 + 100 × 2,50 = 260 kr, men begränsas av P3 till 250 kr.

## 3. Systemdelar

- S1 Kundapp. React-baserad webbapp (PWA) för registrering, bokning, upplåsning, återlämning och kvitton.
- S2 Adminpanel. React-baserad webbapp för kundtjänst och tekniker.
- S3 Backend-API. .NET Web API (ASP.NET Core, C#), REST med JSON.
- S4 Databas. SQL Server i molnleverantörens EU-region.
- S5 Styrenhet. Inbyggd enhet i varje cykel med mobilmodem (LTE-M), GPS-mottagare, batterisensor, elektroniskt lås och firmware. CityBike AB har låtit tillverka styrenheten med eget varumärke och äger firmwaren.
- S6 Externa tjänster. Betaltjänst för kortbetalning, e-posttjänst och ett produktanalysverktyg från en leverantör med huvudkontor i USA.

## 4. Kundresan

1. Kunden registrerar ett konto i kundappen (S1): namn, personnummer, e-postadress, telefonnummer och lösenord. Betalkortet läggs till i betaltjänstens eget formulär.
2. Kunden ser lediga cyklar på kartan och bokar en cykel. Bokningen gäller i 10 minuter.
3. Kunden skannar QR-koden på cykeln. Kundappen skickar en upplåsningsbegäran till API:et (S3), som skickar ett kommando till styrenheten (S5) via mobilnätet.
4. Under resan skickar styrenheten cykelns position var 15:e sekund och batterinivån var 60:e sekund till API:et.
5. Kunden låser cykeln på en station. Styrenheten rapporterar låst läge och resan avslutas.
6. API:et beräknar priset enligt avsnitt 2 och begär betalning hos betaltjänsten.
7. Kunden får ett kvitto via e-post.

Under en normal resa på 18 minuter skickas 18 × 60 / 15 = 72 positioner. Med 4 000 resor per dygn blir det 288 000 rader per dygn i tabellen GpsPoints, eller cirka 44 miljoner rader under en säsong om 153 dagar.

## 5. Datamodell

Databasen (S4) innehåller sex tabeller. Kolumnerna anges inom parentes.

- Users (Id, Name, Personnummer, Email, Phone, PasswordHash, Status, CreatedAt)
- PaymentMethods (Id, UserId, ProviderToken, CardLast4, ExpiryMonth, ExpiryYear)
- Bikes (Id, StationId, FirmwareVersion, BatteryPercent, Status, LastSeenAt)
- Stations (Id, Name, Latitude, Longitude, Capacity)
- Trips (Id, UserId, BikeId, StartStationId, EndStationId, StartedAt, EndedAt, PriceSek)
- GpsPoints (Id, TripId, Latitude, Longitude, RecordedAt)

## 6. Drift och rutiner

Så här fungerar verksamheten och driften i dag. Rutinerna är numrerade R1 till R11.

- R1 Registreringen kräver personnummer. Syftet är att kontrollera att kunden är minst 18 år och att kunna skicka påminnelsefakturor.
- R2 Positioner i GpsPoints och resor i Trips sparas tills vidare. Ingen automatisk gallring finns.
- R3 När en kund stänger sitt konto i appen sätts Users.Status till Inactive. Inga rader raderas.
- R4 Kundtjänst loggar in i adminpanelen (S2) med ett gemensamt konto. Lösenordet delas i teamets chatt. Alla i kundtjänst ser alla kolumner i alla tabeller, inklusive Personnummer.
- R5 API:et (S3) loggar hela innehållet i varje anrop till en loggfil för felsökning. Loggfilerna sparas i 12 månader.
- R6 Alla kunder får ett nyhetsbrev med erbjudanden varje månad. Kunden får ingen separat fråga om detta vid registreringen.
- R7 Produktanalysverktyget (S6) tar emot kundens e-postadress, Id och alla resor för att visa användningsstatistik. Inget avtal med leverantören har tecknats. Leverantören lagrar data i USA.
- R8 Ingen konsekvensbedömning eller förteckning över behandlingar av personuppgifter har gjorts. Appen länkar till användarvillkor men har ingen text om hur personuppgifter behandlas.
- R9 Säkerhetskopior av databasen sparas i 90 dagar.
- R10 Tisdagen den 3 mars 2026 klockan 14:20 upptäckte en tekniker att han hade skickat en CSV-fil med namn, e-postadress och telefonnummer för 2 100 kunder till fel e-postadress hos ett externt företag. Filen hade exporterats för ett servicebrev.
- R11 Lösenord lagras som en SHA-256-hash utan salt i Users.PasswordHash.

## 7. Cykelns styrenhet

Styrenheten (S5) sitter fast i cykeln och drivs av cykelns batteri. Den kommunicerar med API:et via LTE-M, styr det elektroniska låset och mäter batteriets temperatur och laddningsnivå. Firmware uppdateras trådlöst. CityBike AB säljer inte cyklarna, men släpper ut styrenheten på marknaden under eget varumärke och räknas därför som tillverkare av den. Cykeln i sig är en elcykel med högst 250 W kontinuerlig märkeffekt och motorstöd som upphör vid 25 km/h.
