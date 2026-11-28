namespace EventRegistrationSystem
{
    // ============================================================
    //  MEMBER 2 - Participant model
    //  A person. One participant can register for many events,
    //  and is identified by a unique email address.
    // ============================================================
    public class Participant
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
    }
}
