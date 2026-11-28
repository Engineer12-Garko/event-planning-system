# System design

This design describes the current source layout and data flow. It is not a deployment design; the repository does not yet include a solution/project file or startup entry point.

## Architecture

The application is organized as a Windows Forms desktop UI, static service classes for business rules, and a shared in-memory data store persisted to XML.

```text
MainForm (dashboard)
  ├─ EventForm ─────────────── EventService ──┐
  ├─ RegistrationForm ─ RegistrationService ─┤
  ├─ AttendanceForm ──── AttendanceService ──┤
  └─ ReportForm ─────────── ReportService ────┤
                                              v
                                      DataStore (lists)
                                              |
                                      XML files in Data/
```

All components use the `EventRegistrationSystem` namespace. The forms invoke service methods; services read or update the shared `DataStore` lists and call `DataStore.Save()` after changes.

## Main components

| Component | Responsibility |
|---|---|
| `MainForm` | Shows system totals and event overview; opens the event, registration, attendance, and report screens. |
| `EventForm` / `EventService` | Event CRUD, search, and event validation. |
| `RegistrationForm` / `RegistrationService` | Participant registration, capacity and duplicate checks, cancellation, and joined registration rows for grids. |
| `AttendanceForm` / `AttendanceService` | Check-in by email or registration, undo check-in, and calculate attendance totals. |
| `ReportForm` / `ReportService` | Filter lists, prepare CSV output, and prepare printable rows. |
| `DataStore` | Holds event, participant, and registration lists; loads and saves those lists as XML. |

## Data model

```text
Event 1 ───── * Registration * ───── 1 Participant
```

- **Event**: `Id`, `Name`, `Venue`, `Date`, `Capacity`, and `Description`.
- **Participant**: `Id`, `FullName`, `Email`, and `Phone`.
- **Registration**: `Id`, `EventId`, `ParticipantId`, `RegisteredOn`, `Attended`, and optional `CheckInTime`.
- **RegistrationRow**: display projection combining a registration with participant details; used by attendance and registration grids.

A participant can have registrations for multiple events. Registration records link participants and events and also contain attendance state.

## Persistence

`DataStore` serializes three lists to `Data/events.xml`, `Data/participants.xml`, and `Data/registrations.xml`, with `Data` located under `AppDomain.CurrentDomain.BaseDirectory`. Its `Load()` method seeds sample data when `events.xml` does not exist. The startup code that should call `DataStore.Load()` is not present in the repository yet.

## Design limitations to address

- There is no checked-in project configuration or startup entry point, so the complete application cannot currently be built or launched from this repository alone.
- Persistence is local XML and has no demonstrated transaction, concurrent-writer, or backup mechanism.
- The registration phone pattern currently counts spaces and hyphens toward its minimum length, so separator-only values can pass validation; see the registration test cases in [`test-plan.md`](test-plan.md).
