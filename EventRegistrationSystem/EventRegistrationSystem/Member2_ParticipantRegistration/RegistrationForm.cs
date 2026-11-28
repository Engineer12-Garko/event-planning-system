using System;
using System.Windows.Forms;

namespace EventRegistrationSystem
{
    // ============================================================
    //  MEMBER 2 - "Register Participants" screen
    //  Pick an upcoming event, enter a person's details, register them,
    //  and see / cancel the registrations for that event.
    // ============================================================
    public partial class RegistrationForm : Form
    {
        public RegistrationForm()
        {
            InitializeComponent();
        }

        private void RegistrationForm_Load(object sender, EventArgs e)
        {
            // Only events that have not happened yet can take registrations.
            cboEvents.DataSource = EventService.GetUpcoming();

            if (cboEvents.Items.Count == 0)
            {
                lblEventInfo.Text = "No upcoming events. Create one in Manage Events first.";
                lblEventInfo.ForeColor = System.Drawing.Color.Firebrick;
                btnRegister.Enabled = false;
            }
            RefreshRegistrations();
        }

        private Event SelectedEvent
        {
            get { return cboEvents.SelectedItem as Event; }
        }

        // Updates the capacity label and the grid for the chosen event.
        private void RefreshRegistrations()
        {
            Event ev = SelectedEvent;
            if (ev == null)
            {
                dgvRegistrations.DataSource = null;
                return;
            }

            int registered = EventService.RegisteredCount(ev.Id);
            int spotsLeft = RegistrationService.SpotsLeft(ev.Id);
            lblEventInfo.Text = "Venue: " + ev.Venue + "   |   " + registered + " / " + ev.Capacity + " registered   |   " + spotsLeft + " spot(s) left";
            lblEventInfo.ForeColor = spotsLeft > 0 ? System.Drawing.Color.FromArgb(40, 110, 60) : System.Drawing.Color.Firebrick;

            dgvRegistrations.DataSource = RegistrationService.GetRegistrationsForEvent(ev.Id);
            dgvRegistrations.Columns["RegistrationId"].HeaderText = "Reg. No";
            dgvRegistrations.Columns["RegistrationId"].FillWeight = 55;
            dgvRegistrations.Columns["Email"].FillWeight = 170;
            dgvRegistrations.Columns["RegisteredOn"].FillWeight = 125;
            dgvRegistrations.Columns["FullName"].HeaderText = "Full name";
            dgvRegistrations.Columns["RegisteredOn"].HeaderText = "Registered on";
            dgvRegistrations.Columns["RegisteredOn"].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
            // Attendance columns belong to Member 3's screen, so hide them here.
            dgvRegistrations.Columns["Attended"].Visible = false;
            dgvRegistrations.Columns["CheckInTime"].Visible = false;
            dgvRegistrations.Columns["Status"].Visible = false;
            dgvRegistrations.ClearSelection();
        }

        private void cboEvents_SelectedIndexChanged(object sender, EventArgs e)
        {
            RefreshRegistrations();
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            if (SelectedEvent == null) return;

            string message;
            bool ok = RegistrationService.TryRegister(SelectedEvent.Id, txtFullName.Text, txtEmail.Text, txtPhone.Text, out message);

            if (ok)
            {
                MessageBox.Show(message, "Registered", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearInputs();
                RefreshRegistrations();
            }
            else
            {
                MessageBox.Show(message, "Cannot register", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnCancelRegistration_Click(object sender, EventArgs e)
        {
            if (dgvRegistrations.SelectedRows.Count == 0)
            {
                MessageBox.Show("Select a registration in the list first.", "Cancel registration", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            RegistrationRow row = (RegistrationRow)dgvRegistrations.SelectedRows[0].DataBoundItem;
            if (MessageBox.Show("Cancel the registration for " + row.FullName + "?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            string message;
            bool ok = RegistrationService.TryCancel(row.RegistrationId, out message);
            MessageBox.Show(message, "Cancel registration", MessageBoxButtons.OK, ok ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
            RefreshRegistrations();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearInputs();
        }

        private void ClearInputs()
        {
            txtFullName.Clear();
            txtEmail.Clear();
            txtPhone.Clear();
            txtFullName.Focus();
        }
    }
}
