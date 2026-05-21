namespace ClinicManagement.Forms;

partial class PatientsForm
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null)) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        this.lblTitle       = new System.Windows.Forms.Label();
        this.pnlForm        = new System.Windows.Forms.Panel();
        this.lblName        = new System.Windows.Forms.Label();
        this.txtName        = new System.Windows.Forms.TextBox();
        this.lblAge         = new System.Windows.Forms.Label();
        this.nudAge         = new System.Windows.Forms.NumericUpDown();
        this.lblGender      = new System.Windows.Forms.Label();
        this.cmbGender      = new System.Windows.Forms.ComboBox();
        this.btnAdd         = new System.Windows.Forms.Button();
        this.btnUpdate      = new System.Windows.Forms.Button();
        this.btnDelete      = new System.Windows.Forms.Button();
        this.btnClear       = new System.Windows.Forms.Button();
        this.dgvPatients    = new System.Windows.Forms.DataGridView();

        this.pnlForm.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(this.nudAge)).BeginInit();
        ((System.ComponentModel.ISupportInitialize)(this.dgvPatients)).BeginInit();
        this.SuspendLayout();

        // lblTitle
        this.lblTitle.AutoSize = true;
        this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
        this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(30, 30, 30);
        this.lblTitle.Location = new System.Drawing.Point(12, 12);
        this.lblTitle.Name = "lblTitle";
        this.lblTitle.TabIndex = 0;
        this.lblTitle.Text = "Patients Management";

        // pnlForm
        this.pnlForm.BackColor = System.Drawing.Color.FromArgb(250, 250, 250);
        this.pnlForm.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this.pnlForm.Controls.Add(this.lblName);
        this.pnlForm.Controls.Add(this.txtName);
        this.pnlForm.Controls.Add(this.lblAge);
        this.pnlForm.Controls.Add(this.nudAge);
        this.pnlForm.Controls.Add(this.lblGender);
        this.pnlForm.Controls.Add(this.cmbGender);
        this.pnlForm.Controls.Add(this.btnAdd);
        this.pnlForm.Controls.Add(this.btnUpdate);
        this.pnlForm.Controls.Add(this.btnDelete);
        this.pnlForm.Controls.Add(this.btnClear);
        this.pnlForm.Location = new System.Drawing.Point(12, 45);
        this.pnlForm.Name = "pnlForm";
        this.pnlForm.Size = new System.Drawing.Size(676, 115);
        this.pnlForm.TabIndex = 1;

        // lblName
        this.lblName.AutoSize = true;
        this.lblName.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
        this.lblName.Location = new System.Drawing.Point(10, 12);
        this.lblName.Name = "lblName";
        this.lblName.TabIndex = 0;
        this.lblName.Text = "Full Name:";

        // txtName
        this.txtName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this.txtName.Font = new System.Drawing.Font("Segoe UI", 9F);
        this.txtName.Location = new System.Drawing.Point(10, 30);
        this.txtName.Name = "txtName";
        this.txtName.Size = new System.Drawing.Size(200, 23);
        this.txtName.TabIndex = 1;

        // lblAge
        this.lblAge.AutoSize = true;
        this.lblAge.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
        this.lblAge.Location = new System.Drawing.Point(225, 12);
        this.lblAge.Name = "lblAge";
        this.lblAge.TabIndex = 2;
        this.lblAge.Text = "Age:";

        // nudAge
        this.nudAge.Font = new System.Drawing.Font("Segoe UI", 9F);
        this.nudAge.Location = new System.Drawing.Point(225, 30);
        this.nudAge.Maximum = new decimal(new int[] { 120, 0, 0, 0 });
        this.nudAge.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
        this.nudAge.Name = "nudAge";
        this.nudAge.Size = new System.Drawing.Size(70, 23);
        this.nudAge.TabIndex = 3;
        this.nudAge.Value = new decimal(new int[] { 25, 0, 0, 0 });

        // lblGender
        this.lblGender.AutoSize = true;
        this.lblGender.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
        this.lblGender.Location = new System.Drawing.Point(310, 12);
        this.lblGender.Name = "lblGender";
        this.lblGender.TabIndex = 4;
        this.lblGender.Text = "Gender:";

        // cmbGender
        this.cmbGender.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this.cmbGender.Font = new System.Drawing.Font("Segoe UI", 9F);
        this.cmbGender.Items.AddRange(new object[] { "Male", "Female", "Other" });
        this.cmbGender.Location = new System.Drawing.Point(310, 30);
        this.cmbGender.Name = "cmbGender";
        this.cmbGender.Size = new System.Drawing.Size(110, 23);
        this.cmbGender.TabIndex = 5;
        this.cmbGender.SelectedIndex = 0;

        // btnAdd
        this.btnAdd.BackColor = System.Drawing.Color.FromArgb(39, 174, 96);
        this.btnAdd.FlatAppearance.BorderSize = 0;
        this.btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnAdd.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
        this.btnAdd.ForeColor = System.Drawing.Color.White;
        this.btnAdd.Location = new System.Drawing.Point(10, 68);
        this.btnAdd.Name = "btnAdd";
        this.btnAdd.Size = new System.Drawing.Size(90, 32);
        this.btnAdd.TabIndex = 6;
        this.btnAdd.Text = "Add";
        this.btnAdd.UseVisualStyleBackColor = false;
        this.btnAdd.Cursor = System.Windows.Forms.Cursors.Hand;
        this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);

        // btnUpdate
        this.btnUpdate.BackColor = System.Drawing.Color.FromArgb(52, 152, 219);
        this.btnUpdate.FlatAppearance.BorderSize = 0;
        this.btnUpdate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnUpdate.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
        this.btnUpdate.ForeColor = System.Drawing.Color.White;
        this.btnUpdate.Location = new System.Drawing.Point(110, 68);
        this.btnUpdate.Name = "btnUpdate";
        this.btnUpdate.Size = new System.Drawing.Size(90, 32);
        this.btnUpdate.TabIndex = 7;
        this.btnUpdate.Text = "Update";
        this.btnUpdate.UseVisualStyleBackColor = false;
        this.btnUpdate.Cursor = System.Windows.Forms.Cursors.Hand;
        this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);

        // btnDelete
        this.btnDelete.BackColor = System.Drawing.Color.FromArgb(192, 57, 43);
        this.btnDelete.FlatAppearance.BorderSize = 0;
        this.btnDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnDelete.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
        this.btnDelete.ForeColor = System.Drawing.Color.White;
        this.btnDelete.Location = new System.Drawing.Point(210, 68);
        this.btnDelete.Name = "btnDelete";
        this.btnDelete.Size = new System.Drawing.Size(90, 32);
        this.btnDelete.TabIndex = 8;
        this.btnDelete.Text = "Delete";
        this.btnDelete.UseVisualStyleBackColor = false;
        this.btnDelete.Cursor = System.Windows.Forms.Cursors.Hand;
        this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);

        // btnClear
        this.btnClear.BackColor = System.Drawing.Color.FromArgb(127, 140, 141);
        this.btnClear.FlatAppearance.BorderSize = 0;
        this.btnClear.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnClear.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
        this.btnClear.ForeColor = System.Drawing.Color.White;
        this.btnClear.Location = new System.Drawing.Point(310, 68);
        this.btnClear.Name = "btnClear";
        this.btnClear.Size = new System.Drawing.Size(90, 32);
        this.btnClear.TabIndex = 9;
        this.btnClear.Text = "Clear";
        this.btnClear.UseVisualStyleBackColor = false;
        this.btnClear.Cursor = System.Windows.Forms.Cursors.Hand;
        this.btnClear.Click += new System.EventHandler(this.btnClear_Click);

        // dgvPatients
        this.dgvPatients.AllowUserToAddRows = false;
        this.dgvPatients.AlternatingRowsDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(248, 248, 248);
        this.dgvPatients.AutoGenerateColumns = true;
        this.dgvPatients.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
        this.dgvPatients.BackgroundColor = System.Drawing.Color.White;
        this.dgvPatients.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this.dgvPatients.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(30, 30, 30);
        this.dgvPatients.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White;
        this.dgvPatients.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
        this.dgvPatients.EnableHeadersVisualStyles = false;
        this.dgvPatients.Font = new System.Drawing.Font("Segoe UI", 9F);
        this.dgvPatients.GridColor = System.Drawing.Color.FromArgb(220, 220, 220);
        this.dgvPatients.Location = new System.Drawing.Point(12, 175);
        this.dgvPatients.MultiSelect = false;
        this.dgvPatients.Name = "dgvPatients";
        this.dgvPatients.ReadOnly = true;
        this.dgvPatients.RowHeadersVisible = false;
        this.dgvPatients.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
        this.dgvPatients.Size = new System.Drawing.Size(676, 290);
        this.dgvPatients.Anchor = System.Windows.Forms.AnchorStyles.Top
                                 | System.Windows.Forms.AnchorStyles.Bottom
                                 | System.Windows.Forms.AnchorStyles.Left
                                 | System.Windows.Forms.AnchorStyles.Right;
        this.dgvPatients.TabIndex = 2;
        this.dgvPatients.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvPatients_CellClick);

        // define columns so designer can render them and runtime can bind by DataPropertyName
        var colId = new System.Windows.Forms.DataGridViewTextBoxColumn();
        var colName = new System.Windows.Forms.DataGridViewTextBoxColumn();
        var colAge = new System.Windows.Forms.DataGridViewTextBoxColumn();
        var colGender = new System.Windows.Forms.DataGridViewTextBoxColumn();

        colId.Name = "Id"; colId.DataPropertyName = "Id"; colId.HeaderText = "Id"; colId.Visible = false;
        colName.Name = "Name"; colName.DataPropertyName = "Name"; colName.HeaderText = "Name";
        colAge.Name = "Age"; colAge.DataPropertyName = "Age"; colAge.HeaderText = "Age";
        colGender.Name = "Gender"; colGender.DataPropertyName = "Gender"; colGender.HeaderText = "Gender";

        this.dgvPatients.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { colId, colName, colAge, colGender });

        // PatientsForm
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.BackColor = System.Drawing.Color.White;
        this.ClientSize = new System.Drawing.Size(700, 480);
        this.MinimumSize = new System.Drawing.Size(700, 480);
        this.Controls.Add(this.lblTitle);
        this.Controls.Add(this.pnlForm);
        this.Controls.Add(this.dgvPatients);
        this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Sizable;
        this.MaximizeBox = true;
        this.Name = "PatientsForm";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        this.Text = "Patients — Clinic Management";
        this.pnlForm.ResumeLayout(false);
        this.pnlForm.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)(this.nudAge)).EndInit();
        ((System.ComponentModel.ISupportInitialize)(this.dgvPatients)).EndInit();
        this.ResumeLayout(false);
        this.PerformLayout();
    }

    private System.Windows.Forms.Label lblTitle;
    private System.Windows.Forms.Panel pnlForm;
    private System.Windows.Forms.Label lblName;
    private System.Windows.Forms.TextBox txtName;
    private System.Windows.Forms.Label lblAge;
    private System.Windows.Forms.NumericUpDown nudAge;
    private System.Windows.Forms.Label lblGender;
    private System.Windows.Forms.ComboBox cmbGender;
    private System.Windows.Forms.Button btnAdd;
    private System.Windows.Forms.Button btnUpdate;
    private System.Windows.Forms.Button btnDelete;
    private System.Windows.Forms.Button btnClear;
    private System.Windows.Forms.DataGridView dgvPatients;
}
