# Booking Management Service

## Overview

Booking Management Service is a full-stack application developed as part of a technical assessment. The project provides a simple yet extensible booking system that allows users to create, retrieve, and cancel bookings while ensuring that overlapping reservations for the same resource are prevented.

The solution follows a layered architecture and applies common software engineering practices such as Repository Pattern, Service Layer, DTOs, Global Exception Handling, and Unit Testing.

---

# Technology Stack

## Backend

- ASP.NET Core 8 Web API
- Entity Framework Core
- SQL Server
- Repository Pattern
- Service Layer
- xUnit
- Moq
- FluentAssertions

## Frontend

- React (Vite)
- Material UI
- Axios
- Day.js

---

# Architecture

The backend follows a layered architecture to separate responsibilities and improve maintainability.

```
Controller
      │
      ▼
 Service Layer
      │
      ▼
 Repository Layer
      │
      ▼
 SQL Server
```

Each layer has a single responsibility:

- **Controllers** handle HTTP requests and responses.
- **Services** contain business rules and validation.
- **Repositories** manage database operations.
- **Entity Framework Core** handles persistence.

---

# Features

The application supports the following operations:

- Create a booking
- Retrieve bookings for a specific resource
- Cancel an existing booking
- Prevent overlapping active bookings
- Record booking activities through an Audit Log
- Unit testing for the core business logic

---

# API Endpoints

### Create Booking

```
POST /api/Booking
```

Creates a new booking after validating the request and checking for overlapping reservations.

---

### Retrieve Bookings

```
GET /api/Booking/{resourceId}
```

Returns all active bookings for the specified resource.

Optional query parameters:

- `from`
- `to`

Example:

```
GET /api/Booking/Room-A?from=2026-07-04T08:00:00Z&to=2026-07-04T18:00:00Z
```

---

### Cancel Booking

```
PATCH /api/Booking/{bookingId}/cancel
```

Cancels an existing booking without deleting it from the database.

---

# Booking Validation

Before creating a booking, the service performs several validations:

- Resource ID is required.
- User ID is required.
- Start time must be before end time.
- Dates must be provided in UTC.
- Active bookings for the same resource must not overlap.

The overlap validation is implemented using the following rule:

```csharp
newBooking.StartDateTime < existingBooking.EndDateTime &&
newBooking.EndDateTime > existingBooking.StartDateTime
```

Cancelled bookings are excluded from overlap validation.

---

# Audit Log (Extension Task)

As an extension to the assignment, an Audit Log feature was implemented.

Every significant booking operation creates an audit record, allowing the system to maintain a history of booking activities.

Currently, the following actions are logged:

- Booking Created
- Booking Cancelled

Each log entry contains:

- Booking ID
- Action
- Timestamp

---

# Unit Testing

Unit tests were implemented for the Service Layer using xUnit, Moq, and FluentAssertions.

The following scenarios are covered:

- Successful booking creation
- Booking overlap detection
- Invalid booking request validation
- Retrieving bookings
- Successful booking cancellation
- Booking not found
- Already cancelled booking

---

# Running the Backend

Update the SQL Server connection string inside:

```
appsettings.json
```

Apply database migrations:

```bash
Update-Database
```

Run the application:

```bash
dotnet run
```

Swagger UI will be available at:

```
https://localhost:<port>/swagger
```

---

# Running the Frontend

Install dependencies:

```bash
npm install
```

Start the development server:

```bash
npm run dev
```

Update the backend API URL inside:

```
src/api/bookingApi.js
```

---

# Assumptions

The implementation is based on the following assumptions:

- All timestamps are stored in UTC.
- Only active bookings participate in overlap validation.
- Cancelled bookings remain stored for auditing purposes.
- Resource and User entities are managed by external systems; therefore, only their identifiers are stored.

---

# Future Improvements

Possible enhancements include:

- Authentication and Authorization
- Resource Management Module
- User Management Module
- Availability Search API
- Pagination and Filtering
- Docker Support
- Structured Logging
- API Versioning

---

# Project Structure

## Backend

```
Controllers/
Services/
Repository/
Models/
DTOs/
Middleware/
Exceptions/
Data/
```

## Frontend

```
src/
 ├── api/
 ├── components/
 ├── pages/
 ├── App.jsx
 └── main.jsx
```

---

# Design Decisions

Several design decisions were made to keep the solution clean and maintainable:

- Repository Pattern was used to isolate data access.
- Service Layer contains all business logic.
- DTOs prevent exposing domain entities directly.
- Global Exception Middleware centralizes error handling.
- Audit logging was implemented without affecting the core booking workflow.
- Cancel operations perform a soft cancellation by updating the booking status rather than deleting records.

---

# Author

**Mahmood Azzam**

Software Engineer