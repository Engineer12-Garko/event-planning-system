using System;
using System.Linq;

namespace EventRegistrationSystem
{
    // ============================================================
    //  MEMBER 3 - Attendance business logic
    //  Checks people in on the event day and works out statistics.
    // ============================================================
    public static class AttendanceService
    {
        public static int AttendedCount(int eventId)
        {
            return DataStore.Registrations.Count(r => r.EventId == eventId && r.Attended);
        }

        // Marks one registration as present.
        public static bool TryCheckIn(int registrationId, out string message)
        {
            Registration registration = DataStore.Registrations.FirstOrDefault(r => r.Id == registrationId);
            if (registration == null) { message = "Registration not found."; return false; }

            Event ev = EventService.GetById(registration.EventId);
            if (ev != null && ev.Date.Date > DateTime.Today)
            {
                message = "Check-in opens on the day of the event (" + ev.Date.ToString("dd/MM/yyyy") + ").";
                return false;
            }
            if (registration.Attended) { message = "This person is already checked in."; return false; }

            registration.Attended = true;
            registration.CheckInTime = DateTime.Now;
            DataStore.Save();
            message = "Checked in at " + registration.CheckInTime.Value.ToString("HH:mm") + ".";
            return true;
        }

        // Quick check-in: type the email address the person registered with.
        public static bool TryCheckInByEmail(int eventId, string email, out string message)
        {
            Participant participant = RegistrationService.FindParticipantByEmail(email);
            Registration registration = participant == null
                ? null
                : DataStore.Registrations.FirstOrDefault(r => r.EventId == eventId && r.ParticipantId == participant.Id);

            if (registration == null)
            {
                message = "No registration found for \"" + (email ?? "").Trim() + "\" at this event.";
                return false;
            }

            bool ok = TryCheckIn(registration.Id, out message);
            if (ok) message = participant.FullName + " " + message.Substring(0, 1).ToLower() + message.Substring(1);
            return ok;
        }

        // Undo a check-in that was made by mistake.
        public static bool TryMarkAbsent(int registrationId, out string message)
        {
            Registration registration = DataStore.Registrations.FirstOrDefault(r => r.Id == registrationId);
            if (registration == null) { message = "Registration not found."; return false; }
            if (!registration.Attended) { message = "This person is not checked in."; return false; }

            registration.Attended = false;
            registration.CheckInTime = null;
            DataStore.Save();
            message = "Check-in removed.";
            return true;
        }

        public static AttendanceSummary GetSummary(int eventId)
        {
            int registered = EventService.RegisteredCount(eventId);
            int present = AttendedCount(eventId);
            return new AttendanceSummary
            {
                Registered = registered,
                Present = present,
                Absent = registered - present,
                RatePercent = registered == 0 ? 0 : Math.Round(present * 100.0 / registered, 1)
            };
        }
    }

    // Numbers shown in the attendance statistics box.
    public class AttendanceSummary
    {
        public int Registered { get; set; }
        public int Present { get; set; }
        public int Absent { get; set; }
        public double RatePercent { get; set; }
    }
}
