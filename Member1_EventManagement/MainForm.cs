using System;
using System.Linq;
using System.Windows.Forms;

namespace EventRegistrationSystem
{
    // ============================================================
    //  MEMBER 1 - Main dashboard
    //  Shows summary numbers and opens every other screen.
    //  This is where the three members' parts are joined together.
    // ============================================================
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            RefreshDashboard();
        }

        // Re-reads the data and updates the four summary boxes and the grid.
        private void RefreshDashboard()
        {
            int attended = DataStore.Registrations.Count(r => r.Attended);

            lblEventsCount.Text = "Events" + Environment.NewLine + DataStore.Events.Count;
            lblParticipantsCount.Text = "Participants" + Environment.NewLine + DataStore.Participants.Count;
            lblRegistrationsCount.Text = "Registrations" + Environment.NewLine + DataStore.Registrations.Count;
            lblAttendedCount.Text = "Checked in" + Environment.NewLine + attended;

            dgvOverview.DataSource = DataStore.Events
                .OrderBy(ev => ev.Date)
                .Select(ev => new
                {
                    ev.Id,
                    Event = ev.Name,
                    Date = ev.Date.ToString("dd/MM/yyyy HH:mm"),
                    ev.Venue,
                    ev.Capacity,
                    Registered = EventService.RegisteredCount(ev.Id),
                    Attended = AttendanceService.AttendedCount(ev.Id),
                    Status = ev.IsPast ? "Past" : (ev.Date.Date == DateTime.Today ? "Today" : "Upcoming")
                })
                .ToList();

            // Give wide text columns more room than the number columns.
            dgvOverview.Columns["Id"].FillWeight = 30;
            dgvOverview.Columns["Event"].FillWeight = 160;
            dgvOverview.Columns["Date"].FillWeight = 120;
            dgvOverview.Columns["Venue"].FillWeight = 130;
            dgvOverview.ClearSelection();
        }

        // Opens a screen as a dialog, then refreshes the dashboard when it closes.
        private void OpenScreen(Form screen)
        {
            using (screen)
            {
                screen.ShowDialog(this);
            }
            RefreshDashboard();
        }

        private void btnEvents_Click(object sender, EventArgs e)
        {
            OpenScreen(new EventForm());          // Member 1
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            OpenScreen(new RegistrationForm());   // Member 2
        }

        private void btnAttendance_Click(object sender, EventArgs e)
        {
            OpenScreen(new AttendanceForm());     // Member 3
        }

        private void btnReports_Click(object sender, EventArgs e)
        {
            OpenScreen(new ReportForm());         // Member 3
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            DataStore.Save();
        }
    }
}
