using ClinicManagement.Data;
using System.Data.SQLite;

namespace ClinicManagement.Forms;

public partial class UsersForm : Form
{
    private int selectedId = -1;

    public UsersForm()
    {
        InitializeComponent();
        LoadUsers();
    }

    private void LoadUsers()
    {
        var dt = DatabaseHelper.ExecuteQuery("SELECT Id, Username, Role FROM Users ORDER BY Username");
        dgvUsers.DataSource = dt;
        if (dgvUsers.Columns.Contains("Id"))
            dgvUsers.Columns["Id"]!.Visible = false;
    }

    private void dgvUsers_CellClick(object sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0) return;
        var row = dgvUsers.Rows[e.RowIndex];
        selectedId        = Convert.ToInt32(row.Cells["Id"].Value);
        txtUsername.Text  = row.Cells["Username"].Value?.ToString();
        txtPassword.Text  = "";   // never populate password field
        cmbRole.SelectedItem = row.Cells["Role"].Value?.ToString();
    }

    private void btnAdd_Click(object sender, EventArgs e)
    {
        if (!ValidateInput(out string err, requirePassword: true)) { ShowError(err); return; }

        // Check duplicate
        var exists = DatabaseHelper.ExecuteScalar(
            "SELECT COUNT(*) FROM Users WHERE Username=@u",
            new SQLiteParameter("@u", txtUsername.Text.Trim()));
        if (Convert.ToInt64(exists ?? 0L) > 0) { ShowError("Username already exists."); return; }

        DatabaseHelper.ExecuteNonQuery(
            "INSERT INTO Users (Username, PasswordHash, Role) VALUES (@u, @h, @r)",
            new SQLiteParameter("@u", txtUsername.Text.Trim()),
            new SQLiteParameter("@h", BCrypt.Net.BCrypt.HashPassword(txtPassword.Text)),
            new SQLiteParameter("@r", cmbRole.SelectedItem!.ToString()));

        LoadUsers();
        ClearForm();
        MessageBox.Show("User added successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void btnUpdate_Click(object sender, EventArgs e)
    {
        if (selectedId < 0) { ShowError("Please select a user to update."); return; }
        if (!ValidateInput(out string err, requirePassword: false)) { ShowError(err); return; }

        if (!string.IsNullOrWhiteSpace(txtPassword.Text))
        {
            // Update username, role AND password
            DatabaseHelper.ExecuteNonQuery(
                "UPDATE Users SET Username=@u, PasswordHash=@h, Role=@r WHERE Id=@id",
                new SQLiteParameter("@u",  txtUsername.Text.Trim()),
                new SQLiteParameter("@h",  BCrypt.Net.BCrypt.HashPassword(txtPassword.Text)),
                new SQLiteParameter("@r",  cmbRole.SelectedItem!.ToString()),
                new SQLiteParameter("@id", selectedId));
        }
        else
        {
            // Update username and role only
            DatabaseHelper.ExecuteNonQuery(
                "UPDATE Users SET Username=@u, Role=@r WHERE Id=@id",
                new SQLiteParameter("@u",  txtUsername.Text.Trim()),
                new SQLiteParameter("@r",  cmbRole.SelectedItem!.ToString()),
                new SQLiteParameter("@id", selectedId));
        }

        LoadUsers();
        ClearForm();
        MessageBox.Show("User updated successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void btnDelete_Click(object sender, EventArgs e)
    {
        if (selectedId < 0) { ShowError("Please select a user to delete."); return; }

        // Prevent deleting the last admin
        var adminCount = Convert.ToInt64(DatabaseHelper.ExecuteScalar(
            "SELECT COUNT(*) FROM Users WHERE Role='Admin'") ?? 0L);
        var thisRole = cmbRole.SelectedItem?.ToString();
        if (thisRole == "Admin" && adminCount <= 1)
        {
            ShowError("Cannot delete the only Admin account.");
            return;
        }

        if (MessageBox.Show("Delete this user?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
        {
            DatabaseHelper.ExecuteNonQuery("DELETE FROM Users WHERE Id=@id",
                new SQLiteParameter("@id", selectedId));
            LoadUsers();
            ClearForm();
        }
    }

    private void btnClear_Click(object sender, EventArgs e) => ClearForm();

    private void ClearForm()
    {
        selectedId        = -1;
        txtUsername.Text  = "";
        txtPassword.Text  = "";
        cmbRole.SelectedIndex = 0;
    }

    private bool ValidateInput(out string error, bool requirePassword)
    {
        error = "";
        if (string.IsNullOrWhiteSpace(txtUsername.Text)) { error = "Username is required."; return false; }
        if (requirePassword && string.IsNullOrWhiteSpace(txtPassword.Text)) { error = "Password is required."; return false; }
        if (cmbRole.SelectedItem == null) { error = "Please select a role."; return false; }
        return true;
    }

    private void ShowError(string msg) =>
        MessageBox.Show(msg, "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
}
