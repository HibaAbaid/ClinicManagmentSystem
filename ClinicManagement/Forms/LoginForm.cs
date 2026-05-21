using ClinicManagement.Data;
using System.Data.SQLite;

namespace ClinicManagement.Forms;

public partial class LoginForm : Form
{
    public LoginForm()
    {
        InitializeComponent();
    }

    private void btnLogin_Click(object sender, EventArgs e)
    {
        lblError.Text = "";
        string username = txtUsername.Text.Trim();
        string password = txtPassword.Text;

        if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
        {
            lblError.Text = "Please enter username and password.";
            return;
        }

        var result = DatabaseHelper.ExecuteQuery(
            "SELECT PasswordHash FROM Users WHERE Username = @u",
            new SQLiteParameter("@u", username));

        if (result.Rows.Count == 0)
        {
            lblError.Text = "Invalid username or password.";
            return;
        }

        string hash = result.Rows[0]["PasswordHash"].ToString()!;
        if (!BCrypt.Net.BCrypt.Verify(password, hash))
        {
            lblError.Text = "Invalid username or password.";
            return;
        }

        var dashboard = new DashboardForm();
        dashboard.Show();
        this.Hide();
        dashboard.FormClosed += (s, args) => this.Close();
    }
}
