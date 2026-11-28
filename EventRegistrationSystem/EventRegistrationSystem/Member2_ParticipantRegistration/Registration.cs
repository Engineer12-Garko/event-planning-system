using System;

namespace EventRegistrationSystem
{
    // ============================================================
    //  MEMBER 2 - Registration model
    //  Links ONE participant to ONE event (a many-to-many link table).
    //  Member 3 uses Attended / CheckInTime to track attendance.
    // ============================================================
    public class Registration
    {
        public int Id { get; set; }
        public int EventId { get; set; }
        public int ParticipantId { get; set; }
        public DateTime RegisteredOn { get; set; }
        public bool Attended { get; set; }
        public DateTime? CheckInTime { get; set; }
    }

    // ============================================================
    //  MEMBER 2 - Display row
    //  A registration joined with its participant's details so it can
    //  be shown in a DataGridView. Used by Member 2 and Member 3.
    // ============================================================
    public class RegistrationRow
    {
        public int RegistrationId { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public DateTime RegisteredOn { get; set; }
        public bool Attended { get; set; }
        public DateTime? CheckInTime { get; set; }

        public string Status
        {
            get { return Attended ? "Present" : "Not checked in"; }
        }
    }
}
