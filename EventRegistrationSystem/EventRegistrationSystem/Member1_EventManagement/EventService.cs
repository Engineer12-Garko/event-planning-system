using System;
using System.Collections.Generic;
using System.Linq;

namespace EventRegistrationSystem
{
    // ============================================================
    //  MEMBER 1 - Event business logic
    //  Create, read, update, delete (CRUD) and validate events.
    // ============================================================
    public static class EventService
    {
        // Returns events whose name or venue contains the search text, ordered by date.
        public static List<Event> Search(string text)
        {
            text = (text ?? "").Trim();
            return DataStore.Events
                .Where(e => text.Length == 0
                         || e.Name.IndexOf(text, StringComparison.OrdinalIgnoreCase) >= 0
                         || e.Venue.IndexOf(text, StringComparison.OrdinalIgnoreCase) >= 0)
                .OrderBy(e => e.Date)
                .ToList();
        }

        // Events that have not happened yet (used for registration).
        public static List<Event> GetUpcoming()
        {
            return DataStore.Events.Where(e => !e.IsPast).OrderBy(e => e.Date).ToList();
        }

        public static Event GetById(int id)
        {
            return DataStore.Events.FirstOrDefault(e => e.Id == id);
        }

        public static int RegisteredCount(int eventId)
        {
            return DataStore.Registrations.Count(r => r.EventId == eventId);
        }

        // Returns an error message, or null when the event is valid.
        public static string Validate(Event ev, bool isNew)
        {
            if (string.IsNullOrWhiteSpace(ev.Name))
                return "Please enter the event name.";
            if (ev.Name.Trim().Length < 3)
                return "The event name must be at least 3 characters.";
            if (string.IsNullOrWhiteSpace(ev.Venue))
                return "Please enter the venue.";
            if (ev.Capacity < 1)
                return "Capacity must be at least 1.";
            if (isNew && ev.Date < DateTime.Now)
                return "A new event cannot be scheduled in the past.";

            bool duplicate = DataStore.Events.Any(e => e.Id != ev.Id
                && e.Name.Equals(ev.Name.Trim(), StringComparison.OrdinalIgnoreCase)
                && e.Date.Date == ev.Date.Date);
            if (duplicate)
                return "An event with this name already exists on that day.";

            if (!isNew)
            {
                int registered = RegisteredCount(ev.Id);
                if (ev.Capacity < registered)
                    return "Capacity cannot be lower than the " + registered + " people already registered.";
            }
            return null;
        }

        public static void Add(Event ev)
        {
            ev.Id = DataStore.NextEventId();
            ev.Name = ev.Name.Trim();
            ev.Venue = ev.Venue.Trim();
            DataStore.Events.Add(ev);
            DataStore.Save();
        }

        public static void Update(Event ev)
        {
            Event existing = GetById(ev.Id);
            if (existing == null) return;

            existing.Name = ev.Name.Trim();
            existing.Venue = ev.Venue.Trim();
            existing.Date = ev.Date;
            existing.Capacity = ev.Capacity;
            existing.Description = ev.Description;
            DataStore.Save();
        }

        // Deleting an event also deletes its registrations (cascade delete).
        public static void Delete(int eventId)
        {
            DataStore.Registrations.RemoveAll(r => r.EventId == eventId);
            DataStore.Events.RemoveAll(e => e.Id == eventId);
            DataStore.Save();
        }
    }
}
