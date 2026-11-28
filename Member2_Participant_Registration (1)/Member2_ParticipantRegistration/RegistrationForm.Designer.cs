namespace EventRegistrationSystem
{
    partial class RegistrationForm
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
            this.lblEventInfo = new System.Windows.Forms.Label();
            this.grpParticipant = new System.Windows.Forms.GroupBox();
            this.lblFullName = new System.Windows.Forms.Label();
            this.txtFullName = new System.Windows.Forms.TextBox();
            this.lblEmail = new System.Windows.Forms.Label();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.lblPhone = new System.Windows.Forms.Label();
            this.txtPhone = new System.Windows.Forms.TextBox();
            this.btnRegister = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.lblRegistered = new System.Windows.Forms.Label();
            this.dgvRegistrations = new System.Windows.Forms.DataGridView();
            this.btnCancelRegistration = new System.Windows.Forms.Button();
            this.grpParticipant.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRegistrations)).BeginInit();
            this.SuspendLayout();
            //
            // lblTitle
            //
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(33, 64, 154);
            this.lblTitle.Location = new System.Drawing.Point(12, 9);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Text = "Register Participants";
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
            // lblEventInfo
            //
            this.lblEventInfo.AutoSize = true;
            this.lblEventInfo.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblEventInfo.ForeColor = System.Drawing.Color.FromArgb(40, 110, 60);
            this.lblEventInfo.Location = new System.Drawing.Point(480, 58);
            this.lblEventInfo.Name = "lblEventInfo";
            this.lblEventInfo.Text = "-";
            //
            // grpParticipant
            //
            this.grpParticipant.Controls.Add(this.lblFullName);
            this.grpParticipant.Controls.Add(this.txtFullName);
            this.grpParticipant.Controls.Add(this.lblEmail);
            this.grpParticipant.Controls.Add(this.txtEmail);
            this.grpParticipant.Controls.Add(this.lblPhone);
            this.grpParticipant.Controls.Add(this.txtPhone);
            this.grpParticipant.Controls.Add(this.btnRegister);
            this.grpParticipant.Controls.Add(this.btnClear);
            this.grpParticipant.Location = new System.Drawing.Point(15, 95);
            this.grpParticipant.Name = "grpParticipant";
            this.grpParticipant.Size = new System.Drawing.Size(330, 260);
            this.grpParticipant.TabIndex = 1;
            this.grpParticipant.TabStop = false;
            this.grpParticipant.Text = "Participant details";
            //
            // lblFullName
            //
            this.lblFullName.AutoSize = true;
            this.lblFullName.Location = new System.Drawing.Point(15, 28);
            this.lblFullName.Name = "lblFullName";
            this.lblFullName.Text = "Full name:";
            //
            // txtFullName
            //
            this.txtFullName.Location = new System.Drawing.Point(15, 48);
            this.txtFullName.MaxLength = 80;
            this.txtFullName.Name = "txtFullName";
            this.txtFullName.Size = new System.Drawing.Size(295, 25);
            this.txtFullName.TabIndex = 0;
            //
            // lblEmail
            //
            this.lblEmail.AutoSize = true;
            this.lblEmail.Location = new System.Drawing.Point(15, 83);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.Text = "Email address:";
            //
            // txtEmail
            //
            this.txtEmail.Location = new System.Drawing.Point(15, 103);
            this.txtEmail.MaxLength = 100;
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(295, 25);
            this.txtEmail.TabIndex = 1;
            //
            // lblPhone
            //
            this.lblPhone.AutoSize = true;
            this.lblPhone.Location = new System.Drawing.Point(15, 138);
            this.lblPhone.Name = "lblPhone";
            this.lblPhone.Text = "Phone (optional):";
            //
            // txtPhone
            //
            this.txtPhone.Location = new System.Drawing.Point(15, 158);
            this.txtPhone.MaxLength = 20;
            this.txtPhone.Name = "txtPhone";
            this.txtPhone.Size = new System.Drawing.Size(295, 25);
            this.txtPhone.TabIndex = 2;
            //
            // btnRegister
            //
            this.btnRegister.BackColor = System.Drawing.Color.FromArgb(220, 240, 222);
            this.btnRegister.Location = new System.Drawing.Point(15, 200);
            this.btnRegister.Name = "btnRegister";
            this.btnRegister.Size = new System.Drawing.Size(140, 40);
            this.btnRegister.TabIndex = 3;
            this.btnRegister.Text = "Register";
            this.btnRegister.UseVisualStyleBackColor = false;
            this.btnRegister.Click += new System.EventHandler(this.btnRegister_Click);
            //
            // btnClear
            //
            this.btnClear.Location = new System.Drawing.Point(170, 200);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(140, 40);
            this.btnClear.TabIndex = 4;
            this.btnClear.Text = "Clear";
            this.btnClear.UseVisualStyleBackColor = true;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            //
            // lblRegistered
            //
            this.lblRegistered.AutoSize = true;
            this.lblRegistered.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblRegistered.Location = new System.Drawing.Point(360, 98);
            this.lblRegistered.Name = "lblRegistered";
            this.lblRegistered.Text = "People registered for this event:";
            //
            // dgvRegistrations
            //
            this.dgvRegistrations.AllowUserToAddRows = false;
            this.dgvRegistrations.AllowUserToDeleteRows = false;
            this.dgvRegistrations.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvRegistrations.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvRegistrations.BackgroundColor = System.Drawing.Color.White;
            this.dgvRegistrations.Location = new System.Drawing.Point(360, 122);
            this.dgvRegistrations.MultiSelect = false;
            this.dgvRegistrations.Name = "dgvRegistrations";
            this.dgvRegistrations.ReadOnly = true;
            this.dgvRegistrations.RowHeadersVisible = false;
            this.dgvRegistrations.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvRegistrations.Size = new System.Drawing.Size(545, 360);
            this.dgvRegistrations.TabIndex = 2;
            //
            // btnCancelRegistration
            //
            this.btnCancelRegistration.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnCancelRegistration.BackColor = System.Drawing.Color.FromArgb(250, 228, 228);
            this.btnCancelRegistration.Location = new System.Drawing.Point(360, 492);
            this.btnCancelRegistration.Name = "btnCancelRegistration";
            this.btnCancelRegistration.Size = new System.Drawing.Size(220, 34);
            this.btnCancelRegistration.TabIndex = 3;
            this.btnCancelRegistration.Text = "Cancel Selected Registration";
            this.btnCancelRegistration.UseVisualStyleBackColor = false;
            this.btnCancelRegistration.Click += new System.EventHandler(this.btnCancelRegistration_Click);
            //
            // RegistrationForm
            //
            this.AcceptButton = this.btnRegister;
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(920, 540);
            this.Controls.Add(this.btnCancelRegistration);
            this.Controls.Add(this.dgvRegistrations);
            this.Controls.Add(this.lblRegistered);
            this.Controls.Add(this.grpParticipant);
            this.Controls.Add(this.lblEventInfo);
            this.Controls.Add(this.cboEvents);
            this.Controls.Add(this.lblEvent);
            this.Controls.Add(this.lblTitle);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.MinimizeBox = false;
            this.Name = "RegistrationForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Register Participants";
            this.Load += new System.EventHandler(this.RegistrationForm_Load);
            this.grpParticipant.ResumeLayout(false);
            this.grpParticipant.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRegistrations)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblEvent;
        private System.Windows.Forms.ComboBox cboEvents;
        private System.Windows.Forms.Label lblEventInfo;
        private System.Windows.Forms.GroupBox grpParticipant;
        private System.Windows.Forms.Label lblFullName;
        private System.Windows.Forms.TextBox txtFullName;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.Label lblPhone;
        private System.Windows.Forms.TextBox txtPhone;
        private System.Windows.Forms.Button btnRegister;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Label lblRegistered;
        private System.Windows.Forms.DataGridView dgvRegistrations;
        private System.Windows.Forms.Button btnCancelRegistration;
    }
}
