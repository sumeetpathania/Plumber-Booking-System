# Plumber Booking API

REST API for a self-employed plumber built with ASP.NET Core, EF Core, and SQLite.

## Run The API

```bash
cd PlumberBooking.API
dotnet run
```

Then open `http://localhost:5063/swagger` to test all endpoints.

No database setup needed — `plumber.db` is created automatically on first run.

## Endpoints

| Method | URL | Description |
|--------|-----|-------------|
| POST | /api/bookings | Create a booking |
| GET | /api/bookings | Get all bookings |
| GET | /api/bookings/{id} | Get one booking |

## Request Body

```json
{
  "clientName": "John Smith",
  "serviceDate": "2026-06-15"
}
```

## Business Rules

- No Sundays
- No past dates
- No duplicate dates — enforced in app logic and by a database unique index
- Date must be yyyy-MM-dd format

## Assumptions

- Single plumber, no auth required
- SQLite used for zero setup — swap connection string for SQL Server 
- EnsureCreated used instead of migrations