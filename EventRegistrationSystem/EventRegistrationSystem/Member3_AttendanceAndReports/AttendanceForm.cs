using System;
using System.Drawing;
using System.Windows.Forms;

namespace EventRegistrationSystem
{
    // ============================================================
    //  MEMBER 3 - "Track Attendance" screen
    //  Check people in by email or from the list, and show live
    //  attendance statistics for the chosen event.
    // ============================================================
    public partial class AttendanceForm : Form
    {
        public AttendanceForm()
        {
            InitializeComponent();
        }

        private void AttendanceForm_Load(object sender, EventArgs e)
        {
            // All events are listed; today's event is selected by default.
            cboEvents.DataSource = EventService.Search("");
            foreach (Event ev in cboEvents.Items)
            {
                if (ev.Date.Date == DateTime.Today)
                {
                    cboEvents.SelectedItem = ev;
                    break;
                }
            }
            RefreshAttendance();
        }

        private Event SelectedEvent
        {
            get { return cboEvents.SelectedItem as Event; }
        }

        private void RefreshAttendance()
        {
            Event ev = SelectedEvent;
            if (ev == null)
            {
                dgvAttendance.DataSource = null;
                lblStats.Text = "No events yet.";
                return;
            }

            dgvAttendance.DataSource = RegistrationService.GetRegistrationsForEvent(ev.Id);
            dgvAttendance.Columns["RegistrationId"].HeaderText = "Reg. No";
            dgvAttendance.Columns["RegistrationId"].FillWeight = 55;
            dgvAttendance.Columns["Email"].FillWeight = 170;
            dgvAttendance.Columns["FullName"].HeaderText = "Full name";
            dgvAttendance.Columns["CheckInTime"].HeaderText = "Check-in time";
            dgvAttendance.Columns["CheckInTime"].DefaultCellStyle.Format = "HH:mm";
            dgvAttendance.Columns["Phone"].Visible = false;
            dgvAttendance.Columns["RegisteredOn"].Visible = false;
            dgvAttendance.Columns["Attended"].Visible = false;
            dgvAttendance.ClearSelection();

            AttendanceSummary s = AttendanceService.GetSummary(ev.Id);
            lblStats.Text = "Registered:   " + s.Registered + Environment.NewLine
                          + "Present:        " + s.Present + Environment.NewLine
                          + "Absent:          " + s.Absent + Environment.NewLine
                          + "Attendance:    " + s.RatePercent + " %";
        }

        private void cboEvents_SelectedIndexChanged(object sender, EventArgs e)
        {
            RefreshAttendance();
        }

        private RegistrationRow SelectedRow()
        {
            if (dgvAttendance.SelectedRows.Count == 0)
            {
                MessageBox.Show("Select a person in the list first.", "Attendance", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return null;
            }
            return (RegistrationRow)dgvAttendance.SelectedRows[0].DataBoundItem;
        }

        private void ShowResult(bool ok, string message)
        {
            MessageBox.Show(message, "Attendance", MessageBoxButtons.OK, ok ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
            RefreshAttendance();
        }

        private void btnCheckIn_Click(object sender, EventArgs e)
        {
            if (SelectedEvent == null) return;

            string message;
            bool ok = AttendanceService.TryCheckInByEmail(SelectedEvent.Id, txtCheckInEmail.Text, out message);
            if (ok) txtCheckInEmail.Clear();
            ShowResult(ok, message);
            txtCheckInEmail.Focus();
        }

        private void btnMarkPresent_Click(object sender, EventArgs e)
        {
            RegistrationRow row = SelectedRow();
            if (row == null) return;

            string message;
            bool ok = AttendanceService.TryCheckIn(row.RegistrationId, out message);
            ShowResult(ok, row.FullName + ": " + message);
        }

        private void btnMarkAbsent_Click(object sender, EventArgs e)
        {
            RegistrationRow row = SelectedRow();
            if (row == null) return;

            string message;
            bool ok = AttendanceService.TryMarkAbsent(row.RegistrationId, out message);
            ShowResult(ok, row.FullName + ": " + message);
        }

        // Double-click toggles between present and not checked in.
        private void dgvAttendance_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            RegistrationRow row = (RegistrationRow)dgvAttendance.Rows[e.RowIndex].DataBoundItem;

            string message;
            bool ok = row.Attended
                ? AttendanceService.TryMarkAbsent(row.RegistrationId, out message)
                : AttendanceService.TryCheckIn(row.RegistrationId, out message);

            if (ok) RefreshAttendance();
            else ShowResult(false, message);
        }

        // Colours the Status cell green for present people.
        private void dgvAttendance_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dgvAttendance.Columns[e.ColumnIndex].Name != "Status" || e.Value == null) return;
            bool present = e.Value.ToString() == "Present";
            e.CellStyle.ForeColor = present ? Color.FromArgb(30, 120, 50) : Color.Firebrick;
            if (boldFont == null) boldFont = new Font(dgvAttendance.Font, FontStyle.Bold);
            e.CellStyle.Font = boldFont;
        }

        private Font boldFont;   // created once and reused (fonts use system resources)
    }
}
