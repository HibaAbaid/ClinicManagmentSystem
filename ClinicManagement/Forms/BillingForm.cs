using ClinicManagement.Data;
using ClinicManagement.Models;
using System.Collections;
using System.Data.SQLite;
using System.Security.Policy;
using System.Xml.Linq;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Menu;

namespace ClinicManagement.Forms;

public partial class BillingForm : Form
{
    private int selectedId = -1;

    public BillingForm()
    {
        InitializeComponent();
        LoadCombos();
        LoadBills();
    }

    private void LoadCombos()
    {
        var patients = DatabaseHelper.ExecuteQuery("SELECT Id, Name FROM Patients ORDER BY Name");
        cmbPatient.DisplayMember = "Name";
        cmbPatient.ValueMember   = "Id";
        cmbPatient.DataSource = patients;
    }

    private void LoadBills()
    {
        var dt = DatabaseHelper.ExecuteQuery(@"
            SELECT b.Id,
                   p.Name         AS Patient,
                   m.Name         AS Medicine,
                   b.PaidAmount   AS [Paid Amount],
                   b.TotalBillAmount AS [Total Bill Amount],
                   b.BillDate     AS [Bill Date]
            FROM Bills b
            JOIN Patients  p ON b.PatientId  = p.Id
            JOIN Medicines m ON b.MedicineId = m.Id
            ORDER BY b.BillDate DESC");
        dgvBills.DataSource = dt;
        if (dgvBills.Columns.Contains("Id"))
            dgvBills.Columns["Id"]!.Visible = false;
    }

    private void dgvBills_CellClick(object sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0) return;
        var row = dgvBills.Rows[e.RowIndex];
        selectedId = Convert.ToInt32(row.Cells["Id"].Value);

        var dt = DatabaseHelper.ExecuteQuery(
            "SELECT PatientId, MedicineId, PaidAmount, TotalBillAmount, BillDate FROM Bills WHERE Id=@id",
            new SQLiteParameter("@id", selectedId));

        if (dt.Rows.Count == 0) return;
        var r = dt.Rows[0];
        // Automatically selects patient in dropdown
        cmbPatient.SelectedValue = Convert.ToInt32(r["PatientId"]);

        txtMedicine.Text = row.Cells["Medicine"].Value?.ToString() ?? string.Empty;

        nudAmount.Value = Convert.ToDecimal(r["PaidAmount"]);
        nudTotal.Value = Convert.ToDecimal(r["TotalBillAmount"]);
        dtpBillDate.Value = DateTime.Parse(r["BillDate"].ToString()!);
    }

    private void btnAdd_Click(object sender, EventArgs e)
    {
        if (!ValidateInput(out string err)) { ShowError(err); return; }
       

        DatabaseHelper.ExecuteNonQuery(
            "INSERT INTO Bills (PatientId, MedicineId, PaidAmount, TotalBillAmount, BillDate) VALUES (@p, @m, @a, @t, @d)",
            new SQLiteParameter("@p", GetComboSelectedId(cmbPatient)),
            new SQLiteParameter("@m", GetOrCreateMedicineId(txtMedicine.Text.Trim())),
            new SQLiteParameter("@a", nudAmount.Value),
            new SQLiteParameter("@t", nudTotal.Value),
            new SQLiteParameter("@d", dtpBillDate.Value.ToString("yyyy-MM-dd")));

        LoadBills();
        ClearForm();
        MessageBox.Show("Bill added successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void btnUpdate_Click(object sender, EventArgs e)
    {
        if (selectedId < 0) { ShowError("Please select a bill to update."); return; }
        if (!ValidateInput(out string err)) { ShowError(err); return; }

        DatabaseHelper.ExecuteNonQuery(
            "UPDATE Bills SET PatientId=@p, MedicineId=@m, PaidAmount=@a, TotalBillAmount=@t, BillDate=@d WHERE Id=@id",
            new SQLiteParameter("@p", GetComboSelectedId(cmbPatient)),
            new SQLiteParameter("@m",  GetOrCreateMedicineId(txtMedicine.Text.Trim())),
            new SQLiteParameter("@a",  nudAmount.Value),
            new SQLiteParameter("@t",  nudTotal.Value),
            new SQLiteParameter("@d",  dtpBillDate.Value.ToString("yyyy-MM-dd")),
            new SQLiteParameter("@id", selectedId));

        LoadBills();
        ClearForm();
        MessageBox.Show("Bill updated successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void btnDelete_Click(object sender, EventArgs e)
    {
        if (selectedId < 0) { ShowError("Please select a bill to delete."); return; }
        if (MessageBox.Show("Delete this bill?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
        {
            DatabaseHelper.ExecuteNonQuery("DELETE FROM Bills WHERE Id=@id",
                new SQLiteParameter("@id", selectedId));
            LoadBills();
            ClearForm();
        }
    }

    private void btnClear_Click(object sender, EventArgs e) => ClearForm();

    private void ClearForm()
    {
        selectedId       = -1;
        nudAmount.Value  = 0;
        nudTotal.Value   = 0;
        dtpBillDate.Value = DateTime.Today;
        if (cmbPatient.Items.Count  > 0) cmbPatient.SelectedIndex  = 0;
        txtMedicine.Text = string.Empty;
    }

    private bool ValidateInput(out string error)
    {
        error = ""; if (cmbPatient.SelectedValue  == null) { error = "Please select a patient.";  return false; }
        if (string.IsNullOrWhiteSpace(txtMedicine.Text)) { error = "Please enter a medicine name."; return false; }
        if (nudAmount.Value < 0) { error = "Paid amount cannot be negative."; return false; }
        if (nudTotal.Value  < 0) { error = "Total bill amount cannot be negative."; return false; }
        return true;
    }

    private void ShowError(string msg) =>
        MessageBox.Show(msg, "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);

    private int GetOrCreateMedicineId(string name)
    {
        if (string.IsNullOrWhiteSpace(name)) return 0;

        // First check if it already exists 
        // If yes → return its ID
        // If no → insert new medicine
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

    private static int GetComboSelectedId(ComboBox cmb)
    {
        //Safely gets ID from ComboBox
        if (cmb.SelectedItem is System.Data.DataRowView drv)
            return Convert.ToInt32(drv.Row["Id"]);
        return Convert.ToInt32(cmb.SelectedValue ?? 0);
    }
}
