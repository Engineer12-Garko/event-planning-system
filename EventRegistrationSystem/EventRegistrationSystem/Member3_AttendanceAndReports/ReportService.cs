using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace EventRegistrationSystem
{
    // ============================================================
    //  MEMBER 3 - Participant list (report) logic
    //  Builds filtered participant lists and exports them to CSV
    //  (opens in Excel) or prepares them for printing.
    // ============================================================
    public static class ReportService
    {
        // The choices shown in the "Show" drop-down on the report screen.
        public static readonly string[] FilterOptions = { "All registered", "Present only", "Absent / not checked in" };

        public static List<ParticipantListRow> GenerateList(int eventId, int filterIndex)
        {
            IEnumerable<RegistrationRow> rows = RegistrationService.GetRegistrationsForEvent(eventId);

            if (filterIndex == 1) rows = rows.Where(r => r.Attended);
            else if (filterIndex == 2) rows = rows.Where(r => !r.Attended);

            int number = 1;
            return rows.Select(r => new ParticipantListRow
            {
                No = number++,
                FullName = r.FullName,
                Email = r.Email,
                Phone = r.Phone,
                RegisteredOn = r.RegisteredOn.ToString("dd/MM/yyyy"),
                Status = r.Attended ? "Present" : "Absent",
                CheckInTime = r.CheckInTime.HasValue ? r.CheckInTime.Value.ToString("HH:mm") : ""
            }).ToList();
        }

        // Writes the list to a .csv file.
        public static void ExportToCsv(Event ev, string filterName, List<ParticipantListRow> rows, string path)
        {
            StringBuilder csv = new StringBuilder();
            csv.AppendLine(Csv("Participant list") + "," + Csv(ev.Name));
            csv.AppendLine(Csv("Date") + "," + Csv(ev.Date.ToString("dd/MM/yyyy HH:mm")));
            csv.AppendLine(Csv("Venue") + "," + Csv(ev.Venue));
            csv.AppendLine(Csv("Showing") + "," + Csv(filterName));
            csv.AppendLine();
            csv.AppendLine("No,Full name,Email,Phone,Registered on,Status,Check-in time");
            foreach (ParticipantListRow r in rows)
            {
                csv.AppendLine(string.Join(",", new[]
                {
                    r.No.ToString(), Csv(r.FullName), Csv(r.Email), Csv(r.Phone),
                    Csv(r.RegisteredOn), Csv(r.Status), Csv(r.CheckInTime)
                }));
            }
            File.WriteAllText(path, csv.ToString(), Encoding.UTF8);
        }

        // Puts a value in quotes if it contains a comma, quote or new line.
        private static string Csv(string value)
        {
            value = value ?? "";
            if (value.IndexOfAny(new[] { ',', '"', '\n', '\r' }) >= 0)
                return "\"" + value.Replace("\"", "\"\"") + "\"";
            return value;
        }

        // The lines of text that are printed, one string per line.
        public static List<string> BuildPrintLines(Event ev, string filterName, List<ParticipantListRow> rows)
        {
            AttendanceSummary s = AttendanceService.GetSummary(ev.Id);
            List<string> lines = new List<string>
            {
                "PARTICIPANT LIST - " + ev.Name.ToUpper(),
                "Date: " + ev.Date.ToString("dd/MM/yyyy HH:mm") + "     Venue: " + ev.Venue,
                "Showing: " + filterName + "     Registered: " + s.Registered + "     Present: " + s.Present + "     Attendance: " + s.RatePercent + "%",
                "",
                string.Format("{0,-4}{1,-26}{2,-32}{3,-9}{4}", "No", "Full name", "Email", "Status", "Check-in"),
                new string('-', 80)
            };
            foreach (ParticipantListRow r in rows)
            {
                lines.Add(string.Format("{0,-4}{1,-26}{2,-32}{3,-9}{4}", r.No, Cut(r.FullName, 25), Cut(r.Email, 31), r.Status, r.CheckInTime));
            }
            lines.Add(new string('-', 80));
            lines.Add("Total in this list: " + rows.Count + "      Printed: " + DateTime.Now.ToString("dd/MM/yyyy HH:mm"));
            return lines;
        }

        private static string Cut(string text, int max)
        {
            text = text ?? "";
            return text.Length <= max ? text : text.Substring(0, max - 1) + "~";
        }
    }

    // One line of a participant list.
    public class ParticipantListRow
    {
        public int No { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string RegisteredOn { get; set; }
        public string Status { get; set; }
        public string CheckInTime { get; set; }
    }
}
