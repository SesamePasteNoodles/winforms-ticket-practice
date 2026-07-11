namespace 石阮售票系統
{
    partial class Form_Main
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            btn_login = new Button();
            panelTop = new Panel();
            btn_manageEvents = new Button();
            btn_memberInfo = new Button();
            btn_search = new Button();
            tbox_search = new TextBox();
            panelMember = new Panel();
            btn_logout = new Button();
            btn_myTickets = new Button();
            btn_myOrders = new Button();
            btn_myProfile = new Button();
            timer1 = new System.Windows.Forms.Timer(components);
            panelBottom = new Panel();
            btn_modeList = new Button();
            btn_modeImage = new Button();
            btn_showAll = new Button();
            lv_events = new ListView();
            panelTop.SuspendLayout();
            panelMember.SuspendLayout();
            panelBottom.SuspendLayout();
            SuspendLayout();
            // 
            // btn_login
            // 
            btn_login.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btn_login.Font = new Font("微軟正黑體", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 136);
            btn_login.Location = new Point(1058, 12);
            btn_login.Name = "btn_login";
            btn_login.Size = new Size(194, 49);
            btn_login.TabIndex = 7;
            btn_login.Text = "👤會員登入";
            btn_login.UseVisualStyleBackColor = true;
            btn_login.Click += btn_login_Click;
            // 
            // panelTop
            // 
            panelTop.BackColor = SystemColors.ActiveCaption;
            panelTop.Controls.Add(btn_manageEvents);
            panelTop.Controls.Add(btn_memberInfo);
            panelTop.Controls.Add(btn_search);
            panelTop.Controls.Add(btn_login);
            panelTop.Controls.Add(tbox_search);
            panelTop.Dock = DockStyle.Top;
            panelTop.Location = new Point(0, 0);
            panelTop.Name = "panelTop";
            panelTop.Size = new Size(1264, 68);
            panelTop.TabIndex = 0;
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
            btn_memberInfo.Location = new Point(1058, 10);
            btn_memberInfo.Name = "btn_memberInfo";
            btn_memberInfo.Size = new Size(194, 51);
            btn_memberInfo.TabIndex = 10;
            btn_memberInfo.Text = "👤會員資訊";
            btn_memberInfo.UseVisualStyleBackColor = false;
            btn_memberInfo.Visible = false;
            btn_memberInfo.Click += btn_memberInfo_Click;
            // 
            // btn_search
            // 
            btn_search.Font = new Font("微軟正黑體", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 136);
            btn_search.Location = new Point(318, 15);
            btn_search.Name = "btn_search";
            btn_search.Size = new Size(46, 35);
            btn_search.TabIndex = 9;
            btn_search.Text = "🔍";
            btn_search.UseVisualStyleBackColor = true;
            btn_search.Click += btn_search_Click;
            // 
            // tbox_search
            // 
            tbox_search.Font = new Font("微軟正黑體", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 136);
            tbox_search.Location = new Point(12, 15);
            tbox_search.Name = "tbox_search";
            tbox_search.Size = new Size(306, 35);
            tbox_search.TabIndex = 8;
            tbox_search.Text = "搜尋活動";
            tbox_search.MouseClick += tbox_search_MouseClick;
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
            panelMember.TabIndex = 0;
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
            // panelBottom
            // 
            panelBottom.Controls.Add(btn_modeList);
            panelBottom.Controls.Add(btn_modeImage);
            panelBottom.Controls.Add(btn_showAll);
            panelBottom.Dock = DockStyle.Bottom;
            panelBottom.Location = new Point(0, 609);
            panelBottom.Name = "panelBottom";
            panelBottom.Size = new Size(1264, 72);
            panelBottom.TabIndex = 2;
            // 
            // btn_modeList
            // 
            btn_modeList.Location = new Point(223, 17);
            btn_modeList.Name = "btn_modeList";
            btn_modeList.Size = new Size(97, 40);
            btn_modeList.TabIndex = 2;
            btn_modeList.Text = "列表模式";
            btn_modeList.UseVisualStyleBackColor = true;
            btn_modeList.Click += btn_modeList_Click;
            // 
            // btn_modeImage
            // 
            btn_modeImage.Location = new Point(120, 17);
            btn_modeImage.Name = "btn_modeImage";
            btn_modeImage.Size = new Size(97, 40);
            btn_modeImage.TabIndex = 1;
            btn_modeImage.Text = "圖片模式";
            btn_modeImage.UseVisualStyleBackColor = true;
            btn_modeImage.Click += btn_modeImage_Click;
            // 
            // btn_showAll
            // 
            btn_showAll.Location = new Point(17, 17);
            btn_showAll.Name = "btn_showAll";
            btn_showAll.Size = new Size(97, 40);
            btn_showAll.TabIndex = 0;
            btn_showAll.Text = "顯示全部";
            btn_showAll.UseVisualStyleBackColor = true;
            btn_showAll.Click += btn_showAll_Click;
            // 
            // lv_events
            // 
            lv_events.Dock = DockStyle.Fill;
            lv_events.Location = new Point(0, 68);
            lv_events.Name = "lv_events";
            lv_events.Size = new Size(1264, 541);
            lv_events.TabIndex = 3;
            lv_events.UseCompatibleStateImageBehavior = false;
            lv_events.ItemActivate += lv_events_ItemActivate;
            // 
            // Form_Main
            // 
            AutoScaleDimensions = new SizeF(10F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoScroll = true;
            BackColor = SystemColors.GradientInactiveCaption;
            ClientSize = new Size(1264, 681);
            Controls.Add(panelMember);
            Controls.Add(lv_events);
            Controls.Add(panelTop);
            Controls.Add(panelBottom);
            Font = new Font("微軟正黑體", 12F, FontStyle.Regular, GraphicsUnit.Point, 136);
            Margin = new Padding(4, 3, 4, 3);
            Name = "Form_Main";
            Text = "石阮售票系統";
            Load += Form_Main_Load;
            panelTop.ResumeLayout(false);
            panelTop.PerformLayout();
            panelMember.ResumeLayout(false);
            panelBottom.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion
        private Panel panelTop;
        private Button btn_login;
        private Button btn_search;
        private TextBox tbox_search;
        private Button btn_memberInfo;
        private Panel panelMember;
        private System.Windows.Forms.Timer timer1;
        private Button btn_myProfile;
        private Button btn_myTickets;
        private Button btn_myOrders;
        private Button btn_logout;
        private Button btn_manageEvents;
        private Panel panelBottom;
        private ListView lv_events;
        private Button btn_modeList;
        private Button btn_modeImage;
        private Button btn_showAll;
    }
}
