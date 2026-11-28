using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Printing;
using System.IO;
using System.Windows.Forms;

namespace EventRegistrationSystem
{
    // ============================================================
    //  MEMBER 3 - "Participant Lists" screen
    //  Generate a participant list for an event (all / present /
    //  absent), export it to CSV for Excel, or print it.
    // ============================================================
    public partial class ReportForm : Form
    {
        private List<ParticipantListRow> currentRows = new List<ParticipantListRow>();
        private Event currentEvent;
        private List<string> printLines;
        private int printLineIndex;

        public ReportForm()
        {
            InitializeComponent();
        }

        private void ReportForm_Load(object sender, EventArgs e)
        {
            cboEvents.DataSource = EventService.Search("");
            cboFilter.Items.AddRange(ReportService.FilterOptions);
            cboFilter.SelectedIndex = 0;

            if (cboEvents.Items.Count == 0)
            {
                lblSummary.Text = "There are no events yet.";
                btnGenerate.Enabled = false;
            }
        }

        private void btnGenerate_Click(object sender, EventArgs e)
        {
            currentEvent = cboEvents.SelectedItem as Event;
            if (currentEvent == null) return;

            currentRows = ReportService.GenerateList(currentEvent.Id, cboFilter.SelectedIndex);
            dgvParticipants.DataSource = currentRows;
            dgvParticipants.Columns["No"].FillWeight = 30;
            dgvParticipants.Columns["FullName"].HeaderText = "Full name";
            dgvParticipants.Columns["Email"].FillWeight = 170;
            dgvParticipants.Columns["RegisteredOn"].HeaderText = "Registered on";
            dgvParticipants.Columns["CheckInTime"].HeaderText = "Check-in time";

            AttendanceSummary s = AttendanceService.GetSummary(currentEvent.Id);
            lblSummary.Text = currentEvent.Name + "  -  " + currentRows.Count + " shown  |  "
                            + s.Registered + " registered, " + s.Present + " present, " + s.Absent + " absent ("
                            + s.RatePercent + "% attendance)";

            btnExportCsv.Enabled = currentRows.Count > 0;
            btnPrint.Enabled = currentRows.Count > 0;
        }

        private string FilterName
        {
            get { return cboFilter.SelectedItem == null ? "" : cboFilter.SelectedItem.ToString(); }
        }

        private void btnExportCsv_Click(object sender, EventArgs e)
        {
            if (currentEvent == null) return;

            // Suggest a safe file name based on the event name.
            string name = currentEvent.Name;
            foreach (char c in Path.GetInvalidFileNameChars()) name = name.Replace(c, '_');
            saveFileDialog.FileName = name + " - participants.csv";

            if (saveFileDialog.ShowDialog(this) != DialogResult.OK) return;

            try
            {
                ReportService.ExportToCsv(currentEvent, FilterName, currentRows, saveFileDialog.FileName);
                MessageBox.Show("Saved to:" + Environment.NewLine + saveFileDialog.FileName, "Export complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (IOException ex)
            {
                MessageBox.Show("Could not save the file. Is it open in Excel?" + Environment.NewLine + ex.Message, "Export failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            if (currentEvent == null) return;
            printPreviewDialog.ShowDialog(this);
        }

        // Runs before printing starts: prepare the lines and start at line 0.
        private void printDocument_BeginPrint(object sender, PrintEventArgs e)
        {
            printLines = ReportService.BuildPrintLines(currentEvent, FilterName, currentRows);
            printLineIndex = 0;
        }

        // Draws one page. Sets HasMorePages when the list does not fit on this page.
        private void printDocument_PrintPage(object sender, PrintPageEventArgs e)
        {
            using (Font titleFont = new Font("Consolas", 12, FontStyle.Bold))
            using (Font bodyFont = new Font("Consolas", 9))
            {
                float y = e.MarginBounds.Top;
                float lineHeight = bodyFont.GetHeight(e.Graphics) + 2;

                while (printLineIndex < printLines.Count)
                {
                    Font font = printLineIndex == 0 ? titleFont : bodyFont;
                    e.Graphics.DrawString(printLines[printLineIndex], font, Brushes.Black, e.MarginBounds.Left, y);
                    y += printLineIndex == 0 ? titleFont.GetHeight(e.Graphics) + 6 : lineHeight;
                    printLineIndex++;

                    if (y + lineHeight > e.MarginBounds.Bottom && printLineIndex < printLines.Count)
                    {
                        e.HasMorePages = true;
                        return;
                    }
                }
                e.HasMorePages = false;
            }
        }
    }
}
