namespace EventRegistrationSystem
{
    partial class MainForm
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
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblSubtitle = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();
            this.pnlMenu = new System.Windows.Forms.Panel();
            this.btnExit = new System.Windows.Forms.Button();
            this.btnReports = new System.Windows.Forms.Button();
            this.btnAttendance = new System.Windows.Forms.Button();
            this.btnRegister = new System.Windows.Forms.Button();
            this.btnEvents = new System.Windows.Forms.Button();
            this.lblEventsCount = new System.Windows.Forms.Label();
            this.lblParticipantsCount = new System.Windows.Forms.Label();
            this.lblRegistrationsCount = new System.Windows.Forms.Label();
            this.lblAttendedCount = new System.Windows.Forms.Label();
            this.lblOverview = new System.Windows.Forms.Label();
            this.dgvOverview = new System.Windows.Forms.DataGridView();
            this.pnlHeader.SuspendLayout();
            this.pnlMenu.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvOverview)).BeginInit();
            this.SuspendLayout();
            //
            // pnlHeader
            //
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(33, 64, 154);
            this.pnlHeader.Controls.Add(this.lblSubtitle);
            this.pnlHeader.Controls.Add(this.lblTitle);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(940, 70);
            this.pnlHeader.TabIndex = 0;
            //
            // lblTitle
            //
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(18, 6);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Text = "Event Registration System";
            //
            // lblSubtitle
            //
            this.lblSubtitle.AutoSize = true;
            this.lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(210, 220, 255);
            this.lblSubtitle.Location = new System.Drawing.Point(22, 42);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Text = "Group 11  -  Create events, register participants, track attendance, generate participant lists";
            //
            // pnlMenu
            //
            this.pnlMenu.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left)));
            this.pnlMenu.BackColor = System.Drawing.Color.FromArgb(236, 240, 250);
            this.pnlMenu.Controls.Add(this.btnExit);
            this.pnlMenu.Controls.Add(this.btnReports);
            this.pnlMenu.Controls.Add(this.btnAttendance);
            this.pnlMenu.Controls.Add(this.btnRegister);
            this.pnlMenu.Controls.Add(this.btnEvents);
            this.pnlMenu.Location = new System.Drawing.Point(0, 70);
            this.pnlMenu.Name = "pnlMenu";
            this.pnlMenu.Size = new System.Drawing.Size(210, 490);
            this.pnlMenu.TabIndex = 1;
            //
            // btnEvents
            //
            this.btnEvents.BackColor = System.Drawing.Color.White;
            this.btnEvents.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEvents.Location = new System.Drawing.Point(15, 20);
            this.btnEvents.Name = "btnEvents";
            this.btnEvents.Size = new System.Drawing.Size(180, 45);
            this.btnEvents.TabIndex = 0;
            this.btnEvents.Text = "1.  Manage Events";
            this.btnEvents.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnEvents.UseVisualStyleBackColor = false;
            this.btnEvents.Click += new System.EventHandler(this.btnEvents_Click);
            //
            // btnRegister
            //
            this.btnRegister.BackColor = System.Drawing.Color.White;
            this.btnRegister.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRegister.Location = new System.Drawing.Point(15, 75);
            this.btnRegister.Name = "btnRegister";
            this.btnRegister.Size = new System.Drawing.Size(180, 45);
            this.btnRegister.TabIndex = 1;
            this.btnRegister.Text = "2.  Register Participants";
            this.btnRegister.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnRegister.UseVisualStyleBackColor = false;
            this.btnRegister.Click += new System.EventHandler(this.btnRegister_Click);
            //
            // btnAttendance
            //
            this.btnAttendance.BackColor = System.Drawing.Color.White;
            this.btnAttendance.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAttendance.Location = new System.Drawing.Point(15, 130);
            this.btnAttendance.Name = "btnAttendance";
            this.btnAttendance.Size = new System.Drawing.Size(180, 45);
            this.btnAttendance.TabIndex = 2;
            this.btnAttendance.Text = "3.  Track Attendance";
            this.btnAttendance.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnAttendance.UseVisualStyleBackColor = false;
            this.btnAttendance.Click += new System.EventHandler(this.btnAttendance_Click);
            //
            // btnReports
            //
            this.btnReports.BackColor = System.Drawing.Color.White;
            this.btnReports.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReports.Location = new System.Drawing.Point(15, 185);
            this.btnReports.Name = "btnReports";
            this.btnReports.Size = new System.Drawing.Size(180, 45);
            this.btnReports.TabIndex = 3;
            this.btnReports.Text = "4.  Participant Lists";
            this.btnReports.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnReports.UseVisualStyleBackColor = false;
            this.btnReports.Click += new System.EventHandler(this.btnReports_Click);
            //
            // btnExit
            //
            this.btnExit.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnExit.BackColor = System.Drawing.Color.FromArgb(250, 228, 228);
            this.btnExit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExit.Location = new System.Drawing.Point(15, 430);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(180, 40);
            this.btnExit.TabIndex = 4;
            this.btnExit.Text = "Exit";
            this.btnExit.UseVisualStyleBackColor = false;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            //
            // lblEventsCount
            //
            this.lblEventsCount.BackColor = System.Drawing.Color.White;
            this.lblEventsCount.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblEventsCount.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblEventsCount.Location = new System.Drawing.Point(230, 90);
            this.lblEventsCount.Name = "lblEventsCount";
            this.lblEventsCount.Size = new System.Drawing.Size(160, 70);
            this.lblEventsCount.Text = "Events";
            this.lblEventsCount.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // lblParticipantsCount
            //
            this.lblParticipantsCount.BackColor = System.Drawing.Color.White;
            this.lblParticipantsCount.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblParticipantsCount.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblParticipantsCount.Location = new System.Drawing.Point(405, 90);
            this.lblParticipantsCount.Name = "lblParticipantsCount";
            this.lblParticipantsCount.Size = new System.Drawing.Size(160, 70);
            this.lblParticipantsCount.Text = "Participants";
            this.lblParticipantsCount.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // lblRegistrationsCount
            //
            this.lblRegistrationsCount.BackColor = System.Drawing.Color.White;
            this.lblRegistrationsCount.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblRegistrationsCount.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblRegistrationsCount.Location = new System.Drawing.Point(580, 90);
            this.lblRegistrationsCount.Name = "lblRegistrationsCount";
            this.lblRegistrationsCount.Size = new System.Drawing.Size(160, 70);
            this.lblRegistrationsCount.Text = "Registrations";
            this.lblRegistrationsCount.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // lblAttendedCount
            //
            this.lblAttendedCount.BackColor = System.Drawing.Color.White;
            this.lblAttendedCount.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblAttendedCount.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblAttendedCount.Location = new System.Drawing.Point(755, 90);
            this.lblAttendedCount.Name = "lblAttendedCount";
            this.lblAttendedCount.Size = new System.Drawing.Size(160, 70);
            this.lblAttendedCount.Text = "Checked in";
            this.lblAttendedCount.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // lblOverview
            //
            this.lblOverview.AutoSize = true;
            this.lblOverview.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblOverview.Location = new System.Drawing.Point(227, 178);
            this.lblOverview.Name = "lblOverview";
            this.lblOverview.Text = "Events overview";
            //
            // dgvOverview
            //
            this.dgvOverview.AllowUserToAddRows = false;
            this.dgvOverview.AllowUserToDeleteRows = false;
            this.dgvOverview.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvOverview.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvOverview.BackgroundColor = System.Drawing.Color.White;
            this.dgvOverview.Location = new System.Drawing.Point(230, 205);
            this.dgvOverview.MultiSelect = false;
            this.dgvOverview.Name = "dgvOverview";
            this.dgvOverview.ReadOnly = true;
            this.dgvOverview.RowHeadersVisible = false;
            this.dgvOverview.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvOverview.Size = new System.Drawing.Size(685, 335);
            this.dgvOverview.TabIndex = 2;
            //
            // MainForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb(248, 249, 252);
            this.ClientSize = new System.Drawing.Size(940, 560);
            this.Controls.Add(this.dgvOverview);
            this.Controls.Add(this.lblOverview);
            this.Controls.Add(this.lblAttendedCount);
            this.Controls.Add(this.lblRegistrationsCount);
            this.Controls.Add(this.lblParticipantsCount);
            this.Controls.Add(this.lblEventsCount);
            this.Controls.Add(this.pnlMenu);
            this.Controls.Add(this.pnlHeader);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.MinimumSize = new System.Drawing.Size(956, 599);
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Event Registration System - Dashboard";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.MainForm_FormClosing);
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.pnlMenu.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvOverview)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.Panel pnlMenu;
        private System.Windows.Forms.Button btnEvents;
        private System.Windows.Forms.Button btnRegister;
        private System.Windows.Forms.Button btnAttendance;
        private System.Windows.Forms.Button btnReports;
        private System.Windows.Forms.Button btnExit;
        private System.Windows.Forms.Label lblEventsCount;
        private System.Windows.Forms.Label lblParticipantsCount;
        private System.Windows.Forms.Label lblRegistrationsCount;
        private System.Windows.Forms.Label lblAttendedCount;
        private System.Windows.Forms.Label lblOverview;
        private System.Windows.Forms.DataGridView dgvOverview;
    }
}
