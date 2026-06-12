namespace FinexAuth
{
    partial class Login
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            titleBar = new System.Windows.Forms.Panel();
            subtitleLabel = new System.Windows.Forms.Label();
            logoLabel = new System.Windows.Forms.Label();
            closeBtn = new System.Windows.Forms.Button();
            minBtn = new System.Windows.Forms.Button();
            topAccent = new System.Windows.Forms.Panel();
            contentPanel = new System.Windows.Forms.Panel();
            lblError = new System.Windows.Forms.Label();
            tabControl = new System.Windows.Forms.Panel();
            tabLicense = new System.Windows.Forms.Button();
            tabRegister = new System.Windows.Forms.Button();
            tabLogin = new System.Windows.Forms.Button();
            tabUnderline = new System.Windows.Forms.Panel();
            formArea = new System.Windows.Forms.Panel();
            btnAction = new System.Windows.Forms.Button();
            txt2fa = new System.Windows.Forms.TextBox();
            lbl2fa = new System.Windows.Forms.Label();
            txtEmail = new System.Windows.Forms.TextBox();
            lblEmail = new System.Windows.Forms.Label();
            txtKey = new System.Windows.Forms.TextBox();
            lblKey = new System.Windows.Forms.Label();
            txtPass = new System.Windows.Forms.TextBox();
            lblPass = new System.Windows.Forms.Label();
            txtUser = new System.Windows.Forms.TextBox();
            lblUser = new System.Windows.Forms.Label();
            bottomInfo = new System.Windows.Forms.Label();
            titleBar.SuspendLayout();
            contentPanel.SuspendLayout();
            tabControl.SuspendLayout();
            formArea.SuspendLayout();
            SuspendLayout();
            // 
            // titleBar
            // 
            titleBar.BackColor = System.Drawing.Color.FromArgb(8, 10, 18);
            titleBar.Controls.Add(subtitleLabel);
            titleBar.Controls.Add(logoLabel);
            titleBar.Controls.Add(closeBtn);
            titleBar.Controls.Add(minBtn);
            titleBar.Dock = System.Windows.Forms.DockStyle.Top;
            titleBar.Location = new System.Drawing.Point(0, 3);
            titleBar.Name = "titleBar";
            titleBar.Size = new System.Drawing.Size(580, 70);
            titleBar.TabIndex = 0;
            // 
            // subtitleLabel
            // 
            subtitleLabel.AutoSize = true;
            subtitleLabel.Font = new System.Drawing.Font("Segoe UI", 9F);
            subtitleLabel.ForeColor = System.Drawing.Color.FromArgb(100, 110, 140);
            subtitleLabel.Location = new System.Drawing.Point(30, 42);
            subtitleLabel.Name = "subtitleLabel";
            subtitleLabel.Size = new System.Drawing.Size(198, 15);
            subtitleLabel.TabIndex = 3;
            subtitleLabel.Text = "Secure Access & Authentication Panel";
            // 
            // logoLabel
            // 
            logoLabel.AutoSize = true;
            logoLabel.Font = new System.Drawing.Font("Segoe UI Black", 16F, System.Drawing.FontStyle.Bold);
            logoLabel.ForeColor = System.Drawing.Color.FromArgb(200, 20, 50);
            logoLabel.Location = new System.Drawing.Point(30, 12);
            logoLabel.Name = "logoLabel";
            logoLabel.Size = new System.Drawing.Size(149, 30);
            logoLabel.TabIndex = 2;
            logoLabel.Text = "FINEX AUTH";
            // 
            // closeBtn
            // 
            closeBtn.BackColor = System.Drawing.Color.Transparent;
            closeBtn.FlatAppearance.BorderSize = 0;
            closeBtn.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(200, 20, 50);
            closeBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            closeBtn.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            closeBtn.ForeColor = System.Drawing.Color.FromArgb(140, 150, 175);
            closeBtn.Location = new System.Drawing.Point(530, 20);
            closeBtn.Name = "closeBtn";
            closeBtn.Size = new System.Drawing.Size(35, 30);
            closeBtn.TabIndex = 1;
            closeBtn.Text = "✕";
            closeBtn.UseVisualStyleBackColor = false;
            closeBtn.Click += closeBtn_Click;
            // 
            // minBtn
            // 
            minBtn.BackColor = System.Drawing.Color.Transparent;
            minBtn.FlatAppearance.BorderSize = 0;
            minBtn.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(40, 45, 65);
            minBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            minBtn.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            minBtn.ForeColor = System.Drawing.Color.FromArgb(140, 150, 175);
            minBtn.Location = new System.Drawing.Point(487, 20);
            minBtn.Name = "minBtn";
            minBtn.Size = new System.Drawing.Size(35, 30);
            minBtn.TabIndex = 0;
            minBtn.Text = "─";
            minBtn.UseVisualStyleBackColor = false;
            minBtn.Click += minBtn_Click;
            // 
            // topAccent
            // 
            topAccent.BackColor = System.Drawing.Color.FromArgb(200, 20, 50);
            topAccent.Dock = System.Windows.Forms.DockStyle.Top;
            topAccent.Location = new System.Drawing.Point(0, 0);
            topAccent.Name = "topAccent";
            topAccent.Size = new System.Drawing.Size(580, 3);
            topAccent.TabIndex = 1;
            // 
            // contentPanel
            // 
            contentPanel.BackColor = System.Drawing.Color.FromArgb(13, 15, 25);
            contentPanel.Controls.Add(lblError);
            contentPanel.Controls.Add(tabControl);
            contentPanel.Controls.Add(formArea);
            contentPanel.Controls.Add(bottomInfo);
            contentPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            contentPanel.Location = new System.Drawing.Point(0, 73);
            contentPanel.Name = "contentPanel";
            contentPanel.Size = new System.Drawing.Size(580, 517);
            contentPanel.TabIndex = 2;
            // 
            // lblError
            // 
            lblError.AutoSize = true;
            lblError.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            lblError.ForeColor = System.Drawing.Color.FromArgb(255, 80, 110);
            lblError.Location = new System.Drawing.Point(30, 25);
            lblError.Name = "lblError";
            lblError.Size = new System.Drawing.Size(0, 15);
            lblError.TabIndex = 3;
            // 
            // tabControl
            // 
            tabControl.Controls.Add(tabLicense);
            tabControl.Controls.Add(tabRegister);
            tabControl.Controls.Add(tabLogin);
            tabControl.Controls.Add(tabUnderline);
            tabControl.Location = new System.Drawing.Point(30, 60);
            tabControl.Name = "tabControl";
            tabControl.Size = new System.Drawing.Size(520, 42);
            tabControl.TabIndex = 0;
            // 
            // tabLicense
            // 
            tabLicense.BackColor = System.Drawing.Color.Transparent;
            tabLicense.FlatAppearance.BorderSize = 0;
            tabLicense.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            tabLicense.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            tabLicense.ForeColor = System.Drawing.Color.FromArgb(100, 110, 140);
            tabLicense.Location = new System.Drawing.Point(346, 0);
            tabLicense.Name = "tabLicense";
            tabLicense.Size = new System.Drawing.Size(174, 40);
            tabLicense.TabIndex = 2;
            tabLicense.Text = "LICENSE KEY";
            tabLicense.UseVisualStyleBackColor = false;
            tabLicense.Click += SwitchTab;
            // 
            // tabRegister
            // 
            tabRegister.BackColor = System.Drawing.Color.Transparent;
            tabRegister.FlatAppearance.BorderSize = 0;
            tabRegister.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            tabRegister.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            tabRegister.ForeColor = System.Drawing.Color.FromArgb(100, 110, 140);
            tabRegister.Location = new System.Drawing.Point(173, 0);
            tabRegister.Name = "tabRegister";
            tabRegister.Size = new System.Drawing.Size(173, 40);
            tabRegister.TabIndex = 1;
            tabRegister.Text = "REGISTER";
            tabRegister.UseVisualStyleBackColor = false;
            tabRegister.Click += SwitchTab;
            // 
            // tabLogin
            // 
            tabLogin.BackColor = System.Drawing.Color.Transparent;
            tabLogin.FlatAppearance.BorderSize = 0;
            tabLogin.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            tabLogin.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            tabLogin.ForeColor = System.Drawing.Color.FromArgb(200, 20, 50);
            tabLogin.Location = new System.Drawing.Point(0, 0);
            tabLogin.Name = "tabLogin";
            tabLogin.Size = new System.Drawing.Size(173, 40);
            tabLogin.TabIndex = 0;
            tabLogin.Text = "● LOGIN";
            tabLogin.UseVisualStyleBackColor = false;
            tabLogin.Click += SwitchTab;
            // 
            // tabUnderline
            // 
            tabUnderline.BackColor = System.Drawing.Color.FromArgb(200, 20, 50);
            tabUnderline.Location = new System.Drawing.Point(0, 40);
            tabUnderline.Name = "tabUnderline";
            tabUnderline.Size = new System.Drawing.Size(173, 2);
            tabUnderline.TabIndex = 3;
            // 
            // formArea
            // 
            formArea.BackColor = System.Drawing.Color.FromArgb(18, 22, 36);
            formArea.Controls.Add(btnAction);
            formArea.Controls.Add(txt2fa);
            formArea.Controls.Add(lbl2fa);
            formArea.Controls.Add(txtEmail);
            formArea.Controls.Add(lblEmail);
            formArea.Controls.Add(txtKey);
            formArea.Controls.Add(lblKey);
            formArea.Controls.Add(txtPass);
            formArea.Controls.Add(lblPass);
            formArea.Controls.Add(txtUser);
            formArea.Controls.Add(lblUser);
            formArea.Location = new System.Drawing.Point(30, 120);
            formArea.Name = "formArea";
            formArea.Padding = new System.Windows.Forms.Padding(30);
            formArea.Size = new System.Drawing.Size(520, 300);
            formArea.TabIndex = 1;
            // 
            // btnAction
            // 
            btnAction.BackColor = System.Drawing.Color.FromArgb(200, 20, 50);
            btnAction.FlatAppearance.BorderSize = 0;
            btnAction.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnAction.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            btnAction.ForeColor = System.Drawing.Color.White;
            btnAction.Location = new System.Drawing.Point(30, 225);
            btnAction.Name = "btnAction";
            btnAction.Size = new System.Drawing.Size(460, 38);
            btnAction.TabIndex = 9;
            btnAction.Text = "ACCESS ACCOUNT";
            btnAction.UseVisualStyleBackColor = false;
            btnAction.Click += btnAction_Click;
            // 
            // txt2fa
            // 
            txt2fa.BackColor = System.Drawing.Color.FromArgb(22, 26, 40);
            txt2fa.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            txt2fa.Font = new System.Drawing.Font("Segoe UI", 10F);
            txt2fa.ForeColor = System.Drawing.Color.White;
            txt2fa.Location = new System.Drawing.Point(30, 188);
            txt2fa.Name = "txt2fa";
            txt2fa.Size = new System.Drawing.Size(460, 25);
            txt2fa.TabIndex = 8;
            // 
            // lbl2fa
            // 
            lbl2fa.AutoSize = true;
            lbl2fa.Font = new System.Drawing.Font("Segoe UI", 8F);
            lbl2fa.ForeColor = System.Drawing.Color.FromArgb(100, 110, 140);
            lbl2fa.Location = new System.Drawing.Point(30, 170);
            lbl2fa.Name = "lbl2fa";
            lbl2fa.Size = new System.Drawing.Size(119, 13);
            lbl2fa.TabIndex = 7;
            lbl2fa.Text = "2FA CODE (OPTIONAL)";
            // 
            // txtEmail
            // 
            txtEmail.BackColor = System.Drawing.Color.FromArgb(22, 26, 40);
            txtEmail.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            txtEmail.Font = new System.Drawing.Font("Segoe UI", 10F);
            txtEmail.ForeColor = System.Drawing.Color.White;
            txtEmail.Location = new System.Drawing.Point(30, 138);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new System.Drawing.Size(460, 25);
            txtEmail.TabIndex = 6;
            txtEmail.Visible = false;
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.Font = new System.Drawing.Font("Segoe UI", 8F);
            lblEmail.ForeColor = System.Drawing.Color.FromArgb(100, 110, 140);
            lblEmail.Location = new System.Drawing.Point(30, 120);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new System.Drawing.Size(38, 13);
            lblEmail.TabIndex = 5;
            lblEmail.Text = "EMAIL";
            lblEmail.Visible = false;
            // 
            // txtKey
            // 
            txtKey.BackColor = System.Drawing.Color.FromArgb(22, 26, 40);
            txtKey.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            txtKey.Font = new System.Drawing.Font("Segoe UI", 10F);
            txtKey.ForeColor = System.Drawing.Color.White;
            txtKey.Location = new System.Drawing.Point(30, 138);
            txtKey.Name = "txtKey";
            txtKey.Size = new System.Drawing.Size(460, 25);
            txtKey.TabIndex = 4;
            // 
            // lblKey
            // 
            lblKey.AutoSize = true;
            lblKey.Font = new System.Drawing.Font("Segoe UI", 8F);
            lblKey.ForeColor = System.Drawing.Color.FromArgb(100, 110, 140);
            lblKey.Location = new System.Drawing.Point(30, 120);
            lblKey.Name = "lblKey";
            lblKey.Size = new System.Drawing.Size(68, 13);
            lblKey.TabIndex = 3;
            lblKey.Text = "LICENSE KEY";
            // 
            // txtPass
            // 
            txtPass.BackColor = System.Drawing.Color.FromArgb(22, 26, 40);
            txtPass.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            txtPass.Font = new System.Drawing.Font("Segoe UI", 10F);
            txtPass.ForeColor = System.Drawing.Color.White;
            txtPass.Location = new System.Drawing.Point(30, 86);
            txtPass.Name = "txtPass";
            txtPass.PasswordChar = '•';
            txtPass.Size = new System.Drawing.Size(460, 25);
            txtPass.TabIndex = 2;
            // 
            // lblPass
            // 
            lblPass.AutoSize = true;
            lblPass.Font = new System.Drawing.Font("Segoe UI", 8F);
            lblPass.ForeColor = System.Drawing.Color.FromArgb(100, 110, 140);
            lblPass.Location = new System.Drawing.Point(30, 68);
            lblPass.Name = "lblPass";
            lblPass.Size = new System.Drawing.Size(66, 13);
            lblPass.TabIndex = 1;
            lblPass.Text = "PASSWORD";
            // 
            // txtUser
            // 
            txtUser.BackColor = System.Drawing.Color.FromArgb(22, 26, 40);
            txtUser.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            txtUser.Font = new System.Drawing.Font("Segoe UI", 10F);
            txtUser.ForeColor = System.Drawing.Color.White;
            txtUser.Location = new System.Drawing.Point(30, 34);
            txtUser.Name = "txtUser";
            txtUser.Size = new System.Drawing.Size(460, 25);
            txtUser.TabIndex = 0;
            // 
            // lblUser
            // 
            lblUser.AutoSize = true;
            lblUser.Font = new System.Drawing.Font("Segoe UI", 8F);
            lblUser.ForeColor = System.Drawing.Color.FromArgb(100, 110, 140);
            lblUser.Location = new System.Drawing.Point(30, 16);
            lblUser.Name = "lblUser";
            lblUser.Size = new System.Drawing.Size(65, 13);
            lblUser.TabIndex = 0;
            lblUser.Text = "USERNAME";
            // 
            // bottomInfo
            // 
            bottomInfo.AutoSize = true;
            bottomInfo.Font = new System.Drawing.Font("Segoe UI", 8F);
            bottomInfo.ForeColor = System.Drawing.Color.FromArgb(80, 90, 120);
            bottomInfo.Location = new System.Drawing.Point(30, 475);
            bottomInfo.Name = "bottomInfo";
            bottomInfo.Size = new System.Drawing.Size(261, 13);
            bottomInfo.TabIndex = 2;
            bottomInfo.Text = "© 2026 Finex Systems — All rights reserved. v1.0.0";
            // 
            // Login
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            BackColor = System.Drawing.Color.FromArgb(13, 15, 25);
            ClientSize = new System.Drawing.Size(580, 590);
            Controls.Add(contentPanel);
            Controls.Add(titleBar);
            Controls.Add(topAccent);
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            Name = "Login";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            Text = "Login";
            TransparencyKey = System.Drawing.Color.Maroon;
            Load += Login_Load;
            titleBar.ResumeLayout(false);
            titleBar.PerformLayout();
            contentPanel.ResumeLayout(false);
            contentPanel.PerformLayout();
            tabControl.ResumeLayout(false);
            formArea.ResumeLayout(false);
            formArea.PerformLayout();
            ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel titleBar;
        private System.Windows.Forms.Label subtitleLabel;
        private System.Windows.Forms.Label logoLabel;
        private System.Windows.Forms.Button closeBtn;
        private System.Windows.Forms.Button minBtn;
        private System.Windows.Forms.Panel topAccent;
        private System.Windows.Forms.Panel contentPanel;
        private System.Windows.Forms.Panel tabControl;
        private System.Windows.Forms.Button tabLicense;
        private System.Windows.Forms.Button tabRegister;
        private System.Windows.Forms.Button tabLogin;
        private System.Windows.Forms.Panel tabUnderline;
        private System.Windows.Forms.Panel formArea;
        private System.Windows.Forms.Button btnAction;
        private System.Windows.Forms.TextBox txt2fa;
        private System.Windows.Forms.Label lbl2fa;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.TextBox txtKey;
        private System.Windows.Forms.Label lblKey;
        private System.Windows.Forms.TextBox txtPass;
        private System.Windows.Forms.Label lblPass;
        private System.Windows.Forms.TextBox txtUser;
        private System.Windows.Forms.Label lblUser;
        private System.Windows.Forms.Label bottomInfo;
        private System.Windows.Forms.Label lblError;
    }
}
