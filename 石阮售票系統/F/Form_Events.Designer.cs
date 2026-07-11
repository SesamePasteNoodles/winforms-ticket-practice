namespace 石阮售票系統.Form
{
    partial class Form_Events
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            panelMember = new Panel();
            btn_logout = new Button();
            btn_myTickets = new Button();
            btn_myOrders = new Button();
            btn_myProfile = new Button();
            btn_manageEvents = new Button();
            btn_memberInfo = new Button();
            panelTop = new Panel();
            btn_login = new Button();
            panelMain = new Panel();
            rtbox_eventDescription = new RichTextBox();
            tb_event = new TableLayoutPanel();
            txt_saleDate = new Label();
            txt_eventFiled = new Label();
            pbox_event = new PictureBox();
            btn_buy = new Button();
            txt_eventTitle = new Label();
            panelOrdering = new Panel();
            panelMember.SuspendLayout();
            panelTop.SuspendLayout();
            panelMain.SuspendLayout();
            tb_event.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pbox_event).BeginInit();
            SuspendLayout();
            // 
            // panelMember
            // 
            panelMember.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            panelMember.BackColor = SystemColors.Info;
            panelMember.Controls.Add(btn_logout);
            panelMember.Controls.Add(btn_myTickets);
            panelMember.Controls.Add(btn_myOrders);
            panelMember.Controls.Add(btn_myProfile);
            panelMember.Enabled = false;
            panelMember.Location = new Point(1058, 61);
            panelMember.Name = "panelMember";
            panelMember.Size = new Size(194, 258);
            panelMember.TabIndex = 1;
            panelMember.Visible = false;
            panelMember.MouseLeave += panelMember_MouseLeave;
            // 
            // btn_logout
            // 
            btn_logout.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btn_logout.BackColor = SystemColors.Info;
            btn_logout.FlatAppearance.BorderColor = Color.Blue;
            btn_logout.FlatAppearance.MouseOverBackColor = Color.FromArgb(255, 255, 128);
            btn_logout.Font = new Font("微軟正黑體", 12F, FontStyle.Regular, GraphicsUnit.Point, 136);
            btn_logout.Location = new Point(8, 224);
            btn_logout.Name = "btn_logout";
            btn_logout.Size = new Size(178, 28);
            btn_logout.TabIndex = 14;
            btn_logout.Text = "登出";
            btn_logout.UseVisualStyleBackColor = false;
            btn_logout.Click += btn_logout_Click;
            // 
            // btn_myTickets
            // 
            btn_myTickets.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btn_myTickets.BackColor = SystemColors.Info;
            btn_myTickets.FlatAppearance.BorderColor = Color.Blue;
            btn_myTickets.FlatAppearance.MouseOverBackColor = Color.FromArgb(255, 255, 128);
            btn_myTickets.Font = new Font("微軟正黑體", 20.25F, FontStyle.Regular, GraphicsUnit.Point, 136);
            btn_myTickets.Location = new Point(8, 157);
            btn_myTickets.Name = "btn_myTickets";
            btn_myTickets.Size = new Size(178, 55);
            btn_myTickets.TabIndex = 13;
            btn_myTickets.Text = "我的票券";
            btn_myTickets.UseVisualStyleBackColor = false;
            btn_myTickets.Click += btn_myTickets_Click;
            // 
            // btn_myOrders
            // 
            btn_myOrders.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btn_myOrders.BackColor = SystemColors.Info;
            btn_myOrders.FlatAppearance.BorderColor = Color.Blue;
            btn_myOrders.FlatAppearance.MouseOverBackColor = Color.FromArgb(255, 255, 128);
            btn_myOrders.Font = new Font("微軟正黑體", 20.25F, FontStyle.Regular, GraphicsUnit.Point, 136);
            btn_myOrders.Location = new Point(8, 86);
            btn_myOrders.Name = "btn_myOrders";
            btn_myOrders.Size = new Size(178, 55);
            btn_myOrders.TabIndex = 12;
            btn_myOrders.Text = "購買紀錄";
            btn_myOrders.UseVisualStyleBackColor = false;
            btn_myOrders.Click += btn_myOrders_Click;
            // 
            // btn_myProfile
            // 
            btn_myProfile.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btn_myProfile.BackColor = SystemColors.Info;
            btn_myProfile.FlatAppearance.BorderColor = Color.Blue;
            btn_myProfile.FlatAppearance.MouseOverBackColor = Color.FromArgb(255, 255, 128);
            btn_myProfile.Font = new Font("微軟正黑體", 20.25F, FontStyle.Regular, GraphicsUnit.Point, 136);
            btn_myProfile.Location = new Point(8, 13);
            btn_myProfile.Name = "btn_myProfile";
            btn_myProfile.Size = new Size(178, 55);
            btn_myProfile.TabIndex = 11;
            btn_myProfile.Text = "基本資料";
            btn_myProfile.UseVisualStyleBackColor = false;
            btn_myProfile.Click += btn_myProfile_Click;
            // 
            // btn_manageEvents
            // 
            btn_manageEvents.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btn_manageEvents.BackColor = SystemColors.Control;
            btn_manageEvents.FlatAppearance.BorderColor = Color.Blue;
            btn_manageEvents.FlatAppearance.MouseOverBackColor = Color.FromArgb(255, 255, 128);
            btn_manageEvents.Font = new Font("微軟正黑體", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 136);
            btn_manageEvents.Location = new Point(922, 17);
            btn_manageEvents.Name = "btn_manageEvents";
            btn_manageEvents.Size = new Size(111, 41);
            btn_manageEvents.TabIndex = 15;
            btn_manageEvents.Text = "管理活動";
            btn_manageEvents.UseVisualStyleBackColor = false;
            btn_manageEvents.Visible = false;
            btn_manageEvents.Click += btn_manageEvents_Click;
            // 
            // btn_memberInfo
            // 
            btn_memberInfo.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btn_memberInfo.BackColor = SystemColors.Control;
            btn_memberInfo.Enabled = false;
            btn_memberInfo.FlatAppearance.BorderColor = Color.Blue;
            btn_memberInfo.FlatAppearance.MouseOverBackColor = Color.FromArgb(255, 255, 128);
            btn_memberInfo.Font = new Font("微軟正黑體", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 136);
            btn_memberInfo.Location = new Point(1060, 10);
            btn_memberInfo.Name = "btn_memberInfo";
            btn_memberInfo.Size = new Size(194, 51);
            btn_memberInfo.TabIndex = 10;
            btn_memberInfo.Text = "👤會員資訊";
            btn_memberInfo.UseVisualStyleBackColor = false;
            btn_memberInfo.Visible = false;
            btn_memberInfo.Click += btn_memberInfo_Click;
            // 
            // panelTop
            // 
            panelTop.BackColor = SystemColors.ActiveCaption;
            panelTop.Controls.Add(btn_manageEvents);
            panelTop.Controls.Add(btn_memberInfo);
            panelTop.Controls.Add(btn_login);
            panelTop.Dock = DockStyle.Top;
            panelTop.Location = new Point(0, 0);
            panelTop.Name = "panelTop";
            panelTop.Size = new Size(1264, 68);
            panelTop.TabIndex = 2;
            // 
            // btn_login
            // 
            btn_login.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btn_login.Font = new Font("微軟正黑體", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 136);
            btn_login.Location = new Point(1060, 10);
            btn_login.Name = "btn_login";
            btn_login.Size = new Size(194, 49);
            btn_login.TabIndex = 7;
            btn_login.Text = "👤會員登入";
            btn_login.UseVisualStyleBackColor = true;
            btn_login.Click += btn_login_Click;
            // 
            // panelMain
            // 
            panelMain.Controls.Add(rtbox_eventDescription);
            panelMain.Controls.Add(tb_event);
            panelMain.Location = new Point(0, 67);
            panelMain.Name = "panelMain";
            panelMain.Size = new Size(1264, 611);
            panelMain.TabIndex = 3;
            // 
            // rtbox_eventDescription
            // 
            rtbox_eventDescription.BackColor = SystemColors.InactiveCaption;
            rtbox_eventDescription.Font = new Font("微軟正黑體", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 136);
            rtbox_eventDescription.Location = new Point(700, 4);
            rtbox_eventDescription.Name = "rtbox_eventDescription";
            rtbox_eventDescription.ReadOnly = true;
            rtbox_eventDescription.Size = new Size(553, 585);
            rtbox_eventDescription.TabIndex = 6;
            rtbox_eventDescription.Text = "";
            // 
            // tb_event
            // 
            tb_event.ColumnCount = 1;
            tb_event.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tb_event.Controls.Add(txt_saleDate, 0, 3);
            tb_event.Controls.Add(txt_eventFiled, 0, 2);
            tb_event.Controls.Add(pbox_event, 0, 0);
            tb_event.Controls.Add(btn_buy, 0, 4);
            tb_event.Controls.Add(txt_eventTitle, 0, 1);
            tb_event.Location = new Point(10, 4);
            tb_event.Name = "tb_event";
            tb_event.RowCount = 5;
            tb_event.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tb_event.RowStyles.Add(new RowStyle(SizeType.Absolute, 50F));
            tb_event.RowStyles.Add(new RowStyle(SizeType.Absolute, 50F));
            tb_event.RowStyles.Add(new RowStyle(SizeType.Absolute, 50F));
            tb_event.RowStyles.Add(new RowStyle(SizeType.Absolute, 50F));
            tb_event.Size = new Size(684, 585);
            tb_event.TabIndex = 5;
            // 
            // txt_saleDate
            // 
            txt_saleDate.AutoSize = true;
            txt_saleDate.Dock = DockStyle.Left;
            txt_saleDate.Font = new Font("微軟正黑體", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 136);
            txt_saleDate.Location = new Point(3, 485);
            txt_saleDate.Name = "txt_saleDate";
            txt_saleDate.Size = new Size(75, 50);
            txt_saleDate.TabIndex = 4;
            txt_saleDate.Text = "售票日";
            txt_saleDate.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txt_eventFiled
            // 
            txt_eventFiled.AutoSize = true;
            txt_eventFiled.Dock = DockStyle.Left;
            txt_eventFiled.Font = new Font("微軟正黑體", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 136);
            txt_eventFiled.Location = new Point(3, 435);
            txt_eventFiled.Name = "txt_eventFiled";
            txt_eventFiled.Size = new Size(96, 50);
            txt_eventFiled.TabIndex = 3;
            txt_eventFiled.Text = "活動場館";
            txt_eventFiled.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pbox_event
            // 
            pbox_event.Dock = DockStyle.Fill;
            pbox_event.Location = new Point(3, 3);
            pbox_event.Name = "pbox_event";
            pbox_event.Size = new Size(678, 379);
            pbox_event.TabIndex = 0;
            pbox_event.TabStop = false;
            // 
            // btn_buy
            // 
            btn_buy.BackColor = SystemColors.ButtonHighlight;
            btn_buy.Dock = DockStyle.Fill;
            btn_buy.Font = new Font("微軟正黑體", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 136);
            btn_buy.ForeColor = Color.Red;
            btn_buy.Location = new Point(3, 538);
            btn_buy.Name = "btn_buy";
            btn_buy.Size = new Size(678, 44);
            btn_buy.TabIndex = 1;
            btn_buy.Text = "立即購票";
            btn_buy.UseVisualStyleBackColor = false;
            btn_buy.Click += btn_buy_Click;
            // 
            // txt_eventTitle
            // 
            txt_eventTitle.AutoSize = true;
            txt_eventTitle.Dock = DockStyle.Left;
            txt_eventTitle.Font = new Font("微軟正黑體", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 136);
            txt_eventTitle.Location = new Point(3, 385);
            txt_eventTitle.Name = "txt_eventTitle";
            txt_eventTitle.Size = new Size(96, 50);
            txt_eventTitle.TabIndex = 2;
            txt_eventTitle.Text = "活動名稱";
            txt_eventTitle.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // panelOrdering
            // 
            panelOrdering.Location = new Point(0, 67);
            panelOrdering.Name = "panelOrdering";
            panelOrdering.Size = new Size(1264, 614);
            panelOrdering.TabIndex = 4;
            // 
            // Form_Events
            // 
            AutoScaleDimensions = new SizeF(10F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.GradientInactiveCaption;
            ClientSize = new Size(1264, 681);
            Controls.Add(panelMember);
            Controls.Add(panelTop);
            Controls.Add(panelMain);
            Controls.Add(panelOrdering);
            Font = new Font("微軟正黑體", 12F);
            Margin = new Padding(4);
            Name = "Form_Events";
            Text = "石阮售票系統：活動";
            Load += Form_Events_Load;
            panelMember.ResumeLayout(false);
            panelTop.ResumeLayout(false);
            panelMain.ResumeLayout(false);
            tb_event.ResumeLayout(false);
            tb_event.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pbox_event).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelMember;
        private Button btn_logout;
        private Button btn_myTickets;
        private Button btn_myOrders;
        private Button btn_myProfile;
        private Button btn_manageEvents;
        private Button btn_memberInfo;
        private Panel panelTop;
        private Button btn_login;
        private Panel panelMain;
        private RichTextBox rtbox_eventDescription;
        private TableLayoutPanel tb_event;
        private Label txt_saleDate;
        private Label txt_eventFiled;
        private PictureBox pbox_event;
        private Button btn_buy;
        private Label txt_eventTitle;
        private Panel panelOrdering;
    }
}