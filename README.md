# Theehuis API — Student Code

Een kleine ASP.NET Core-API om te leren hoe je gebruikers en boekingen vanuit een Laravel-applicatie beheert. Het project gebruikt .NET 10, Dapper en SQLite.

## Doel van deze branch

De branch `student-code` is een referentie voor studenten. Gebruik de code en deze uitleg om te bekijken wat er van je eigen code wordt verwacht: een duidelijke opbouw, begrijpelijke namen, correcte requests en responses en controle op fouten. Zorg dat je kunt uitleggen wat je code doet en waarom je voor een bepaalde oplossing kiest.

Dit is een oefenproject met bekende beperkingen. Gebruik de voorbeelden om de werking te begrijpen en lees ook de beperkingen onderaan. De opdracht van je docent bepaalt welke onderdelen je zelf moet opleveren.

## Wat wordt er van je code verwacht?

| Onderdeel | Wat laat je zien? | Waarom? |
| --- | --- | --- |
| Structuur | Geef modellen, controllers en configuratie een herkenbare plek. Houd methoden gericht op één taak. | Een ander moet je code kunnen volgen en aanpassen. |
| Naamgeving | Gebruik namen die vertellen wat een klasse, methode of variabele voorstelt, zoals `CreateBooking` en `userId`. | De bedoeling moet uit de code blijken. |
| API-gebruik | Kies de juiste HTTP-methode, route en JSON-velden. Controleer de status voordat je de response gebruikt. | Een mislukte actie mag niet als geslaagd worden getoond. |
| Database | Gebruik parameters voor waarden in SQL, zoals `WHERE Id = @Id`. Leg relaties vast met ID's. | Invoer blijft gescheiden van SQL en gegevens worden niet onnodig gekopieerd. |
| Foutafhandeling | Controleer of een gebruiker of boeking bestaat en handel een mislukte actie af. | Je applicatie moet ook bij fouten begrijpelijk reageren. |
| Uitleg | Schrijf korte opmerkingen waar een keuze uitleg nodig heeft. Kun je de requestflow zelf uitleggen? | Je moet je oplossing kunnen onderbouwen. |

Werk je aan de Laravel-applicatie? Laat dan zien dat je formulieren valideert, de API-URL via configuratie instelt en HTTP- en verbindingsfouten afhandelt. De voorbeelden verderop helpen je op weg; voeg de afhandeling toe die jouw applicatie nodig heeft.

## Zo lees je de voorbeeldcode

Volg één request van begin tot eind. Begin bijvoorbeeld bij het aanmaken van een boeking:

1. Bekijk in [Program.cs](test_api_theehuis/Program.cs) hoe controllers en de databaseverbinding worden ingesteld.
2. Lees in [Booking.cs](test_api_theehuis/Models/Booking.cs) welke gegevens een boeking bevat.
3. Volg `CreateBooking` in [BookingController.cs](test_api_theehuis/Controllers/BookingController.cs): gebruiker controleren, boeking opslaan, koppeling toevoegen en een response teruggeven.
4. Zoek de bijbehorende tabellen en sleutels op in [database.sql](test_api_theehuis/database.sql).
5. Vergelijk de response met het Laravel-voorbeeld in deze README. Wat gebeurt er bij succes en wat bij een fout?

Bekijk daarna [UserController.cs](test_api_theehuis/Controllers/UserController.cs) en [User.cs](test_api_theehuis/Models/User.cs). Vergelijk het aanmaken, ophalen, bijwerken en verwijderen van een gebruiker met dezelfde acties voor een boeking.

## Controleer je eigen werk

- [ ] Ik kan uitleggen hoe een request van mijn applicatie via de API bij de database komt en hoe de response teruggaat.
- [ ] Mijn namen en bestandsindeling maken duidelijk waar iedere taak thuishoort.
- [ ] Ik gebruik de juiste HTTP-methoden en stuur de vereiste gegevens mee.
- [ ] Ik gebruik het teruggegeven ID bij vervolgrequests en neem geen vaste gebruikers-ID's over uit de voorbeelden.
- [ ] Ik controleer de HTTP-status en lees alleen JSON uit wanneer de response een JSON-body heeft.
- [ ] Mijn applicatie toont een passende melding als een item ontbreekt of een request mislukt.
- [ ] Ik valideer formulierinvoer, waaronder verplichte velden, e-mail, datumvolgorde en een positieve capaciteit.
- [ ] Ik kan de koppeltabel `BookingUsers` uitleggen en benoemen wat er gebeurt bij verwijderen.
- [ ] Ik heb zowel succesvolle acties als foutgevallen gecontroleerd en kan het resultaat laten zien.

### Probeer deze situaties

Gebruik lokale oefengegevens. Noteer per actie de verstuurde gegevens, de HTTP-status, de responsebody en wat je applicatie aan de gebruiker toont.

| Situatie | Wat controleer je? |
| --- | --- |
| Maak een gebruiker aan en daarna een boeking met het ontvangen gebruikers-ID. | Beide acties geven `201`; de boeking is vervolgens op te halen en aan de gebruiker gekoppeld. |
| Vraag een gebruiker of boeking op met een ID dat niet bestaat. | De API geeft `404`; je applicatie toont een begrijpelijke melding. |
| Maak een boeking met een gebruikers-ID dat niet bestaat. | De API geeft `404`; je applicatie meldt geen geslaagde boeking. |
| Werk een bestaande boeking bij en haal deze opnieuw op. | De update geeft `204` zonder body; de opgehaalde gegevens bevatten je wijziging. |
| Verwijder een boeking en vraag deze opnieuw op. | Verwijderen geeft `200` met `success: true`; opnieuw ophalen geeft `404`. |
| Probeer een formulier met ongeldige invoer en probeer een request terwijl de API uitstaat. | Je applicatie vangt validatie- en verbindingsproblemen op en geeft een passende melding. |

Let bij het beoordelen van de voorbeeldcode op de beperkingen onderaan: de API valideert niet alle bedrijfsregels en meerdere databasebewerkingen kunnen gedeeltelijk slagen. Kun je uitleggen wat dat betekent voor jouw applicatie?

Hieronder vind je de startinstructies, het databaseontwerp en de API- en Laravel-voorbeelden die je bij deze controle kunt gebruiken.

## Lokaal starten

Installeer de .NET 10 SDK en voer vanuit de hoofdmap van het project de volgende opdrachten uit:

```sh
dotnet restore test_api_theehuis.sln
dotnet run --project test_api_theehuis --launch-profile http
```

De basis-URL is `http://localhost:5013`. In de Development-omgeving vind je interactieve documentatie op `http://localhost:5013/api/scalar/` en het OpenAPI-document op `/openapi/v1.json`.

Bij het opstarten maakt de API de SQLite-tabellen aan en voegt deze een beheerder en een demogebruiker toe als hun e-mailadressen nog niet bestaan. De standaarddatabase is `test_api_theehuis/theehuis.db`. Je kunt de locatie aanpassen via `ConnectionStrings:DefaultConnection`.

De lokale API-code op deze branch vereist geen authenticatie. De gedeployde test-API gebruikt wel een Bearer-token, zoals hieronder uitgelegd. Er is geen inlogendpoint. Het veld `role` wordt opgeslagen, maar bepaalt geen toegangsrechten.

## De gedeployde API gebruiken voor je Laravel-project

Gebruik voor het testen van je Laravel-project de basis-URL `https://theehuis-api-1.webdeployment.nl`. Je hoeft hiervoor de C#-API niet zelf te starten of aan te passen.

- **GET**: gegevens ophalen kan zonder token.
- **POST, PUT en DELETE**: stuur het gedeelde Bearer-token mee dat je van je docent krijgt.

Zet het token voor deze oefening gewoon als tekst in je Laravel-code. Vervang `PLAK_HIER_HET_TOKEN_VAN_JE_DOCENT` in de voorbeelden door dat token. Het token hoeft voor deze oefening niet in `.env`.

De header voor een schrijfrequest ziet er zo uit:

```http
Authorization: Bearer PLAK_HIER_HET_TOKEN_VAN_JE_DOCENT
```

Het token hoort in de header, niet in de JSON-body of de URL. Een ontbrekend of verkeerd token geeft `401 Unauthorized`. Het is een gedeeld token voor de test-API; je vraagt het niet aan door een gebruiker aan te maken of in te loggen.

Wil je een request eerst uitproberen? Open [Scalar](https://theehuis-api-1.webdeployment.nl/api/scalar/), kies een endpoint en vul bij de Bearer-authenticatie het token in zonder het woord `Bearer`. Voer daarna het request uit. Gebruik vervolgens hetzelfde token in je Laravel-project; de invoer in Scalar stelt het token niet voor Laravel in.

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

Stuur de header `Accept: application/json` mee. Voeg bij POST- en PUT-requests ook `Content-Type: application/json` en een JSON-body toe. Veldnamen in de voorbeelden gebruiken camelCase. Datums zijn tekenreeksen in ISO 8601-formaat, booleans zijn `true` of `false` en ID's zijn getallen.

Bij de gedeployde test-API stuur je voor POST, PUT en DELETE ook de header `Authorization: Bearer <token>` mee. GET-requests hebben geen token nodig.

| Status | Betekenis | Responsebody |
| --- | --- | --- |
| `200 OK` | Ophalen of verwijderen gelukt | JSON-object of array; verwijderen retourneert `{"success":true}` |
| `201 Created` | Gebruiker of boeking aangemaakt | `{"id":123}` en een `Location`-header voor het nieuwe item |
| `204 No Content` | Bijwerken gelukt | Leeg; probeer geen JSON uit te lezen |
| `400 Bad Request` | Request kon niet worden omgezet of voldeed niet aan de frameworkvalidatie | Meestal een JSON-foutresponse |
| `401 Unauthorized` | Bearer-token ontbreekt of is onjuist bij een schrijfrequest naar de gedeployde test-API | Leeg; controleer de Authorization-header |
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
Authorization: Bearer PLAK_HIER_HET_TOKEN_VAN_JE_DOCENT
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
Authorization: Bearer PLAK_HIER_HET_TOKEN_VAN_JE_DOCENT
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

Stel voor het testen van je Laravel-project de API-URL in via het `.env`-bestand van Laravel:

```dotenv
THEEHUIS_API_URL=https://theehuis-api-1.webdeployment.nl
```

Voeg een instelling toe aan `config/services.php`:

```php
 'theehuis' => [
     'url' => env('THEEHUIS_API_URL', 'http://localhost:5013'),
 ],
```

De volgende voorbeelden kun je in een Laravel-controller of -service plaatsen. Laravel verstuurt arrays bij POST- en PUT-requests standaard als JSON. Met `acceptJson()` vraag je om JSON-responses. Met [`withToken($token)`](https://laravel.com/php/docs/12.x/http-client#bearer-tokens) voegt Laravel de header `Authorization: Bearer ...` toe. Geef aan `withToken()` alleen het token door, zonder het woord `Bearer`.

### Een gebruiker en daarna een boeking aanmaken

```php
use Illuminate\Support\Facades\Http;

// Plak hier het token dat je van je docent hebt gekregen.
$token = 'PLAK_HIER_HET_TOKEN_VAN_JE_DOCENT';

$api = Http::baseUrl(config('services.theehuis.url'))
    ->acceptJson()
    ->withToken($token);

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

Gebruik dezelfde `$api` in de voorbeelden hieronder. Het token gaat dan ook mee bij bijwerken en verwijderen. Bij GET mag het meegestuurd worden, maar is het niet verplicht. Krijg je `401`? Controleer of je de voorbeeldtekst hebt vervangen door het token van je docent en of `withToken($token)` in je code staat. Test ook een schrijfrequest zonder token: dit hoort `401` te geven.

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
- De Laravel-voorbeelden gebruiken de gedeployde test-API. Gebruik je de API lokaal, stel dan een basis-URL in die bereikbaar is vanaf de Laravel-server. In een container verwijst `localhost` naar die container. HTTP-requests vanuit de Laravel-server vereisen geen CORS-configuratie voor de browser.
