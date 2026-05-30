namespace FitnessFlow.Forms
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            menuStrip = new MenuStrip();
            fileMenu = new ToolStripMenuItem();
            logoutMenuItem = new ToolStripMenuItem();
            exitMenuItem = new ToolStripMenuItem();
            dataMenu = new ToolStripMenuItem();
            clientsMenuItem = new ToolStripMenuItem();
            membershipsMenuItem = new ToolStripMenuItem();
            visitsMenuItem = new ToolStripMenuItem();
            adminMenu = new ToolStripMenuItem();
            usersMenuItem = new ToolStripMenuItem();
            loginAttemptsMenuItem = new ToolStripMenuItem();
            statusStrip = new StatusStrip();
            lblUserInfo = new ToolStripStatusLabel();
            panelContent = new Panel();
            panelStats = new Panel();
            cardVisits = new Panel();
            lblVisitsTitle = new Label();
            lblVisitsCount = new Label();
            lblVisitsIcon = new Label();
            cardMemberships = new Panel();
            lblMembershipsTitle = new Label();
            lblMembershipsCount = new Label();
            lblMembershipsIcon = new Label();
            cardClients = new Panel();
            lblClientsTitle = new Label();
            lblClientsCount = new Label();
            lblClientsIcon = new Label();
            panelTop = new Panel();
            lblDateTime = new Label();
            lblGreeting = new Label();
            menuStrip.SuspendLayout();
            statusStrip.SuspendLayout();
            panelContent.SuspendLayout();
            panelStats.SuspendLayout();
            cardVisits.SuspendLayout();
            cardMemberships.SuspendLayout();
            cardClients.SuspendLayout();
            panelTop.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip
            // 
            menuStrip.BackColor = Color.FromArgb(30, 30, 35);
            menuStrip.Font = new Font("Segoe UI", 10F);
            menuStrip.ForeColor = Color.White;
            menuStrip.Items.AddRange(new ToolStripItem[] { fileMenu, dataMenu, adminMenu });
            menuStrip.Location = new Point(0, 0);
            menuStrip.Name = "menuStrip";
            menuStrip.Padding = new Padding(5, 2, 0, 2);
            menuStrip.Size = new Size(788, 27);
            menuStrip.TabIndex = 0;
            // 
            // fileMenu
            // 
            fileMenu.DropDownItems.AddRange(new ToolStripItem[] { logoutMenuItem, exitMenuItem });
            fileMenu.Name = "fileMenu";
            fileMenu.Size = new Size(74, 23);
            fileMenu.Text = "Система";
            // 
            // logoutMenuItem
            // 
            logoutMenuItem.Name = "logoutMenuItem";
            logoutMenuItem.Size = new Size(222, 24);
            logoutMenuItem.Text = "Сменить пользователя";
            logoutMenuItem.Click += logoutMenuItem_Click;
            // 
            // exitMenuItem
            // 
            exitMenuItem.Name = "exitMenuItem";
            exitMenuItem.Size = new Size(222, 24);
            exitMenuItem.Text = "Выход";
            exitMenuItem.Click += exitMenuItem_Click;
            // 
            // dataMenu
            // 
            dataMenu.DropDownItems.AddRange(new ToolStripItem[] { clientsMenuItem, membershipsMenuItem, visitsMenuItem });
            dataMenu.Name = "dataMenu";
            dataMenu.Size = new Size(71, 23);
            dataMenu.Text = "Данные";
            // 
            // clientsMenuItem
            // 
            clientsMenuItem.Name = "clientsMenuItem";
            clientsMenuItem.Size = new Size(159, 24);
            clientsMenuItem.Text = "Клиенты";
            clientsMenuItem.Click += clientsMenuItem_Click;
            // 
            // membershipsMenuItem
            // 
            membershipsMenuItem.Name = "membershipsMenuItem";
            membershipsMenuItem.Size = new Size(159, 24);
            membershipsMenuItem.Text = "Абонементы";
            membershipsMenuItem.Click += membershipsMenuItem_Click;
            // 
            // visitsMenuItem
            // 
            visitsMenuItem.Name = "visitsMenuItem";
            visitsMenuItem.Size = new Size(159, 24);
            visitsMenuItem.Text = "Посещения";
            visitsMenuItem.Click += visitsMenuItem_Click;
            // 
            // adminMenu
            // 
            adminMenu.DropDownItems.AddRange(new ToolStripItem[] { usersMenuItem, loginAttemptsMenuItem });
            adminMenu.Name = "adminMenu";
            adminMenu.Size = new Size(153, 23);
            adminMenu.Text = "Администрирование";
            // 
            // usersMenuItem
            // 
            usersMenuItem.Name = "usersMenuItem";
            usersMenuItem.Size = new Size(175, 24);
            usersMenuItem.Text = "Пользователи";
            usersMenuItem.Click += usersMenuItem_Click;
            // 
            // loginAttemptsMenuItem
            // 
            loginAttemptsMenuItem.Name = "loginAttemptsMenuItem";
            loginAttemptsMenuItem.Size = new Size(175, 24);
            loginAttemptsMenuItem.Text = "Журнал входов";
            loginAttemptsMenuItem.Click += loginAttemptsMenuItem_Click;
            // 
            // statusStrip
            // 
            statusStrip.BackColor = Color.FromArgb(30, 30, 35);
            statusStrip.Items.AddRange(new ToolStripItem[] { lblUserInfo });
            statusStrip.Location = new Point(0, 390);
            statusStrip.Name = "statusStrip";
            statusStrip.Padding = new Padding(1, 0, 12, 0);
            statusStrip.Size = new Size(788, 22);
            statusStrip.TabIndex = 2;
            // 
            // lblUserInfo
            // 
            lblUserInfo.ForeColor = Color.White;
            lblUserInfo.Name = "lblUserInfo";
            lblUserInfo.Size = new Size(84, 17);
            lblUserInfo.Text = "Пользователь";
            // 
            // panelContent
            // 
            panelContent.Controls.Add(panelStats);
            panelContent.Controls.Add(panelTop);
            panelContent.Dock = DockStyle.Fill;
            panelContent.Location = new Point(0, 27);
            panelContent.Margin = new Padding(3, 2, 3, 2);
            panelContent.Name = "panelContent";
            panelContent.Size = new Size(788, 363);
            panelContent.TabIndex = 1;
            // 
            // panelStats
            // 
            panelStats.BackColor = Color.FromArgb(35, 35, 40);
            panelStats.Controls.Add(cardVisits);
            panelStats.Controls.Add(cardMemberships);
            panelStats.Controls.Add(cardClients);
            panelStats.Dock = DockStyle.Fill;
            panelStats.Location = new Point(0, 60);
            panelStats.Margin = new Padding(3, 2, 3, 2);
            panelStats.Name = "panelStats";
            panelStats.Padding = new Padding(26, 22, 26, 22);
            panelStats.Size = new Size(788, 303);
            panelStats.TabIndex = 0;
            // 
            // cardVisits
            // 
            cardVisits.BackColor = Color.FromArgb(200, 100, 30);
            cardVisits.Controls.Add(lblVisitsTitle);
            cardVisits.Controls.Add(lblVisitsCount);
            cardVisits.Controls.Add(lblVisitsIcon);
            cardVisits.Location = new Point(542, 38);
            cardVisits.Margin = new Padding(3, 2, 3, 2);
            cardVisits.Name = "cardVisits";
            cardVisits.Size = new Size(210, 105);
            cardVisits.TabIndex = 0;
            // 
            // lblVisitsTitle
            // 
            lblVisitsTitle.AutoSize = true;
            lblVisitsTitle.Font = new Font("Segoe UI", 12F);
            lblVisitsTitle.ForeColor = Color.White;
            lblVisitsTitle.Location = new Point(18, 64);
            lblVisitsTitle.Name = "lblVisitsTitle";
            lblVisitsTitle.Size = new Size(93, 21);
            lblVisitsTitle.TabIndex = 0;
            lblVisitsTitle.Text = "Посещений";
            // 
            // lblVisitsCount
            // 
            lblVisitsCount.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
            lblVisitsCount.ForeColor = Color.White;
            lblVisitsCount.Location = new Point(122, 26);
            lblVisitsCount.Name = "lblVisitsCount";
            lblVisitsCount.Size = new Size(88, 49);
            lblVisitsCount.TabIndex = 1;
            lblVisitsCount.Text = "0";
            lblVisitsCount.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblVisitsIcon
            // 
            lblVisitsIcon.AutoSize = true;
            lblVisitsIcon.Font = new Font("Segoe UI", 28F);
            lblVisitsIcon.ForeColor = Color.White;
            lblVisitsIcon.Location = new Point(18, 11);
            lblVisitsIcon.Name = "lblVisitsIcon";
            lblVisitsIcon.Size = new Size(72, 51);
            lblVisitsIcon.TabIndex = 2;
            lblVisitsIcon.Text = "📅";
            // 
            // cardMemberships
            // 
            cardMemberships.BackColor = Color.FromArgb(40, 120, 70);
            cardMemberships.Controls.Add(lblMembershipsTitle);
            cardMemberships.Controls.Add(lblMembershipsCount);
            cardMemberships.Controls.Add(lblMembershipsIcon);
            cardMemberships.Location = new Point(289, 38);
            cardMemberships.Margin = new Padding(3, 2, 3, 2);
            cardMemberships.Name = "cardMemberships";
            cardMemberships.Size = new Size(210, 105);
            cardMemberships.TabIndex = 1;
            // 
            // lblMembershipsTitle
            // 
            lblMembershipsTitle.AutoSize = true;
            lblMembershipsTitle.Font = new Font("Segoe UI", 12F);
            lblMembershipsTitle.ForeColor = Color.White;
            lblMembershipsTitle.Location = new Point(18, 64);
            lblMembershipsTitle.Name = "lblMembershipsTitle";
            lblMembershipsTitle.Size = new Size(107, 21);
            lblMembershipsTitle.TabIndex = 0;
            lblMembershipsTitle.Text = "Абонементов";
            // 
            // lblMembershipsCount
            // 
            lblMembershipsCount.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
            lblMembershipsCount.ForeColor = Color.White;
            lblMembershipsCount.Location = new Point(122, 26);
            lblMembershipsCount.Name = "lblMembershipsCount";
            lblMembershipsCount.Size = new Size(88, 49);
            lblMembershipsCount.TabIndex = 1;
            lblMembershipsCount.Text = "0";
            lblMembershipsCount.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblMembershipsIcon
            // 
            lblMembershipsIcon.AutoSize = true;
            lblMembershipsIcon.Font = new Font("Segoe UI", 28F);
            lblMembershipsIcon.ForeColor = Color.White;
            lblMembershipsIcon.Location = new Point(18, 11);
            lblMembershipsIcon.Name = "lblMembershipsIcon";
            lblMembershipsIcon.Size = new Size(74, 51);
            lblMembershipsIcon.TabIndex = 2;
            lblMembershipsIcon.Text = "🏷️";
            // 
            // cardClients
            // 
            cardClients.BackColor = Color.FromArgb(0, 100, 180);
            cardClients.Controls.Add(lblClientsTitle);
            cardClients.Controls.Add(lblClientsCount);
            cardClients.Controls.Add(lblClientsIcon);
            cardClients.Location = new Point(35, 38);
            cardClients.Margin = new Padding(3, 2, 3, 2);
            cardClients.Name = "cardClients";
            cardClients.Size = new Size(210, 105);
            cardClients.TabIndex = 0;
            // 
            // lblClientsTitle
            // 
            lblClientsTitle.AutoSize = true;
            lblClientsTitle.Font = new Font("Segoe UI", 12F);
            lblClientsTitle.ForeColor = Color.White;
            lblClientsTitle.Location = new Point(18, 64);
            lblClientsTitle.Name = "lblClientsTitle";
            lblClientsTitle.Size = new Size(77, 21);
            lblClientsTitle.TabIndex = 0;
            lblClientsTitle.Text = "Клиентов";
            // 
            // lblClientsCount
            // 
            lblClientsCount.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
            lblClientsCount.ForeColor = Color.White;
            lblClientsCount.Location = new Point(122, 26);
            lblClientsCount.Name = "lblClientsCount";
            lblClientsCount.Size = new Size(70, 49);
            lblClientsCount.TabIndex = 1;
            lblClientsCount.Text = "0";
            lblClientsCount.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblClientsIcon
            // 
            lblClientsIcon.AutoSize = true;
            lblClientsIcon.Font = new Font("Segoe UI", 28F);
            lblClientsIcon.ForeColor = Color.White;
            lblClientsIcon.Location = new Point(18, 11);
            lblClientsIcon.Name = "lblClientsIcon";
            lblClientsIcon.Size = new Size(74, 51);
            lblClientsIcon.TabIndex = 2;
            lblClientsIcon.Text = "👥";
            // 
            // panelTop
            // 
            panelTop.BackColor = Color.FromArgb(45, 45, 50);
            panelTop.Controls.Add(lblDateTime);
            panelTop.Controls.Add(lblGreeting);
            panelTop.Dock = DockStyle.Top;
            panelTop.Location = new Point(0, 0);
            panelTop.Margin = new Padding(3, 2, 3, 2);
            panelTop.Name = "panelTop";
            panelTop.Size = new Size(788, 60);
            panelTop.TabIndex = 0;
            // 
            // lblDateTime
            // 
            lblDateTime.AutoSize = true;
            lblDateTime.Font = new Font("Segoe UI", 10F);
            lblDateTime.ForeColor = Color.LightGray;
            lblDateTime.Location = new Point(612, 22);
            lblDateTime.Name = "lblDateTime";
            lblDateTime.Size = new Size(0, 19);
            lblDateTime.TabIndex = 0;
            // 
            // lblGreeting
            // 
            lblGreeting.AutoSize = true;
            lblGreeting.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblGreeting.ForeColor = Color.White;
            lblGreeting.Location = new Point(26, 19);
            lblGreeting.Name = "lblGreeting";
            lblGreeting.Size = new Size(226, 30);
            lblGreeting.TabIndex = 1;
            lblGreeting.Text = "Добро пожаловать!";
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(32, 32, 32);
            ClientSize = new Size(788, 412);
            Controls.Add(panelContent);
            Controls.Add(statusStrip);
            Controls.Add(menuStrip);
            MainMenuStrip = menuStrip;
            Margin = new Padding(3, 2, 3, 2);
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FitnessFlow - Спортивный клуб";
            menuStrip.ResumeLayout(false);
            menuStrip.PerformLayout();
            statusStrip.ResumeLayout(false);
            statusStrip.PerformLayout();
            panelContent.ResumeLayout(false);
            panelStats.ResumeLayout(false);
            cardVisits.ResumeLayout(false);
            cardVisits.PerformLayout();
            cardMemberships.ResumeLayout(false);
            cardMemberships.PerformLayout();
            cardClients.ResumeLayout(false);
            cardClients.PerformLayout();
            panelTop.ResumeLayout(false);
            panelTop.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        private System.Windows.Forms.MenuStrip menuStrip;
        private System.Windows.Forms.ToolStripMenuItem fileMenu;
        private System.Windows.Forms.ToolStripMenuItem logoutMenuItem;
        private System.Windows.Forms.ToolStripMenuItem exitMenuItem;
        private System.Windows.Forms.ToolStripMenuItem dataMenu;
        private System.Windows.Forms.ToolStripMenuItem clientsMenuItem;
        private System.Windows.Forms.ToolStripMenuItem membershipsMenuItem;
        private System.Windows.Forms.ToolStripMenuItem visitsMenuItem;
        private System.Windows.Forms.ToolStripMenuItem adminMenu;
        private System.Windows.Forms.ToolStripMenuItem usersMenuItem;
        private System.Windows.Forms.ToolStripMenuItem loginAttemptsMenuItem;
        private System.Windows.Forms.StatusStrip statusStrip;
        private System.Windows.Forms.ToolStripStatusLabel lblUserInfo;
        private System.Windows.Forms.Panel panelContent;
        private System.Windows.Forms.Panel panelTop;
        private System.Windows.Forms.Label lblGreeting;
        private System.Windows.Forms.Label lblDateTime;
        private System.Windows.Forms.Panel panelStats;
        private System.Windows.Forms.Panel cardClients;
        private System.Windows.Forms.Label lblClientsIcon;
        private System.Windows.Forms.Label lblClientsCount;
        private System.Windows.Forms.Label lblClientsTitle;
        private System.Windows.Forms.Panel cardMemberships;
        private System.Windows.Forms.Label lblMembershipsIcon;
        private System.Windows.Forms.Label lblMembershipsCount;
        private System.Windows.Forms.Label lblMembershipsTitle;
        private System.Windows.Forms.Panel cardVisits;
        private System.Windows.Forms.Label lblVisitsIcon;
        private System.Windows.Forms.Label lblVisitsCount;
        private System.Windows.Forms.Label lblVisitsTitle;
    }

    public class MyColorTable : ProfessionalColorTable
    {
        public override Color MenuItemSelected
        {
            get { return System.Drawing.Color.FromArgb(0, 122, 204); }
        }
        public override Color MenuItemBorder
        {
            get { return System.Drawing.Color.FromArgb(0, 122, 204); }
        }
        public override Color MenuItemPressedGradientBegin
        {
            get { return System.Drawing.Color.FromArgb(45, 45, 50); }
        }
        public override Color MenuItemPressedGradientEnd
        {
            get { return System.Drawing.Color.FromArgb(45, 45, 50); }
        }
    }
}