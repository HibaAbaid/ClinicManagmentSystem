using ClinicManagement.Data;
using System.Data.SQLite;

namespace ClinicManagement.Forms;

public partial class DoctorsForm : Form
{
    private int selectedId = -1;

    public DoctorsForm()
    {
        InitializeComponent();
        LoadDoctors();
    }

    private void LoadDoctors()
    {   // dt variable holding DataTable, DataSource displays it in the DataGridView
        var dt = DatabaseHelper.ExecuteQuery("SELECT Id, Name, Specialization, Gender FROM Doctors ORDER BY Name");
        dgvDoctors.DataSource = dt;
        if (dgvDoctors.Columns.Contains("Id"))
            dgvDoctors.Columns["Id"]!.Visible = false;
    }

    private void dgvDoctors_CellClick(object sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0) return;
        var row = dgvDoctors.Rows[e.RowIndex];
        selectedId = Convert.ToInt32(row.Cells["Id"].Value);
        txtName.Text = row.Cells["Name"].Value?.ToString();
        txtSpecialization.Text = row.Cells["Specialization"].Value?.ToString();
        cmbGender.SelectedItem = row.Cells["Gender"].Value?.ToString();
    }

    private void btnAdd_Click(object sender, EventArgs e)
    {
        // validation check for input fields
        if (!ValidateInput(out string err)) { ShowError(err); return; }
        DatabaseHelper.ExecuteNonQuery(
            "INSERT INTO Doctors (Name, Specialization, Gender) VALUES (@n, @s, @g)",
            new SQLiteParameter("@n", txtName.Text.Trim()),
            new SQLiteParameter("@s", txtSpecialization.Text.Trim()),
            new SQLiteParameter("@g", cmbGender.SelectedItem!.ToString()));
        LoadDoctors();
        ClearForm();
        MessageBox.Show("Doctor added successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void btnUpdate_Click(object sender, EventArgs e)
    {
        if (selectedId < 0) { ShowError("Please select a doctor to update."); return; }
        if (!ValidateInput(out string err)) { ShowError(err); return; }
        DatabaseHelper.ExecuteNonQuery(
            "UPDATE Doctors SET Name=@n, Specialization=@s, Gender=@g WHERE Id=@id",
            new SQLiteParameter("@n", txtName.Text.Trim()),
            new SQLiteParameter("@s", txtSpecialization.Text.Trim()),
            new SQLiteParameter("@g", cmbGender.SelectedItem!.ToString()),
            new SQLiteParameter("@id", selectedId));
        LoadDoctors();
        ClearForm();
        MessageBox.Show("Doctor updated successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void btnDelete_Click(object sender, EventArgs e)
    {
        if (selectedId < 0) { ShowError("Please select a doctor to delete."); return; }
        if (MessageBox.Show("Delete this doctor?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
        {
            DatabaseHelper.ExecuteNonQuery("DELETE FROM Doctors WHERE Id=@id",
                new SQLiteParameter("@id", selectedId));
            LoadDoctors();
            ClearForm();
        }
    }

    private void btnClear_Click(object sender, EventArgs e) => ClearForm();

    private void ClearForm()
    {
        selectedId = -1;
        txtName.Text = "";
        txtSpecialization.Text = "";
        cmbGender.SelectedIndex = 0;
    }

    private bool ValidateInput(out string error)
    {
        error = "";
        if (string.IsNullOrWhiteSpace(txtName.Text)) { error = "Name is required."; return false; }
        if (string.IsNullOrWhiteSpace(txtSpecialization.Text)) { error = "Specialization is required."; return false; }
        return true;
    }

    private void ShowError(string msg) =>
        MessageBox.Show(msg, "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
}
