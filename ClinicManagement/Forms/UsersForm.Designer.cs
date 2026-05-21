namespace ClinicManagement.Forms;

partial class UsersForm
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
        this.lblHint     = new System.Windows.Forms.Label();
        this.lblUsername = new System.Windows.Forms.Label();
        this.txtUsername = new System.Windows.Forms.TextBox();
        this.lblPassword = new System.Windows.Forms.Label();
        this.txtPassword = new System.Windows.Forms.TextBox();
        this.lblRole     = new System.Windows.Forms.Label();
        this.cmbRole     = new System.Windows.Forms.ComboBox();
        this.btnAdd      = new System.Windows.Forms.Button();
        this.btnUpdate   = new System.Windows.Forms.Button();
        this.btnDelete   = new System.Windows.Forms.Button();
        this.btnClear    = new System.Windows.Forms.Button();
        this.dgvUsers    = new System.Windows.Forms.DataGridView();

        this.pnlHeader.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)this.dgvUsers).BeginInit();
        this.SuspendLayout();

        // ── Header ────────────────────────────────────────────────────────────
        this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(44, 62, 80);
        this.pnlHeader.Dock      = System.Windows.Forms.DockStyle.Top;
        this.pnlHeader.Height    = 60;
        this.pnlHeader.Controls.Add(this.lblTitle);
        this.pnlHeader.Controls.Add(this.lblHint);

        this.lblTitle.AutoSize  = true;
        this.lblTitle.Font      = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
        this.lblTitle.ForeColor = System.Drawing.Color.White;
        this.lblTitle.Location  = new System.Drawing.Point(16, 8);
        this.lblTitle.Text      = "User Management";

        this.lblHint.AutoSize  = true;
        this.lblHint.Font      = new System.Drawing.Font("Segoe UI", 8F);
        this.lblHint.ForeColor = System.Drawing.Color.FromArgb(200, 255, 255, 255);
        this.lblHint.Location  = new System.Drawing.Point(18, 36);
        this.lblHint.Text      = "Leave password blank when updating to keep existing password.";

        // ── Row 1: Username & Password ────────────────────────────────────────
        this.lblUsername.AutoSize = true;
        this.lblUsername.Font     = new System.Drawing.Font("Segoe UI", 9F);
        this.lblUsername.Location = new System.Drawing.Point(14, 78);
        this.lblUsername.Text     = "Username:";

        this.txtUsername.Font     = new System.Drawing.Font("Segoe UI", 9F);
        this.txtUsername.Location = new System.Drawing.Point(110, 74);
        this.txtUsername.Size     = new System.Drawing.Size(200, 26);

        this.lblPassword.AutoSize = true;
        this.lblPassword.Font     = new System.Drawing.Font("Segoe UI", 9F);
        this.lblPassword.Location = new System.Drawing.Point(340, 78);
        this.lblPassword.Text     = "Password:";

        this.txtPassword.Font         = new System.Drawing.Font("Segoe UI", 9F);
        this.txtPassword.Location     = new System.Drawing.Point(430, 74);
        this.txtPassword.Size         = new System.Drawing.Size(200, 26);
        this.txtPassword.PasswordChar = '●';

        // ── Row 2: Role ───────────────────────────────────────────────────────
        this.lblRole.AutoSize = true;
        this.lblRole.Font     = new System.Drawing.Font("Segoe UI", 9F);
        this.lblRole.Location = new System.Drawing.Point(14, 118);
        this.lblRole.Text     = "Role:";

        this.cmbRole.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this.cmbRole.Font          = new System.Drawing.Font("Segoe UI", 9F);
        this.cmbRole.Items.AddRange(new object[] { "Admin", "Staff" });
        this.cmbRole.SelectedIndex = 1;
        this.cmbRole.Location      = new System.Drawing.Point(110, 115);
        this.cmbRole.Size          = new System.Drawing.Size(200, 26);

        // ── Buttons ───────────────────────────────────────────────────────────
        this.btnAdd.BackColor              = System.Drawing.Color.FromArgb(39, 174, 96);
        this.btnAdd.FlatStyle              = System.Windows.Forms.FlatStyle.Flat;
        this.btnAdd.FlatAppearance.BorderSize = 0;
        this.btnAdd.Font                   = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
        this.btnAdd.ForeColor              = System.Drawing.Color.White;
        this.btnAdd.Location               = new System.Drawing.Point(14, 158);
        this.btnAdd.Size                   = new System.Drawing.Size(110, 34);
        this.btnAdd.Text                   = "Add User";
        this.btnAdd.UseVisualStyleBackColor = false;
        this.btnAdd.Cursor                 = System.Windows.Forms.Cursors.Hand;
        this.btnAdd.Click                 += new System.EventHandler(this.btnAdd_Click);

        this.btnUpdate.BackColor              = System.Drawing.Color.FromArgb(52, 152, 219);
        this.btnUpdate.FlatStyle              = System.Windows.Forms.FlatStyle.Flat;
        this.btnUpdate.FlatAppearance.BorderSize = 0;
        this.btnUpdate.Font                   = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
        this.btnUpdate.ForeColor              = System.Drawing.Color.White;
        this.btnUpdate.Location               = new System.Drawing.Point(134, 158);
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
        this.btnDelete.Location               = new System.Drawing.Point(254, 158);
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
        this.btnClear.Location               = new System.Drawing.Point(374, 158);
        this.btnClear.Size                   = new System.Drawing.Size(110, 34);
        this.btnClear.Text                   = "Clear";
        this.btnClear.UseVisualStyleBackColor = false;
        this.btnClear.Cursor                 = System.Windows.Forms.Cursors.Hand;
        this.btnClear.Click                 += new System.EventHandler(this.btnClear_Click);

        // dgvUsers
        this.dgvUsers.AllowUserToAddRows = false;
        this.dgvUsers.AutoGenerateColumns = true;
        this.dgvUsers.AllowUserToDeleteRows = false;
        this.dgvUsers.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
        this.dgvUsers.BackgroundColor = System.Drawing.Color.White;
        this.dgvUsers.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this.dgvUsers.Font = new System.Drawing.Font("Segoe UI", 9F);
        this.dgvUsers.Location = new System.Drawing.Point(14, 208);
        this.dgvUsers.ReadOnly = true;
        this.dgvUsers.RowTemplate.Height = 28;
        this.dgvUsers.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
        this.dgvUsers.Size = new System.Drawing.Size(656, 280);
        this.dgvUsers.Anchor = System.Windows.Forms.AnchorStyles.Top
                                    | System.Windows.Forms.AnchorStyles.Bottom
                                    | System.Windows.Forms.AnchorStyles.Left
                                    | System.Windows.Forms.AnchorStyles.Right;
        this.dgvUsers.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvUsers_CellClick);
        // define columns so designer can render them and runtime can bind by DataPropertyName
        var colId = new System.Windows.Forms.DataGridViewTextBoxColumn();
        var colUsername = new System.Windows.Forms.DataGridViewTextBoxColumn();
        var colRole = new System.Windows.Forms.DataGridViewTextBoxColumn();
      
        colId.Name = "Id"; colId.DataPropertyName = "Id"; colId.HeaderText = "Id"; colId.Visible = false;
        colUsername.Name = "Username"; colUsername.DataPropertyName = "Username"; colUsername.HeaderText = "Username";
        colRole.Name = "Role"; colRole.DataPropertyName = "Role"; colRole.HeaderText = "Role";
       
        this.dgvUsers.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { colId, colUsername, colRole });

        // ── Form ──────────────────────────────────────────────────────────────
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        this.AutoScaleMode       = System.Windows.Forms.AutoScaleMode.Font;
        this.BackColor           = System.Drawing.Color.FromArgb(245, 245, 245);
        this.ClientSize          = new System.Drawing.Size(684, 502);
        this.MinimumSize         = new System.Drawing.Size(684, 502);
        this.Controls.Add(this.pnlHeader);
        this.Controls.Add(this.lblUsername);
        this.Controls.Add(this.txtUsername);
        this.Controls.Add(this.lblPassword);
        this.Controls.Add(this.txtPassword);
        this.Controls.Add(this.lblRole);
        this.Controls.Add(this.cmbRole);
        this.Controls.Add(this.btnAdd);
        this.Controls.Add(this.btnUpdate);
        this.Controls.Add(this.btnDelete);
        this.Controls.Add(this.btnClear);
        this.Controls.Add(this.dgvUsers);
        this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Sizable;
        this.MaximizeBox     = true;
        this.Name            = "UsersForm";
        this.StartPosition   = System.Windows.Forms.FormStartPosition.CenterScreen;
        this.Text            = "Users — Clinic Management System";

        this.pnlHeader.ResumeLayout(false);
        this.pnlHeader.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)this.dgvUsers).EndInit();
        this.ResumeLayout(false);
        this.PerformLayout();
    }

    private System.Windows.Forms.Panel        pnlHeader;
    private System.Windows.Forms.Label        lblTitle;
    private System.Windows.Forms.Label        lblHint;
    private System.Windows.Forms.Label        lblUsername;
    private System.Windows.Forms.TextBox      txtUsername;
    private System.Windows.Forms.Label        lblPassword;
    private System.Windows.Forms.TextBox      txtPassword;
    private System.Windows.Forms.Label        lblRole;
    private System.Windows.Forms.ComboBox     cmbRole;
    private System.Windows.Forms.Button       btnAdd;
    private System.Windows.Forms.Button       btnUpdate;
    private System.Windows.Forms.Button       btnDelete;
    private System.Windows.Forms.Button       btnClear;
    private System.Windows.Forms.DataGridView dgvUsers;
    private System.Windows.Forms.DataGridViewTextBoxColumn colUserId;
    private System.Windows.Forms.DataGridViewTextBoxColumn colUsername;
    private System.Windows.Forms.DataGridViewTextBoxColumn colRole;
}
