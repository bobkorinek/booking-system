# Festool Reservation System

Reservation API for rooms and reservations.

## Stack

- .NET 9
- ASP.NET Core Web API
- Entity Framework Core
- SQLite

## Run without Docker

1. Restore packages:

```bash
dotnet restore
```

2. Run the API:

```bash
dotnet run --project FestoolBookingSystem/FestoolBookingSystem.csproj --launch-profile http
```

3. Open:

```text
http://localhost:5074
```

## Run with Docker

1. Build the image:

```bash
docker build -t festool-booking -f FestoolBookingSystem/Dockerfile .
```

2. Run the container:

```bash
docker run --rm -p 8080:8080 -p 8081:8081 festool-booking
```

3. Open the app on the mapped port.

## API

List of routes. For more detailed description, visit `/openapi/v1.json` route while running the app.

| Method | Route | Description |
| --- | --- | --- |
| `GET` | `/rooms` | Retrieves a list of available rooms. |
| `POST` | `/rooms` | Adds a new room to the system. |
| `GET` | `/rooms/{id}` | Retrieves details of a specific room by its UUID. |
| `GET` | `/rooms/{roomId}/reservations` | Retrieves all active reservations for a specific room. |
| `GET` | `/reservations` | Retrieves a list of all current reservations. |
| `POST` | `/reservations` | Books a room for a specific time window. |
| `GET` | `/reservations/{id}` | Retrieves details of a specific reservation by its UUID. |

## Architecture

The project uses simple onion/hexagonal architecture with some DDD patterns:

- `Presentation` handles HTTP requests and responses.
  - Can depend only on `Application` layer.
  - Translates errors into appropriate HTTP status codes.
  - This layers returns its own DTOs instead of passing `Application` DTOs for preventing breaking the API scheme.
- `Application` uses `Domain` layer to execute required operations.
  - To seperate domain form other layers, this layer must map returned data into DTO.
  - Depends only on `Domain` layer. 
- `Domain` contains the business logic.
  - Main goal of this layer is to represent the model of the targeted domain.
  - Main transactional unit is aggregate root made of single entity with the possibility of containing other child entities.
  - Aggregate roots might reference other ones only by their identity to keep their transactional boundery.
  - For modelling objects without identity, value objects might be used (i.e. `Location`, `Equipment`...); each instance is not defined by their identity but rather by their values.
  - For persisting and retriving aggregate roots, repository pattern is used.
  - This layer is at the core of the code and can't depend on any other layer.
  - Each aggregate root has their identity defined with strongly typed identity classes.
- `Infrastructure` contains database access and EF Core code.
  - Porpose of ths layer is to "connect" the code with outside world (databases, filesystem).
  - For now, only EntityFramework implemenations are located here.
  - Domain services requiring infrastructure logic can be implemented here (for example EF repositories).
- `Common` contains cross-curring logic accross all layers.

## Notes

- SQLite was chosen for simplicity, but could be replaced with pretty much any database.
- This projects experiments with result pattern instead of using classical exceptions for error handling.

## Possible improvements

- Splitting EF mapping configurations into standalone classes and remove duplicate mapping.
- Better strongly types identifiers (maybe generators?).
- Better error reporting (adding message + locales).
- Changing DB related operations to `async`.
- Adding integration tests.
- Improving data querying: everything not goes through domain layer with entity tracking. This might not sacle well for more complex queries.
