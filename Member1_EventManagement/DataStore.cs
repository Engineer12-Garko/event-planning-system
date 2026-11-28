using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Xml.Serialization;

namespace EventRegistrationSystem
{
    // ============================================================
    //  MEMBER 1 - Data layer
    //  Holds all lists in memory and saves/loads them as XML files
    //  in a "Data" folder next to the .exe. Every other part of the
    //  program reads and writes data through this class.
    // ============================================================
    public static class DataStore
    {
        public static List<Event> Events { get; private set; } = new List<Event>();
        public static List<Participant> Participants { get; private set; } = new List<Participant>();
        public static List<Registration> Registrations { get; private set; } = new List<Registration>();

        private const string EventsFile = "events.xml";
        private const string ParticipantsFile = "participants.xml";
        private const string RegistrationsFile = "registrations.xml";

        public static string DataFolder
        {
            get { return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data"); }
        }

        // Reads all three files. On the very first run (no files yet)
        // some sample data is created so the system can be demonstrated.
        public static void Load()
        {
            bool firstRun = !File.Exists(Path.Combine(DataFolder, EventsFile));

            Events = LoadList<Event>(EventsFile);
            Participants = LoadList<Participant>(ParticipantsFile);
            Registrations = LoadList<Registration>(RegistrationsFile);

            if (firstRun)
            {
                SeedSampleData();
                Save();
            }
        }

        // Writes all three lists to disk.
        public static void Save()
        {
            Directory.CreateDirectory(DataFolder);
            SaveList(Events, EventsFile);
            SaveList(Participants, ParticipantsFile);
            SaveList(Registrations, RegistrationsFile);
        }

        // ---------- ID generators (auto-increment like a database) ----------
        public static int NextEventId()
        {
            return Events.Count == 0 ? 1 : Events.Max(e => e.Id) + 1;
        }

        public static int NextParticipantId()
        {
            return Participants.Count == 0 ? 1 : Participants.Max(p => p.Id) + 1;
        }

        public static int NextRegistrationId()
        {
            return Registrations.Count == 0 ? 1 : Registrations.Max(r => r.Id) + 1;
        }

        // ---------- Generic XML helpers ----------
        private static List<T> LoadList<T>(string fileName)
        {
            string path = Path.Combine(DataFolder, fileName);
            if (!File.Exists(path))
                return new List<T>();

            try
            {
                XmlSerializer serializer = new XmlSerializer(typeof(List<T>));
                using (StreamReader reader = new StreamReader(path))
                {
                    return (List<T>)serializer.Deserialize(reader);
                }
            }
            catch (InvalidOperationException)
            {
                // The file is damaged. Keep a copy so nothing is lost, then start empty.
                File.Copy(path, path + ".damaged", true);
                return new List<T>();
            }
        }

        private static void SaveList<T>(List<T> list, string fileName)
        {
            string path = Path.Combine(DataFolder, fileName);
            XmlSerializer serializer = new XmlSerializer(typeof(List<T>));
            using (StreamWriter writer = new StreamWriter(path))
            {
                serializer.Serialize(writer, list);
            }
        }

        // ---------- Sample data for the first run ----------
        private static void SeedSampleData()
        {
            DateTime today = DateTime.Today;

            Events.Add(new Event { Id = 1, Name = "Tech Career Fair", Venue = "Main Auditorium", Date = today.AddDays(-3).AddHours(10), Capacity = 100, Description = "Meet employers from the tech industry." });
            Events.Add(new Event { Id = 2, Name = "Programming Workshop", Venue = "Computer Lab 2", Date = today.AddHours(14), Capacity = 30, Description = "Hands-on C# and WinForms session." });
            Events.Add(new Event { Id = 3, Name = "Annual Sports Day", Venue = "Sports Complex", Date = today.AddDays(14).AddHours(9), Capacity = 200, Description = "Inter-department sports competition." });

            Participants.Add(new Participant { Id = 1, FullName = "Ada Okafor", Email = "ada.okafor@example.com", Phone = "08012345678" });
            Participants.Add(new Participant { Id = 2, FullName = "John Mensah", Email = "john.mensah@example.com", Phone = "08023456789" });
            Participants.Add(new Participant { Id = 3, FullName = "Grace Bello", Email = "grace.bello@example.com", Phone = "08034567890" });
            Participants.Add(new Participant { Id = 4, FullName = "Samuel Eze", Email = "samuel.eze@example.com", Phone = "08045678901" });

            int id = 1;
            // Past event: some people attended, some did not.
            Registrations.Add(new Registration { Id = id++, EventId = 1, ParticipantId = 1, RegisteredOn = today.AddDays(-10), Attended = true, CheckInTime = today.AddDays(-3).AddHours(9.75) });
            Registrations.Add(new Registration { Id = id++, EventId = 1, ParticipantId = 2, RegisteredOn = today.AddDays(-9), Attended = true, CheckInTime = today.AddDays(-3).AddHours(10.1) });
            Registrations.Add(new Registration { Id = id++, EventId = 1, ParticipantId = 3, RegisteredOn = today.AddDays(-8), Attended = false });
            // Today's event: nobody checked in yet.
            Registrations.Add(new Registration { Id = id++, EventId = 2, ParticipantId = 1, RegisteredOn = today.AddDays(-2) });
            Registrations.Add(new Registration { Id = id++, EventId = 2, ParticipantId = 4, RegisteredOn = today.AddDays(-1) });
            // Future event.
            Registrations.Add(new Registration { Id = id++, EventId = 3, ParticipantId = 2, RegisteredOn = today });
        }
    }
}
