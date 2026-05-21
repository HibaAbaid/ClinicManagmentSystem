using ClinicManagement.Data;
using System.Data.SQLite;

namespace ClinicManagement.Forms;

public partial class PrescriptionForm : Form
{

    public PrescriptionForm()
    {
        InitializeComponent();
        LoadCombos();
        LoadPrescriptions();
    }

    private void LoadCombos()
    {
        var patients = DatabaseHelper.ExecuteQuery("SELECT Id, Name FROM Patients ORDER BY Name");
        cmbPatient.DisplayMember = "Name";
        cmbPatient.ValueMember   = "Id";
        cmbPatient.DataSource    = patients;

        var doctors = DatabaseHelper.ExecuteQuery("SELECT Id, Name FROM Doctors ORDER BY Name");
        cmbDoctor.DisplayMember = "Name";
        cmbDoctor.ValueMember   = "Id";
        cmbDoctor.DataSource    = doctors;
        txtMedicine.Text = string.Empty;
    }

    private void LoadPrescriptions()
    {
        var dt = DatabaseHelper.ExecuteQuery(@"
            SELECT pr.Id,
                   p.Name  AS Patient,
                   d.Name  AS Doctor,
                   m.Name  AS Medicine,
                   pr.Dose,
                   pr.Frequency,
                   pr.Duration,
                   pr.PrescDate AS [Date]
            FROM Prescriptions pr
            JOIN Patients  p ON pr.PatientId  = p.Id
            JOIN Doctors   d ON pr.DoctorId   = d.Id
            JOIN Medicines m ON pr.MedicineId = m.Id
            ORDER BY pr.PrescDate DESC");
        dgvPrescriptions.DataSource = dt;
        if (dgvPrescriptions.Columns.Contains("Id"))
            dgvPrescriptions.Columns["Id"]!.Visible = false;
    }

    private void btnAdd_Click(object sender, EventArgs e)
    {
        if (!ValidateInput(out string err)) { ShowError(err); return; }

        DatabaseHelper.ExecuteNonQuery(
            @"INSERT INTO Prescriptions (PatientId, DoctorId, MedicineId, Dose, Frequency, Duration, PrescDate)
              VALUES (@p, @d, @m, @dose, @freq, @dur, @dt)",
            new SQLiteParameter("@p", Convert.ToInt32(cmbPatient.SelectedValue)),
            new SQLiteParameter("@d", Convert.ToInt32(cmbDoctor.SelectedValue)),
            // medicine may be typed by user; get or create the medicine id
            new SQLiteParameter("@m", GetOrCreateMedicineId(txtMedicine.Text.Trim())),
            new SQLiteParameter("@dose", txtDose.Text.Trim()),
            new SQLiteParameter("@freq", txtFrequency.Text.Trim()),
            new SQLiteParameter("@dur", txtDuration.Text.Trim()),
            new SQLiteParameter("@dt", dtpPrescDate.Value));
        LoadPrescriptions();
        MessageBox.Show("Prescription added successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private bool ValidateInput(out string error)
    {
        error = "";
        if (cmbPatient.SelectedItem == null) { error = "Please select a patient."; return false; }
        if (cmbDoctor.SelectedItem == null) { error = "Please select a doctor."; return false; }
        if (string.IsNullOrWhiteSpace(txtMedicine.Text)) { error = "Please enter a medicine name.";  return false; }
        if (string.IsNullOrWhiteSpace(txtDose.Text))     { error = "Dose is required.";          return false; }
        if (string.IsNullOrWhiteSpace(txtFrequency.Text)){ error = "Frequency is required.";     return false; }
        if (string.IsNullOrWhiteSpace(txtDuration.Text)) { error = "Duration is required.";      return false; }
        return true;
    }

    private void ShowError(string msg) =>
        MessageBox.Show(msg, "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);

    private int GetOrCreateMedicineId(string name)
    {
        if (string.IsNullOrWhiteSpace(name)) return 0;

        // First check if it already exists
        var dt = DatabaseHelper.ExecuteQuery(
            "SELECT Id FROM Medicines WHERE Name = @name LIMIT 1",
            new SQLiteParameter("@name", name));
        if (dt.Rows.Count > 0)
            return Convert.ToInt32(dt.Rows[0]["Id"]);

        // Insert AND retrieve the new id in ONE connection
        var idObj = DatabaseHelper.ExecuteScalar(
            "INSERT INTO Medicines (Name) VALUES (@name); SELECT last_insert_rowid();",
            new SQLiteParameter("@name", name));
        return Convert.ToInt32(idObj ?? 0);
    }

}
