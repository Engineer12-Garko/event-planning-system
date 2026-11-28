# Test plan

These are proposed functional tests based on the current source. They have **not been executed** because the repository does not include a `.sln`, `.csproj`, or application entry point. Record actual results and evidence after the application can be built and run.

## Preconditions

- Add a Windows Forms project configuration and startup entry point that includes all source files.
- Ensure startup loads the data store before opening forms.
- Use a disposable test data directory; do not run destructive tests against real user data.

## Test cases

| ID | Area | Test | Expected result | Status |
|---|---|---|---|---|
| TC-01 | Startup/data | Start with no XML files and load the data store. | Lists load and sample data is seeded; XML files are written when saved. | Not run |
| TC-02 | Events | Add an event with valid name, venue, future date, and positive capacity. | Event is created and appears in search and dashboard. | Not run |
| TC-03 | Events | Attempt to add an event with a blank name, blank venue, capacity below one, or past date. | The relevant validation message is shown and the event is not added. | Not run |
| TC-04 | Events | Search by a partial event name and by a partial venue. | Matching events are shown, ordered by date. | Not run |
| TC-05 | Events | Lower event capacity below its existing registration count. | Update is rejected. | Not run |
| TC-06 | Events | Delete an event that has registrations and confirm. | Event and its registrations are removed. | Not run |
| TC-07 | Registration | Register a new participant for an upcoming event with valid details. | Participant and registration are created; capacity and dashboard totals update. | Not run |
| TC-08 | Registration | Register the same email for the same event twice. | Second registration is rejected as a duplicate. | Not run |
| TC-09 | Registration | Register the same participant for a different upcoming event. | A new registration is created, reusing the participant record. | Not run |
| TC-10 | Registration | Attempt registration for a past event or full event. | Registration is rejected with a clear message. | Not run |
| TC-11 | Registration | Cancel an unchecked-in registration, then attempt to cancel a checked-in registration. | First cancellation succeeds; second is rejected. | Not run |
| TC-12 | Attendance | Check in using the registered email on or after the event date. | Registration is marked present and check-in time is recorded. | Not run |
| TC-13 | Attendance | Check in for a future event, use an unknown email, and check in someone twice. | Each invalid action is rejected with an appropriate message. | Not run |
| TC-14 | Attendance | Undo a check-in. | Attended is reset and check-in time is cleared; summary is recalculated. | Not run |
| TC-15 | Reports | Generate all, present-only, and absent-only lists. | Each list contains only the expected registrations and summary counts. | Not run |
| TC-16 | Reports | Export a list containing commas, quotes, and line breaks in participant fields. | CSV is saved with values escaped correctly and opens with the intended field boundaries. | Not run |
| TC-17 | Reports | Preview and print a list long enough to span multiple pages. | All rows print across pages without omissions. | Not run |
| TC-18 | Persistence | Save changes, close, and reload the data store. | Events, participants, registrations, and check-in state persist. | Not run |
| TC-19 | Phone validation | Submit a phone value containing only spaces/hyphens, then valid digits with separators. | Separator-only input should be rejected; a valid phone should be accepted. Current implementation may incorrectly accept separator-only input because its regex counts separators toward the minimum. | Known concern; not run |

## Result recording

For each test, record the execution date, build/runtime version, test data, actual result, pass/fail status, and a screenshot or log where useful. Do not mark a test as passed until it has been run against the built application.
