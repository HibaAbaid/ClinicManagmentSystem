using ClinicManagement.Data;
using System.Data.SQLite;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace ClinicManagement.Forms;

public partial class AppointmentsForm : Form
{
    private int selectedId = -1;

    public AppointmentsForm()
    {
        InitializeComponent();
        LoadCombos();
        LoadAppointments();
    }
    // loadcombos() fill/refresh ComboBoxes
    private void LoadCombos()
    {
        var patients = DatabaseHelper.ExecuteQuery("SELECT Id, Name FROM Patients ORDER BY Name");
        cmbPatient.DisplayMember = "Name"; // displaymember - visible text, valuemember - actual value
        cmbPatient.ValueMember = "Id";
        cmbPatient.DataSource = patients;

        var doctors = DatabaseHelper.ExecuteQuery("SELECT Id, Name FROM Doctors ORDER BY Name");
        cmbDoctor.DisplayMember = "Name";
        cmbDoctor.ValueMember = "Id";
        cmbDoctor.DataSource = doctors; // Fill ComboBox with doctor data.
    }

    private void LoadAppointments()
    {
        var dt = DatabaseHelper.ExecuteQuery(@"
            SELECT a.Id,
                   p.Name AS Patient,
                   d.Name AS Doctor,
                   a.AppointmentDate AS Date
            FROM Appointments a
            JOIN Patients p ON a.PatientId = p.Id
            JOIN Doctors  d ON a.DoctorId  = d.Id
            ORDER BY a.AppointmentDate DESC");
        dgvAppointments.DataSource = dt;
        if (dgvAppointments.Columns.Contains("Id"))
            dgvAppointments.Columns["Id"]!.Visible = false;
    }

    private void dgvAppointments_CellClick(object sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0) return;
        selectedId = Convert.ToInt32(dgvAppointments.Rows[e.RowIndex].Cells["Id"].Value);
    }

    private void btnAdd_Click(object sender, EventArgs e)
    {
        if (cmbPatient.SelectedValue == null) { ShowError("Please select a patient."); return; }
        if (cmbDoctor.SelectedValue == null)  { ShowError("Please select a doctor.");  return; }

        DatabaseHelper.ExecuteNonQuery(
            "INSERT INTO Appointments (PatientId, DoctorId, AppointmentDate) VALUES (@p, @d, @dt)",
            new SQLiteParameter("@p",  Convert.ToInt32(cmbPatient.SelectedValue)),
            new SQLiteParameter("@d",  Convert.ToInt32(cmbDoctor.SelectedValue)),
            new SQLiteParameter("@dt", dtpDate.Value));

        LoadAppointments();
        ClearForm();
        MessageBox.Show("Appointment added successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void btnDelete_Click(object sender, EventArgs e)
    {
        if (selectedId < 0) { ShowError("Please select an appointment to delete."); return; }
        if (MessageBox.Show("Delete this appointment?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
        {
            DatabaseHelper.ExecuteNonQuery("DELETE FROM Appointments WHERE Id=@id",
                new SQLiteParameter("@id", selectedId));
            LoadAppointments();
            ClearForm();
        }
    }

    private void btnClear_Click(object sender, EventArgs e) => ClearForm();

    private void ClearForm()
    {
        selectedId = -1;
        if (cmbPatient.Items.Count > 0) cmbPatient.SelectedIndex = 0;
        if (cmbDoctor.Items.Count > 0)  cmbDoctor.SelectedIndex  = 0;
        dtpDate.Value = DateTime.Today;
    }

    private void ShowError(string msg) =>
        MessageBox.Show(msg, "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
}
