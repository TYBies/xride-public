# xride | Booking lifecycle

xride is a ride-booking project in development. The intended business model is a subscription rather than a commission per trip. This public snapshot contains the C# booking rules and their tests, not the full application. It has no live dispatch, payment processing or subscription billing.

## What the code does

A trip moves from request to acceptance, pickup, start, destination arrival and completion. For example, a driver cannot complete a trip before recording arrival at the destination. An invalid command must leave the trip, its timestamp and its fare unchanged. The fare in the tests is a fixture, not a quoted commercial rate.

- [Trip rules](src/Xride.Domain/Booking/Trip.cs)
- [Lifecycle tests](tests/Xride.UnitTests/TripTests.cs)
- [Example ICM task brief](work/01-booking-rules/CONTEXT.md): what a coding agent should read, what to produce and what a person checks.

## Run the tests

With the .NET 10 SDK installed, run from the repository root:

```sh
dotnet test tests/Xride.UnitTests/Xride.UnitTests.csproj
```

No database, credentials or external service is required to exercise the booking rules. The first restore needs access to NuGet unless the packages are already cached.
