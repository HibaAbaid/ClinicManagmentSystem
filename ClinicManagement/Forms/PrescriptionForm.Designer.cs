using static System.Windows.Forms.VisualStyles.VisualStyleElement.ToolTip;

namespace ClinicManagement.Forms;

partial class PrescriptionForm
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null)) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        pnlHeader = new Panel();
        lblTitle = new Label();
        lblPatient = new Label();
        cmbPatient = new ComboBox();
        lblDoctor = new Label();
        cmbDoctor = new ComboBox();
        lblMedicine = new Label();
        txtMedicine = new TextBox();
        lblDose = new Label();
        txtDose = new TextBox();
        lblFrequency = new Label();
        txtFrequency = new TextBox();
        lblDuration = new Label();
        txtDuration = new TextBox();
        lblPrescDate = new Label();
        dtpPrescDate = new DateTimePicker();
        btnAdd = new Button();
        btnUpdate = new Button();
        btnDelete = new Button();
        btnClear = new Button();
        dgvPrescriptions = new DataGridView();
        pnlHeader.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvPrescriptions).BeginInit();
        SuspendLayout();
        // 
        // pnlHeader
        // 
        pnlHeader.BackColor = Color.FromArgb(22, 160, 133);
        pnlHeader.Controls.Add(lblTitle);
        pnlHeader.Dock = DockStyle.Top;
        pnlHeader.Location = new Point(0, 0);
        pnlHeader.Margin = new Padding(4, 5, 4, 5);
        pnlHeader.Name = "pnlHeader";
        pnlHeader.Size = new Size(1263, 83);
        pnlHeader.TabIndex = 0;
        // 
        // lblTitle
        // 
        lblTitle.AutoSize = true;
        lblTitle.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
        lblTitle.ForeColor = Color.White;
        lblTitle.Location = new Point(23, 20);
        lblTitle.Margin = new Padding(4, 0, 4, 0);
        lblTitle.Name = "lblTitle";
        lblTitle.Size = new Size(330, 36);
        lblTitle.TabIndex = 0;
        lblTitle.Text = "Prescription Management";
        // 
        // lblPatient
        // 
        lblPatient.AutoSize = true;
        lblPatient.Font = new Font("Segoe UI", 9F);
        lblPatient.Location = new Point(13, 113);
        lblPatient.Margin = new Padding(4, 0, 4, 0);
        lblPatient.Name = "lblPatient";
        lblPatient.Size = new Size(69, 25);
        lblPatient.TabIndex = 1;
        lblPatient.Text = "Patient:";
        // 
        // cmbPatient
        // 
        cmbPatient.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbPatient.Font = new Font("Segoe UI", 9F);
        cmbPatient.Location = new Point(90, 110);
        cmbPatient.Margin = new Padding(4, 5, 4, 5);
        cmbPatient.Name = "cmbPatient";
        cmbPatient.Size = new Size(281, 33);
        cmbPatient.TabIndex = 2;
        // 
        // lblDoctor
        // 
        lblDoctor.AutoSize = true;
        lblDoctor.Font = new Font("Segoe UI", 9F);
        lblDoctor.Location = new Point(420, 113);
        lblDoctor.Margin = new Padding(4, 0, 4, 0);
        lblDoctor.Name = "lblDoctor";
        lblDoctor.Size = new Size(71, 25);
        lblDoctor.TabIndex = 3;
        lblDoctor.Text = "Doctor:";
        // 
        // cmbDoctor
        // 
        cmbDoctor.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbDoctor.Font = new Font("Segoe UI", 9F);
        cmbDoctor.Location = new Point(510, 110);
        cmbDoctor.Margin = new Padding(4, 5, 4, 5);
        cmbDoctor.Name = "cmbDoctor";
        cmbDoctor.Size = new Size(281, 33);
        cmbDoctor.TabIndex = 4;
        // 
        // lblMedicine
        // 
        lblMedicine.AutoSize = true;
        lblMedicine.Font = new Font("Segoe UI", 9F);
        lblMedicine.Location = new Point(831, 118);
        lblMedicine.Margin = new Padding(4, 0, 4, 0);
        lblMedicine.Name = "lblMedicine";
        lblMedicine.Size = new Size(87, 25);
        lblMedicine.TabIndex = 5;
        lblMedicine.Text = "Medicine:";
        // 
        // txtMedicine
        // 
        txtMedicine.Font = new Font("Segoe UI", 9F);
        txtMedicine.Location = new Point(926, 110);
        txtMedicine.Margin = new Padding(4, 5, 4, 5);
        txtMedicine.Name = "txtMedicine";
        txtMedicine.Size = new Size(281, 31);
        txtMedicine.TabIndex = 6;
        // 
        // lblDose
        // 
        lblDose.AutoSize = true;
        lblDose.Font = new Font("Segoe UI", 9F);
        lblDose.Location = new Point(20, 180);
        lblDose.Margin = new Padding(4, 0, 4, 0);
        lblDose.Name = "lblDose";
        lblDose.Size = new Size(57, 25);
        lblDose.TabIndex = 7;
        lblDose.Text = "Dose:";
        // 
        // txtDose
        // 
        txtDose.Font = new Font("Segoe UI", 9F);
        txtDose.Location = new Point(90, 174);
        txtDose.Margin = new Padding(4, 5, 4, 5);
        txtDose.Name = "txtDose";
        txtDose.Size = new Size(281, 31);
        txtDose.TabIndex = 8;
        // 
        // lblFrequency
        // 
        lblFrequency.AutoSize = true;
        lblFrequency.Font = new Font("Segoe UI", 9F);
        lblFrequency.Location = new Point(405, 174);
        lblFrequency.Margin = new Padding(4, 0, 4, 0);
        lblFrequency.Name = "lblFrequency";
        lblFrequency.Size = new Size(97, 25);
        lblFrequency.TabIndex = 9;
        lblFrequency.Text = "Frequency:";
        // 
        // txtFrequency
        // 
        txtFrequency.Font = new Font("Segoe UI", 9F);
        txtFrequency.Location = new Point(510, 174);
        txtFrequency.Margin = new Padding(4, 5, 4, 5);
        txtFrequency.Name = "txtFrequency";
        txtFrequency.Size = new Size(281, 31);
        txtFrequency.TabIndex = 10;
        // 
        // lblDuration
        // 
        lblDuration.AutoSize = true;
        lblDuration.Font = new Font("Segoe UI", 9F);
        lblDuration.Location = new Point(833, 174);
        lblDuration.Margin = new Padding(4, 0, 4, 0);
        lblDuration.Name = "lblDuration";
        lblDuration.Size = new Size(85, 25);
        lblDuration.TabIndex = 11;
        lblDuration.Text = "Duration:";
        // 
        // txtDuration
        // 
        txtDuration.Font = new Font("Segoe UI", 9F);
        txtDuration.Location = new Point(926, 174);
        txtDuration.Margin = new Padding(4, 5, 4, 5);
        txtDuration.Name = "txtDuration";
        txtDuration.Size = new Size(281, 31);
        txtDuration.TabIndex = 12;
        // 
        // lblPrescDate
        // 
        lblPrescDate.AutoSize = true;
        lblPrescDate.Font = new Font("Segoe UI", 9F);
        lblPrescDate.Location = new Point(20, 250);
        lblPrescDate.Margin = new Padding(4, 0, 4, 0);
        lblPrescDate.Name = "lblPrescDate";
        lblPrescDate.Size = new Size(53, 25);
        lblPrescDate.TabIndex = 13;
        lblPrescDate.Text = "Date:";
        // 
        // dtpPrescDate
        // 
        dtpPrescDate.Font = new Font("Segoe UI", 9F);
        dtpPrescDate.Format = DateTimePickerFormat.Short;
        dtpPrescDate.Location = new Point(90, 245);
        dtpPrescDate.Margin = new Padding(4, 5, 4, 5);
        dtpPrescDate.Name = "dtpPrescDate";
        dtpPrescDate.Size = new Size(281, 31);
        dtpPrescDate.TabIndex = 14;
        // 
        // btnAdd
        // 
        btnAdd.BackColor = Color.FromArgb(39, 174, 96);
        btnAdd.Cursor = Cursors.Hand;
        btnAdd.FlatAppearance.BorderSize = 0;
        btnAdd.FlatStyle = FlatStyle.Flat;
        btnAdd.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        btnAdd.ForeColor = Color.White;
        btnAdd.Location = new Point(20, 320);
        btnAdd.Margin = new Padding(4, 5, 4, 5);
        btnAdd.Name = "btnAdd";
        btnAdd.Size = new Size(157, 57);
        btnAdd.TabIndex = 15;
        btnAdd.Text = "Add";
        btnAdd.UseVisualStyleBackColor = false;
        btnAdd.Click += btnAdd_Click;
        // 
        // btnUpdate
        // 
        btnUpdate.BackColor = Color.FromArgb(52, 152, 219);
        btnUpdate.Cursor = Cursors.Hand;
        btnUpdate.FlatAppearance.BorderSize = 0;
        btnUpdate.FlatStyle = FlatStyle.Flat;
        btnUpdate.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        btnUpdate.ForeColor = Color.White;
        btnUpdate.Location = new Point(20, 320);
        btnUpdate.Margin = new Padding(4, 5, 4, 5);
        btnUpdate.Name = "btnUpdate";
        btnUpdate.Size = new Size(157, 57);
        btnUpdate.TabIndex = 16;
        btnUpdate.Text = "Update";
        btnUpdate.UseVisualStyleBackColor = false;
        //btnUpdate.Click += btnUpdate_Click;
        // 
        // btnDelete
        // 
        btnDelete.BackColor = Color.FromArgb(192, 57, 43);
        btnDelete.Cursor = Cursors.Hand;
        btnDelete.FlatAppearance.BorderSize = 0;
        btnDelete.FlatStyle = FlatStyle.Flat;
        btnDelete.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        btnDelete.ForeColor = Color.White;
        btnDelete.Location = new Point(20, 320);
        btnDelete.Margin = new Padding(4, 5, 4, 5);
        btnDelete.Name = "btnDelete";
        btnDelete.Size = new Size(157, 57);
        btnDelete.TabIndex = 17;
        btnDelete.Text = "Delete";
        btnDelete.UseVisualStyleBackColor = false;
        //btnDelete.Click += btnDelete_Click;
        // 
        // btnClear
        // 
        btnClear.BackColor = Color.FromArgb(100, 100, 100);
        btnClear.Cursor = Cursors.Hand;
        btnClear.FlatAppearance.BorderSize = 0;
        btnClear.FlatStyle = FlatStyle.Flat;
        btnClear.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        btnClear.ForeColor = Color.White;
        btnClear.Location = new Point(20, 320);
        btnClear.Margin = new Padding(4, 5, 4, 5);
        btnClear.Name = "btnClear";
        btnClear.Size = new Size(157, 57);
        btnClear.TabIndex = 18;
        btnClear.Text = "Clear";
        btnClear.UseVisualStyleBackColor = false;
        //btnClear.Click += btnClear_Click;
        // 
        // dgvPrescriptions
        // 
        dgvPrescriptions.AutoGenerateColumns = false;
        this.colPrescId = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colPrescPatient = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colPrescDoctor = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colPrescMedicine = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colPrescDose = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colPrescFrequency = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colPrescDuration = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colPrescDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
        // 
        //  dgvprescription
        
        dgvPrescriptions.AllowUserToAddRows = false;
        dgvPrescriptions.AllowUserToDeleteRows = false;
        dgvPrescriptions.AutoGenerateColumns = true;
        dgvPrescriptions.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        dgvPrescriptions.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvPrescriptions.BackgroundColor = Color.White;
        dgvPrescriptions.ColumnHeadersHeight = 34;
        dgvPrescriptions.Font = new Font("Segoe UI", 9F);
        dgvPrescriptions.Location = new Point(20, 400);
        dgvPrescriptions.Margin = new Padding(4, 5, 4, 5);
        dgvPrescriptions.Name = "dgvPrescriptions";
        dgvPrescriptions.ReadOnly = true;
        dgvPrescriptions.RowHeadersWidth = 62;
        dgvPrescriptions.RowTemplate.Height = 28;
        dgvPrescriptions.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvPrescriptions.Size = new Size(1223, 500);
        dgvPrescriptions.TabIndex = 19;

        var colId = new System.Windows.Forms.DataGridViewTextBoxColumn();
        var colPatient = new System.Windows.Forms.DataGridViewTextBoxColumn();
        var colDoctor = new System.Windows.Forms.DataGridViewTextBoxColumn();
        var colMedicine = new System.Windows.Forms.DataGridViewTextBoxColumn();
        var colDose = new System.Windows.Forms.DataGridViewTextBoxColumn();
        var colFrequency = new System.Windows.Forms.DataGridViewTextBoxColumn();
        var colDuration = new System.Windows.Forms.DataGridViewTextBoxColumn();
        var colDate = new System.Windows.Forms.DataGridViewTextBoxColumn();

        colId.Name = "Id"; colId.DataPropertyName = "Id"; colId.HeaderText = "Id"; colId.Visible = false;
        colPatient.Name = "Patient"; colPatient.DataPropertyName = "Patient"; colPatient.HeaderText = "Patient";
        colMedicine.Name = "Medicine"; colMedicine.DataPropertyName = "Medicine"; colMedicine.HeaderText = "Medicine";
        colDoctor.Name = "Doctor"; colDoctor.DataPropertyName = "Doctor"; colDoctor.HeaderText = "Doctor";
        colMedicine.Name = "Medicine"; colMedicine.DataPropertyName = "Medicine"; colMedicine.HeaderText = "Medicine";
        colDose.Name = "Dose"; colDose.DataPropertyName = "Dose"; colDose.HeaderText = "Dose";
        colFrequency.Name = "Frequency"; colFrequency.DataPropertyName = "Frequency"; colFrequency.HeaderText = "Frequency";
        colDuration.Name = "Duration"; colDuration.DataPropertyName = "Duration"; colDuration.HeaderText = "Duration";
        colDate.Name = "Date"; colDate.DataPropertyName = "Date"; colDate.HeaderText = "Date";

        dgvPrescriptions.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            colId,
            colPatient,
            colDoctor,
            colMedicine,
            colDose,
            colFrequency,
            colDuration,
            colDate});
        
        // PrescriptionForm
        // 
        AutoScaleDimensions = new SizeF(10F, 25F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(245, 245, 245);
        ClientSize = new Size(1263, 923);
        Controls.Add(pnlHeader);
        Controls.Add(lblPatient);
        Controls.Add(cmbPatient);
        Controls.Add(lblDoctor);
        Controls.Add(cmbDoctor);
        Controls.Add(lblMedicine);
        Controls.Add(txtMedicine);
        Controls.Add(lblDose);
        Controls.Add(txtDose);
        Controls.Add(lblFrequency);
        Controls.Add(txtFrequency);
        Controls.Add(lblDuration);
        Controls.Add(txtDuration);
        Controls.Add(lblPrescDate);
        Controls.Add(dtpPrescDate);
        Controls.Add(btnAdd);
        Controls.Add(btnUpdate);
        Controls.Add(btnDelete);
        Controls.Add(btnClear);
        Controls.Add(dgvPrescriptions);
        Margin = new Padding(4, 5, 4, 5);
        MinimumSize = new Size(1253, 886);
        Name = "PrescriptionForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Prescriptions — Clinic Management System";
        pnlHeader.ResumeLayout(false);
        pnlHeader.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)dgvPrescriptions).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    private System.Windows.Forms.Panel          pnlHeader;
    private System.Windows.Forms.Label          lblTitle;
    private System.Windows.Forms.Label          lblPatient;
    private System.Windows.Forms.ComboBox       cmbPatient;
    private System.Windows.Forms.Label          lblDoctor;
    private System.Windows.Forms.ComboBox       cmbDoctor;
    private System.Windows.Forms.Label          lblMedicine;
    private System.Windows.Forms.TextBox        txtMedicine;
    private System.Windows.Forms.Label          lblDose;
    private System.Windows.Forms.TextBox        txtDose;
    private System.Windows.Forms.Label          lblFrequency;
    private System.Windows.Forms.TextBox        txtFrequency;
    private System.Windows.Forms.Label          lblDuration;
    private System.Windows.Forms.TextBox        txtDuration;
    private System.Windows.Forms.Label          lblPrescDate;
    private System.Windows.Forms.DateTimePicker dtpPrescDate;
    private System.Windows.Forms.Button         btnAdd;
    private System.Windows.Forms.Button         btnUpdate;
    private System.Windows.Forms.Button         btnDelete;
    private System.Windows.Forms.Button         btnClear;
    private System.Windows.Forms.DataGridView   dgvPrescriptions;
    private System.Windows.Forms.DataGridViewTextBoxColumn colPrescId;
    private System.Windows.Forms.DataGridViewTextBoxColumn colPrescPatient;
    private System.Windows.Forms.DataGridViewTextBoxColumn colPrescDoctor;
    private System.Windows.Forms.DataGridViewTextBoxColumn colPrescMedicine;
    private System.Windows.Forms.DataGridViewTextBoxColumn colPrescDose;
    private System.Windows.Forms.DataGridViewTextBoxColumn colPrescFrequency;
    private System.Windows.Forms.DataGridViewTextBoxColumn colPrescDuration;
    private System.Windows.Forms.DataGridViewTextBoxColumn colPrescDate;
}
