namespace EventRegistrationSystem
{
    partial class AttendanceForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblEvent = new System.Windows.Forms.Label();
            this.cboEvents = new System.Windows.Forms.ComboBox();
            this.grpQuickCheckIn = new System.Windows.Forms.GroupBox();
            this.lblEmail = new System.Windows.Forms.Label();
            this.txtCheckInEmail = new System.Windows.Forms.TextBox();
            this.btnCheckIn = new System.Windows.Forms.Button();
            this.grpStats = new System.Windows.Forms.GroupBox();
            this.lblStats = new System.Windows.Forms.Label();
            this.lblHint = new System.Windows.Forms.Label();
            this.dgvAttendance = new System.Windows.Forms.DataGridView();
            this.btnMarkPresent = new System.Windows.Forms.Button();
            this.btnMarkAbsent = new System.Windows.Forms.Button();
            this.grpQuickCheckIn.SuspendLayout();
            this.grpStats.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAttendance)).BeginInit();
            this.SuspendLayout();
            //
            // lblTitle
            //
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(33, 64, 154);
            this.lblTitle.Location = new System.Drawing.Point(12, 9);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Text = "Track Attendance";
            //
            // lblEvent
            //
            this.lblEvent.AutoSize = true;
            this.lblEvent.Location = new System.Drawing.Point(15, 58);
            this.lblEvent.Name = "lblEvent";
            this.lblEvent.Text = "Event:";
            //
            // cboEvents
            //
            this.cboEvents.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboEvents.Location = new System.Drawing.Point(65, 54);
            this.cboEvents.Name = "cboEvents";
            this.cboEvents.Size = new System.Drawing.Size(400, 25);
            this.cboEvents.TabIndex = 0;
            this.cboEvents.SelectedIndexChanged += new System.EventHandler(this.cboEvents_SelectedIndexChanged);
            //
            // grpQuickCheckIn
            //
            this.grpQuickCheckIn.Controls.Add(this.lblEmail);
            this.grpQuickCheckIn.Controls.Add(this.txtCheckInEmail);
            this.grpQuickCheckIn.Controls.Add(this.btnCheckIn);
            this.grpQuickCheckIn.Location = new System.Drawing.Point(15, 95);
            this.grpQuickCheckIn.Name = "grpQuickCheckIn";
            this.grpQuickCheckIn.Size = new System.Drawing.Size(330, 140);
            this.grpQuickCheckIn.TabIndex = 1;
            this.grpQuickCheckIn.TabStop = false;
            this.grpQuickCheckIn.Text = "Quick check-in";
            //
            // lblEmail
            //
            this.lblEmail.AutoSize = true;
            this.lblEmail.Location = new System.Drawing.Point(15, 28);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.Text = "Participant's email address:";
            //
            // txtCheckInEmail
            //
            this.txtCheckInEmail.Location = new System.Drawing.Point(15, 48);
            this.txtCheckInEmail.Name = "txtCheckInEmail";
            this.txtCheckInEmail.Size = new System.Drawing.Size(295, 25);
            this.txtCheckInEmail.TabIndex = 0;
            //
            // btnCheckIn
            //
            this.btnCheckIn.BackColor = System.Drawing.Color.FromArgb(220, 240, 222);
            this.btnCheckIn.Location = new System.Drawing.Point(15, 85);
            this.btnCheckIn.Name = "btnCheckIn";
            this.btnCheckIn.Size = new System.Drawing.Size(295, 38);
            this.btnCheckIn.TabIndex = 1;
            this.btnCheckIn.Text = "Check In";
            this.btnCheckIn.UseVisualStyleBackColor = false;
            this.btnCheckIn.Click += new System.EventHandler(this.btnCheckIn_Click);
            //
            // grpStats
            //
            this.grpStats.Controls.Add(this.lblStats);
            this.grpStats.Location = new System.Drawing.Point(15, 250);
            this.grpStats.Name = "grpStats";
            this.grpStats.Size = new System.Drawing.Size(330, 150);
            this.grpStats.TabIndex = 2;
            this.grpStats.TabStop = false;
            this.grpStats.Text = "Attendance statistics";
            //
            // lblStats
            //
            this.lblStats.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblStats.Location = new System.Drawing.Point(15, 28);
            this.lblStats.Name = "lblStats";
            this.lblStats.Size = new System.Drawing.Size(300, 110);
            this.lblStats.Text = "-";
            //
            // lblHint
            //
            this.lblHint.AutoSize = true;
            this.lblHint.ForeColor = System.Drawing.Color.DimGray;
            this.lblHint.Location = new System.Drawing.Point(360, 98);
            this.lblHint.Name = "lblHint";
            this.lblHint.Text = "Tip: double-click a person to check them in or out.";
            //
            // dgvAttendance
            //
            this.dgvAttendance.AllowUserToAddRows = false;
            this.dgvAttendance.AllowUserToDeleteRows = false;
            this.dgvAttendance.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvAttendance.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvAttendance.BackgroundColor = System.Drawing.Color.White;
            this.dgvAttendance.Location = new System.Drawing.Point(360, 122);
            this.dgvAttendance.MultiSelect = false;
            this.dgvAttendance.Name = "dgvAttendance";
            this.dgvAttendance.ReadOnly = true;
            this.dgvAttendance.RowHeadersVisible = false;
            this.dgvAttendance.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvAttendance.Size = new System.Drawing.Size(545, 360);
            this.dgvAttendance.TabIndex = 3;
            this.dgvAttendance.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvAttendance_CellDoubleClick);
            this.dgvAttendance.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dgvAttendance_CellFormatting);
            //
            // btnMarkPresent
            //
            this.btnMarkPresent.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnMarkPresent.BackColor = System.Drawing.Color.FromArgb(220, 240, 222);
            this.btnMarkPresent.Location = new System.Drawing.Point(360, 492);
            this.btnMarkPresent.Name = "btnMarkPresent";
            this.btnMarkPresent.Size = new System.Drawing.Size(170, 34);
            this.btnMarkPresent.TabIndex = 4;
            this.btnMarkPresent.Text = "Mark Present";
            this.btnMarkPresent.UseVisualStyleBackColor = false;
            this.btnMarkPresent.Click += new System.EventHandler(this.btnMarkPresent_Click);
            //
            // btnMarkAbsent
            //
            this.btnMarkAbsent.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnMarkAbsent.Location = new System.Drawing.Point(540, 492);
            this.btnMarkAbsent.Name = "btnMarkAbsent";
            this.btnMarkAbsent.Size = new System.Drawing.Size(170, 34);
            this.btnMarkAbsent.TabIndex = 5;
            this.btnMarkAbsent.Text = "Undo Check-in";
            this.btnMarkAbsent.UseVisualStyleBackColor = true;
            this.btnMarkAbsent.Click += new System.EventHandler(this.btnMarkAbsent_Click);
            //
            // AttendanceForm
            //
            this.AcceptButton = this.btnCheckIn;
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(920, 540);
            this.Controls.Add(this.btnMarkAbsent);
            this.Controls.Add(this.btnMarkPresent);
            this.Controls.Add(this.dgvAttendance);
            this.Controls.Add(this.lblHint);
            this.Controls.Add(this.grpStats);
            this.Controls.Add(this.grpQuickCheckIn);
            this.Controls.Add(this.cboEvents);
            this.Controls.Add(this.lblEvent);
            this.Controls.Add(this.lblTitle);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.MinimizeBox = false;
            this.Name = "AttendanceForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Track Attendance";
            this.Load += new System.EventHandler(this.AttendanceForm_Load);
            this.grpQuickCheckIn.ResumeLayout(false);
            this.grpQuickCheckIn.PerformLayout();
            this.grpStats.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvAttendance)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblEvent;
        private System.Windows.Forms.ComboBox cboEvents;
        private System.Windows.Forms.GroupBox grpQuickCheckIn;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.TextBox txtCheckInEmail;
        private System.Windows.Forms.Button btnCheckIn;
        private System.Windows.Forms.GroupBox grpStats;
        private System.Windows.Forms.Label lblStats;
        private System.Windows.Forms.Label lblHint;
        private System.Windows.Forms.DataGridView dgvAttendance;
        private System.Windows.Forms.Button btnMarkPresent;
        private System.Windows.Forms.Button btnMarkAbsent;
    }
}
