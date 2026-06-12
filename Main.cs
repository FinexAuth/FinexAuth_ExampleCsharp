using System;
using System.Windows.Forms;
using Loader;

namespace FinexAuth
{
    public partial class Main : Form
    {
        string chatchannel = "test";

        public Main()
        {
            InitializeComponent();
            Drag.MakeDraggable(this, topBar);
        }

        private async void Main_Load(object sender, EventArgs e)
        {
            // Fill Profile info
            userInfoBox.Clear();
            userInfoBox.AppendText("Username: " + Login.FinexAuthApp.user_data.username + Environment.NewLine + Environment.NewLine);
            if (Login.FinexAuthApp.user_data.subscriptions.Count > 0)
            {
                userInfoBox.AppendText("License Key: " + Login.FinexAuthApp.user_data.subscriptions[0].key + Environment.NewLine);
                userInfoBox.AppendText("Expires: " + Login.FinexAuthApp.user_data.subscriptions[0].expiration + Environment.NewLine);
                userInfoBox.AppendText("Subscription: " + Login.FinexAuthApp.user_data.subscriptions[0].subscription + Environment.NewLine + Environment.NewLine);
            }
            userInfoBox.AppendText("IP: " + Login.FinexAuthApp.user_data.ip + Environment.NewLine);
            userInfoBox.AppendText("HWID: " + Login.FinexAuthApp.user_data.hwid + Environment.NewLine);
            userInfoBox.AppendText("Created: " + Login.FinexAuthApp.user_data.CreationDate + Environment.NewLine);
            userInfoBox.AppendText("Last Login: " + Login.FinexAuthApp.user_data.LastLoginDate + Environment.NewLine);
            userInfoBox.AppendText("Time Left: " + Login.FinexAuthApp.expirydaysleft() + Environment.NewLine);

            // Default webhook params
            txtWebhookParam.Text = "{\"message\":\"Hello from Finex Xiters!\"}";

            // Setup chat
            chatDisplay.Columns.Clear();
            chatDisplay.Columns.Add("Sender", "Sender");
            chatDisplay.Columns.Add("Message", "Message");
            chatDisplay.Columns.Add("Time", "Time");
            chatDisplay.Columns[0].Width = 150;
            chatDisplay.Columns[1].Width = 650;
            chatDisplay.Columns[2].Width = 150;

            await LoadChat();
            timerChat.Start();
        }

        private async System.Threading.Tasks.Task LoadChat()
        {
            try
            {
                var messages = await Login.FinexAuthApp.chatget(chatchannel);
                chatDisplay.Rows.Clear();
                if (messages == null || messages.Count == 0)
                {
                    chatDisplay.Rows.Add("Finex Xiters", "No messages yet...", DateTime.Now.ToString("g"));
                }
                else
                {
                    foreach (var msg in messages)
                    {
                        chatDisplay.Rows.Insert(0, msg.author, msg.message, FinexAuth.UnixTimeToDateTime(long.Parse(msg.timestamp)));
                    }
                }
            }
            catch { }
        }

        private async void timerChat_Tick(object sender, EventArgs e)
        {
            await LoadChat();
        }

        private void SwitchTab(object sender, EventArgs e)
        {
            Button clickedBtn = sender as Button;
            if (clickedBtn == null) return;

            // Reset all tabs
            tabProfile.BackColor = System.Drawing.Color.FromArgb(14, 17, 28);
            tabProfile.ForeColor = System.Drawing.Color.FromArgb(160, 170, 190);
            tabChat.BackColor = System.Drawing.Color.FromArgb(14, 17, 28);
            tabChat.ForeColor = System.Drawing.Color.FromArgb(160, 170, 190);
            tabTools.BackColor = System.Drawing.Color.FromArgb(14, 17, 28);
            tabTools.ForeColor = System.Drawing.Color.FromArgb(160, 170, 190);
            tabSettings.BackColor = System.Drawing.Color.FromArgb(14, 17, 28);
            tabSettings.ForeColor = System.Drawing.Color.FromArgb(160, 170, 190);

            // Hide all panels
            panelProfile.Visible = false;
            panelChat.Visible = false;
            panelTools.Visible = false;
            panelSettings.Visible = false;

            // Highlight clicked
            clickedBtn.BackColor = System.Drawing.Color.FromArgb(220, 30, 60);
            clickedBtn.ForeColor = System.Drawing.Color.White;

            // Show correct panel
            if (clickedBtn == tabProfile) panelProfile.Visible = true;
            else if (clickedBtn == tabChat) panelChat.Visible = true;
            else if (clickedBtn == tabTools) panelTools.Visible = true;
            else if (clickedBtn == tabSettings) panelSettings.Visible = true;

            // Move underline
            
        }

        private async void btnWebhook_Click(object sender, EventArgs e)
        {
            string paramsText = txtWebhookParam.Text;
            try
            {
                System.Text.Json.JsonDocument.Parse(paramsText);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Invalid JSON: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            await Login.FinexAuthApp.webhook(txtWebhookId.Text, paramsText);
            MessageBox.Show("Webhook sent! " + Login.FinexAuthApp.response.message, "Info");
        }

        private async void btnSetVar_Click(object sender, EventArgs e)
        {
            await Login.FinexAuthApp.setvar(txtUserVarName.Text, txtUserVarData.Text);
            MessageBox.Show("Var set! " + Login.FinexAuthApp.response.message, "Info");
        }

        private async void btnGetVar_Click(object sender, EventArgs e)
        {
            await Login.FinexAuthApp.getvar(txtUserVarName.Text);
            MessageBox.Show("Var value: " + Login.FinexAuthApp.response.message, "Info");
        }

        private async void btnCheckSession_Click(object sender, EventArgs e)
        {
            await Login.FinexAuthApp.check();
            MessageBox.Show("Session: " + Login.FinexAuthApp.response.message, "Info");
        }

        private async void btnGetGlobalVar_Click(object sender, EventArgs e)
        {
            string val = await Login.FinexAuthApp.var(txtGlobalVar.Text);
            MessageBox.Show("Global var: " + val + "\n" + Login.FinexAuthApp.response.message, "Info");
        }

        private async void btnSendChat_Click(object sender, EventArgs e)
        {
            if (await Login.FinexAuthApp.chatsend(chatInput.Text, chatchannel))
            {
                chatDisplay.Rows.Insert(0, Login.FinexAuthApp.user_data.username, chatInput.Text, DateTime.Now.ToString("g"));
                chatInput.Clear();
            }
            else
            {
                MessageBox.Show("Failed to send! " + Login.FinexAuthApp.response.message, "Error");
            }
        }

        private async void btnLogout_Click(object sender, EventArgs e)
        {
            await Login.FinexAuthApp.logout();
            Environment.Exit(0);
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Environment.Exit(0);
        }

        private void btnMin_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }
    }
}
