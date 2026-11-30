# Integrationstest: administratörsfunktionen kräver nyckel

## Syfte

Kontrollera att endast den som har rätt API-nyckel får tillgång till administratörsfunktionen.

## Förutsättningar

CityBike.Api och testprojektet CityBike.Api.Tests finns. Testerna använder WebApplicationFactory för att starta API:et.

## Anrop

Testet skickar GET till `/api/admin/customers`, först utan API-nyckel och sedan med headern `X-Api-Key: test-admin-key`.

## Förväntat resultat

Utan nyckel ska API:et svara HTTP 401 (Unauthorized). Med rätt nyckel ska det svara HTTP 200 (OK).

## Hur det körs

Öppna terminalen i projektets huvudmapp och kör:

`dotnet test tests/CityBike.Api.Tests`
