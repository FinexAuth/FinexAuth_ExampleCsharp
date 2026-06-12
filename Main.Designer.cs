namespace FinexAuth
{
    partial class Main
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
            components = new System.ComponentModel.Container();
            topBar = new System.Windows.Forms.Panel();
            lblHeader = new System.Windows.Forms.Label();
            btnClose = new System.Windows.Forms.Button();
            tabContainer = new System.Windows.Forms.Panel();
            tabSettings = new System.Windows.Forms.Button();
            tabTools = new System.Windows.Forms.Button();
            tabChat = new System.Windows.Forms.Button();
            tabProfile = new System.Windows.Forms.Button();
            panelProfile = new System.Windows.Forms.Panel();
            lblProfileTitle = new System.Windows.Forms.Label();
            userInfoBox = new System.Windows.Forms.TextBox();
            panelChat = new System.Windows.Forms.Panel();
            lblChatTitle = new System.Windows.Forms.Label();
            chatDisplay = new System.Windows.Forms.DataGridView();
            chatInput = new System.Windows.Forms.TextBox();
            btnSendChat = new System.Windows.Forms.Button();
            panelTools = new System.Windows.Forms.Panel();
            lblToolsTitle = new System.Windows.Forms.Label();
            btnCheckSession = new System.Windows.Forms.Button();
            btnLogout = new System.Windows.Forms.Button();
            lblWebhook = new System.Windows.Forms.Label();
            txtWebhookId = new System.Windows.Forms.TextBox();
            txtWebhookParam = new System.Windows.Forms.TextBox();
            btnWebhook = new System.Windows.Forms.Button();
            lblUserVar = new System.Windows.Forms.Label();
            txtUserVarName = new System.Windows.Forms.TextBox();
            txtUserVarData = new System.Windows.Forms.TextBox();
            btnSetUserVar = new System.Windows.Forms.Button();
            btnGetUserVar = new System.Windows.Forms.Button();
            lblGlobalVar = new System.Windows.Forms.Label();
            txtGlobalVar = new System.Windows.Forms.TextBox();
            btnGetGlobalVar = new System.Windows.Forms.Button();
            panelSettings = new System.Windows.Forms.Panel();
            aimbotExternalPanel = new System.Windows.Forms.Panel();
            aimbotExternalLabel = new System.Windows.Forms.Label();
            aimbotExternalDesc = new System.Windows.Forms.Label();
            btnAimbotExternalLoad = new System.Windows.Forms.Button();
            aimbotTogglePanel = new System.Windows.Forms.Panel();
            aimbotToggleLabel = new System.Windows.Forms.Label();
            aimbotToggleDesc = new System.Windows.Forms.Label();
            btnAimbotToggle = new System.Windows.Forms.Button();
            aimbotDllTogglePanel = new System.Windows.Forms.Panel();
            aimbotDllToggleLabel = new System.Windows.Forms.Label();
            aimbotDllToggleDesc = new System.Windows.Forms.Label();
            btnAimbotDllToggle = new System.Windows.Forms.Button();
            btnAimbotDllLoad = new System.Windows.Forms.Button();
            lblAlive = new System.Windows.Forms.Label();
            lblDead = new System.Windows.Forms.Label();
            lblKnocked = new System.Windows.Forms.Label();
            lblSignature = new System.Windows.Forms.Label();
            lblNABottom = new System.Windows.Forms.Label();
            lblSettingsTitle = new System.Windows.Forms.Label();
            label1 = new System.Windows.Forms.Label();
            timerChat = new System.Windows.Forms.Timer(components);
            topBar.SuspendLayout();
            tabContainer.SuspendLayout();
            panelProfile.SuspendLayout();
            panelChat.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)chatDisplay).BeginInit();
            panelTools.SuspendLayout();
            panelSettings.SuspendLayout();
            aimbotExternalPanel.SuspendLayout();
            aimbotTogglePanel.SuspendLayout();
            aimbotDllTogglePanel.SuspendLayout();
            SuspendLayout();
            // 
            // topBar
            // 
            topBar.BackColor = System.Drawing.Color.FromArgb(8, 10, 18);
            topBar.Controls.Add(lblHeader);
            topBar.Controls.Add(btnClose);
            topBar.Dock = System.Windows.Forms.DockStyle.Top;
            topBar.Location = new System.Drawing.Point(0, 0);
            topBar.Name = "topBar";
            topBar.Size = new System.Drawing.Size(980, 60);
            topBar.TabIndex = 0;
            // 
            // lblHeader
            // 
            lblHeader.AutoSize = true;
            lblHeader.Font = new System.Drawing.Font("Segoe UI Black", 20F, System.Drawing.FontStyle.Bold);
            lblHeader.ForeColor = System.Drawing.Color.FromArgb(220, 30, 60);
            lblHeader.Location = new System.Drawing.Point(25, 12);
            lblHeader.Name = "lblHeader";
            lblHeader.Size = new System.Drawing.Size(198, 37);
            lblHeader.TabIndex = 1;
            lblHeader.Text = "FINEX XITERS";
            // 
            // btnClose
            // 
            btnClose.BackColor = System.Drawing.Color.Transparent;
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(220, 30, 60);
            btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnClose.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            btnClose.ForeColor = System.Drawing.Color.FromArgb(140, 150, 175);
            btnClose.Location = new System.Drawing.Point(930, 15);
            btnClose.Name = "btnClose";
            btnClose.Size = new System.Drawing.Size(35, 30);
            btnClose.TabIndex = 0;
            btnClose.Text = "X";
            btnClose.UseVisualStyleBackColor = false;
            btnClose.Click += btnClose_Click;
            // 
            // tabContainer
            // 
            tabContainer.BackColor = System.Drawing.Color.FromArgb(10, 12, 22);
            tabContainer.Controls.Add(tabSettings);
            tabContainer.Controls.Add(tabTools);
            tabContainer.Controls.Add(tabChat);
            tabContainer.Controls.Add(tabProfile);
            tabContainer.Dock = System.Windows.Forms.DockStyle.Top;
            tabContainer.Location = new System.Drawing.Point(0, 60);
            tabContainer.Name = "tabContainer";
            tabContainer.Size = new System.Drawing.Size(980, 55);
            tabContainer.TabIndex = 1;
            // 
            // tabSettings
            // 
            tabSettings.BackColor = System.Drawing.Color.FromArgb(14, 17, 28);
            tabSettings.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(40, 46, 68);
            tabSettings.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            tabSettings.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            tabSettings.ForeColor = System.Drawing.Color.FromArgb(160, 170, 190);
            tabSettings.Location = new System.Drawing.Point(735, 10);
            tabSettings.Name = "tabSettings";
            tabSettings.Size = new System.Drawing.Size(220, 35);
            tabSettings.TabIndex = 3;
            tabSettings.Text = "SETTINGS";
            tabSettings.UseVisualStyleBackColor = false;
            tabSettings.Click += SwitchTab;
            // 
            // tabTools
            // 
            tabTools.BackColor = System.Drawing.Color.FromArgb(14, 17, 28);
            tabTools.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(40, 46, 68);
            tabTools.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            tabTools.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            tabTools.ForeColor = System.Drawing.Color.FromArgb(160, 170, 190);
            tabTools.Location = new System.Drawing.Point(495, 10);
            tabTools.Name = "tabTools";
            tabTools.Size = new System.Drawing.Size(220, 35);
            tabTools.TabIndex = 2;
            tabTools.Text = "TOOLS";
            tabTools.UseVisualStyleBackColor = false;
            tabTools.Click += SwitchTab;
            // 
            // tabChat
            // 
            tabChat.BackColor = System.Drawing.Color.FromArgb(14, 17, 28);
            tabChat.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(40, 46, 68);
            tabChat.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            tabChat.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            tabChat.ForeColor = System.Drawing.Color.FromArgb(160, 170, 190);
            tabChat.Location = new System.Drawing.Point(255, 10);
            tabChat.Name = "tabChat";
            tabChat.Size = new System.Drawing.Size(220, 35);
            tabChat.TabIndex = 1;
            tabChat.Text = "CHAT";
            tabChat.UseVisualStyleBackColor = false;
            tabChat.Click += SwitchTab;
            // 
            // tabProfile
            // 
            tabProfile.BackColor = System.Drawing.Color.FromArgb(220, 30, 60);
            tabProfile.FlatAppearance.BorderSize = 0;
            tabProfile.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            tabProfile.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            tabProfile.ForeColor = System.Drawing.Color.White;
            tabProfile.Location = new System.Drawing.Point(25, 10);
            tabProfile.Name = "tabProfile";
            tabProfile.Size = new System.Drawing.Size(220, 35);
            tabProfile.TabIndex = 0;
            tabProfile.Text = "PROFILE";
            tabProfile.UseVisualStyleBackColor = false;
            tabProfile.Click += SwitchTab;
            // 
            // panelProfile
            // 
            panelProfile.BackColor = System.Drawing.Color.FromArgb(13, 15, 25);
            panelProfile.Controls.Add(lblProfileTitle);
            panelProfile.Controls.Add(userInfoBox);
            panelProfile.Location = new System.Drawing.Point(0, 115);
            panelProfile.Name = "panelProfile";
            panelProfile.Size = new System.Drawing.Size(980, 485);
            panelProfile.TabIndex = 2;
            // 
            // lblProfileTitle
            // 
            lblProfileTitle.AutoSize = true;
            lblProfileTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 14F);
            lblProfileTitle.ForeColor = System.Drawing.Color.White;
            lblProfileTitle.Location = new System.Drawing.Point(25, 25);
            lblProfileTitle.Name = "lblProfileTitle";
            lblProfileTitle.Size = new System.Drawing.Size(144, 25);
            lblProfileTitle.TabIndex = 1;
            lblProfileTitle.Text = "Account Profile";
            // 
            // userInfoBox
            // 
            userInfoBox.BackColor = System.Drawing.Color.FromArgb(18, 22, 36);
            userInfoBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            userInfoBox.Font = new System.Drawing.Font("Consolas", 10F);
            userInfoBox.ForeColor = System.Drawing.Color.FromArgb(200, 210, 230);
            userInfoBox.Location = new System.Drawing.Point(25, 65);
            userInfoBox.Multiline = true;
            userInfoBox.Name = "userInfoBox";
            userInfoBox.ReadOnly = true;
            userInfoBox.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            userInfoBox.Size = new System.Drawing.Size(930, 395);
            userInfoBox.TabIndex = 0;
            // 
            // panelChat
            // 
            panelChat.BackColor = System.Drawing.Color.FromArgb(13, 15, 25);
            panelChat.Controls.Add(lblChatTitle);
            panelChat.Controls.Add(chatDisplay);
            panelChat.Controls.Add(chatInput);
            panelChat.Controls.Add(btnSendChat);
            panelChat.Location = new System.Drawing.Point(0, 115);
            panelChat.Name = "panelChat";
            panelChat.Size = new System.Drawing.Size(980, 485);
            panelChat.TabIndex = 3;
            panelChat.Visible = false;
            // 
            // lblChatTitle
            // 
            lblChatTitle.AutoSize = true;
            lblChatTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 14F);
            lblChatTitle.ForeColor = System.Drawing.Color.White;
            lblChatTitle.Location = new System.Drawing.Point(25, 25);
            lblChatTitle.Name = "lblChatTitle";
            lblChatTitle.Size = new System.Drawing.Size(107, 25);
            lblChatTitle.TabIndex = 2;
            lblChatTitle.Text = "Chat Room";
            // 
            // chatDisplay
            // 
            chatDisplay.AllowUserToAddRows = false;
            chatDisplay.AllowUserToDeleteRows = false;
            chatDisplay.AllowUserToResizeRows = false;
            chatDisplay.BackgroundColor = System.Drawing.Color.FromArgb(18, 22, 36);
            chatDisplay.BorderStyle = System.Windows.Forms.BorderStyle.None;
            chatDisplay.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            chatDisplay.Location = new System.Drawing.Point(25, 65);
            chatDisplay.Name = "chatDisplay";
            chatDisplay.ReadOnly = true;
            chatDisplay.RowHeadersVisible = false;
            chatDisplay.Size = new System.Drawing.Size(930, 345);
            chatDisplay.TabIndex = 3;
            // 
            // chatInput
            // 
            chatInput.BackColor = System.Drawing.Color.FromArgb(18, 22, 36);
            chatInput.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            chatInput.Font = new System.Drawing.Font("Segoe UI", 10F);
            chatInput.ForeColor = System.Drawing.Color.White;
            chatInput.Location = new System.Drawing.Point(25, 425);
            chatInput.Name = "chatInput";
            chatInput.Size = new System.Drawing.Size(820, 25);
            chatInput.TabIndex = 4;
            // 
            // btnSendChat
            // 
            btnSendChat.BackColor = System.Drawing.Color.FromArgb(220, 30, 60);
            btnSendChat.FlatAppearance.BorderSize = 0;
            btnSendChat.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnSendChat.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            btnSendChat.ForeColor = System.Drawing.Color.White;
            btnSendChat.Location = new System.Drawing.Point(855, 422);
            btnSendChat.Name = "btnSendChat";
            btnSendChat.Size = new System.Drawing.Size(100, 32);
            btnSendChat.TabIndex = 5;
            btnSendChat.Text = "SEND";
            btnSendChat.UseVisualStyleBackColor = false;
            btnSendChat.Click += btnSendChat_Click;
            // 
            // panelTools
            // 
            panelTools.BackColor = System.Drawing.Color.FromArgb(13, 15, 25);
            panelTools.Controls.Add(lblToolsTitle);
            panelTools.Controls.Add(btnCheckSession);
            panelTools.Controls.Add(btnLogout);
            panelTools.Controls.Add(lblWebhook);
            panelTools.Controls.Add(txtWebhookId);
            panelTools.Controls.Add(txtWebhookParam);
            panelTools.Controls.Add(btnWebhook);
            panelTools.Controls.Add(lblUserVar);
            panelTools.Controls.Add(txtUserVarName);
            panelTools.Controls.Add(txtUserVarData);
            panelTools.Controls.Add(btnSetUserVar);
            panelTools.Controls.Add(btnGetUserVar);
            panelTools.Controls.Add(lblGlobalVar);
            panelTools.Controls.Add(txtGlobalVar);
            panelTools.Controls.Add(btnGetGlobalVar);
            panelTools.Location = new System.Drawing.Point(0, 115);
            panelTools.Name = "panelTools";
            panelTools.Size = new System.Drawing.Size(980, 485);
            panelTools.TabIndex = 4;
            panelTools.Visible = false;
            // 
            // lblToolsTitle
            // 
            lblToolsTitle.AutoSize = true;
            lblToolsTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 14F);
            lblToolsTitle.ForeColor = System.Drawing.Color.White;
            lblToolsTitle.Location = new System.Drawing.Point(25, 25);
            lblToolsTitle.Name = "lblToolsTitle";
            lblToolsTitle.Size = new System.Drawing.Size(69, 25);
            lblToolsTitle.TabIndex = 0;
            lblToolsTitle.Text = "Toolkit";
            // 
            // btnCheckSession
            // 
            btnCheckSession.BackColor = System.Drawing.Color.FromArgb(14, 17, 28);
            btnCheckSession.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(40, 46, 68);
            btnCheckSession.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnCheckSession.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            btnCheckSession.ForeColor = System.Drawing.Color.FromArgb(180, 190, 210);
            btnCheckSession.Location = new System.Drawing.Point(25, 65);
            btnCheckSession.Name = "btnCheckSession";
            btnCheckSession.Size = new System.Drawing.Size(440, 40);
            btnCheckSession.TabIndex = 1;
            btnCheckSession.Text = "Check Session Status";
            btnCheckSession.UseVisualStyleBackColor = false;
            btnCheckSession.Click += btnCheckSession_Click;
            // 
            // btnLogout
            // 
            btnLogout.BackColor = System.Drawing.Color.FromArgb(220, 30, 60);
            btnLogout.FlatAppearance.BorderSize = 0;
            btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnLogout.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            btnLogout.ForeColor = System.Drawing.Color.White;
            btnLogout.Location = new System.Drawing.Point(515, 65);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new System.Drawing.Size(440, 40);
            btnLogout.TabIndex = 2;
            btnLogout.Text = "Logout & Exit";
            btnLogout.UseVisualStyleBackColor = false;
            btnLogout.Click += btnLogout_Click;
            // 
            // lblWebhook
            // 
            lblWebhook.AutoSize = true;
            lblWebhook.Font = new System.Drawing.Font("Segoe UI", 9F);
            lblWebhook.ForeColor = System.Drawing.Color.FromArgb(120, 130, 155);
            lblWebhook.Location = new System.Drawing.Point(25, 125);
            lblWebhook.Name = "lblWebhook";
            lblWebhook.Size = new System.Drawing.Size(122, 15);
            lblWebhook.TabIndex = 3;
            lblWebhook.Text = "Webhook ID / Params";
            // 
            // txtWebhookId
            // 
            txtWebhookId.BackColor = System.Drawing.Color.FromArgb(18, 22, 36);
            txtWebhookId.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            txtWebhookId.Font = new System.Drawing.Font("Consolas", 10F);
            txtWebhookId.ForeColor = System.Drawing.Color.White;
            txtWebhookId.Location = new System.Drawing.Point(25, 148);
            txtWebhookId.Name = "txtWebhookId";
            txtWebhookId.Size = new System.Drawing.Size(440, 23);
            txtWebhookId.TabIndex = 4;
            // 
            // txtWebhookParam
            // 
            txtWebhookParam.BackColor = System.Drawing.Color.FromArgb(18, 22, 36);
            txtWebhookParam.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            txtWebhookParam.Font = new System.Drawing.Font("Consolas", 10F);
            txtWebhookParam.ForeColor = System.Drawing.Color.White;
            txtWebhookParam.Location = new System.Drawing.Point(25, 183);
            txtWebhookParam.Name = "txtWebhookParam";
            txtWebhookParam.Size = new System.Drawing.Size(805, 23);
            txtWebhookParam.TabIndex = 5;
            // 
            // btnWebhook
            // 
            btnWebhook.BackColor = System.Drawing.Color.FromArgb(220, 30, 60);
            btnWebhook.FlatAppearance.BorderSize = 0;
            btnWebhook.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnWebhook.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            btnWebhook.ForeColor = System.Drawing.Color.White;
            btnWebhook.Location = new System.Drawing.Point(850, 180);
            btnWebhook.Name = "btnWebhook";
            btnWebhook.Size = new System.Drawing.Size(105, 30);
            btnWebhook.TabIndex = 6;
            btnWebhook.Text = "Send";
            btnWebhook.UseVisualStyleBackColor = false;
            btnWebhook.Click += btnWebhook_Click;
            // 
            // lblUserVar
            // 
            lblUserVar.AutoSize = true;
            lblUserVar.Font = new System.Drawing.Font("Segoe UI", 9F);
            lblUserVar.ForeColor = System.Drawing.Color.FromArgb(120, 130, 155);
            lblUserVar.Location = new System.Drawing.Point(25, 230);
            lblUserVar.Name = "lblUserVar";
            lblUserVar.Size = new System.Drawing.Size(84, 15);
            lblUserVar.TabIndex = 7;
            lblUserVar.Text = "User Var / Data";
            // 
            // txtUserVarName
            // 
            txtUserVarName.BackColor = System.Drawing.Color.FromArgb(18, 22, 36);
            txtUserVarName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            txtUserVarName.Font = new System.Drawing.Font("Consolas", 10F);
            txtUserVarName.ForeColor = System.Drawing.Color.White;
            txtUserVarName.Location = new System.Drawing.Point(25, 253);
            txtUserVarName.Name = "txtUserVarName";
            txtUserVarName.Size = new System.Drawing.Size(440, 23);
            txtUserVarName.TabIndex = 8;
            // 
            // txtUserVarData
            // 
            txtUserVarData.BackColor = System.Drawing.Color.FromArgb(18, 22, 36);
            txtUserVarData.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            txtUserVarData.Font = new System.Drawing.Font("Consolas", 10F);
            txtUserVarData.ForeColor = System.Drawing.Color.White;
            txtUserVarData.Location = new System.Drawing.Point(25, 288);
            txtUserVarData.Name = "txtUserVarData";
            txtUserVarData.Size = new System.Drawing.Size(805, 23);
            txtUserVarData.TabIndex = 9;
            // 
            // btnSetUserVar
            // 
            btnSetUserVar.BackColor = System.Drawing.Color.FromArgb(140, 20, 40);
            btnSetUserVar.FlatAppearance.BorderSize = 0;
            btnSetUserVar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnSetUserVar.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            btnSetUserVar.ForeColor = System.Drawing.Color.White;
            btnSetUserVar.Location = new System.Drawing.Point(850, 285);
            btnSetUserVar.Name = "btnSetUserVar";
            btnSetUserVar.Size = new System.Drawing.Size(105, 30);
            btnSetUserVar.TabIndex = 10;
            btnSetUserVar.Text = "Set Var";
            btnSetUserVar.UseVisualStyleBackColor = false;
            btnSetUserVar.Click += btnSetVar_Click;
            // 
            // btnGetUserVar
            // 
            btnGetUserVar.BackColor = System.Drawing.Color.FromArgb(14, 17, 28);
            btnGetUserVar.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(40, 46, 68);
            btnGetUserVar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnGetUserVar.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            btnGetUserVar.ForeColor = System.Drawing.Color.FromArgb(180, 190, 210);
            btnGetUserVar.Location = new System.Drawing.Point(25, 325);
            btnGetUserVar.Name = "btnGetUserVar";
            btnGetUserVar.Size = new System.Drawing.Size(440, 35);
            btnGetUserVar.TabIndex = 11;
            btnGetUserVar.Text = "Get User Variable";
            btnGetUserVar.UseVisualStyleBackColor = false;
            btnGetUserVar.Click += btnGetVar_Click;
            // 
            // lblGlobalVar
            // 
            lblGlobalVar.AutoSize = true;
            lblGlobalVar.Font = new System.Drawing.Font("Segoe UI", 9F);
            lblGlobalVar.ForeColor = System.Drawing.Color.FromArgb(120, 130, 155);
            lblGlobalVar.Location = new System.Drawing.Point(25, 380);
            lblGlobalVar.Name = "lblGlobalVar";
            lblGlobalVar.Size = new System.Drawing.Size(60, 15);
            lblGlobalVar.TabIndex = 12;
            lblGlobalVar.Text = "Global Var";
            // 
            // txtGlobalVar
            // 
            txtGlobalVar.BackColor = System.Drawing.Color.FromArgb(18, 22, 36);
            txtGlobalVar.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            txtGlobalVar.Font = new System.Drawing.Font("Consolas", 10F);
            txtGlobalVar.ForeColor = System.Drawing.Color.White;
            txtGlobalVar.Location = new System.Drawing.Point(25, 403);
            txtGlobalVar.Name = "txtGlobalVar";
            txtGlobalVar.Size = new System.Drawing.Size(805, 23);
            txtGlobalVar.TabIndex = 13;
            // 
            // btnGetGlobalVar
            // 
            btnGetGlobalVar.BackColor = System.Drawing.Color.FromArgb(220, 30, 60);
            btnGetGlobalVar.FlatAppearance.BorderSize = 0;
            btnGetGlobalVar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnGetGlobalVar.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            btnGetGlobalVar.ForeColor = System.Drawing.Color.White;
            btnGetGlobalVar.Location = new System.Drawing.Point(850, 400);
            btnGetGlobalVar.Name = "btnGetGlobalVar";
            btnGetGlobalVar.Size = new System.Drawing.Size(105, 30);
            btnGetGlobalVar.TabIndex = 14;
            btnGetGlobalVar.Text = "Get";
            btnGetGlobalVar.UseVisualStyleBackColor = false;
            btnGetGlobalVar.Click += btnGetGlobalVar_Click;
            // 
            // panelSettings
            // 
            panelSettings.BackColor = System.Drawing.Color.FromArgb(13, 15, 25);
            panelSettings.Controls.Add(aimbotExternalPanel);
            panelSettings.Controls.Add(aimbotTogglePanel);
            panelSettings.Controls.Add(aimbotDllTogglePanel);
            panelSettings.Controls.Add(lblAlive);
            panelSettings.Controls.Add(lblDead);
            panelSettings.Controls.Add(lblKnocked);
            panelSettings.Controls.Add(lblSignature);
            panelSettings.Controls.Add(lblNABottom);
            panelSettings.Controls.Add(lblSettingsTitle);
            panelSettings.Controls.Add(label1);
            panelSettings.Location = new System.Drawing.Point(0, 115);
            panelSettings.Name = "panelSettings";
            panelSettings.Size = new System.Drawing.Size(980, 485);
            panelSettings.TabIndex = 5;
            panelSettings.Visible = false;
            // 
            // aimbotExternalPanel
            // 
            aimbotExternalPanel.BackColor = System.Drawing.Color.FromArgb(18, 22, 36);
            aimbotExternalPanel.Controls.Add(aimbotExternalLabel);
            aimbotExternalPanel.Controls.Add(aimbotExternalDesc);
            aimbotExternalPanel.Controls.Add(btnAimbotExternalLoad);
            aimbotExternalPanel.Location = new System.Drawing.Point(23, 41);
            aimbotExternalPanel.Name = "aimbotExternalPanel";
            aimbotExternalPanel.Size = new System.Drawing.Size(934, 70);
            aimbotExternalPanel.TabIndex = 9;
            // 
            // aimbotExternalLabel
            // 
            aimbotExternalLabel.AutoSize = true;
            aimbotExternalLabel.Font = new System.Drawing.Font("Segoe UI Semibold", 13F);
            aimbotExternalLabel.ForeColor = System.Drawing.Color.White;
            aimbotExternalLabel.Location = new System.Drawing.Point(30, 14);
            aimbotExternalLabel.Name = "aimbotExternalLabel";
            aimbotExternalLabel.Size = new System.Drawing.Size(170, 25);
            aimbotExternalLabel.TabIndex = 0;
            aimbotExternalLabel.Text = "AIMBOT EXTERNAL";
            // 
            // aimbotExternalDesc
            // 
            aimbotExternalDesc.AutoSize = true;
            aimbotExternalDesc.Font = new System.Drawing.Font("Segoe UI", 9F);
            aimbotExternalDesc.ForeColor = System.Drawing.Color.FromArgb(160, 170, 190);
            aimbotExternalDesc.Location = new System.Drawing.Point(30, 40);
            aimbotExternalDesc.Name = "aimbotExternalDesc";
            aimbotExternalDesc.Size = new System.Drawing.Size(101, 15);
            aimbotExternalDesc.TabIndex = 1;
            aimbotExternalDesc.Text = "Enabled In-Match";
            // 
            // btnAimbotExternalLoad
            // 
            btnAimbotExternalLoad.BackColor = System.Drawing.Color.FromArgb(14, 17, 28);
            btnAimbotExternalLoad.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(60, 65, 85);
            btnAimbotExternalLoad.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnAimbotExternalLoad.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            btnAimbotExternalLoad.ForeColor = System.Drawing.Color.FromArgb(180, 190, 210);
            btnAimbotExternalLoad.Location = new System.Drawing.Point(800, 20);
            btnAimbotExternalLoad.Name = "btnAimbotExternalLoad";
            btnAimbotExternalLoad.Size = new System.Drawing.Size(100, 30);
            btnAimbotExternalLoad.TabIndex = 2;
            btnAimbotExternalLoad.Text = "LOAD";
            btnAimbotExternalLoad.UseVisualStyleBackColor = false;
            // 
            // aimbotTogglePanel
            // 
            aimbotTogglePanel.BackColor = System.Drawing.Color.FromArgb(18, 22, 36);
            aimbotTogglePanel.Controls.Add(aimbotToggleLabel);
            aimbotTogglePanel.Controls.Add(aimbotToggleDesc);
            aimbotTogglePanel.Controls.Add(btnAimbotToggle);
            aimbotTogglePanel.Location = new System.Drawing.Point(23, 131);
            aimbotTogglePanel.Name = "aimbotTogglePanel";
            aimbotTogglePanel.Size = new System.Drawing.Size(934, 70);
            aimbotTogglePanel.TabIndex = 10;
            // 
            // aimbotToggleLabel
            // 
            aimbotToggleLabel.AutoSize = true;
            aimbotToggleLabel.Font = new System.Drawing.Font("Segoe UI Semibold", 13F);
            aimbotToggleLabel.ForeColor = System.Drawing.Color.White;
            aimbotToggleLabel.Location = new System.Drawing.Point(30, 14);
            aimbotToggleLabel.Name = "aimbotToggleLabel";
            aimbotToggleLabel.Size = new System.Drawing.Size(152, 25);
            aimbotToggleLabel.TabIndex = 0;
            aimbotToggleLabel.Text = "AIMBOT TOGGLE";
            // 
            // aimbotToggleDesc
            // 
            aimbotToggleDesc.AutoSize = true;
            aimbotToggleDesc.Font = new System.Drawing.Font("Segoe UI", 9F);
            aimbotToggleDesc.ForeColor = System.Drawing.Color.FromArgb(160, 170, 190);
            aimbotToggleDesc.Location = new System.Drawing.Point(30, 40);
            aimbotToggleDesc.Name = "aimbotToggleDesc";
            aimbotToggleDesc.Size = new System.Drawing.Size(101, 15);
            aimbotToggleDesc.TabIndex = 1;
            aimbotToggleDesc.Text = "Enabled In-Match";
            // 
            // btnAimbotToggle
            // 
            btnAimbotToggle.BackColor = System.Drawing.Color.FromArgb(40, 45, 65);
            btnAimbotToggle.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(60, 65, 85);
            btnAimbotToggle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnAimbotToggle.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            btnAimbotToggle.ForeColor = System.Drawing.Color.FromArgb(160, 170, 190);
            btnAimbotToggle.Location = new System.Drawing.Point(870, 20);
            btnAimbotToggle.Name = "btnAimbotToggle";
            btnAimbotToggle.Size = new System.Drawing.Size(30, 30);
            btnAimbotToggle.TabIndex = 2;
            btnAimbotToggle.UseVisualStyleBackColor = false;
            // 
            // aimbotDllTogglePanel
            // 
            aimbotDllTogglePanel.BackColor = System.Drawing.Color.FromArgb(18, 22, 36);
            aimbotDllTogglePanel.Controls.Add(aimbotDllToggleLabel);
            aimbotDllTogglePanel.Controls.Add(aimbotDllToggleDesc);
            aimbotDllTogglePanel.Controls.Add(btnAimbotDllToggle);
            aimbotDllTogglePanel.Controls.Add(btnAimbotDllLoad);
            aimbotDllTogglePanel.Location = new System.Drawing.Point(23, 221);
            aimbotDllTogglePanel.Name = "aimbotDllTogglePanel";
            aimbotDllTogglePanel.Size = new System.Drawing.Size(934, 70);
            aimbotDllTogglePanel.TabIndex = 11;
            // 
            // aimbotDllToggleLabel
            // 
            aimbotDllToggleLabel.AutoSize = true;
            aimbotDllToggleLabel.Font = new System.Drawing.Font("Segoe UI Semibold", 13F);
            aimbotDllToggleLabel.ForeColor = System.Drawing.Color.White;
            aimbotDllToggleLabel.Location = new System.Drawing.Point(30, 14);
            aimbotDllToggleLabel.Name = "aimbotDllToggleLabel";
            aimbotDllToggleLabel.Size = new System.Drawing.Size(188, 25);
            aimbotDllToggleLabel.TabIndex = 0;
            aimbotDllToggleLabel.Text = "AIMBOT DLL TOGGLE";
            // 
            // aimbotDllToggleDesc
            // 
            aimbotDllToggleDesc.AutoSize = true;
            aimbotDllToggleDesc.Font = new System.Drawing.Font("Segoe UI", 9F);
            aimbotDllToggleDesc.ForeColor = System.Drawing.Color.FromArgb(160, 170, 190);
            aimbotDllToggleDesc.Location = new System.Drawing.Point(30, 40);
            aimbotDllToggleDesc.Name = "aimbotDllToggleDesc";
            aimbotDllToggleDesc.Size = new System.Drawing.Size(101, 15);
            aimbotDllToggleDesc.TabIndex = 1;
            aimbotDllToggleDesc.Text = "Enabled In-Match";
            // 
            // btnAimbotDllToggle
            // 
            btnAimbotDllToggle.BackColor = System.Drawing.Color.FromArgb(40, 45, 65);
            btnAimbotDllToggle.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(60, 65, 85);
            btnAimbotDllToggle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnAimbotDllToggle.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            btnAimbotDllToggle.ForeColor = System.Drawing.Color.FromArgb(160, 170, 190);
            btnAimbotDllToggle.Location = new System.Drawing.Point(700, 20);
            btnAimbotDllToggle.Name = "btnAimbotDllToggle";
            btnAimbotDllToggle.Size = new System.Drawing.Size(30, 30);
            btnAimbotDllToggle.TabIndex = 2;
            btnAimbotDllToggle.UseVisualStyleBackColor = false;
            // 
            // btnAimbotDllLoad
            // 
            btnAimbotDllLoad.BackColor = System.Drawing.Color.FromArgb(14, 17, 28);
            btnAimbotDllLoad.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(60, 65, 85);
            btnAimbotDllLoad.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnAimbotDllLoad.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            btnAimbotDllLoad.ForeColor = System.Drawing.Color.FromArgb(180, 190, 210);
            btnAimbotDllLoad.Location = new System.Drawing.Point(800, 20);
            btnAimbotDllLoad.Name = "btnAimbotDllLoad";
            btnAimbotDllLoad.Size = new System.Drawing.Size(100, 30);
            btnAimbotDllLoad.TabIndex = 3;
            btnAimbotDllLoad.Text = "LOAD";
            btnAimbotDllLoad.UseVisualStyleBackColor = false;
            // 
            // lblAlive
            // 
            lblAlive.AutoSize = true;
            lblAlive.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            lblAlive.ForeColor = System.Drawing.Color.White;
            lblAlive.Location = new System.Drawing.Point(23, 361);
            lblAlive.Name = "lblAlive";
            lblAlive.Size = new System.Drawing.Size(65, 20);
            lblAlive.TabIndex = 12;
            lblAlive.Text = "Alive : 0";
            // 
            // lblDead
            // 
            lblDead.AutoSize = true;
            lblDead.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            lblDead.ForeColor = System.Drawing.Color.White;
            lblDead.Location = new System.Drawing.Point(23, 391);
            lblDead.Name = "lblDead";
            lblDead.Size = new System.Drawing.Size(66, 20);
            lblDead.TabIndex = 13;
            lblDead.Text = "Dead : 0";
            // 
            // lblKnocked
            // 
            lblKnocked.AutoSize = true;
            lblKnocked.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            lblKnocked.ForeColor = System.Drawing.Color.White;
            lblKnocked.Location = new System.Drawing.Point(23, 421);
            lblKnocked.Name = "lblKnocked";
            lblKnocked.Size = new System.Drawing.Size(90, 20);
            lblKnocked.TabIndex = 14;
            lblKnocked.Text = "Knocked : 0";
            // 
            // lblSignature
            // 
            lblSignature.AutoSize = true;
            lblSignature.Font = new System.Drawing.Font("Consolas", 10F);
            lblSignature.ForeColor = System.Drawing.Color.FromArgb(160, 170, 190);
            lblSignature.Location = new System.Drawing.Point(840, 443);
            lblSignature.Name = "lblSignature";
            lblSignature.Size = new System.Drawing.Size(72, 17);
            lblSignature.TabIndex = 15;
            lblSignature.Text = "</>Finex";
            // 
            // lblNABottom
            // 
            lblNABottom.AutoSize = true;
            lblNABottom.Font = new System.Drawing.Font("Segoe UI", 10F);
            lblNABottom.ForeColor = System.Drawing.Color.FromArgb(160, 170, 190);
            lblNABottom.Location = new System.Drawing.Point(23, 424);
            lblNABottom.Name = "lblNABottom";
            lblNABottom.Size = new System.Drawing.Size(33, 19);
            lblNABottom.TabIndex = 16;
            lblNABottom.Text = "N/A";
            // 
            // lblSettingsTitle
            // 
            lblSettingsTitle.AutoSize = true;
            lblSettingsTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 14F);
            lblSettingsTitle.ForeColor = System.Drawing.Color.White;
            lblSettingsTitle.Location = new System.Drawing.Point(23, 3);
            lblSettingsTitle.Name = "lblSettingsTitle";
            lblSettingsTitle.Size = new System.Drawing.Size(81, 25);
            lblSettingsTitle.TabIndex = 0;
            lblSettingsTitle.Text = "Settings";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new System.Drawing.Font("Segoe UI", 10F);
            label1.ForeColor = System.Drawing.Color.FromArgb(160, 170, 190);
            label1.Location = new System.Drawing.Point(25, 70);
            label1.Name = "label1";
            label1.Size = new System.Drawing.Size(150, 19);
            label1.TabIndex = 1;
            label1.Text = "Settings coming soon...";
            // 
            // timerChat
            // 
            timerChat.Interval = 15000;
            timerChat.Tick += timerChat_Tick;
            // 
            // Main
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            BackColor = System.Drawing.Color.FromArgb(13, 15, 25);
            ClientSize = new System.Drawing.Size(980, 600);
            Controls.Add(tabContainer);
            Controls.Add(topBar);
            Controls.Add(panelTools);
            Controls.Add(panelChat);
            Controls.Add(panelProfile);
            Controls.Add(panelSettings);
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            Name = "Main";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            Text = "Finex Xiters";
            TransparencyKey = System.Drawing.Color.Maroon;
            Load += Main_Load;
            topBar.ResumeLayout(false);
            topBar.PerformLayout();
            tabContainer.ResumeLayout(false);
            panelProfile.ResumeLayout(false);
            panelProfile.PerformLayout();
            panelChat.ResumeLayout(false);
            panelChat.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)chatDisplay).EndInit();
            panelTools.ResumeLayout(false);
            panelTools.PerformLayout();
            panelSettings.ResumeLayout(false);
            panelSettings.PerformLayout();
            aimbotExternalPanel.ResumeLayout(false);
            aimbotExternalPanel.PerformLayout();
            aimbotTogglePanel.ResumeLayout(false);
            aimbotTogglePanel.PerformLayout();
            aimbotDllTogglePanel.ResumeLayout(false);
            aimbotDllTogglePanel.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel topBar;
        private System.Windows.Forms.Label lblHeader;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Panel tabContainer;
        private System.Windows.Forms.Button tabSettings;
        private System.Windows.Forms.Button tabTools;
        private System.Windows.Forms.Button tabChat;
        private System.Windows.Forms.Button tabProfile;
        private System.Windows.Forms.Panel panelProfile;
        private System.Windows.Forms.Label lblProfileTitle;
        private System.Windows.Forms.TextBox userInfoBox;
        private System.Windows.Forms.Panel panelChat;
        private System.Windows.Forms.Label lblChatTitle;
        private System.Windows.Forms.DataGridView chatDisplay;
        private System.Windows.Forms.TextBox chatInput;
        private System.Windows.Forms.Button btnSendChat;
        private System.Windows.Forms.Panel panelTools;
        private System.Windows.Forms.Label lblToolsTitle;
        private System.Windows.Forms.Button btnCheckSession;
        private System.Windows.Forms.Button btnLogout;
        private System.Windows.Forms.Label lblWebhook;
        private System.Windows.Forms.TextBox txtWebhookId;
        private System.Windows.Forms.TextBox txtWebhookParam;
        private System.Windows.Forms.Button btnWebhook;
        private System.Windows.Forms.Label lblUserVar;
        private System.Windows.Forms.TextBox txtUserVarName;
        private System.Windows.Forms.TextBox txtUserVarData;
        private System.Windows.Forms.Button btnSetUserVar;
        private System.Windows.Forms.Button btnGetUserVar;
        private System.Windows.Forms.Label lblGlobalVar;
        private System.Windows.Forms.TextBox txtGlobalVar;
        private System.Windows.Forms.Button btnGetGlobalVar;
        private System.Windows.Forms.Panel panelSettings;
        private System.Windows.Forms.Label lblSettingsTitle;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Timer timerChat;
        private System.Windows.Forms.Panel aimbotExternalPanel;
        private System.Windows.Forms.Label aimbotExternalLabel;
        private System.Windows.Forms.Label aimbotExternalDesc;
        private System.Windows.Forms.Button btnAimbotExternalLoad;
        private System.Windows.Forms.Panel aimbotTogglePanel;
        private System.Windows.Forms.Label aimbotToggleLabel;
        private System.Windows.Forms.Label aimbotToggleDesc;
        private System.Windows.Forms.Button btnAimbotToggle;
        private System.Windows.Forms.Panel aimbotDllTogglePanel;
        private System.Windows.Forms.Label aimbotDllToggleLabel;
        private System.Windows.Forms.Label aimbotDllToggleDesc;
        private System.Windows.Forms.Button btnAimbotDllToggle;
        private System.Windows.Forms.Button btnAimbotDllLoad;
        private System.Windows.Forms.Label lblAlive;
        private System.Windows.Forms.Label lblDead;
        private System.Windows.Forms.Label lblKnocked;
        private System.Windows.Forms.Label lblSignature;
        private System.Windows.Forms.Label lblNABottom;
    }
}
