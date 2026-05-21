namespace ClinicManagement.Forms;

partial class AppointmentsForm
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null)) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
        lblTitle = new Label();
        pnlForm = new Panel();
        lblPatient = new Label();
        cmbPatient = new ComboBox();
        lblDoctor = new Label();
        cmbDoctor = new ComboBox();
        lblDate = new Label();
        dtpDate = new DateTimePicker();
        btnAdd = new Button();
        btnDelete = new Button();
        btnClear = new Button();
        dgvAppointments = new DataGridView();
       
        pnlForm.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvAppointments).BeginInit();
        SuspendLayout();
        // 
        // lblTitle
        // 
        lblTitle.AutoSize = true;
        lblTitle.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
        lblTitle.ForeColor = Color.FromArgb(30, 30, 30);
        lblTitle.Location = new Point(17, 20);
        lblTitle.Margin = new Padding(4, 0, 4, 0);
        lblTitle.Name = "lblTitle";
        lblTitle.Size = new Size(359, 36);
        lblTitle.TabIndex = 0;
        lblTitle.Text = "Appointments Management";
        // 
        // pnlForm
        // 
        pnlForm.BackColor = Color.FromArgb(250, 250, 250);
        pnlForm.BorderStyle = BorderStyle.FixedSingle;
        pnlForm.Controls.Add(lblPatient);
        pnlForm.Controls.Add(cmbPatient);
        pnlForm.Controls.Add(lblDoctor);
        pnlForm.Controls.Add(cmbDoctor);
        pnlForm.Controls.Add(lblDate);
        pnlForm.Controls.Add(dtpDate);
        pnlForm.Controls.Add(btnAdd);
        pnlForm.Controls.Add(btnDelete);
        pnlForm.Controls.Add(btnClear);
        pnlForm.Location = new Point(17, 75);
        pnlForm.Margin = new Padding(4, 5, 4, 5);
        pnlForm.Name = "pnlForm";
        pnlForm.Size = new Size(1079, 190);
        pnlForm.TabIndex = 1;
        // 
        // lblPatient
        // 
        lblPatient.AutoSize = true;
        lblPatient.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
        lblPatient.Location = new Point(14, 20);
        lblPatient.Margin = new Padding(4, 0, 4, 0);
        lblPatient.Name = "lblPatient";
        lblPatient.Size = new Size(72, 23);
        lblPatient.TabIndex = 0;
        lblPatient.Text = "Patient:";
        // 
        // cmbPatient
        // 
        cmbPatient.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbPatient.Font = new Font("Segoe UI", 9F);
        cmbPatient.Location = new Point(14, 50);
        cmbPatient.Margin = new Padding(4, 5, 4, 5);
        cmbPatient.Name = "cmbPatient";
        cmbPatient.Size = new Size(284, 33);
        cmbPatient.TabIndex = 1;
        // 
        // lblDoctor
        // 
        lblDoctor.AutoSize = true;
        lblDoctor.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
        lblDoctor.Location = new Point(321, 20);
        lblDoctor.Margin = new Padding(4, 0, 4, 0);
        lblDoctor.Name = "lblDoctor";
        lblDoctor.Size = new Size(71, 23);
        lblDoctor.TabIndex = 2;
        lblDoctor.Text = "Doctor:";
        // 
        // cmbDoctor
        // 
        cmbDoctor.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbDoctor.Font = new Font("Segoe UI", 9F);
        cmbDoctor.Location = new Point(321, 50);
        cmbDoctor.Margin = new Padding(4, 5, 4, 5);
        cmbDoctor.Name = "cmbDoctor";
        cmbDoctor.Size = new Size(313, 33);
        cmbDoctor.TabIndex = 3;
        // 
        // lblDate
        // 
        lblDate.AutoSize = true;
        lblDate.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
        lblDate.Location = new Point(657, 20);
        lblDate.Margin = new Padding(4, 0, 4, 0);
        lblDate.Name = "lblDate";
        lblDate.Size = new Size(166, 23);
        lblDate.TabIndex = 4;
        lblDate.Text = "Appointment Date:";
        // 
        // dtpDate
        // 
        dtpDate.Font = new Font("Segoe UI", 9F);
        dtpDate.Format = DateTimePickerFormat.Short;
        dtpDate.Location = new Point(657, 50);
        dtpDate.Margin = new Padding(4, 5, 4, 5);
        dtpDate.Name = "dtpDate";
        dtpDate.Size = new Size(213, 31);
        dtpDate.TabIndex = 5;
        // 
        // btnAdd
        // 
        btnAdd.BackColor = Color.FromArgb(39, 174, 96);
        btnAdd.Cursor = Cursors.Hand;
        btnAdd.FlatAppearance.BorderSize = 0;
        btnAdd.FlatStyle = FlatStyle.Flat;
        btnAdd.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
        btnAdd.ForeColor = Color.White;
        btnAdd.Location = new Point(14, 113);
        btnAdd.Margin = new Padding(4, 5, 4, 5);
        btnAdd.Name = "btnAdd";
        btnAdd.Size = new Size(186, 53);
        btnAdd.TabIndex = 6;
        btnAdd.Text = "Add Appointment";
        btnAdd.UseVisualStyleBackColor = false;
        btnAdd.Click += btnAdd_Click;
        // 
        // btnDelete
        // 
        btnDelete.BackColor = Color.FromArgb(192, 57, 43);
        btnDelete.Cursor = Cursors.Hand;
        btnDelete.FlatAppearance.BorderSize = 0;
        btnDelete.FlatStyle = FlatStyle.Flat;
        btnDelete.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
        btnDelete.ForeColor = Color.White;
        btnDelete.Location = new Point(214, 113);
        btnDelete.Margin = new Padding(4, 5, 4, 5);
        btnDelete.Name = "btnDelete";
        btnDelete.Size = new Size(186, 53);
        btnDelete.TabIndex = 7;
        btnDelete.Text = "Delete Selected";
        btnDelete.UseVisualStyleBackColor = false;
        btnDelete.Click += btnDelete_Click;
        // 
        // btnClear
        // 
        btnClear.BackColor = Color.FromArgb(127, 140, 141);
        btnClear.Cursor = Cursors.Hand;
        btnClear.FlatAppearance.BorderSize = 0;
        btnClear.FlatStyle = FlatStyle.Flat;
        btnClear.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
        btnClear.ForeColor = Color.White;
        btnClear.Location = new Point(414, 113);
        btnClear.Margin = new Padding(4, 5, 4, 5);
        btnClear.Name = "btnClear";
        btnClear.Size = new Size(129, 53);
        btnClear.TabIndex = 8;
        btnClear.Text = "Clear";
        btnClear.UseVisualStyleBackColor = false;
        btnClear.Click += btnClear_Click;
        // 
        // dgvAppointments
        // 
        dgvAppointments.AllowUserToAddRows = false;
        dataGridViewCellStyle3.BackColor = Color.FromArgb(248, 248, 248);
        dgvAppointments.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle3;
        dgvAppointments.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        dgvAppointments.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvAppointments.BackgroundColor = Color.White;
        dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle4.BackColor = Color.FromArgb(30, 30, 30);
        dataGridViewCellStyle4.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        dataGridViewCellStyle4.ForeColor = Color.White;
        dataGridViewCellStyle4.SelectionBackColor = SystemColors.Highlight;
        dataGridViewCellStyle4.SelectionForeColor = SystemColors.HighlightText;
        dataGridViewCellStyle4.WrapMode = DataGridViewTriState.True;
        dgvAppointments.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle4;
        dgvAppointments.ColumnHeadersHeight = 34;
        dgvAppointments.EnableHeadersVisualStyles = false;
        dgvAppointments.Font = new Font("Segoe UI", 9F);
        dgvAppointments.GridColor = Color.FromArgb(220, 220, 220);
        dgvAppointments.Location = new Point(17, 292);
        dgvAppointments.Margin = new Padding(4, 5, 4, 5);
        dgvAppointments.MultiSelect = false;
        dgvAppointments.Name = "dgvAppointments";
        dgvAppointments.ReadOnly = true;
        dgvAppointments.RowHeadersVisible = false;
        dgvAppointments.RowHeadersWidth = 62;
        dgvAppointments.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvAppointments.Size = new Size(1080, 492);
        dgvAppointments.TabIndex = 2;
        dgvAppointments.CellClick += dgvAppointments_CellClick;
        var colId = new System.Windows.Forms.DataGridViewTextBoxColumn();
        var colPatient = new System.Windows.Forms.DataGridViewTextBoxColumn();
        var colDoctor = new System.Windows.Forms.DataGridViewTextBoxColumn();
        var colDate = new System.Windows.Forms.DataGridViewTextBoxColumn();

        colId.Name = "Id"; colId.DataPropertyName = "Id"; colId.HeaderText = "Id"; colId.Visible = false;
        colPatient.Name = "Patient"; colPatient.DataPropertyName = "Patient"; colPatient.HeaderText = "Patient";
        colDoctor.Name = "Doctor"; colDoctor.DataPropertyName = "Doctor"; colDoctor.HeaderText = "Doctor";
        colDate.Name = "Date"; colDate.DataPropertyName = "Date"; colDate.HeaderText = "Date";


        this.dgvAppointments.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { colId, colPatient, colDoctor, colDate });
        // 
        // AppointmentsForm
        // 
        AutoScaleDimensions = new SizeF(10F, 25F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.White;
        ClientSize = new Size(1114, 817);
        Controls.Add(lblTitle);
        Controls.Add(pnlForm);
        Controls.Add(dgvAppointments);
        Margin = new Padding(4, 5, 4, 5);
        MinimumSize = new Size(1105, 779);
        Name = "AppointmentsForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Appointments — Clinic Management";
        pnlForm.ResumeLayout(false);
        pnlForm.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)dgvAppointments).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    private System.Windows.Forms.Label lblTitle;
    private System.Windows.Forms.Panel pnlForm;
    private System.Windows.Forms.Label lblPatient;
    private System.Windows.Forms.ComboBox cmbPatient;
    private System.Windows.Forms.Label lblDoctor;
    private System.Windows.Forms.ComboBox cmbDoctor;
    private System.Windows.Forms.Label lblDate;
    private System.Windows.Forms.DateTimePicker dtpDate;
    private System.Windows.Forms.Button btnAdd;
    private System.Windows.Forms.Button btnDelete;
    private System.Windows.Forms.Button btnClear;
    private System.Windows.Forms.DataGridView dgvAppointments;
    private System.Windows.Forms.DataGridViewTextBoxColumn colAppId;
    private System.Windows.Forms.DataGridViewTextBoxColumn colAppPatient;
    private System.Windows.Forms.DataGridViewTextBoxColumn colAppDoctor;
    private System.Windows.Forms.DataGridViewTextBoxColumn colAppDate;
    private DataGridViewTextBoxColumn colId;
    private DataGridViewTextBoxColumn colPatient;
    private DataGridViewTextBoxColumn colDoctor;
    private DataGridViewTextBoxColumn colDate;
}
