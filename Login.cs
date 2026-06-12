using Loader;
using System;
using System.Diagnostics;
using System.Net;
using System.Windows.Forms;

namespace FinexAuth
{
    public partial class Login : Form
    {
        private int currentTab = 0; // 0=Login,1=Register,2=License

        public static FinexAuth FinexAuthApp = new FinexAuth(
            name: "FXPREMIUM",
            ownerid: "FNX-MX0OZ6IS8XI",
            version: "1.0",
            url: "https://finex-authenticator.pages.dev"
        );

        public Login()
        {
            InitializeComponent();
            Drag.MakeDraggable(this, titleBar);
        }

        private async void Login_Load(object sender, EventArgs e)
        {
            await FinexAuthApp.init();

            if (!FinexAuthApp.response.success)
            {
                MessageBox.Show(FinexAuthApp.response.message, "Init Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Environment.Exit(0);
            }
        }

        private void SwitchTab(object sender, EventArgs e)
        {
            Button clicked = (Button)sender;
            if (clicked == tabLogin) currentTab = 0;
            else if (clicked == tabRegister) currentTab = 1;
            else currentTab = 2;

            // Reset tab styles
            tabLogin.ForeColor = System.Drawing.Color.FromArgb(100, 110, 140);
            tabLogin.Text = "LOGIN";
            tabRegister.ForeColor = System.Drawing.Color.FromArgb(100, 110, 140);
            tabRegister.Text = "REGISTER";
            tabLicense.ForeColor = System.Drawing.Color.FromArgb(100, 110, 140);
            tabLicense.Text = "LICENSE KEY";

            // Highlight active tab
            clicked.ForeColor = System.Drawing.Color.FromArgb(200, 20, 50);
            if (currentTab == 0) tabLogin.Text = "● LOGIN";
            else if (currentTab == 1) tabRegister.Text = "● REGISTER";
            else tabLicense.Text = "● LICENSE KEY";

            // Move underline
            tabUnderline.Location = new System.Drawing.Point(currentTab * 173, 40);

            // Update form fields
            UpdateFormLayout();
        }

        private void UpdateFormLayout()
        {
            // Reset all controls to their original positions first
            lblUser.Location = new System.Drawing.Point(30, 16);
            txtUser.Location = new System.Drawing.Point(30, 34);
            lblPass.Location = new System.Drawing.Point(30, 68);
            txtPass.Location = new System.Drawing.Point(30, 86);
            lblKey.Location = new System.Drawing.Point(30, 120);
            txtKey.Location = new System.Drawing.Point(30, 138);
            txtKey.Size = new System.Drawing.Size(460, 25);
            lblEmail.Location = new System.Drawing.Point(30, 120);
            txtEmail.Location = new System.Drawing.Point(30, 138);
            lbl2fa.Location = new System.Drawing.Point(30, 170);
            txt2fa.Location = new System.Drawing.Point(30, 188);

            if (currentTab == 0) // Login
            {
                lblUser.Visible = true; txtUser.Visible = true;
                lblPass.Visible = true; txtPass.Visible = true;
                lblKey.Visible = false; txtKey.Visible = false;
                lblEmail.Visible = false; txtEmail.Visible = false;
                lbl2fa.Visible = true; txt2fa.Visible = true;
                btnAction.Text = "ACCESS ACCOUNT";
              //  linkForgot.Visible = true;
                //linkUpgrade.Visible = true;
            }
            else if (currentTab == 1) // Register
            {
                lblUser.Visible = true; txtUser.Visible = true;
                lblPass.Visible = true; txtPass.Visible = true;
                lblKey.Visible = true; txtKey.Visible = true;
                lblEmail.Visible = false; txtEmail.Visible = false;
                lbl2fa.Visible = false; txt2fa.Visible = false;
                btnAction.Text = "CREATE NEW ACCOUNT";
               // linkForgot.Visible = false;
                //linkUpgrade.Visible = false;
            }
            else // License
            {
                lblUser.Visible = false; txtUser.Visible = false;
                lblPass.Visible = false; txtPass.Visible = false;
                lblKey.Visible = true; txtKey.Visible = true;
                lblKey.Location = new System.Drawing.Point(30, 20);
                txtKey.Location = new System.Drawing.Point(30, 36);
                txtKey.Size = new System.Drawing.Size(460, 25);
                lblEmail.Visible = false; txtEmail.Visible = false;
                lbl2fa.Visible = true; txt2fa.Visible = true;
                lbl2fa.Location = new System.Drawing.Point(30, 74);
                txt2fa.Location = new System.Drawing.Point(30, 90);
                btnAction.Text = "ACTIVATE LICENSE";
               // linkForgot.Visible = false;
               //linkUpgrade.Visible = false;
            }
        }

        private async void btnAction_Click(object sender, EventArgs e)
        {
            if (currentTab == 0)
            {
                await FinexAuthApp.login(txtUser.Text, txtPass.Text, txt2fa.Text);
            }
            else if (currentTab == 1)
            {
                //string email = txtEmail.Text;
                //if (email == "") email = null;
                await FinexAuthApp.register(txtUser.Text, txtPass.Text, txtKey.Text);
            }
            else
            {
                await FinexAuthApp.license(txtKey.Text, txt2fa.Text);
            }

            if (FinexAuthApp.response.success)
            {
                Main main = new Main();
                main.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Status: " + FinexAuthApp.response.message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void linkForgot_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            await FinexAuthApp.forgot(txtUser.Text, txtEmail.Text);
            MessageBox.Show("Status: " + FinexAuthApp.response.message);
        }

        private async void linkUpgrade_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            await FinexAuthApp.upgrade(txtUser.Text, txtKey.Text);
            MessageBox.Show("Status: " + FinexAuthApp.response.message);
        }

        private void closeBtn_Click(object sender, EventArgs e)
        {
            Environment.Exit(0);
        }

        private void minBtn_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }
    }
}