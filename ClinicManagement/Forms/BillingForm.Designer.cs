namespace ClinicManagement.Forms;

partial class BillingForm
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null)) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        this.pnlHeader   = new System.Windows.Forms.Panel();
        this.lblTitle    = new System.Windows.Forms.Label();
        this.lblPatient  = new System.Windows.Forms.Label();
        this.cmbPatient  = new System.Windows.Forms.ComboBox();
        this.lblMedicine = new System.Windows.Forms.Label();
        this.txtMedicine = new System.Windows.Forms.TextBox();
        this.lblAmount   = new System.Windows.Forms.Label();
        this.nudAmount   = new System.Windows.Forms.NumericUpDown();
        this.lblTotal    = new System.Windows.Forms.Label();
        this.nudTotal    = new System.Windows.Forms.NumericUpDown();
        this.lblBillDate = new System.Windows.Forms.Label();
        this.dtpBillDate = new System.Windows.Forms.DateTimePicker();
        this.btnAdd      = new System.Windows.Forms.Button();
        this.btnUpdate   = new System.Windows.Forms.Button();
        this.btnDelete   = new System.Windows.Forms.Button();
        this.btnClear    = new System.Windows.Forms.Button();
        this.dgvBills    = new System.Windows.Forms.DataGridView();

        this.pnlHeader.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)this.nudAmount).BeginInit();
        ((System.ComponentModel.ISupportInitialize)this.nudTotal).BeginInit();
        ((System.ComponentModel.ISupportInitialize)this.dgvBills).BeginInit();
        this.SuspendLayout();

        // ── Header ───────────────────────────────────────────────────────────
        this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(230, 126, 34);
        this.pnlHeader.Dock      = System.Windows.Forms.DockStyle.Top;
        this.pnlHeader.Height    = 50;
        this.pnlHeader.Controls.Add(this.lblTitle);

        this.lblTitle.AutoSize  = true;
        this.lblTitle.Font      = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
        this.lblTitle.ForeColor = System.Drawing.Color.White;
        this.lblTitle.Location  = new System.Drawing.Point(16, 12);
        this.lblTitle.Text      = "Billing Management";

        // ── Row 1: Patient & Medicine ─────────────────────────────────────────
        this.lblPatient.AutoSize = true;
        this.lblPatient.Font     = new System.Drawing.Font("Segoe UI", 9F);
        this.lblPatient.Location = new System.Drawing.Point(14, 66);
        this.lblPatient.Text     = "Patient:";

        this.cmbPatient.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this.cmbPatient.Font          = new System.Drawing.Font("Segoe UI", 9F);
        this.cmbPatient.Location      = new System.Drawing.Point(100, 62);
        this.cmbPatient.Size          = new System.Drawing.Size(220, 26);

        this.lblMedicine.AutoSize = true;
        this.lblMedicine.Font     = new System.Drawing.Font("Segoe UI", 9F);
        this.lblMedicine.Location = new System.Drawing.Point(350, 66);
        this.lblMedicine.Text     = "Medicine:";

        // txtMedicine
        // 
        txtMedicine.Font = new System.Drawing.Font("Segoe UI", 9F);
        txtMedicine.Location = new System.Drawing.Point(440, 62);
        txtMedicine.Size = new System.Drawing.Size(220, 26);

        // ── Row 2: Amount & Date ──────────────────────────────────────────────
        this.lblAmount.AutoSize = true;
        this.lblAmount.Font     = new System.Drawing.Font("Segoe UI", 9F);
        this.lblAmount.Location = new System.Drawing.Point(14, 110);
        this.lblAmount.Text     = "Paid Amount (Rs):";

        this.nudAmount.DecimalPlaces = 2;
        this.nudAmount.Maximum       = 9999999;
        this.nudAmount.Font          = new System.Drawing.Font("Segoe UI", 9F);
        this.nudAmount.Location      = new System.Drawing.Point(150, 107);
        this.nudAmount.Size          = new System.Drawing.Size(170, 26);

        this.lblBillDate.AutoSize = true;
        this.lblBillDate.Font     = new System.Drawing.Font("Segoe UI", 9F);
        this.lblBillDate.Location = new System.Drawing.Point(350, 110);
        this.lblBillDate.Text     = "Bill Date:";

        this.dtpBillDate.Font     = new System.Drawing.Font("Segoe UI", 9F);
        this.dtpBillDate.Format   = System.Windows.Forms.DateTimePickerFormat.Short;
        this.dtpBillDate.Location = new System.Drawing.Point(440, 107);
        this.dtpBillDate.Size     = new System.Drawing.Size(170, 26);

        // ── Row 3: Total Bill Amount ──────────────────────────────────────────
        this.lblTotal.AutoSize = true;
        this.lblTotal.Font     = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
        this.lblTotal.ForeColor = System.Drawing.Color.FromArgb(192, 57, 43);
        this.lblTotal.Location = new System.Drawing.Point(14, 151);
        this.lblTotal.Text     = "Total Bill Amount (Rs):";

        this.nudTotal.DecimalPlaces = 2;
        this.nudTotal.Maximum       = 9999999;
        this.nudTotal.Font          = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
        this.nudTotal.ForeColor     = System.Drawing.Color.FromArgb(192, 57, 43);
        this.nudTotal.Location      = new System.Drawing.Point(175, 148);
        this.nudTotal.Size          = new System.Drawing.Size(170, 26);

        // ── Row 4: Buttons ────────────────────────────────────────────────────
        this.btnAdd.BackColor              = System.Drawing.Color.FromArgb(39, 174, 96);
        this.btnAdd.FlatStyle              = System.Windows.Forms.FlatStyle.Flat;
        this.btnAdd.FlatAppearance.BorderSize = 0;
        this.btnAdd.Font                   = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
        this.btnAdd.ForeColor              = System.Drawing.Color.White;
        this.btnAdd.Location               = new System.Drawing.Point(14, 190);
        this.btnAdd.Size                   = new System.Drawing.Size(110, 34);
        this.btnAdd.Text                   = "Add Bill";
        this.btnAdd.UseVisualStyleBackColor = false;
        this.btnAdd.Cursor                 = System.Windows.Forms.Cursors.Hand;
        this.btnAdd.Click                 += new System.EventHandler(this.btnAdd_Click);

        this.btnUpdate.BackColor              = System.Drawing.Color.FromArgb(52, 152, 219);
        this.btnUpdate.FlatStyle              = System.Windows.Forms.FlatStyle.Flat;
        this.btnUpdate.FlatAppearance.BorderSize = 0;
        this.btnUpdate.Font                   = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
        this.btnUpdate.ForeColor              = System.Drawing.Color.White;
        this.btnUpdate.Location               = new System.Drawing.Point(134, 190);
        this.btnUpdate.Size                   = new System.Drawing.Size(110, 34);
        this.btnUpdate.Text                   = "Update";
        this.btnUpdate.UseVisualStyleBackColor = false;
        this.btnUpdate.Cursor                 = System.Windows.Forms.Cursors.Hand;
        this.btnUpdate.Click                 += new System.EventHandler(this.btnUpdate_Click);

        this.btnDelete.BackColor              = System.Drawing.Color.FromArgb(192, 57, 43);
        this.btnDelete.FlatStyle              = System.Windows.Forms.FlatStyle.Flat;
        this.btnDelete.FlatAppearance.BorderSize = 0;
        this.btnDelete.Font                   = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
        this.btnDelete.ForeColor              = System.Drawing.Color.White;
        this.btnDelete.Location               = new System.Drawing.Point(254, 190);
        this.btnDelete.Size                   = new System.Drawing.Size(110, 34);
        this.btnDelete.Text                   = "Delete";
        this.btnDelete.UseVisualStyleBackColor = false;
        this.btnDelete.Cursor                 = System.Windows.Forms.Cursors.Hand;
        this.btnDelete.Click                 += new System.EventHandler(this.btnDelete_Click);

        this.btnClear.BackColor              = System.Drawing.Color.FromArgb(100, 100, 100);
        this.btnClear.FlatStyle              = System.Windows.Forms.FlatStyle.Flat;
        this.btnClear.FlatAppearance.BorderSize = 0;
        this.btnClear.Font                   = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
        this.btnClear.ForeColor              = System.Drawing.Color.White;
        this.btnClear.Location               = new System.Drawing.Point(374, 190);
        this.btnClear.Size                   = new System.Drawing.Size(110, 34);
        this.btnClear.Text                   = "Clear";
        this.btnClear.UseVisualStyleBackColor = false;
        this.btnClear.Cursor                 = System.Windows.Forms.Cursors.Hand;
        this.btnClear.Click                 += new System.EventHandler(this.btnClear_Click);

        // dgvBills

        this.dgvBills.AllowUserToAddRows = false;
        this.dgvBills.AllowUserToDeleteRows = false;
        this.dgvBills.AutoSizeColumnsMode   = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
        this.dgvBills.BackgroundColor       = System.Drawing.Color.White;
        this.dgvBills.BorderStyle           = System.Windows.Forms.BorderStyle.FixedSingle;
        this.dgvBills.Font                  = new System.Drawing.Font("Segoe UI", 9F);
        this.dgvBills.Location              = new System.Drawing.Point(14, 240);
        this.dgvBills.ReadOnly              = true;
        this.dgvBills.RowTemplate.Height    = 28;
        this.dgvBills.SelectionMode         = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
        this.dgvBills.Size                  = new System.Drawing.Size(856, 310);
        this.dgvBills.Anchor                = System.Windows.Forms.AnchorStyles.Top
                                            | System.Windows.Forms.AnchorStyles.Bottom
                                            | System.Windows.Forms.AnchorStyles.Left
                                            | System.Windows.Forms.AnchorStyles.Right;
        this.dgvBills.CellClick            += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvBills_CellClick);
        var colId = new System.Windows.Forms.DataGridViewTextBoxColumn();
        var colPatient = new System.Windows.Forms.DataGridViewTextBoxColumn();
        var colMedicine = new System.Windows.Forms.DataGridViewTextBoxColumn();
        var colPaidAmount= new System.Windows.Forms.DataGridViewTextBoxColumn();
        var colTotalBillAmount = new System.Windows.Forms.DataGridViewTextBoxColumn();
        var colBillDate = new System.Windows.Forms.DataGridViewTextBoxColumn();

        colId.Name = "Id"; colId.DataPropertyName = "Id"; colId.HeaderText = "Id"; colId.Visible = false;
        colPatient.Name = "Patient"; colPatient.DataPropertyName = "Patient"; colPatient.HeaderText = "Patient";
        colMedicine.Name = "Medicine"; colMedicine.DataPropertyName = "Medicine"; colMedicine.HeaderText = "Medicine";
        colPaidAmount.Name = "Paid Amount"; colPaidAmount.DataPropertyName = "Paid Amount"; colPaidAmount.HeaderText = "Paid Amount";
        colTotalBillAmount.Name = "Total Bill Amount"; colTotalBillAmount.DataPropertyName = "Total Bill Amount"; colTotalBillAmount.HeaderText = "Total Bill Amount";
        colBillDate.Name = "Bill Date"; colBillDate.DataPropertyName = "Bill Date"; colBillDate.HeaderText = "Bill Date";

        this.dgvBills.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { colId,
            colPatient,
            colMedicine,
            colPaidAmount,
            colTotalBillAmount,
            colBillDate});
        // ── Form ──────────────────────────────────────────────────────────────
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        this.AutoScaleMode       = System.Windows.Forms.AutoScaleMode.Font;
        this.BackColor           = System.Drawing.Color.FromArgb(245, 245, 245);
        this.ClientSize          = new System.Drawing.Size(884, 570);
        this.MinimumSize         = new System.Drawing.Size(884, 570);
        this.Controls.Add(this.pnlHeader);
        this.Controls.Add(this.lblPatient);
        this.Controls.Add(this.cmbPatient);
        this.Controls.Add(this.lblMedicine);
        this.Controls.Add(this.txtMedicine);
        this.Controls.Add(this.lblAmount);
        this.Controls.Add(this.nudAmount);
        this.Controls.Add(this.lblTotal);
        this.Controls.Add(this.nudTotal);
        this.Controls.Add(this.lblBillDate);
        this.Controls.Add(this.dtpBillDate);
        this.Controls.Add(this.btnAdd);
        this.Controls.Add(this.btnUpdate);
        this.Controls.Add(this.btnDelete);
        this.Controls.Add(this.btnClear);
        this.Controls.Add(this.dgvBills);
        this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Sizable;
        this.MaximizeBox     = true;
        this.Name            = "BillingForm";
        this.StartPosition   = System.Windows.Forms.FormStartPosition.CenterScreen;
        this.Text            = "Billing — Clinic Management System";

        this.pnlHeader.ResumeLayout(false);
        this.pnlHeader.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)this.nudAmount).EndInit();
        ((System.ComponentModel.ISupportInitialize)this.nudTotal).EndInit();
        ((System.ComponentModel.ISupportInitialize)this.dgvBills).EndInit();
        this.ResumeLayout(false);
        this.PerformLayout();
    }

    private System.Windows.Forms.Panel          pnlHeader;
    private System.Windows.Forms.Label          lblTitle;
    private System.Windows.Forms.Label          lblPatient;
    private System.Windows.Forms.ComboBox       cmbPatient;
    private System.Windows.Forms.Label          lblMedicine;
    private System.Windows.Forms.TextBox        txtMedicine;
    private System.Windows.Forms.Label          lblAmount;
    private System.Windows.Forms.NumericUpDown  nudAmount;
    private System.Windows.Forms.Label          lblTotal;
    private System.Windows.Forms.NumericUpDown  nudTotal;
    private System.Windows.Forms.Label          lblBillDate;
    private System.Windows.Forms.DateTimePicker dtpBillDate;
    private System.Windows.Forms.Button         btnAdd;
    private System.Windows.Forms.Button         btnUpdate;
    private System.Windows.Forms.Button         btnDelete;
    private System.Windows.Forms.Button         btnClear;
    private System.Windows.Forms.DataGridView   dgvBills;
    private System.Windows.Forms.DataGridViewTextBoxColumn colBillId;
    private System.Windows.Forms.DataGridViewTextBoxColumn colBillPatient;
    private System.Windows.Forms.DataGridViewTextBoxColumn colBillMedicine;
    private System.Windows.Forms.DataGridViewTextBoxColumn colBillPaid;
    private System.Windows.Forms.DataGridViewTextBoxColumn colBillTotal;
    private System.Windows.Forms.DataGridViewTextBoxColumn colBillDate;
}
