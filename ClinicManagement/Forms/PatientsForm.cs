using ClinicManagement.Data;
using System.Data.SQLite;

namespace ClinicManagement.Forms;

public partial class PatientsForm : Form
{
    private int selectedId = -1;

    public PatientsForm()
    {
        InitializeComponent();
        LoadPatients();
    }

    private void LoadPatients()
    {
        // Execute SELECT query and store result in DataTable --> dt table in memory, similar to a spreadsheet or database table.
        var dt = DatabaseHelper.ExecuteQuery("SELECT Id, Name, Age, Gender FROM Patients ORDER BY Name");
        dgvPatients.DataSource = dt;
        // Check if Id column exists
        if (dgvPatients.Columns.Contains("Id"))
        // Hide Id column because user does not need to see database IDs
            dgvPatients.Columns["Id"]!.Visible = false;
    }

    private void dgvPatients_CellClick(object sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0) return;
        var row = dgvPatients.Rows[e.RowIndex];
        selectedId = Convert.ToInt32(row.Cells["Id"].Value);
        txtName.Text = row.Cells["Name"].Value?.ToString();
        nudAge.Value = Convert.ToInt32(row.Cells["Age"].Value);
        cmbGender.SelectedItem = row.Cells["Gender"].Value?.ToString();
    }

    private void btnAdd_Click(object sender, EventArgs e)
    {
        if (!ValidateInput(out string err)) { ShowError(err); return; }
        DatabaseHelper.ExecuteNonQuery(
            "INSERT INTO Patients (Name, Age, Gender) VALUES (@n, @a, @g)",
            new SQLiteParameter("@n", txtName.Text.Trim()),
            new SQLiteParameter("@a", (int)nudAge.Value),
            new SQLiteParameter("@g", cmbGender.SelectedItem!.ToString()));
        LoadPatients();
        ClearForm();
        MessageBox.Show("Patient added successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void btnUpdate_Click(object sender, EventArgs e)
    {
        if (selectedId < 0) { ShowError("Please select a patient to update."); return; }
        if (!ValidateInput(out string err)) { ShowError(err); return; }
        DatabaseHelper.ExecuteNonQuery(
            "UPDATE Patients SET Name=@n, Age=@a, Gender=@g WHERE Id=@id",
            new SQLiteParameter("@n", txtName.Text.Trim()),
            new SQLiteParameter("@a", (int)nudAge.Value),
            new SQLiteParameter("@g", cmbGender.SelectedItem!.ToString()),
            new SQLiteParameter("@id", selectedId));
        LoadPatients();
        ClearForm();
        MessageBox.Show("Patient updated successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void btnDelete_Click(object sender, EventArgs e)
    {
        if (selectedId < 0) { ShowError("Please select a patient to delete."); return; }
        if (MessageBox.Show("Delete this patient?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
        {
            DatabaseHelper.ExecuteNonQuery("DELETE FROM Patients WHERE Id=@id",
                new SQLiteParameter("@id", selectedId));
            LoadPatients();
            ClearForm();
        }
    }

    private void btnClear_Click(object sender, EventArgs e) => ClearForm(); // lambda operator --> used to make code shorter and cleaner.

    private void ClearForm()
    {
        selectedId = -1;
        txtName.Text = "";
        nudAge.Value = 25;
        cmbGender.SelectedIndex = 0;
    }

    // Method to validate user input
    private bool ValidateInput(out string error)
    {
        error = "";
        if (string.IsNullOrWhiteSpace(txtName.Text)) { error = "Name is required."; return false; }
        if (cmbGender.SelectedItem == null) { error = "Please select a gender."; return false; }
        // Everything valid
        return true;
    }

    private void ShowError(string msg) =>
        MessageBox.Show(msg, "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
}
