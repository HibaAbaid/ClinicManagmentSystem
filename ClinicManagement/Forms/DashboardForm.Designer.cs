namespace ClinicManagement.Forms;

partial class DashboardForm
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null)) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        pnlHeader = new Panel();
        lblAppTitle = new Label();
        btnLogout = new Button();
        pnlStats = new Panel();
        pnlPatientStat = new Panel();
        lblPatientCount = new Label();
        lblPatientLabel = new Label();
        pnlDoctorStat = new Panel();
        lblDoctorCount = new Label();
        lblDoctorLabel = new Label();
        pnlApptStat = new Panel();
        lblAppointmentCount = new Label();
        lblApptLabel = new Label();
        pnlUnpaidStat = new Panel();
        lblUnpaidCount = new Label();
        lblUnpaidLabel = new Label();
        pnlRevenueStat = new Panel();
        lblRevenueCount = new Label();
        lblRevenueLabel = new Label();
        pnlPrescStat = new Panel();
        lblPrescriptionCount = new Label();
        lblPrescLabel = new Label();
        pnlNavButtons = new Panel();
        btnPatients = new Button();
        btnDoctors = new Button();
        btnAppointments = new Button();
        btnBilling = new Button();
        btnPrescriptions = new Button();
        btnUsers = new Button();
        pnlHeader.SuspendLayout();
        pnlStats.SuspendLayout();
        pnlPatientStat.SuspendLayout();
        pnlDoctorStat.SuspendLayout();
        pnlApptStat.SuspendLayout();
        pnlUnpaidStat.SuspendLayout();
        pnlRevenueStat.SuspendLayout();
        pnlPrescStat.SuspendLayout();
        pnlNavButtons.SuspendLayout();
        SuspendLayout();
        // 
        // pnlHeader
        // 
        pnlHeader.BackColor = Color.FromArgb(30, 30, 30);
        pnlHeader.Controls.Add(lblAppTitle);
        pnlHeader.Controls.Add(btnLogout);
        pnlHeader.Dock = DockStyle.Top;
        pnlHeader.Location = new Point(0, 0);
        pnlHeader.Margin = new Padding(6, 8, 6, 8);
        pnlHeader.Name = "pnlHeader";
        pnlHeader.Size = new Size(1286, 93);
        pnlHeader.TabIndex = 0;
        // 
        // lblAppTitle
        // 
        lblAppTitle.AutoSize = true;
        lblAppTitle.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
        lblAppTitle.ForeColor = Color.White;
        lblAppTitle.Location = new Point(33, 42);
        lblAppTitle.Margin = new Padding(6, 0, 6, 0);
        lblAppTitle.Name = "lblAppTitle";
        lblAppTitle.Size = new Size(344, 36);
        lblAppTitle.TabIndex = 0;
        lblAppTitle.Text = "Clinic Management System";
        // 
        // btnLogout
        // 
        btnLogout.BackColor = Color.FromArgb(180, 30, 30);
        btnLogout.Cursor = Cursors.Hand;
        btnLogout.FlatAppearance.BorderSize = 0;
        btnLogout.FlatStyle = FlatStyle.Flat;
        btnLogout.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
        btnLogout.ForeColor = Color.White;
        btnLogout.Location = new Point(1157, 22);
        btnLogout.Margin = new Padding(6, 8, 6, 8);
        btnLogout.Name = "btnLogout";
        btnLogout.Size = new Size(114, 50);
        btnLogout.TabIndex = 1;
        btnLogout.Text = "Logout";
        btnLogout.UseVisualStyleBackColor = false;
        btnLogout.Click += btnLogout_Click;
        // 
        // pnlStats
        // 
        pnlStats.BackColor = Color.FromArgb(245, 245, 245);
        pnlStats.Controls.Add(pnlPatientStat);
        pnlStats.Controls.Add(pnlDoctorStat);
        pnlStats.Controls.Add(pnlApptStat);
        pnlStats.Controls.Add(pnlUnpaidStat);
        pnlStats.Controls.Add(pnlRevenueStat);
        pnlStats.Controls.Add(pnlPrescStat);
        pnlStats.Location = new Point(17, 110);
        pnlStats.Margin = new Padding(6, 8, 6, 8);
        pnlStats.Name = "pnlStats";
        pnlStats.Size = new Size(1251, 350);
        pnlStats.TabIndex = 1;
        // 
        // pnlPatientStat
        // 
        pnlPatientStat.BackColor = Color.FromArgb(52, 152, 219);
        pnlPatientStat.Controls.Add(lblPatientCount);
        pnlPatientStat.Controls.Add(lblPatientLabel);
        pnlPatientStat.Location = new Point(0, 0);
        pnlPatientStat.Margin = new Padding(6, 8, 6, 8);
        pnlPatientStat.Name = "pnlPatientStat";
        pnlPatientStat.Size = new Size(391, 150);
        pnlPatientStat.TabIndex = 0;
        // 
        // lblPatientCount
        // 
        lblPatientCount.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
        lblPatientCount.ForeColor = Color.White;
        lblPatientCount.Location = new Point(0, 17);
        lblPatientCount.Margin = new Padding(6, 0, 6, 0);
        lblPatientCount.Name = "lblPatientCount";
        lblPatientCount.Size = new Size(391, 77);
        lblPatientCount.TabIndex = 0;
        lblPatientCount.Text = "0";
        lblPatientCount.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // lblPatientLabel
        // 
        lblPatientLabel.Font = new Font("Segoe UI", 8.5F);
        lblPatientLabel.ForeColor = Color.White;
        lblPatientLabel.Location = new Point(0, 100);
        lblPatientLabel.Margin = new Padding(6, 0, 6, 0);
        lblPatientLabel.Name = "lblPatientLabel";
        lblPatientLabel.Size = new Size(391, 37);
        lblPatientLabel.TabIndex = 1;
        lblPatientLabel.Text = "Total Patients";
        lblPatientLabel.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // pnlDoctorStat
        // 
        pnlDoctorStat.BackColor = Color.FromArgb(39, 174, 96);
        pnlDoctorStat.Controls.Add(lblDoctorCount);
        pnlDoctorStat.Controls.Add(lblDoctorLabel);
        pnlDoctorStat.Location = new Point(406, 0);
        pnlDoctorStat.Margin = new Padding(6, 8, 6, 8);
        pnlDoctorStat.Name = "pnlDoctorStat";
        pnlDoctorStat.Size = new Size(391, 150);
        pnlDoctorStat.TabIndex = 1;
        // 
        // lblDoctorCount
        // 
        lblDoctorCount.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
        lblDoctorCount.ForeColor = Color.White;
        lblDoctorCount.Location = new Point(0, 17);
        lblDoctorCount.Margin = new Padding(6, 0, 6, 0);
        lblDoctorCount.Name = "lblDoctorCount";
        lblDoctorCount.Size = new Size(391, 77);
        lblDoctorCount.TabIndex = 0;
        lblDoctorCount.Text = "0";
        lblDoctorCount.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // lblDoctorLabel
        // 
        lblDoctorLabel.Font = new Font("Segoe UI", 8.5F);
        lblDoctorLabel.ForeColor = Color.White;
        lblDoctorLabel.Location = new Point(0, 100);
        lblDoctorLabel.Margin = new Padding(6, 0, 6, 0);
        lblDoctorLabel.Name = "lblDoctorLabel";
        lblDoctorLabel.Size = new Size(391, 37);
        lblDoctorLabel.TabIndex = 1;
        lblDoctorLabel.Text = "Total Doctors";
        lblDoctorLabel.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // pnlApptStat
        // 
        pnlApptStat.BackColor = Color.FromArgb(155, 89, 182);
        pnlApptStat.Controls.Add(lblAppointmentCount);
        pnlApptStat.Controls.Add(lblApptLabel);
        pnlApptStat.Location = new Point(811, 0);
        pnlApptStat.Margin = new Padding(6, 8, 6, 8);
        pnlApptStat.Name = "pnlApptStat";
        pnlApptStat.Size = new Size(391, 150);
        pnlApptStat.TabIndex = 2;
        // 
        // lblAppointmentCount
        // 
        lblAppointmentCount.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
        lblAppointmentCount.ForeColor = Color.White;
        lblAppointmentCount.Location = new Point(0, 17);
        lblAppointmentCount.Margin = new Padding(6, 0, 6, 0);
        lblAppointmentCount.Name = "lblAppointmentCount";
        lblAppointmentCount.Size = new Size(391, 77);
        lblAppointmentCount.TabIndex = 0;
        lblAppointmentCount.Text = "0";
        lblAppointmentCount.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // lblApptLabel
        // 
        lblApptLabel.Font = new Font("Segoe UI", 8.5F);
        lblApptLabel.ForeColor = Color.White;
        lblApptLabel.Location = new Point(0, 100);
        lblApptLabel.Margin = new Padding(6, 0, 6, 0);
        lblApptLabel.Name = "lblApptLabel";
        lblApptLabel.Size = new Size(391, 37);
        lblApptLabel.TabIndex = 1;
        lblApptLabel.Text = "Appointments";
        lblApptLabel.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // pnlUnpaidStat
        // 
        pnlUnpaidStat.BackColor = Color.FromArgb(231, 76, 60);
        pnlUnpaidStat.Controls.Add(lblUnpaidCount);
        pnlUnpaidStat.Controls.Add(lblUnpaidLabel);
        pnlUnpaidStat.Location = new Point(0, 167);
        pnlUnpaidStat.Margin = new Padding(6, 8, 6, 8);
        pnlUnpaidStat.Name = "pnlUnpaidStat";
        pnlUnpaidStat.Size = new Size(391, 150);
        pnlUnpaidStat.TabIndex = 3;
        // 
        // lblUnpaidCount
        // 
        lblUnpaidCount.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
        lblUnpaidCount.ForeColor = Color.White;
        lblUnpaidCount.Location = new Point(0, 17);
        lblUnpaidCount.Margin = new Padding(6, 0, 6, 0);
        lblUnpaidCount.Name = "lblUnpaidCount";
        lblUnpaidCount.Size = new Size(391, 77);
        lblUnpaidCount.TabIndex = 0;
        lblUnpaidCount.Text = "0";
        lblUnpaidCount.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // lblUnpaidLabel
        // 
        lblUnpaidLabel.Font = new Font("Segoe UI", 8.5F);
        lblUnpaidLabel.ForeColor = Color.White;
        lblUnpaidLabel.Location = new Point(0, 100);
        lblUnpaidLabel.Margin = new Padding(6, 0, 6, 0);
        lblUnpaidLabel.Name = "lblUnpaidLabel";
        lblUnpaidLabel.Size = new Size(391, 37);
        lblUnpaidLabel.TabIndex = 1;
        lblUnpaidLabel.Text = "Unpaid Bills";
        lblUnpaidLabel.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // pnlRevenueStat
        // 
        pnlRevenueStat.BackColor = Color.FromArgb(230, 126, 34);
        pnlRevenueStat.Controls.Add(lblRevenueCount);
        pnlRevenueStat.Controls.Add(lblRevenueLabel);
        pnlRevenueStat.Location = new Point(406, 167);
        pnlRevenueStat.Margin = new Padding(6, 8, 6, 8);
        pnlRevenueStat.Name = "pnlRevenueStat";
        pnlRevenueStat.Size = new Size(391, 150);
        pnlRevenueStat.TabIndex = 4;
        // 
        // lblRevenueCount
        // 
        lblRevenueCount.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
        lblRevenueCount.ForeColor = Color.White;
        lblRevenueCount.Location = new Point(0, 17);
        lblRevenueCount.Margin = new Padding(6, 0, 6, 0);
        lblRevenueCount.Name = "lblRevenueCount";
        lblRevenueCount.Size = new Size(391, 77);
        lblRevenueCount.TabIndex = 0;
        lblRevenueCount.Text = "Rs 0";
        lblRevenueCount.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // lblRevenueLabel
        // 
        lblRevenueLabel.Font = new Font("Segoe UI", 8.5F);
        lblRevenueLabel.ForeColor = Color.White;
        lblRevenueLabel.Location = new Point(0, 100);
        lblRevenueLabel.Margin = new Padding(6, 0, 6, 0);
        lblRevenueLabel.Name = "lblRevenueLabel";
        lblRevenueLabel.Size = new Size(391, 37);
        lblRevenueLabel.TabIndex = 1;
        lblRevenueLabel.Text = "Total Revenue";
        lblRevenueLabel.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // pnlPrescStat
        // 
        pnlPrescStat.BackColor = Color.FromArgb(22, 160, 133);
        pnlPrescStat.Controls.Add(lblPrescriptionCount);
        pnlPrescStat.Controls.Add(lblPrescLabel);
        pnlPrescStat.Location = new Point(811, 167);
        pnlPrescStat.Margin = new Padding(6, 8, 6, 8);
        pnlPrescStat.Name = "pnlPrescStat";
        pnlPrescStat.Size = new Size(391, 150);
        pnlPrescStat.TabIndex = 5;
        // 
        // lblPrescriptionCount
        // 
        lblPrescriptionCount.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
        lblPrescriptionCount.ForeColor = Color.White;
        lblPrescriptionCount.Location = new Point(0, 17);
        lblPrescriptionCount.Margin = new Padding(6, 0, 6, 0);
        lblPrescriptionCount.Name = "lblPrescriptionCount";
        lblPrescriptionCount.Size = new Size(391, 77);
        lblPrescriptionCount.TabIndex = 0;
        lblPrescriptionCount.Text = "0";
        lblPrescriptionCount.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // lblPrescLabel
        // 
        lblPrescLabel.Font = new Font("Segoe UI", 8.5F);
        lblPrescLabel.ForeColor = Color.White;
        lblPrescLabel.Location = new Point(0, 100);
        lblPrescLabel.Margin = new Padding(6, 0, 6, 0);
        lblPrescLabel.Name = "lblPrescLabel";
        lblPrescLabel.Size = new Size(391, 37);
        lblPrescLabel.TabIndex = 1;
        lblPrescLabel.Text = "Prescriptions";
        lblPrescLabel.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // pnlNavButtons
        // 
        pnlNavButtons.BackColor = Color.FromArgb(245, 245, 245);
        pnlNavButtons.Controls.Add(btnPatients);
        pnlNavButtons.Controls.Add(btnDoctors);
        pnlNavButtons.Controls.Add(btnAppointments);
        pnlNavButtons.Controls.Add(btnBilling);
        pnlNavButtons.Controls.Add(btnPrescriptions);
        pnlNavButtons.Controls.Add(btnUsers);
        pnlNavButtons.Location = new Point(17, 483);
        pnlNavButtons.Margin = new Padding(6, 8, 6, 8);
        pnlNavButtons.Name = "pnlNavButtons";
        pnlNavButtons.Size = new Size(1251, 292);
        pnlNavButtons.TabIndex = 2;
        // 
        // btnPatients
        // 
        btnPatients.BackColor = Color.FromArgb(50, 50, 50);
        btnPatients.Cursor = Cursors.Hand;
        btnPatients.FlatAppearance.BorderSize = 0;
        btnPatients.FlatStyle = FlatStyle.Flat;
        btnPatients.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnPatients.ForeColor = Color.White;
        btnPatients.Location = new Point(0, 0);
        btnPatients.Margin = new Padding(6, 8, 6, 8);
        btnPatients.Name = "btnPatients";
        btnPatients.Size = new Size(391, 120);
        btnPatients.TabIndex = 0;
        btnPatients.Text = "Patients";
        btnPatients.UseVisualStyleBackColor = false;
        // 
        // btnDoctors
        // 
        btnDoctors.BackColor = Color.FromArgb(50, 50, 50);
        btnDoctors.Cursor = Cursors.Hand;
        btnDoctors.FlatAppearance.BorderSize = 0;
        btnDoctors.FlatStyle = FlatStyle.Flat;
        btnDoctors.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnDoctors.ForeColor = Color.White;
        btnDoctors.Location = new Point(406, 0);
        btnDoctors.Margin = new Padding(6, 8, 6, 8);
        btnDoctors.Name = "btnDoctors";
        btnDoctors.Size = new Size(391, 120);
        btnDoctors.TabIndex = 1;
        btnDoctors.Text = "Doctors";
        btnDoctors.UseVisualStyleBackColor = false;
        // 
        // btnAppointments
        // 
        btnAppointments.BackColor = Color.FromArgb(50, 50, 50);
        btnAppointments.Cursor = Cursors.Hand;
        btnAppointments.FlatAppearance.BorderSize = 0;
        btnAppointments.FlatStyle = FlatStyle.Flat;
        btnAppointments.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnAppointments.ForeColor = Color.White;
        btnAppointments.Location = new Point(811, 0);
        btnAppointments.Margin = new Padding(6, 8, 6, 8);
        btnAppointments.Name = "btnAppointments";
        btnAppointments.Size = new Size(391, 120);
        btnAppointments.TabIndex = 2;
        btnAppointments.Text = "Appointments";
        btnAppointments.UseVisualStyleBackColor = false;
        // 
        // btnBilling
        // 
        btnBilling.BackColor = Color.FromArgb(50, 50, 50);
        btnBilling.Cursor = Cursors.Hand;
        btnBilling.FlatAppearance.BorderSize = 0;
        btnBilling.FlatStyle = FlatStyle.Flat;
        btnBilling.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnBilling.ForeColor = Color.White;
        btnBilling.Location = new Point(0, 137);
        btnBilling.Margin = new Padding(6, 8, 6, 8);
        btnBilling.Name = "btnBilling";
        btnBilling.Size = new Size(391, 120);
        btnBilling.TabIndex = 3;
        btnBilling.Text = "Billing";
        btnBilling.UseVisualStyleBackColor = false;
        // 
        // btnPrescriptions
        // 
        btnPrescriptions.BackColor = Color.FromArgb(50, 50, 50);
        btnPrescriptions.Cursor = Cursors.Hand;
        btnPrescriptions.FlatAppearance.BorderSize = 0;
        btnPrescriptions.FlatStyle = FlatStyle.Flat;
        btnPrescriptions.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnPrescriptions.ForeColor = Color.White;
        btnPrescriptions.Location = new Point(406, 137);
        btnPrescriptions.Margin = new Padding(6, 8, 6, 8);
        btnPrescriptions.Name = "btnPrescriptions";
        btnPrescriptions.Size = new Size(391, 120);
        btnPrescriptions.TabIndex = 4;
        btnPrescriptions.Text = "Prescriptions";
        btnPrescriptions.UseVisualStyleBackColor = false;
        // 
        // btnUsers
        // 
        btnUsers.BackColor = Color.FromArgb(50, 50, 50);
        btnUsers.Cursor = Cursors.Hand;
        btnUsers.FlatAppearance.BorderSize = 0;
        btnUsers.FlatStyle = FlatStyle.Flat;
        btnUsers.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnUsers.ForeColor = Color.White;
        btnUsers.Location = new Point(811, 137);
        btnUsers.Margin = new Padding(6, 8, 6, 8);
        btnUsers.Name = "btnUsers";
        btnUsers.Size = new Size(391, 120);
        btnUsers.TabIndex = 5;
        btnUsers.Text = "Users";
        btnUsers.UseVisualStyleBackColor = false;
        // 
        // DashboardForm
        // 
        AutoScaleDimensions = new SizeF(10F, 25F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(245, 245, 245);
        ClientSize = new Size(1286, 817);
        Controls.Add(pnlHeader);
        Controls.Add(pnlStats);
        Controls.Add(pnlNavButtons);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        Margin = new Padding(6, 8, 6, 8);
        MaximizeBox = false;
        Name = "DashboardForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Dashboard — Clinic Management System";
        pnlHeader.ResumeLayout(false);
        pnlHeader.PerformLayout();
        pnlStats.ResumeLayout(false);
        pnlPatientStat.ResumeLayout(false);
        pnlDoctorStat.ResumeLayout(false);
        pnlApptStat.ResumeLayout(false);
        pnlUnpaidStat.ResumeLayout(false);
        pnlRevenueStat.ResumeLayout(false);
        pnlPrescStat.ResumeLayout(false);
        pnlNavButtons.ResumeLayout(false);
        ResumeLayout(false);
    }

    // helper methods moved to code-behind (DashboardForm.cs) to keep designer stable

    // ── Field declarations ────────────────────────────────────────────────────

    private System.Windows.Forms.Panel  pnlHeader;
    private System.Windows.Forms.Label  lblAppTitle;
    private System.Windows.Forms.Button btnLogout;

    private System.Windows.Forms.Panel  pnlStats;
    private System.Windows.Forms.Panel  pnlPatientStat;
    private System.Windows.Forms.Label  lblPatientCount;
    private System.Windows.Forms.Label  lblPatientLabel;
    private System.Windows.Forms.Panel  pnlDoctorStat;
    private System.Windows.Forms.Label  lblDoctorCount;
    private System.Windows.Forms.Label  lblDoctorLabel;
    private System.Windows.Forms.Panel  pnlApptStat;
    private System.Windows.Forms.Label  lblAppointmentCount;
    private System.Windows.Forms.Label  lblApptLabel;
    private System.Windows.Forms.Panel  pnlUnpaidStat;
    private System.Windows.Forms.Label  lblUnpaidCount;
    private System.Windows.Forms.Label  lblUnpaidLabel;
    private System.Windows.Forms.Panel  pnlRevenueStat;
    private System.Windows.Forms.Label  lblRevenueCount;
    private System.Windows.Forms.Label  lblRevenueLabel;
    private System.Windows.Forms.Panel  pnlPrescStat;
    private System.Windows.Forms.Label  lblPrescriptionCount;
    private System.Windows.Forms.Label  lblPrescLabel;

    private System.Windows.Forms.Panel  pnlNavButtons;
    private System.Windows.Forms.Button btnPatients;
    private System.Windows.Forms.Button btnDoctors;
    private System.Windows.Forms.Button btnAppointments;
    private System.Windows.Forms.Button btnBilling;
    private System.Windows.Forms.Button btnPrescriptions;
    private System.Windows.Forms.Button btnUsers;

    // footer removed
}
