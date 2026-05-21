using ClinicManagement.Data;

namespace ClinicManagement.Forms;

public partial class DashboardForm : Form
{
    public DashboardForm()
    {
        InitializeComponent();
        // always apply layout so runtime and designer use the same final look
        // 3 cols x 2 rows: each card 274w x 90h, gap 10
        SetupStatCard(this.pnlPatientStat,  this.lblPatientCount,      this.lblPatientLabel,
                      "0", "Total Patients",   0, 0, System.Drawing.Color.FromArgb(52, 152, 219));
        SetupStatCard(this.pnlDoctorStat,   this.lblDoctorCount,       this.lblDoctorLabel,
                      "0", "Total Doctors",    0, 1, System.Drawing.Color.FromArgb(39, 174, 96));
        SetupStatCard(this.pnlApptStat,     this.lblAppointmentCount,  this.lblApptLabel,
                      "0", "Appointments",     0, 2, System.Drawing.Color.FromArgb(155, 89, 182));
        SetupStatCard(this.pnlUnpaidStat,   this.lblUnpaidCount,       this.lblUnpaidLabel,
                      "0", "Unpaid Bills",     1, 0, System.Drawing.Color.FromArgb(231, 76, 60));
        SetupStatCard(this.pnlRevenueStat,  this.lblRevenueCount,      this.lblRevenueLabel,
                      "Rs 0", "Total Revenue", 1, 1, System.Drawing.Color.FromArgb(230, 126, 34));
        SetupStatCard(this.pnlPrescStat,    this.lblPrescriptionCount, this.lblPrescLabel,
                      "0", "Prescriptions",   1, 2, System.Drawing.Color.FromArgb(22, 160, 133));

        // nav buttons
        SetupNavButton(this.btnPatients,      "Patients",      0, 0, this.btnPatients_Click);
        SetupNavButton(this.btnDoctors,       "Doctors",       0, 1, this.btnDoctors_Click);
        SetupNavButton(this.btnAppointments,  "Appointments",  0, 2, this.btnAppointments_Click);
        SetupNavButton(this.btnBilling,       "Billing",       1, 0, this.btnBilling_Click);
        SetupNavButton(this.btnPrescriptions, "Prescriptions", 1, 1, this.btnPrescriptions_Click);
        SetupNavButton(this.btnUsers,         "Users",         1, 2, this.btnUsers_Click);

        // only run data loading at runtime (not in designer)
        if (System.ComponentModel.LicenseManager.UsageMode != System.ComponentModel.LicenseUsageMode.Designtime)
        {
            LoadStats();
        }
    }

    private void LoadStats()
    {
        long patients      = (long)(DatabaseHelper.ExecuteScalar("SELECT COUNT(*) FROM Patients")     ?? 0L);
        long doctors       = (long)(DatabaseHelper.ExecuteScalar("SELECT COUNT(*) FROM Doctors")      ?? 0L);
        long appointments  = (long)(DatabaseHelper.ExecuteScalar("SELECT COUNT(*) FROM Appointments") ?? 0L);
        long unpaidBills   = (long)(DatabaseHelper.ExecuteScalar("SELECT COUNT(*) FROM Bills WHERE PaidAmount = 0") ?? 0L);
        object? rev        = DatabaseHelper.ExecuteScalar("SELECT COALESCE(SUM(PaidAmount),0) FROM Bills");
        decimal revenue    = Convert.ToDecimal(rev ?? 0m);
        long prescriptions = (long)(DatabaseHelper.ExecuteScalar("SELECT COUNT(*) FROM Prescriptions") ?? 0L);

        lblPatientCount.Text      = patients.ToString();
        lblDoctorCount.Text       = doctors.ToString();
        lblAppointmentCount.Text  = appointments.ToString();
        lblUnpaidCount.Text       = unpaidBills.ToString();
        lblRevenueCount.Text      = $"Rs {revenue:N0}";
        lblPrescriptionCount.Text = prescriptions.ToString();
    }

    private void btnPatients_Click(object sender, EventArgs e)
    {
        using var f = new PatientsForm();
        f.ShowDialog();
        LoadStats();
    }

    private void btnDoctors_Click(object sender, EventArgs e)
    {
        using var f = new DoctorsForm();
        f.ShowDialog();
        LoadStats();
    }

    private void btnAppointments_Click(object sender, EventArgs e)
    {
        using var f = new AppointmentsForm();
        f.ShowDialog();
        LoadStats();
    }

    private void btnBilling_Click(object sender, EventArgs e)
    {
        using var f = new BillingForm();
        f.ShowDialog();
        LoadStats();
    }

    private void btnPrescriptions_Click(object sender, EventArgs e)
    {
        using var f = new PrescriptionForm();
        f.ShowDialog();
        LoadStats();
    }

    private void btnUsers_Click(object sender, EventArgs e)
    {
        using var f = new UsersForm();
        f.ShowDialog();
        LoadStats();
    }

    private void btnLogout_Click(object sender, EventArgs e)
    {
        this.Close();
    }

    // moved helper methods from Designer to code-behind so designer can render controls
    private void SetupStatCard(
        System.Windows.Forms.Panel card,
        System.Windows.Forms.Label countLbl,
        System.Windows.Forms.Label nameLbl,
        string countText, string nameText,
        int row, int col,
        System.Drawing.Color color)
    {
        const int W = 391, H = 150, gap = 15;

        card.BackColor = color;
        card.Size      = new System.Drawing.Size(W, H);
        // center the grid inside the parent container
        var parent = card.Parent as System.Windows.Forms.Control;
        int originX = 0, originY = 0;
        if (parent != null)
        {
            int totalW = 3 * W + 2 * gap;
            int totalH = 2 * H + gap;
            originX = Math.Max(0, (parent.ClientSize.Width - totalW) / 2);
            originY = Math.Max(0, (parent.ClientSize.Height - totalH) / 2);
        }
        card.Location  = new System.Drawing.Point(originX + col * (W + gap), originY + row * (H + gap));
        card.Controls.Add(countLbl);
        card.Controls.Add(nameLbl);

        countLbl.AutoSize  = false;
        countLbl.Dock      = System.Windows.Forms.DockStyle.None;
        countLbl.Font      = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold);
        countLbl.ForeColor = System.Drawing.Color.White;
        countLbl.Location  = new System.Drawing.Point(0, 10);
        countLbl.Size      = new System.Drawing.Size(W, 77);
        countLbl.Text      = countText;
        countLbl.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

        nameLbl.AutoSize  = false;
        nameLbl.Font      = new System.Drawing.Font("Segoe UI", 8.5F);
        nameLbl.ForeColor = System.Drawing.Color.FromArgb(230, 255, 255, 255);
        nameLbl.Location  = new System.Drawing.Point(0, 100);
        nameLbl.Size      = new System.Drawing.Size(W, 37);
        nameLbl.Text      = nameText;
        nameLbl.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
    }

    private void SetupNavButton(
        System.Windows.Forms.Button btn,
        string text, int row, int col,
        System.EventHandler handler)
    {
        const int W = 391, H = 120, gap = 15;

        btn.BackColor              = System.Drawing.Color.FromArgb(50, 50, 50);
        btn.FlatStyle              = System.Windows.Forms.FlatStyle.Flat;
        btn.FlatAppearance.BorderSize = 0;
        btn.Font                   = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
        btn.ForeColor              = System.Drawing.Color.White;
        btn.Size                   = new System.Drawing.Size(W, H);
        // center the grid of buttons inside parent
        var parent = btn.Parent as System.Windows.Forms.Control;
        int originX = 0, originY = 0;
        if (parent != null)
        {
            int totalW = 3 * W + 2 * gap;
            int totalH = 2 * H + gap;
            originX = Math.Max(0, (parent.ClientSize.Width - totalW) / 2);
            originY = Math.Max(0, (parent.ClientSize.Height - totalH) / 2);
        }
        btn.Location               = new System.Drawing.Point(originX + col * (W + gap), originY + row * (H + gap));
        btn.Text                   = text;
        btn.Cursor                 = System.Windows.Forms.Cursors.Hand;
        btn.UseVisualStyleBackColor = false;
        btn.Click                 += handler;
    }
}
