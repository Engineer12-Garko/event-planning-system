# User guide

This guide describes the workflows implemented by the forms. The application cannot be launched from the current repository until a Windows Forms project file and startup entry point are added.

## Dashboard

The dashboard displays counts for events, participants, registrations, and check-ins, plus an event overview. Use the menu buttons to open event management, registration, attendance, or participant lists. Closing the application saves data through `DataStore.Save()`.

## Manage events

1. Open **Manage Events**.
2. Enter the event name, venue, date/time, capacity, and optional description.
3. Select **Add**. The form reports validation errors, including missing name/venue, capacity below one, duplicate event name on the same day, or a past date for a new event.
4. To find an event, type part of its name or venue into the search field.
5. Select an event row to load its details, then choose **Update** to save changes or **Delete** to remove it. Deleting an event also deletes its registrations after confirmation.
6. Use **Clear** to reset the event form.

## Register participants

1. Open **Register Participants** and choose an upcoming event.
2. Enter the participant's full name and email. Phone is optional.
3. Select **Register**. The system rejects invalid details, duplicate registration for that event, past events, and events at capacity.
4. The list shows registrations for the selected event and the remaining capacity.
5. To cancel a registration, select its row and choose **Cancel Selected Registration**. A registration cannot be cancelled after check-in.

## Track attendance

1. Open **Track Attendance** and select an event. Today's event is selected by default when one exists.
2. To check someone in by email, enter the same email used for registration and select **Check In**.
3. Alternatively, select a registration and use the present/absent controls. Double-clicking a row toggles its attendance state.
4. The screen displays registered, present, absent, and attendance-rate totals. A future event cannot be checked in.

## Generate participant lists

1. Open **Participant Lists**, select an event, and choose **All registered**, **Present only**, or **Absent / not checked in**.
2. Select **Generate** to populate the list and summary.
3. Select **Export CSV** and choose a destination to save the generated rows as a CSV file.
4. Select **Print** to preview and print the list.

## Data files

The application stores its XML data files under `Data` next to the executable. Back up that folder before manually changing or removing data files. When `events.xml` is absent, the current data-store code seeds sample records.
