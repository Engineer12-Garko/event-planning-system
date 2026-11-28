# Event Registration System

A Windows desktop application for managing events, registering participants, tracking attendance, and preparing participant lists. The interface is implemented with Windows Forms in the `EventRegistrationSystem` namespace.

## Features

- View event, participant, registration, and check-in totals on the dashboard.
- Create, search, update, and delete events.
- Register participants for upcoming events, with capacity and duplicate-registration checks.
- Check participants in by email or by selecting their registration; view attendance statistics.
- Filter participant lists by everyone registered, present, or absent; export CSV files and print lists.
- Persist events, participants, and registrations as XML files.

## Repository layout

- `EventRegistrationSystem/EventRegistrationSystem/Member1_EventManagement/` — dashboard, event screens, event model, and XML data store.
- `EventRegistrationSystem/EventRegistrationSystem/Member2_ParticipantRegistration/` — participant and registration models, registration screen, and registration logic.
- `EventRegistrationSystem/EventRegistrationSystem/Member3_AttendanceAndReports/` — attendance and participant-list screens and logic.
- [`docs/requirements.md`](docs/requirements.md) — implemented requirements and acceptance criteria.
- [`docs/design.md`](docs/design.md) — architecture and data model.
- [`docs/user-guide.md`](docs/user-guide.md) — user workflows.
- [`docs/test-plan.md`](docs/test-plan.md) — test cases and execution status.

## Build and run status

The repository currently contains C# source files only. It does not include a Visual Studio solution (`.sln`), project file (`.csproj`), or application entry point (`Program.cs`). Therefore, build and run steps cannot be provided or verified yet. Add the Windows Forms project configuration and startup code before attempting to build or run the application.

The project targets Windows Forms APIs, so it must be built and run on Windows with a compatible .NET SDK/runtime. The exact .NET version is not specified in the repository.

## Data storage

`DataStore` reads and writes `events.xml`, `participants.xml`, and `registrations.xml` in a `Data` directory under the application's base directory. The source seeds demonstration data when `events.xml` is absent. Back up the `Data` directory before replacing or deleting it.

## Documentation notes

The requirements and workflows in `docs/` are derived from the current source code, not from an assignment brief. Confirm them against the official project rubric before submission. Test cases are proposed; they are not reported as executed.
