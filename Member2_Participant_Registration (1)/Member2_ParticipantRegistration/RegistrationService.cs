using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace EventRegistrationSystem
{
    // ============================================================
    //  MEMBER 2 - Registration business logic
    //  Validates participant details and applies the registration
    //  rules: no duplicates, no full events, no past events.
    // ============================================================
    public static class RegistrationService
    {
        private static readonly Regex EmailPattern = new Regex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$");
        private static readonly Regex PhonePattern = new Regex(@"^\+?[0-9 \-]{7,15}$");

        public static bool IsValidEmail(string email)
        {
            return !string.IsNullOrWhiteSpace(email) && EmailPattern.IsMatch(email.Trim());
        }

        public static Participant FindParticipantByEmail(string email)
        {
            email = (email ?? "").Trim();
            return DataStore.Participants.FirstOrDefault(p => p.Email.Equals(email, StringComparison.OrdinalIgnoreCase));
        }

        public static int SpotsLeft(int eventId)
        {
            Event ev = EventService.GetById(eventId);
            if (ev == null) return 0;
            return Math.Max(0, ev.Capacity - EventService.RegisteredCount(eventId));
        }

        // Registers a person for an event.
        // Returns true on success. "message" explains the result either way.
        public static bool TryRegister(int eventId, string fullName, string email, string phone, out string message)
        {
            fullName = (fullName ?? "").Trim();
            email = (email ?? "").Trim().ToLowerInvariant();
            phone = (phone ?? "").Trim();

            // 1. Check the input.
            Event ev = EventService.GetById(eventId);
            if (ev == null) { message = "Please select an event."; return false; }
            if (fullName.Length < 2) { message = "Please enter the participant's full name."; return false; }
            if (!IsValidEmail(email)) { message = "Please enter a valid email address (e.g. name@example.com)."; return false; }
            if (phone.Length > 0 && !PhonePattern.IsMatch(phone)) { message = "The phone number should contain 7 to 15 digits."; return false; }

            // 2. Check the business rules.
            if (ev.IsPast) { message = "Registration is closed: this event has already taken place."; return false; }

            Participant participant = FindParticipantByEmail(email);
            if (participant != null && DataStore.Registrations.Any(r => r.EventId == eventId && r.ParticipantId == participant.Id))
            {
                message = participant.FullName + " is already registered for this event.";
                return false;
            }
            if (SpotsLeft(eventId) <= 0) { message = "Sorry, this event is full (capacity " + ev.Capacity + ")."; return false; }

            // 3. Save. Re-use the participant if the email is known, otherwise create one.
            if (participant == null)
            {
                participant = new Participant { Id = DataStore.NextParticipantId(), Email = email };
                DataStore.Participants.Add(participant);
            }
            participant.FullName = fullName;                    // keep the latest spelling of the name
            if (phone.Length > 0) participant.Phone = phone;    // never wipe a saved phone with a blank one

            Registration registration = new Registration
            {
                Id = DataStore.NextRegistrationId(),
                EventId = eventId,
                ParticipantId = participant.Id,
                RegisteredOn = DateTime.Now,
                Attended = false
            };
            DataStore.Registrations.Add(registration);
            DataStore.Save();

            message = fullName + " is registered for \"" + ev.Name + "\". Registration number: " + registration.Id;
            return true;
        }

        // Cancels a registration (not allowed once the person has checked in).
        public static bool TryCancel(int registrationId, out string message)
        {
            Registration registration = DataStore.Registrations.FirstOrDefault(r => r.Id == registrationId);
            if (registration == null) { message = "Registration not found."; return false; }
            if (registration.Attended) { message = "This person has already checked in, so the registration cannot be cancelled."; return false; }

            DataStore.Registrations.Remove(registration);
            DataStore.Save();
            message = "Registration cancelled.";
            return true;
        }

        // All registrations for one event, joined with participant details.
        public static List<RegistrationRow> GetRegistrationsForEvent(int eventId)
        {
            return (from r in DataStore.Registrations
                    join p in DataStore.Participants on r.ParticipantId equals p.Id
                    where r.EventId == eventId
                    orderby p.FullName
                    select new RegistrationRow
                    {
                        RegistrationId = r.Id,
                        FullName = p.FullName,
                        Email = p.Email,
                        Phone = p.Phone,
                        RegisteredOn = r.RegisteredOn,
                        Attended = r.Attended,
                        CheckInTime = r.CheckInTime
                    }).ToList();
        }
    }
}
