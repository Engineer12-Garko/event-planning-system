# Requirements and scope

These requirements are inferred from the current implementation. They describe the features visible in the source and are not a substitute for an instructor-approved specification. Reconcile this document with the assignment brief before submission.

## Purpose

The system supports event organizers in managing events, registering participants, recording attendance, and preparing participant lists.

## Functional requirements

| ID | Requirement | Acceptance criteria |
|---|---|---|
| FR-01 | Show a dashboard. | Display totals for events, participants, registrations, and checked-in registrations, plus an event overview with date, venue, capacity, registration count, attendance count, and status. |
| FR-02 | Manage events. | Create, search by name or venue, update, and delete events. Require a name, venue, and capacity of at least one; reject past dates for new events and capacity below the existing registration count. Deleting an event also deletes its registrations. |
| FR-03 | Register participants. | Allow registration only for events that have not passed. Require a full name of at least two characters and a valid email; phone is optional. Reject duplicate registration for the same event and registration when capacity is full. Reuse participants with an existing email address. |
| FR-04 | Cancel registrations. | Allow cancellation of an existing registration only if the participant has not checked in. |
| FR-05 | Track attendance. | Show registrations for a selected event, support check-in by registered email or selected row, allow undoing an incorrect check-in, and display registered, present, absent, and attendance-rate statistics. Future events cannot be checked in. |
| FR-06 | Produce participant lists. | Generate an event list filtered to all registered participants, present participants, or absent participants. Show registration and check-in details where applicable. |
| FR-07 | Export and print lists. | Export a generated list to CSV and provide print preview/printing. |
| FR-08 | Persist application data. | Store events, participants, and registrations in XML files under the application's `Data` directory. |

## Quality and platform constraints

- The interface uses Windows Forms and is therefore intended for Windows.
- The repository does not specify a target .NET version.
- The source persists data in local XML files; it does not currently show a database, user authentication, or a network service.
- The repository currently lacks a `.sln`, `.csproj`, and `Program.cs`, so packaging and execution are not yet verifiable.

## Out of scope / not established

The source does not establish requirements for user accounts, role-based access, online registration, payment processing, email notifications, concurrent multi-user operation, or cloud backup. Do not treat these as implemented features without adding and testing them.
