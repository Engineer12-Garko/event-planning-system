using System;

namespace EventRegistrationSystem
{
    // ============================================================
    //  MEMBER 1 - Event model
    //  One event that participants can register for.
    // ============================================================
    public class Event
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Venue { get; set; }
        public DateTime Date { get; set; }
        public int Capacity { get; set; }
        public string Description { get; set; }

        // True when the event day has already passed.
        public bool IsPast
        {
            get { return Date.Date < DateTime.Today; }
        }

        // Text shown when an Event is placed in a ComboBox.
        public override string ToString()
        {
            return Name + "  (" + Date.ToString("dd MMM yyyy, HH:mm") + ")";
        }
    }
}
