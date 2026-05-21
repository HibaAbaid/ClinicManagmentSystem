namespace ClinicManagement.Forms;

partial class LoginForm
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null)) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        pnlMain = new Panel();
        lblTitle = new Label();
        lblSubtitle = new Label();
        lblUsername = new Label();
        txtUsername = new TextBox();
        lblPassword = new Label();
        txtPassword = new TextBox();
        lblError = new Label();
        btnLogin = new Button();
        lblHint = new Label();
        pnlMain.SuspendLayout();
        SuspendLayout();
        // 
        // pnlMain
        // 
        pnlMain.BackColor = Color.White;
        pnlMain.BorderStyle = BorderStyle.FixedSingle;
        pnlMain.Controls.Add(lblTitle);
        pnlMain.Controls.Add(lblSubtitle);
        pnlMain.Controls.Add(lblUsername);
        pnlMain.Controls.Add(txtUsername);
        pnlMain.Controls.Add(lblPassword);
        pnlMain.Controls.Add(txtPassword);
        pnlMain.Controls.Add(lblError);
        pnlMain.Controls.Add(btnLogin);
        pnlMain.Controls.Add(lblHint);
        pnlMain.Location = new Point(50, 58);
        pnlMain.Margin = new Padding(4, 5, 4, 5);
        pnlMain.Name = "pnlMain";
        pnlMain.Size = new Size(485, 532);
        pnlMain.TabIndex = 0;
        // 
        // lblTitle
        // 
        lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
        lblTitle.ForeColor = Color.FromArgb(30, 30, 30);
        lblTitle.Location = new Point(0, 30);
        lblTitle.Margin = new Padding(4, 0, 4, 0);
        lblTitle.Name = "lblTitle";
        lblTitle.Size = new Size(486, 50);
        lblTitle.TabIndex = 0;
        lblTitle.Text = "Clinic Management";
        lblTitle.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // lblSubtitle
        // 
        lblSubtitle.Font = new Font("Segoe UI", 9F);
        lblSubtitle.ForeColor = Color.Gray;
        lblSubtitle.Location = new Point(0, 83);
        lblSubtitle.Margin = new Padding(4, 0, 4, 0);
        lblSubtitle.Name = "lblSubtitle";
        lblSubtitle.Size = new Size(486, 33);
        lblSubtitle.TabIndex = 1;
        lblSubtitle.Text = "Sign in to your account";
        lblSubtitle.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // lblUsername
        // 
        lblUsername.AutoSize = true;
        lblUsername.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
        lblUsername.Location = new Point(29, 157);
        lblUsername.Margin = new Padding(4, 0, 4, 0);
        lblUsername.Name = "lblUsername";
        lblUsername.Size = new Size(89, 23);
        lblUsername.TabIndex = 3;
        lblUsername.Text = "Username";
        // 
        // txtUsername
        // 
        txtUsername.BorderStyle = BorderStyle.FixedSingle;
        txtUsername.Font = new Font("Segoe UI", 9.5F);
        txtUsername.Location = new Point(29, 190);
        txtUsername.Margin = new Padding(4, 5, 4, 5);
        txtUsername.Name = "txtUsername";
        txtUsername.Size = new Size(428, 33);
        txtUsername.TabIndex = 4;
        // 
        // lblPassword
        // 
        lblPassword.AutoSize = true;
        lblPassword.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
        lblPassword.Location = new Point(29, 257);
        lblPassword.Margin = new Padding(4, 0, 4, 0);
        lblPassword.Name = "lblPassword";
        lblPassword.Size = new Size(85, 23);
        lblPassword.TabIndex = 5;
        lblPassword.Text = "Password";
        // 
        // txtPassword
        // 
        txtPassword.BorderStyle = BorderStyle.FixedSingle;
        txtPassword.Font = new Font("Segoe UI", 9.5F);
        txtPassword.Location = new Point(29, 290);
        txtPassword.Margin = new Padding(4, 5, 4, 5);
        txtPassword.Name = "txtPassword";
        txtPassword.PasswordChar = '●';
        txtPassword.Size = new Size(428, 33);
        txtPassword.TabIndex = 6;
        // 
        // lblError
        // 
        lblError.Font = new Font("Segoe UI", 8F);
        lblError.ForeColor = Color.Crimson;
        lblError.Location = new Point(29, 343);
        lblError.Margin = new Padding(4, 0, 4, 0);
        lblError.Name = "lblError";
        lblError.Size = new Size(429, 30);
        lblError.TabIndex = 7;
        // 
        // btnLogin
        // 
        btnLogin.BackColor = Color.FromArgb(30, 30, 30);
        btnLogin.Cursor = Cursors.Hand;
        btnLogin.FlatAppearance.BorderSize = 0;
        btnLogin.FlatStyle = FlatStyle.Flat;
        btnLogin.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnLogin.ForeColor = Color.White;
        btnLogin.Location = new Point(29, 383);
        btnLogin.Margin = new Padding(4, 5, 4, 5);
        btnLogin.Name = "btnLogin";
        btnLogin.Size = new Size(429, 67);
        btnLogin.TabIndex = 8;
        btnLogin.Text = "Sign In";
        btnLogin.UseVisualStyleBackColor = false;
        btnLogin.Click += btnLogin_Click;
        // 
        // lblHint
        // 
        lblHint.Font = new Font("Segoe UI", 8F);
        lblHint.ForeColor = Color.DimGray;
        lblHint.Location = new Point(0, 473);
        lblHint.Margin = new Padding(4, 0, 4, 0);
        lblHint.Name = "lblHint";
        lblHint.Size = new Size(486, 33);
        lblHint.TabIndex = 9;
        lblHint.Text = "Default credentials:  admin / admin123";
        lblHint.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // LoginForm
        // 
        AcceptButton = btnLogin;
        AutoScaleDimensions = new SizeF(10F, 25F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(235, 235, 235);
        ClientSize = new Size(586, 650);
        Controls.Add(pnlMain);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        Margin = new Padding(4, 5, 4, 5);
        MaximizeBox = false;
        Name = "LoginForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Clinic Management System — Login";
        pnlMain.ResumeLayout(false);
        pnlMain.PerformLayout();
        ResumeLayout(false);
    }

    private System.Windows.Forms.Panel   pnlMain;
    private System.Windows.Forms.Label   lblTitle;
    private System.Windows.Forms.Label   lblSubtitle;
    private System.Windows.Forms.Label   lblUsername;
    private System.Windows.Forms.TextBox txtUsername;
    private System.Windows.Forms.Label   lblPassword;
    private System.Windows.Forms.TextBox txtPassword;
    private System.Windows.Forms.Label   lblError;
    private System.Windows.Forms.Button  btnLogin;
    private System.Windows.Forms.Label   lblHint;
}
