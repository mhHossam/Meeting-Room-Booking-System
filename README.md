# Digital Hub – Meeting Room Booking System

A full-stack **Meeting Room Booking System** built with **.NET 10**, **EF Core 10**, **SQLite**, **Angular 21**, and **Bootstrap 5**.

## Features

- **Rooms Dashboard (`/rooms`)**: View all meeting rooms with name, floor, and seating capacity.
- **Room Schedule (`/rooms/:id`)**: Browse bookings for any room and date, and cancel bookings with confirmation.
- **Create Booking (`/rooms/:id/book`)**: Reactive form with client-side validation and clear backend validation (`400`) and overlap conflict (`409`) errors.
- **Find Available Rooms (`/rooms/available`)**: Search for free rooms for a time slot and minimum capacity.
- **Business Rules**: Working hours (`08:00–20:00`), same-day constraint, max 4-hour duration, no past bookings, and no overlapping bookings in the same room (back-to-back allowed).

## Tech Stack & Structure

- **Backend**: ASP.NET Core Web API (.NET 10), EF Core 10, SQLite, FluentValidation, Swagger, xUnit — structured as a 3-tier solution (`API → BLL → DAL`).
- **Frontend**: Angular 21 (Standalone Components, Signals, Reactive Forms), Bootstrap 5, Bootstrap Icons.

```text
.
├── backend/
│   ├── Dockerfile
│   ├── MeetingRoomBooking.sln
│   ├── src/
│   │   ├── MeetingRoomBooking.API/   # Controllers, DI root, exception handler, Swagger, CORS
│   │   ├── MeetingRoomBooking.BLL/   # Services, DTOs (sealed records), validators, constants
│   │   └── MeetingRoomBooking.DAL/   # Entities (sealed), DbContext, migrations, repositories
│   └── tests/
│       └── MeetingRoomBooking.Tests/ # xUnit booking rule & overlap tests
├── frontend/
│   ├── Dockerfile
│   ├── nginx.conf
│   └── src/app/                      # core/, shared/, features/rooms/, features/bookings/
└── docker-compose.yml
```

## How to Run the Project

### Option 1: Run Locally

**1. Backend (.NET 10 SDK required)**
```bash
cd backend
dotnet restore
dotnet run --project src/MeetingRoomBooking.API/MeetingRoomBooking.API.csproj
```
- API: `https://localhost:7059` (and `http://localhost:5240`)
- Swagger UI: `https://localhost:7059/swagger`
- **Database**: SQLite (`meeting-room-booking.db`) is created, migrated, and seeded with 5 rooms automatically on startup—no external database server or manual scripts required.

**2. Frontend (Node.js 20+ / 24 LTS required)**
```bash
cd frontend
npm install
npm start
```
- Frontend: `http://localhost:4200`

**3. Unit Tests**
```bash
dotnet test backend/MeetingRoomBooking.sln
```

### Option 2: Run with Docker Compose

```bash
docker compose up --build
```
- Frontend: `http://localhost:4200`
- Backend API: `http://localhost:5240`
- SQLite data persists across restarts in the `meeting-room-booking-sqlite-data` Docker volume.

## API Endpoints

| Method | Endpoint | Description |
|---|---|---|
| `GET` | `/api/rooms` | Get all meeting rooms |
| `GET` | `/api/rooms/{id}/bookings?date=YYYY-MM-DD` | Get bookings for a room on a date |
| `GET` | `/api/rooms/available?startTime=...&endTime=...&minCapacity=5` | Find free rooms for a slot |
| `POST` | `/api/bookings` | Create a booking (`201`, `400`, `404`, `409`) |
| `DELETE` | `/api/bookings/{id}` | Cancel a booking (`204`, `404`) |

## Assumptions & Limitations

- **No Authentication**: User identity (`bookedBy`) is entered on the booking form as specified in the assessment.

## What I Would Change or Add With More Time

- **Rate Limiting**: Add ASP.NET Core `AddRateLimiter` (`429 Too Many Requests`) on booking creation and availability search endpoints to protect against abuse.
- **Idempotency Keys**: Support an `Idempotency-Key` header on `POST /api/bookings` so network retries or double-clicks safely return the original `201 Created` booking instead of failing with `409 Conflict`.
- **Authentication & Authorization**: Integrate JWT / Microsoft Entra ID to derive `bookedBy` from the signed-in user and restrict cancellations to the creator or an admin.
- **Soft Deletes & Audit Trail**: Store `IsCancelled`, `CancelledAt`, and `CancelledBy` instead of hard-deleting bookings so utilization metrics and history are preserved.
- **Caching & Health Checks**: Cache `GET /api/rooms` with `OutputCache` and expose a `/health` endpoint for container readiness probes.
- **API Versioning**: Introduce URL or header-based API versioning (e.g., `/api/v1/...`) using `Asp.Versioning.Http` so contract changes can evolve safely without breaking existing clients.