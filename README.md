# WebAppApi – Campus / Building / Floor / Room API

An ASP.NET Core 8 Web API for managing the physical layout of a university: **Campus → Building → Floor → Room**.
It exposes CRUD endpoints for **Buildings**, **Floors** and **Rooms**, with business rules enforced in the controllers.

**Assignment 2 – CRUD Operations**, BBU.

---

## Tech stack

| Area | Technology |
|------|------------|
| Framework | .NET 8 (`net8.0`, ASP.NET Core Web API with controllers) |
| Database access | Entity Framework Core 8 (8.0.13) + SQL Server |
| API docs | Swashbuckle.AspNetCore 6.6.2 (Swagger UI) |
| Authentication | ASP.NET Core Identity (`Identity.EntityFrameworkCore` 8.0.13) + JWT Bearer (`JwtBearer` 8.0.13) |
| Shared code | `AcademicAttendance.Shared.dll` (teacher's library: base entity, DbContext base, Identity, JWT, Swagger setup) |

---

## Project structure

```text
WebAppApi/
├── Controllers/
│   ├── BuildingsController.cs   # CRUD for buildings
│   ├── FloorsController.cs      # CRUD for floors (+ ?buildingId= filter)
│   └── RoomsController.cs       # CRUD for rooms
├── Data/
│   ├── AppDbContext.cs          # DbContext: Campuses, Buildings, Floors, RoomTypes, Rooms
│   └── DataSeeder.cs            # Seeds 2 campuses and 2 room types on startup
├── Models/
│   ├── Entities.cs              # Campus, Building, Floor, RoomType, Room
│   ├── BuildingModels.cs        # BuildingDto + BuildingRequest
│   ├── FloorModels.cs           # FloorDto + FloorRequest
│   └── RoomModels.cs            # RoomDto + RoomRequest
├── Migrations/                  # EF Core migration (AddCampusBuildingFloorRoom)
├── Shared/
│   └── AcademicAttendance.Shared.dll   # Teacher's shared library (referenced in the .csproj)
├── Properties/
│   └── launchSettings.json      # Run profiles (http -> http://localhost:5231)
├── docs/
│   └── images/                  # Swagger screenshots used in this README
├── Program.cs                   # App startup and service registration
├── appsettings.json             # Connection string and JWT settings
├── appsettings.Development.json # Development logging settings
├── global.json                  # Pins the .NET SDK (8.0.x)
├── WebAppApi.csproj             # Project file and package references
├── WebAppApi.sln                # Solution file
└── WebAppApi.http               # Template HTTP request file (its sample request does not match any endpoint)
```

---

## Data model

Five tables: `Campuses`, `Buildings`, `Floors`, `RoomTypes`, `Rooms`.

Every table also has the columns from the shared `BaseEntity`: `Id` (bigint, identity), `CreatedAt`, `CreatedBy`, `UpdatedAt`, `UpdatedBy` and `Active`.

| Table | Own columns | Links to |
|-------|-------------|----------|
| **Campus** | `Code`, `Name`, `Address`, `Note` | – |
| **Building** | `CampusId`, `Code`, `Name`, `Note` | Campus (by `CampusId`) |
| **Floor** | `BuildingId`, `Code`, `Name`, `Note` | Building (by `BuildingId`) |
| **RoomType** | `Code`, `Name` | – |
| **Room** | `FloorId`, `RoomTypeId`, `Code`, `Name`, `Capacity`, `Note` | Floor (by `FloorId`), RoomType (by `RoomTypeId`) |

```text
Campus 1──* Building 1──* Floor 1──* Room *──1 RoomType
```

**Important:** the tables are linked **by Id only**. There are no navigation properties and no foreign key constraints in the database. Because of this, the rules (parent must exist, no duplicate codes, no deleting a parent that still has children) are enforced **in the controller code**, not by SQL Server.

The API returns DTOs that include readable names, for example `campusName` on a building, `buildingName` on a floor, and `floorName`, `buildingName`, `roomTypeName` on a room. These are built with LINQ joins.

---

## Prerequisites and setup

### Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- Docker (for SQL Server)
- The EF Core CLI tool: `dotnet tool install --global dotnet-ef`
- The teacher's `AcademicAttendance.Shared.dll`

### 1. Start SQL Server in Docker (port 1401)

```bash
docker run -e "ACCEPT_EULA=Y" -e "MSSQL_SA_PASSWORD=YOUR_SA_PASSWORD" \
  -p 1401:1433 --name sqlserver -d mcr.microsoft.com/mssql/server:2019-latest
```

Choose your own strong `sa` password and use the same one in the connection string below.

### 2. Configure the connection string and JWT key

Edit `appsettings.json` (or better, keep real values out of Git, see [Notes](#notes)):

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost,1401;Database=WebAppApiDb;User Id=sa;Password=YOUR_SA_PASSWORD;TrustServerCertificate=True"
  },
  "Jwt": {
    "Key": "YOUR_JWT_KEY",
    "Issuer": "web-app-api",
    "Audience": "web-app-client",
    "AccessTokenMinutes": 15,
    "RefreshTokenDays": 7
  }
}
```

### 3. Add the shared DLL

Copy the teacher's `AcademicAttendance.Shared.dll` into the `Shared/` folder, so the path is:

```text
Shared/AcademicAttendance.Shared.dll
```

The `.csproj` references it from this path (`<HintPath>Shared\AcademicAttendance.Shared.dll</HintPath>`). Skip this step if the file is already there.

### 4. Create the database

```bash
dotnet ef database update
```

This applies the `AddCampusBuildingFloorRoom` migration. It creates the five campus tables and the Identity tables (`User`, `Role`, `UserRole`, `RefreshToken`, and others).

### 5. Run the API

```bash
dotnet run
```

Open Swagger at **http://localhost:5231/swagger**.

![Swagger overview](docs/images/01-swagger-overview.png)

*The Swagger UI at `/swagger`. The Auth endpoints come from the shared DLL.*

---

## API endpoints

Base URL: `http://localhost:5231`. All bodies are JSON.

### Buildings – `/api/buildings`

| Method | Route | Description | Success | Errors |
|--------|-------|-------------|---------|--------|
| GET | `/api/buildings` | List all buildings (ordered by Id) | 200 | – |
| GET | `/api/buildings/{id}` | Get one building | 200 | 404 |
| POST | `/api/buildings` | Create a building | 201 | 400, 409 |
| PUT | `/api/buildings/{id}` | Update a building | 200 | 400, 404, 409 |
| DELETE | `/api/buildings/{id}` | Delete a building | 204 | 404, 409 |

### Floors – `/api/floors`

| Method | Route | Description | Success | Errors |
|--------|-------|-------------|---------|--------|
| GET | `/api/floors` | List all floors. Optional filter: `/api/floors?buildingId=1` returns only the floors of that building | 200 | – |
| GET | `/api/floors/{id}` | Get one floor | 200 | 404 |
| POST | `/api/floors` | Create a floor | 201 | 400, 409 |
| PUT | `/api/floors/{id}` | Update a floor | 200 | 400, 404, 409 |
| DELETE | `/api/floors/{id}` | Delete a floor | 204 | 404, 409 |

### Rooms – `/api/rooms`

| Method | Route | Description | Success | Errors |
|--------|-------|-------------|---------|--------|
| GET | `/api/rooms` | List all rooms (ordered by Id) | 200 | – |
| GET | `/api/rooms/{id}` | Get one room | 200 | 404 |
| POST | `/api/rooms` | Create a room | 201 | 400, 409 |
| PUT | `/api/rooms/{id}` | Update a room | 200 | 400, 404, 409 |
| DELETE | `/api/rooms/{id}` | Delete a room | 204 | 404 |

Notes:

- A successful `POST` returns `201 Created` with a `Location` header pointing to the new resource.
- `{id}` is a `long`.
- Only `/api/floors` has a query filter (`buildingId`). Buildings and Rooms have none.
- There are no Campus or RoomType endpoints. Those two tables are filled by the seeder.

### Request bodies

| Resource | Fields |
|----------|--------|
| Building | `campusId`, `code`, `name`, `note` |
| Floor | `buildingId`, `code`, `name`, `note` |
| Room | `floorId`, `roomTypeId`, `code`, `name`, `capacity`, `note` |

`code` and `name` are required. `note` is optional.

---

## Business rules

| Rule | Where | Result when broken |
|------|-------|--------------------|
| The **campus must exist** when creating or updating a building | Buildings | 400 |
| The **building must exist** when creating or updating a floor | Floors | 400 |
| The **floor and the room type must exist** when creating or updating a room | Rooms | 400 |
| **Unique code** per parent: building code per campus, floor code per building, room code per floor | Create and update | 409 |
| **Capacity must be greater than 0** (`"Capacity must be greater than 0."`) | Rooms | 400 |
| `code` and `name` are required. Parent Ids must be 1 or greater. Field lengths are limited | All | 400 |
| **Cannot delete a building** that still has floors | `DELETE /api/buildings/{id}` | 409 |
| **Cannot delete a floor** that still has rooms | `DELETE /api/floors/{id}` | 409 |
| A room can be deleted freely (no extra check) | `DELETE /api/rooms/{id}` | 204 |
| `UpdatedAt` is set to the current UTC time on every update | PUT | – |

Other behaviour: `code` and `name` are trimmed before saving, and new records are created with `Active = true`. When updating, the record itself is ignored by the duplicate-code check.

Delete order for a full cleanup: **rooms → floors → buildings**.

---

## Status codes used

| Code | Meaning | Used for |
|------|---------|----------|
| **200 OK** | Success | GET (list and by id) and PUT |
| **201 Created** | Resource created | POST |
| **204 No Content** | Deleted | DELETE |
| **400 Bad Request** | Invalid input or a parent record that does not exist | Validation errors, campus, building, floor or room type not found |
| **404 Not Found** | Record not found | GET, PUT and DELETE by id |
| **409 Conflict** | Business rule conflict | Duplicate code, deleting a parent that still has children |

Errors are returned as `application/problem+json` (ProblemDetails), with `title`, `status` and `detail`.

---

## Swagger test sequence (7 steps)

Run these in order on a fresh database. The Ids below (`1`) assume the first record created in each table. The seed data gives Campus `1` = Main Campus and Room type `1` = Lecture Room.

### Step 1 – Create a building → `201`

`POST /api/buildings`

```json
{
  "campusId": 1,
  "code": "A",
  "name": "Building A",
  "note": ""
}
```

![Create building 201](docs/images/02-create-building-201.png)

*POST /api/buildings returns 201 and the new building, including `campusName`.*

### Step 2 – Create a floor → `201`

`POST /api/floors`

```json
{
  "buildingId": 1,
  "code": "F1",
  "name": "Floor 1",
  "note": ""
}
```

![Create floor 201](docs/images/03-create-floor-201.png)

*POST /api/floors returns 201 and the new floor, including `buildingName`.*

### Step 3 – Create a room, then list rooms → `201`, `200`

`POST /api/rooms`

```json
{
  "floorId": 1,
  "roomTypeId": 1,
  "code": "A101",
  "name": "Room A101",
  "capacity": 40,
  "note": ""
}
```

![Create room 201](docs/images/04-create-room-201.png)

*POST /api/rooms returns 201 with the floor, building and room type names filled in.*

Then call `GET /api/rooms` and expect `200`.

![Get rooms 200](docs/images/05-get-rooms-200.png)

*GET /api/rooms returns 200 with the room list. This screenshot was taken after the update in step 5, so it shows `capacity` 50. If you run the steps in order, you will see 40 here.*

### Step 4 – Duplicate floor code → `409`

`POST /api/floors` with the same `buildingId` and `code` as step 2:

```json
{
  "buildingId": 1,
  "code": "F1",
  "name": "Floor 1 duplicate",
  "note": ""
}
```

![Duplicate floor 409](docs/images/06-duplicate-floor-409.png)

*409 Conflict: "Floor code 'F1' already exists in this building."*

### Step 5 – Update a room, then request a missing room → `200`, `404`

`PUT /api/rooms/1`

```json
{
  "floorId": 1,
  "roomTypeId": 1,
  "code": "A101",
  "name": "Room A101",
  "capacity": 50,
  "note": ""
}
```

![Update room 200](docs/images/07-update-room-200.png)

*PUT /api/rooms/1 returns 200 with the updated capacity of 50.*

Then call `GET /api/rooms/999` and expect `404`.

![Room 999 404](docs/images/08-room-999-404.png)

*GET /api/rooms/999 returns 404 Not Found because the room does not exist.*

### Step 6 – Delete a building that still has floors → `409`

`DELETE /api/buildings/1`

![Delete building with floors 409](docs/images/09-delete-building-with-floors-409.png)

*409 Conflict: "This building still has floors. Delete the floors first."*

### Step 7 – Delete in the correct order → `204`, `204`, `204`

1. `DELETE /api/rooms/1`

   ![Delete room 204](docs/images/10-delete-room-204.png)

   *DELETE /api/rooms/1 returns 204 No Content.*

2. `DELETE /api/floors/1`

   ![Delete floor 204](docs/images/11-delete-floor-204.png)

   *DELETE /api/floors/1 returns 204 No Content once the floor has no rooms.*

3. `DELETE /api/buildings/1`

   ![Delete building 204](docs/images/12-delete-building-204.png)

   *DELETE /api/buildings/1 returns 204 No Content once the building has no floors.*

---

## Notes

- **Seed data.** On startup, if the tables are empty, the app inserts:
  - 2 campuses: `MAIN` – Main Campus (Phnom Penh) and `BTB` – Battambang Campus (Battambang)
  - 2 room types: `LEC` – Lecture Room and `LAB` – Computer Lab
- **Auth and Roles endpoints come from the teacher's shared DLL.** `AuthController` and `RolesController` live in `AcademicAttendance.Shared.dll`. `Program.cs` adds them with `AddApplicationPart`. They are not part of this assignment's code. The Swagger title ("Academic Attendance API"), Identity setup, JWT setup and the global exception handler also come from that DLL.
- **No login needed for this assignment's endpoints.** The Buildings, Floors and Rooms controllers have no `[Authorize]` attribute, so you can call them from Swagger without a token.
- **Do not commit real passwords.** `appsettings.json` holds the SQL Server `sa` password and the JWT signing key. Replace them with placeholders (`YOUR_SA_PASSWORD`, `YOUR_JWT_KEY`) before you push or upload the project. For real use, keep the secrets outside Git, for example with .NET user secrets or environment variables.
