SZÁLLÁSFOGLALÁSI API

1. A projekt bemutatása

A projekt célja egy kisebb panzió szállásfoglalási rendszerének megvalósítása volt. Az API segítségével kezelhetők a szobatípusok, a szobák, a vendégek, a foglalások és az értékelések. Emellett különböző statisztikák lekérdezésére is lehetőség van.

A projektet C# nyelven, ASP.NET Core Web API segítségével készítettük. Az adatok tárolására SQLite adatbázist használunk.

2. Felhasznált technológiák

C#
ASP.NET Core Web API
.NET 10
Entity Framework Core
SQLite
Swagger / OpenAPI
Visual Studio 2026

3. Az adatbázis felépítése

Az adatbázis öt fő táblából áll.

RoomTypes – A szobatípusok adatait tárolja, például a nevüket, kapacitásukat és az éjszakánkénti árukat.

Rooms – A panzió szobáinak adatait tartalmazza, például a szobaszámot, az emeletet és a szobatípust.

Guests – A vendégek adatait tárolja, például a nevüket, e-mail-címüket és telefonszámukat.

Bookings – A vendégek foglalásait tartalmazza, az érkezés és távozás dátumával, a vendégek számával, az állapottal és a végösszeggel.

Reviews – A foglalásokhoz kapcsolódó értékeléseket tárolja.

A táblák közötti kapcsolatok:

Egy szobatípushoz több szoba tartozhat.
Egy szobához több foglalás tartozhat.
Egy vendégnek több foglalása is lehet.
Egy foglaláshoz legfeljebb egy értékelés tartozhat.

4. A projekt elindítása

A futtatáshoz .NET 10 SDK szükséges.

A repository letöltése után a projekt belső mappájába kell lépni:

cd Szallas_foglalasi_API/Szallas_foglalasi_API

A szükséges csomagok visszaállítása:

dotnet restore

Az adatbázis létrehozása vagy frissítése:

dotnet ef database update

Az alkalmazás elindítása:

dotnet run

Az alkalmazás az alábbi címeken érhető el:

HTTP: http://localhost:5126
HTTPS: https://localhost:7261

Swagger felület:
http://localhost:5126/swagger

A Swagger segítségével a különböző API-végpontok kipróbálhatók.

Az alkalmazás indulásakor automatikusan lefut a kezdeti tesztadatok feltöltése.

5. API-végpontok

SZOBATÍPUSOK (RoomTypes)

GET /api/RoomTypes – Az összes szobatípus lekérdezése.
GET /api/RoomTypes/{id} – Egy szobatípus lekérdezése.
POST /api/RoomTypes – Új szobatípus létrehozása.
PUT /api/RoomTypes/{id} – Szobatípus módosítása.
DELETE /api/RoomTypes/{id} – Szobatípus törlése.

SZOBÁK (Rooms)

GET /api/Rooms – Az összes szoba lekérdezése.
GET /api/Rooms/{id} – Egy adott szoba lekérdezése.
GET /api/Rooms/available – Szabad szobák keresése dátum és vendégszám alapján.
POST /api/Rooms – Új szoba létrehozása.
PUT /api/Rooms/{id} – Szoba adatainak módosítása.
DELETE /api/Rooms/{id} – Szoba törlése.

VENDÉGEK (Guests)

GET /api/Guests – Az összes vendég lekérdezése.
GET /api/Guests/{id} – Egy adott vendég lekérdezése.
POST /api/Guests – Új vendég létrehozása.
PUT /api/Guests/{id} – Vendég adatainak módosítása.
DELETE /api/Guests/{id} – Vendég törlése.

FOGLALÁSOK (Bookings)

GET /api/Bookings – Foglalások lekérdezése, szűrése, rendezése és lapozása.
POST /api/Bookings – Új foglalás létrehozása.
PUT /api/Bookings/{id} – Foglalás módosítása.
PUT /api/Bookings/{id}/status – Foglalás állapotának módosítása.
DELETE /api/Bookings/{id} – Foglalás törlése.

ÉRTÉKELÉSEK (Reviews)

GET /api/Reviews – Az összes értékelés lekérdezése.
POST /api/Reviews – Új értékelés létrehozása.

STATISZTIKÁK (Statistics)

GET /api/Statistics/room-type-occupancy – Szobatípusok foglaltsági adatainak lekérdezése.
GET /api/Statistics/revenue – Bevételi statisztikák lekérdezése.
GET /api/Statistics/room-reviews – Szobák értékelési statisztikái.
GET /api/Statistics/top-guests – A legtöbb foglalással rendelkező vendégek listája.

6. Fontosabb üzleti szabályok

Ugyanarra a szobára nem lehet egymást átfedő, nem lemondott foglalást létrehozni.

Foglalás csak aktív szobára készíthető.

A vendégek száma nem haladhatja meg a szoba kapacitását.

A foglalás végösszegét a szerver számolja ki.

Egy e-mail-cím csak egyszer szerepelhet a vendégek között.

A szobaszámok és a szobatípusok nevei egyediek.

A foglalások állapota csak a megengedett állapotátmenetek szerint módosítható.

Lemondani csak a bejelentkezés előtt lehet.

Értékelést csak kijelentkezett foglaláshoz lehet hozzáadni.

Egy foglaláshoz csak egy értékelés tartozhat.

Foglalással rendelkező vendég vagy szoba nem törölhető.

Olyan szobatípus sem törölhető, amelyhez még szoba tartozik.

7. Adatbázis és migrációk

A projekt Entity Framework Core Code First megközelítést használ.

Az adatbázis neve: szallas_foglalas.db

A kapcsolat beállítása az appsettings.json fájlban található.

A migrációk a Migrations mappában vannak.

Az adatbázis frissítéséhez az alábbi parancs használható:

dotnet ef database update

8. Tesztelés

Az API működését Swagger felületen és a Szallas_foglalasi_API.http fájlon keresztül is lehet tesztelni.

A tesztelések során ellenőriztük a lekérdezéseket, a szűréseket, a lapozást, az új adatok létrehozását, a módosításokat és a törléseket.

A HTTP-válaszkódok segítségével ellenőrizhető a műveletek eredménye. Például a 200 OK sikeres lekérdezést, a 201 Created sikeres létrehozást, a 204 No Content sikeres módosítást vagy törlést jelez.

A hibás kérések esetén az API megfelelő hibakódot és üzenetet ad vissza.