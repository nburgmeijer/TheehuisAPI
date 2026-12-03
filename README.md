# Theehuis API

Een kleine ASP.NET Core-API om te leren hoe je gebruikers en boekingen vanuit een Laravel-applicatie beheert. Het project gebruikt .NET 10, Dapper en SQLite.

## Lokaal starten

Installeer de .NET 10 SDK en voer vanuit de hoofdmap van het project de volgende opdrachten uit:

```sh
export Authentication__BearerToken="$(openssl rand -hex 32)"
dotnet restore test_api_theehuis.sln
dotnet run --project test_api_theehuis --launch-profile http
```

De basis-URL is `http://localhost:5013`. Je vindt interactieve documentatie op `http://localhost:5013/api/scalar/` en het OpenAPI-document op `/openapi/v1.json`.

Bij het opstarten maakt de API de SQLite-tabellen aan en voegt deze een beheerder en een demogebruiker toe als hun e-mailadressen nog niet bestaan. De standaarddatabase is `test_api_theehuis/theehuis.db`. Je kunt de locatie aanpassen via `ConnectionStrings:DefaultConnection`.

GET-endpoints zijn zonder token bereikbaar. POST-, PUT- en DELETE-endpoints vereisen één gedeeld testtoken in de header `Authorization: Bearer <token>`. Stel dit bij het starten in via `Authentication__BearerToken`; zonder token start de API niet. Bewaar het gegenereerde token voor je clients en gebruik hetzelfde token bij een volgende start. Er is geen inlogendpoint, verloopdatum of toegang per gebruiker. Het veld `role` wordt opgeslagen, maar bepaalt geen toegangsrechten.

Bijvoorbeeld:

```sh
curl http://localhost:5013/api/users
```

In Scalar kun je GET-aanroepen zonder token uitvoeren. Voor POST, PUT en DELETE kies je de Bearer-authenticatie en plak je alleen het token, zonder `Bearer ` ervoor. Scalar en het OpenAPI-document zijn ook in Production zonder token bereikbaar. Het token wordt niet vooraf ingevuld of in het OpenAPI-document opgenomen. Zie ook de [Scalar-documentatie](https://scalar.com/products/api-references/integrations/aspnetcore/integration).

Gebruik HTTPS voor toegang buiten localhost. De API controleert het token zelf; een authenticatieregel in NGINX is niet nodig. Een reverse proxy kan wel HTTPS en routering naar de container verzorgen.

Het OpenAPI-document gebruikt de relatieve server-URL `/`. Scalar gebruikt daardoor hetzelfde domein en protocol als de documentatiepagina, ook als de reverse proxy HTTPS doorstuurt naar HTTP in de container. Dit voorkomt HTTP-aanroepen vanuit de HTTPS-pagina.

CORS staat alle origins, requestheaders en HTTP-methodes toe, zodat je de API vanuit elke browserapp kunt aanroepen. POST, PUT en DELETE vereisen daarbij nog steeds het gedeelde Bearer-token. OPTIONS-preflight-requests hebben geen token nodig.

## Testen met Docker

De [Dockerfile](Dockerfile) bouwt de API met de .NET 10 SDK en gebruikt een kleinere ASP.NET-runtime om deze uit te voeren. De container draait als niet-rootgebruiker. Bestaande lokale databases en buildbestanden worden niet naar de image gekopieerd.

### Op de Mac (Apple Silicon / ARM64)

Start vanuit de hoofdmap met Docker Desktop actief:

```sh
# Eenmalig: maak een lokaal bestand met een willekeurig token.
(umask 077; printf 'THEEHUIS_API_TOKEN=%s\n' "$(openssl rand -hex 32)" > .env)
docker compose up --build -d
docker compose logs -f api
```

Compose leest `THEEHUIS_API_TOKEN` uit `.env` en geeft dit als `Authentication__BearerToken` aan de container door. `.env` staat buiten Git en wordt niet naar de image gekopieerd. Maak het bestand alleen bij de eerste start; opnieuw genereren verandert het token.

De API is bereikbaar op `http://localhost:5013/api/users` en Scalar op `http://localhost:5013/api/scalar/`. De lokale Compose-configuratie gebruikt `linux/arm64`, image `theehuisapi:test-arm64` en de Development-omgeving. De poort is alleen aan localhost gekoppeld. Stop eventueel eerst de API in Rider als poort 5013 al bezet is.

SQLite staat in `/data/theehuis.db` in het volume `theehuis-data` (Compose voegt de projectnaam toe). `docker compose down` behoudt deze gegevens. Met `docker compose down --volumes` verwijder je ook de testdatabase; bij de volgende start worden de tabellen en demogebruikers opnieuw aangemaakt.

### Voor de deploymentserver (x86-64 / AMD64)

Bouw op de Mac expliciet voor de serverarchitectuur:

```sh
docker buildx build --platform linux/amd64 --pull --load -t theehuisapi:test-amd64 .
```

De SDK draait tijdens het bouwen op de architectuur van de Mac. `TARGETARCH` zorgt dat onder meer de native SQLite-bibliotheek voor de doelarchitectuur wordt gepubliceerd. Docker haalt de bijbehorende AMD64-runtime-image op. Gebruik op de x86-64-server de AMD64-image; de ARM64-image is voor de Mac.

Om de AMD64-image ook op de Mac te testen, stop je eerst de ARM64-container en start je onder emulatie:

```sh
docker compose down
THEEHUIS_ARCH=amd64 docker compose up -d --no-build
```

Dezelfde database blijft daarbij beschikbaar. De image zelf gebruikt standaard Production. Compose gebruikt voor de lokale test Development. Scalar is in beide omgevingen bereikbaar. Het gedeelde Bearer-token is in beide omgevingen verplicht. Cloudflare-configuratie wordt hiermee niet toegevoegd.

### Pullen vanuit Docker Hub

De private repository is `nburgmeijer/theehuisapi`. De tags `test` en `test-20261202` bevatten zowel `linux/arm64` als `linux/amd64`. Docker kiest bij het pullen automatisch de architectuur van de machine. `test` is bedoeld voor de huidige testversie; gebruik de datumtag om deze versie terug te vinden.

Voer de volgende stappen uit op de deploymentserver:

1. Kopieer [compose.deploy.yaml](compose.deploy.yaml) naar een map op de server en open die map in de terminal.

2. Genereer een willekeurig API-token:

   ```sh
   openssl rand -hex 32
   ```

   Kopieer de volledige uitvoer: dit is het token dat je clients straks gebruiken.

3. Maak in dezelfde map als `compose.deploy.yaml` een bestand met de naam `.env`, of open het bestaande bestand:

   ```sh
   nano .env
   ```

   Voeg de volgende regel toe en vervang de voorbeeldwaarde door het gegenereerde token. Bestaat deze instelling al, vervang dan alleen de waarde en behoud de andere instellingen in het bestand.

   ```dotenv
   THEEHUIS_API_TOKEN=plak-hier-het-gegenereerde-token
   ```

   Zet alleen het token achter het gelijkteken, zonder `Bearer ` ervoor. Sla het bestand op en beperk de leesrechten:

   ```sh
   chmod 600 .env
   ```

   Compose leest deze instelling en geeft het token als `Authentication__BearerToken` door aan de API-container. Bewaar dit bestand op de server en gebruik bij volgende deployments hetzelfde token.

4. Log in bij Docker Hub en start de API. Gebruik een Docker Hub-account dat leesrechten heeft op de repository, bij voorkeur met een Docker Hub-token met alleen leesrechten. Dit is een ander token dan het API-token uit `.env`.

   ```sh
   docker login
   docker compose -f compose.deploy.yaml pull
   docker compose -f compose.deploy.yaml up -d
   docker compose -f compose.deploy.yaml logs -f api
   ```

De tags `test` en `test-20261202` bevatten de tokencontrole: GET is openbaar; POST, PUT en DELETE vereisen het ingestelde Bearer-token. Oudere images bevatten deze wijziging niet. Gebruik `THEEHUIS_IMAGE` om een specifieke image te kiezen.

Het token wordt pas bij het starten ingesteld en zit niet in de image. Je kunt ook `THEEHUIS_API_TOKEN` via de deploymentomgeving instellen in plaats van `.env`. Om het token te wijzigen, pas je de waarde aan en voer je `docker compose -f compose.deploy.yaml up -d --force-recreate` uit; opnieuw bouwen is niet nodig. Clients moeten daarna het nieuwe token gebruiken.

Dit bestand werkt zelfstandig, zonder broncode of lokale build, en gebruikt expliciet `linux/amd64`. De container herstart automatisch, tenzij je deze zelf stopt. De API is op de server bereikbaar via `http://127.0.0.1:5013/api/users`; voor toegang van buitenaf gebruik je een reverse proxy of tunnel naar deze poort.

Deze configuratie gebruikt Production. Scalar is bereikbaar via `/api/scalar/` en het OpenAPI-document via `/openapi/v1.json`, ook achter de reverse proxy op je eigen domein. GET-aanroepen kun je daar zonder token testen; voor POST, PUT en DELETE voer je het Bearer-token in Scalar in. SQLite blijft bewaard in het volume `theehuis-data`, ook na `docker compose -f compose.deploy.yaml down`. Dit is dezelfde volumenaam als in de eerdere `docker run`-opdracht; stop en verwijder een eventuele oude `theehuis-api`-container voordat je Compose start, zodat poort 5013 vrijkomt.

Voor een andere imagetag stel je `THEEHUIS_IMAGE` in, bijvoorbeeld `THEEHUIS_IMAGE=nburgmeijer/theehuisapi:test-20261202 docker compose -f compose.deploy.yaml up -d`. Een nieuwe versie van de standaardtag ophalen en starten kan met opnieuw `pull` en `up -d` zoals hierboven.

Een nieuwe testversie publiceren vanaf de Mac:

```sh
docker buildx build --platform linux/arm64,linux/amd64 --pull --push \
  -t nburgmeijer/theehuisapi:test \
  -t nburgmeijer/theehuisapi:test-YYYYMMDD .
```

### Overzetten zonder containerregistry

```sh
docker save -o /tmp/theehuisapi-amd64.tar theehuisapi:test-amd64
```

Kopieer dit bestand naar de server en voer daar uit:

```sh
docker load -i theehuisapi-amd64.tar
export THEEHUIS_API_TOKEN="$(openssl rand -hex 32)"
docker volume create theehuis-data
docker run -d --name theehuis-api --platform linux/amd64 \
  -e Authentication__BearerToken="$THEEHUIS_API_TOKEN" \
  -p 127.0.0.1:5013:8080 \
  -v theehuis-data:/data \
  theehuisapi:test-amd64
```

## Databaseontwerp

De database bestaat uit drie tabellen. `Users` bevat de gebruikersgegevens en het gehashte wachtwoord. `Bookings` bevat de gegevens van een boeking: begin- en einddatum, bevestiging en capaciteit. `BookingUsers` is een **koppeltabel** die vastlegt welke gebruikers bij welke boekingen horen.

```mermaid
erDiagram
    Users ||--o{ BookingUsers : "heeft koppelingen"
    Bookings ||--o{ BookingUsers : "heeft koppelingen"

    Users {
        INTEGER Id PK
        TEXT FirstName
        TEXT LastName
        TEXT Email
        TEXT PhotoUrl
        TEXT PhoneNumber
        TEXT Role
        TEXT Password
    }

    Bookings {
        INTEGER Id PK
        TEXT StartDate
        TEXT EndDate
        INTEGER Booked
        INTEGER MaxUsers
    }

    BookingUsers {
        INTEGER BookingId PK, FK
        INTEGER UserId PK, FK
    }
```

### Sleutels en relaties

Een **primaire sleutel** (`PK`) identificeert een rij. In `Users` en `Bookings` is dat `Id`, een getal dat SQLite automatisch genereert. Een **vreemde sleutel** (`FK`) verwijst naar een rij in een andere tabel: `BookingUsers.UserId` verwijst naar `Users.Id` en `BookingUsers.BookingId` naar `Bookings.Id`. Daardoor kan een koppeling alleen naar bestaande gebruikers en boekingen verwijzen.

In het diagram betekent `||` precies één en `o{` nul of meer. Iedere koppeling hoort dus bij precies één gebruiker en precies één boeking. Een gebruiker of boeking kan nul of meer koppelingen hebben.

Het databaseontwerp ondersteunt hiermee een **veel-op-veelrelatie**: een gebruiker kan meerdere boekingen hebben en een boeking kan meerdere gebruikers hebben. In plaats van gebruikersgegevens bij elke boeking te kopiëren, slaat de koppeltabel alleen de twee ID's op.

Bijvoorbeeld: `(BookingId: 5, UserId: 3)` koppelt gebruiker 3 aan boeking 5. Met `(BookingId: 5, UserId: 4)` zou ook gebruiker 4 aan dezelfde boeking gekoppeld zijn. De combinatie van beide kolommen vormt de primaire sleutel van `BookingUsers`, zodat dezelfde gebruiker niet twee keer aan dezelfde boeking gekoppeld kan worden.

De huidige API maakt bij een nieuwe boeking één gebruikerskoppeling aan via `userId`. Bij het bijwerken vervangt de API de bestaande koppelingen door één koppeling. Er is momenteel geen apart endpoint om extra gebruikers aan een bestaande boeking toe te voegen, hoewel het databaseontwerp dat wel ondersteunt.

### Opslag en verwijderen

SQLite slaat `StartDate` en `EndDate` op als `TEXT`. `Booked` wordt opgeslagen als `INTEGER`: `0` voor niet bevestigd en `1` voor bevestigd. De API gebruikt hiervoor respectievelijk datumwaarden en een boolean in JSON. `MaxUsers` is een geheel getal; de database controleert niet of het aantal gekoppelde gebruikers binnen die capaciteit blijft.

Beide vreemde sleutels gebruiken `ON DELETE CASCADE`. Verwijder je een gebruiker of boeking, dan verwijdert SQLite automatisch de bijbehorende rijen uit `BookingUsers`. De andere hoofdtabel blijft behouden: het verwijderen van een gebruiker verwijdert dus geen boekingen en het verwijderen van een boeking verwijdert geen gebruikers.

De tabeldefinities staan in [database.sql](test_api_theehuis/database.sql). Alleen de boekingsvelden en de velden van de koppeltabel zijn expliciet `NOT NULL`; de overige gebruikersvelden mogen leeg (`NULL`) zijn. Het e-mailadres heeft momenteel geen unieke databaseconstraint.

## Basisprincipes van requests en responses

Stuur de header `Accept: application/json` mee. Voeg bij POST, PUT en DELETE ook `Authorization: Bearer <token>` toe; GET vereist geen token. Voeg bij POST- en PUT-requests ook `Content-Type: application/json` en een JSON-body toe. Veldnamen in de voorbeelden gebruiken camelCase. Datums zijn tekenreeksen in ISO 8601-formaat, booleans zijn `true` of `false` en ID's zijn getallen.

| Status | Betekenis | Responsebody |
| --- | --- | --- |
| `200 OK` | Ophalen of verwijderen gelukt | JSON-object of array; verwijderen retourneert `{"success":true}` |
| `201 Created` | Gebruiker of boeking aangemaakt | `{"id":123}` en een `Location`-header voor het nieuwe item |
| `204 No Content` | Bijwerken gelukt | Leeg; probeer geen JSON uit te lezen |
| `400 Bad Request` | Request kon niet worden omgezet of voldeed niet aan de frameworkvalidatie | Meestal een JSON-foutresponse |
| `401 Unauthorized` | Bearer-token ontbreekt of is ongeldig | Leeg; `WWW-Authenticate: Bearer` |
| `404 Not Found` | Item of opgegeven gebruiker bestaat niet | Foutmelding verschilt per endpoint |
| `500 Internal Server Error` | Server- of databasebewerking mislukt | Inhoud kan verschillen, vooral in Development |

Controleer de HTTP-status voordat je de responsebody gebruikt. Niet elke foutmelding is JSON: als een gebruiker ontbreekt bij het aanmaken of bijwerken van een boeking, retourneert de API een tekstbericht. Database-excepties worden momenteel niet omgezet naar een uniform JSON-foutformaat.

## Endpoints

Alle onderstaande paden zijn relatief ten opzichte van de basis-URL.

| Methode | Pad | Doel | Bij succes |
| --- | --- | --- | --- |
| GET | `/api/users` | Gebruikers ophalen | `200`, array |
| GET | `/api/users/{id}` | Eén gebruiker ophalen | `200`, object |
| GET | `/api/users/{id}/bookings` | Boekingen van een gebruiker ophalen | `200`, array |
| POST | `/api/users` | Gebruiker aanmaken | `201`, `{"id":...}` |
| PUT | `/api/users/{id}` | Gebruiker bijwerken | `204` |
| DELETE | `/api/users/{id}` | Gebruiker verwijderen | `200`, `{"success":true}` |
| GET | `/api/bookings` | Boekingen ophalen | `200`, array |
| GET | `/api/bookings/{id}` | Eén boeking ophalen | `200`, object |
| GET | `/api/bookings/{id}/users` | Gebruikers van een boeking ophalen | `200`, array |
| POST | `/api/bookings` | Boeking aanmaken en aan een bestaande gebruiker koppelen | `201`, `{"id":...}` |
| PUT | `/api/bookings/{id}` | Boeking bijwerken en gebruikerskoppeling vervangen | `204` |
| DELETE | `/api/bookings/{id}` | Boeking verwijderen | `200`, `{"success":true}` |

Een lege lijst is `[]`. Als bij een relatie-endpoint de gebruiker of boeking uit het pad niet bestaat, retourneert de API `404`.

## Een gebruiker aanmaken

```http
POST /api/users
Authorization: Bearer <token>
Content-Type: application/json
Accept: application/json

{
  "firstName": "Sam",
  "lastName": "Jansen",
  "email": "sam@example.com",
  "photoUrl": "https://example.com/sam.jpg",
  "phoneNumber": "0612345678",
  "role": "user",
  "password": "LearningExample123!"
}
```

De API hasht het wachtwoord voordat het wordt opgeslagen. Endpoints voor het ophalen van gebruikers geven het wachtwoord niet terug. Stuur geen `id` mee; SQLite genereert dit. Bewaar het teruggegeven ID om later een boeking aan te maken.

```json
{ "id": 3 }
```

```mermaid
flowchart TD
    A[Laravel verzamelt gebruikersgegevens] --> B[POST /api/users met JSON]
    B --> C[API hasht het opgegeven wachtwoord]
    C --> D[Gebruiker opslaan in SQLite]
    D --> E{Opslaan gelukt?}
    E -- Ja --> F[201 Created met id en Location-header]
    F --> G[Laravel bewaart het gebruikers-ID]
    G --> H[Gebruiker ophalen via GET /api/users/id]
    E -- Nee --> I[Request mislukt; fout afhandelen]
```

## Een boeking aanmaken

Maak eerst een gebruiker aan of selecteer een bestaande gebruiker. Gebruik vervolgens het ID van die gebruiker:

```http
POST /api/bookings
Content-Type: application/json
Accept: application/json

{
  "startDate": "2027-01-15T10:00:00",
  "endDate": "2027-01-15T12:00:00",
  "booked": true,
  "maxUsers": 8,
  "userId": 3
}
```

`booked` geeft aan of de boeking bevestigd is; `maxUsers` is de capaciteit van de boeking. De API koppelt de nieuwe boeking aan `userId` in de tabel `BookingUsers`. Bij succes retourneert de API `201 Created` met het nieuwe boekings-ID, bijvoorbeeld `{"id":5}`.

```mermaid
flowchart TD
    A[Laravel heeft een bestaand gebruikers-ID] --> B[POST /api/bookings met JSON]
    B --> C{Bestaat de gebruiker?}
    C -- Nee --> D[404 Not Found]
    C -- Ja --> E[Boeking opslaan]
    E --> F{Boekings-ID ontvangen?}
    F -- Nee --> G[500-response]
    F -- Ja --> H[Gebruikerskoppeling toevoegen]
    H --> I{Precies één koppeling toegevoegd?}
    I -- Ja --> J[201 Created met id en Location-header]
    I -- Nee --> G
    E -- Database-exceptie --> K[Request mislukt]
    H -- Database-exceptie --> K
    J --> L[Laravel haalt de boeking op of toont deze]
```

Deze schrijfbewerkingen worden na elkaar uitgevoerd, zonder transacties. De gebruikerskoppeling wordt pas toegevoegd nadat het opslaan van de boeking een ID heeft opgeleverd. Als het koppelen mislukt, blijft de boeking opgeslagen, ook al mislukt het request. Controleer bestaande boekingen voordat je het opnieuw probeert om dubbele boekingen te voorkomen.

## De API gebruiken vanuit Laravel

Stel de API-URL en het gedeelde token in via het `.env`-bestand van Laravel:

```dotenv
THEEHUIS_API_URL=http://localhost:5013
THEEHUIS_API_TOKEN=het-token-van-de-deployment
```

Voeg een instelling toe aan `config/services.php`:

```php
 'theehuis' => [
     'url' => env('THEEHUIS_API_URL', 'http://localhost:5013'),
     'token' => env('THEEHUIS_API_TOKEN'),
 ],
```

De volgende voorbeelden kun je in een Laravel-controller of -service plaatsen. Laravel verstuurt arrays bij POST- en PUT-requests standaard als JSON. Met `acceptJson()` vraag je om JSON-responses.

### Een gebruiker en daarna een boeking aanmaken

```php
use Illuminate\Support\Facades\Http;

$api = Http::baseUrl(config('services.theehuis.url'))
    ->withToken(config('services.theehuis.token'))
    ->acceptJson();

$userResponse = $api->post('/api/users', [
    'firstName' => 'Sam',
    'lastName' => 'Jansen',
    'email' => 'sam@example.com',
    'phoneNumber' => '0612345678',
    'role' => 'user',
    'password' => 'LearningExample123!',
]);

// Stopt deze flow met een exceptie bij een 4xx- of 5xx-response.
$userResponse->throw();
$userId = $userResponse->json('id');

$bookingResponse = $api->post('/api/bookings', [
    'startDate' => '2027-01-15T10:00:00',
    'endDate' => '2027-01-15T12:00:00',
    'booked' => true,
    'maxUsers' => 8,
    'userId' => $userId,
]);

if ($bookingResponse->notFound()) {
    abort(404, 'De geselecteerde gebruiker bestaat niet meer.');
}

$bookingResponse->throw();
$bookingId = $bookingResponse->json('id');
```

Als het aanmaken van de boeking mislukt, blijft de gebruiker uit het eerdere request opgeslagen. Handel HTTP-excepties af in je applicatie om een passende melding te tonen. Verbindingsfouten veroorzaken ook excepties.

### Gebruikers en boekingen ophalen

```php
$users = $api->get('/api/users')->throw()->json();
$booking = $api->get("/api/bookings/{$bookingId}")->throw()->json();
$userBookings = $api->get("/api/users/{$userId}/bookings")->throw()->json();
$bookingUsers = $api->get("/api/bookings/{$bookingId}/users")->throw()->json();
```

### Een boeking bijwerken

Stuur bij het bijwerken alle boekingsvelden mee; weggelaten velden blijven niet automatisch behouden. Het ID in de route bepaalt welke boeking wordt bijgewerkt. De opgegeven `userId` vervangt de bestaande gebruikerskoppelingen.

```php
$response = $api->put("/api/bookings/{$bookingId}", [
    'startDate' => '2027-01-15T11:00:00',
    'endDate' => '2027-01-15T13:00:00',
    'booked' => true,
    'maxUsers' => 10,
    'userId' => $userId,
]);

$response->throw();
$updated = $response->noContent(); // Een 204-response heeft geen JSON-body.
```

Stuur bij het bijwerken van een gebruiker eveneens de gebruikersvelden mee die je wilt opslaan. Als je `password` weglaat of als `null` verstuurt, blijft het bestaande wachtwoord behouden. Andere weggelaten gebruikersvelden kunnen `null` worden.

### Een boeking of gebruiker verwijderen

```php
$response = $api->delete("/api/bookings/{$bookingId}");

if ($response->notFound()) {
    abort(404, 'Boeking niet gevonden.');
}

$response->throw();
$deleted = $response->json('success') === true;

// Een gebruiker verwijderen geeft hetzelfde responseformaat:
// $response = $api->delete("/api/users/{$userId}");
```

Bij het verwijderen van een boeking worden ook de gebruikerskoppelingen verwijderd. Bij het verwijderen van een gebruiker worden de koppelingen van die gebruiker verwijderd, maar blijven de boekingen zelf bestaan.

## Huidige beperkingen van het oefenproject

- De validatie van bedrijfsregels is minimaal: controleer e-mailadressen, verplichte velden, de volgorde van datums en een positieve capaciteit in je Laravel-formulieren. De API controleert deze regels momenteel niet volledig.
- `/api/users/{id}/bookings` selecteert momenteel geen `UserId` in de SQL-query, waardoor elke teruggegeven boeking `userId: 0` bevat. Gebruik bij dit endpoint het gebruikers-ID uit het request als context.
- De lijst- en detailresponses van boekingen bevatten één gekoppeld gebruikers-ID. Een boeking zonder resterende gebruikerskoppeling kan `userId: 0` teruggeven; gebruik `/api/bookings/{id}/users` om de daadwerkelijk gekoppelde gebruikers op te halen.
- Ook boekingsupdates gebruiken afzonderlijke schrijfbewerkingen zonder transactie. Een fout kan daardoor een gedeeltelijk bijgewerkte boeking achterlaten.
- De voorbeelden gaan ervan uit dat Laravel en de API op dezelfde host draaien. In een container verwijst `localhost` naar die container; stel een basis-URL in die bereikbaar is vanaf de Laravel-server. HTTP-requests vanuit de Laravel-server vereisen geen CORS-configuratie voor de browser.
