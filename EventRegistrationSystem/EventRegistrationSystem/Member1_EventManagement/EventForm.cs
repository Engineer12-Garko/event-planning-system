using System;
using System.Linq;
using System.Windows.Forms;

namespace EventRegistrationSystem
{
    // ============================================================
    //  MEMBER 1 - "Manage Events" screen
    //  Add, update, delete and search events.
    // ============================================================
    public partial class EventForm : Form
    {
        // Id of the event picked in the grid (0 = nothing selected).
        private int selectedEventId = 0;

        public EventForm()
        {
            InitializeComponent();
        }

        private void EventForm_Load(object sender, EventArgs e)
        {
            ClearForm();
            LoadEvents();
        }

        // Fills the grid with the events that match the search box.
        private void LoadEvents()
        {
            dgvEvents.DataSource = EventService.Search(txtSearch.Text)
                .Select(ev => new
                {
                    ev.Id,
                    ev.Name,
                    Date = ev.Date.ToString("dd/MM/yyyy HH:mm"),
                    ev.Venue,
                    ev.Capacity,
                    Registered = EventService.RegisteredCount(ev.Id)
                })
                .ToList();
            dgvEvents.Columns["Id"].FillWeight = 30;
            dgvEvents.Columns["Name"].FillWeight = 160;
            dgvEvents.Columns["Date"].FillWeight = 125;
            dgvEvents.Columns["Venue"].FillWeight = 130;
            dgvEvents.ClearSelection();
        }

        // Builds an Event object from what the user typed.
        private Event ReadForm()
        {
            return new Event
            {
                Id = selectedEventId,
                Name = txtName.Text.Trim(),
                Venue = txtVenue.Text.Trim(),
                Date = dtpDate.Value,
                Capacity = (int)numCapacity.Value,
                Description = txtDescription.Text.Trim()
            };
        }

        private void ClearForm()
        {
            selectedEventId = 0;
            txtName.Clear();
            txtVenue.Clear();
            txtDescription.Clear();
            numCapacity.Value = 50;
            dtpDate.Value = DateTime.Today.AddDays(7).AddHours(10);  // default: next week, 10:00
            btnUpdate.Enabled = false;
            btnDelete.Enabled = false;
            btnAdd.Enabled = true;
            txtName.Focus();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            Event ev = ReadForm();
            string error = EventService.Validate(ev, true);
            if (error != null)
            {
                MessageBox.Show(error, "Check the details", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            EventService.Add(ev);
            MessageBox.Show("Event \"" + ev.Name + "\" was created.", "Event added", MessageBoxButtons.OK, MessageBoxIcon.Information);
            ClearForm();
            LoadEvents();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedEventId == 0)
            {
                MessageBox.Show("Select an event in the list first.", "Update", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            Event ev = ReadForm();
            string error = EventService.Validate(ev, false);
            if (error != null)
            {
                MessageBox.Show(error, "Check the details", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            EventService.Update(ev);
            MessageBox.Show("Event updated.", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
            ClearForm();
            LoadEvents();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedEventId == 0) return;

            int registered = EventService.RegisteredCount(selectedEventId);
            string question = "Delete this event?";
            if (registered > 0)
                question += Environment.NewLine + registered + " registration(s) for it will also be deleted.";

            if (MessageBox.Show(question, "Confirm delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                EventService.Delete(selectedEventId);
                ClearForm();
                LoadEvents();
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearForm();
            dgvEvents.ClearSelection();
        }

        // Clicking a row copies that event into the form so it can be edited.
        private void dgvEvents_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            int id = (int)dgvEvents.Rows[e.RowIndex].Cells["Id"].Value;
            Event ev = EventService.GetById(id);
            if (ev == null) return;

            selectedEventId = ev.Id;
            txtName.Text = ev.Name;
            txtVenue.Text = ev.Venue;
            // DateTimePicker cannot show dates outside its allowed range.
            dtpDate.Value = ev.Date < dtpDate.MinDate ? dtpDate.MinDate : ev.Date;
            numCapacity.Value = Math.Max(numCapacity.Minimum, Math.Min(numCapacity.Maximum, ev.Capacity));
            txtDescription.Text = ev.Description;

            btnAdd.Enabled = false;
            btnUpdate.Enabled = true;
            btnDelete.Enabled = true;
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            LoadEvents();
        }
    }
}
