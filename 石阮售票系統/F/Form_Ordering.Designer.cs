namespace 石阮售票系統.F
{
    partial class Form_Ordering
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
            components = new System.ComponentModel.Container();
            panelTop = new Panel();
            txt_timer = new Label();
            tbp_title = new TableLayoutPanel();
            txt_eventTitle = new Label();
            tbp_event2 = new TableLayoutPanel();
            txt_eventField = new Label();
            txt_eventSession = new Label();
            panelAdd = new Panel();
            btn_ok = new Button();
            tbp_label = new TableLayoutPanel();
            txt_area = new Label();
            lbl_area = new Label();
            lbl_4 = new Label();
            tbp_orderDetail = new TableLayoutPanel();
            txt_price = new Label();
            lbl_note = new Label();
            lbl_amount = new Label();
            lbl_price = new Label();
            cbox_amount = new ComboBox();
            panelCart = new Panel();
            flp_order = new FlowLayoutPanel();
            tbp_memberInfo = new TableLayoutPanel();
            rbtn_atm = new RadioButton();
            lbl_pay = new Label();
            txt_phone = new Label();
            txt_email = new Label();
            txt_name = new Label();
            lbl_phone = new Label();
            lbl_email = new Label();
            lbl_name = new Label();
            lbl_info = new Label();
            rbtn_card = new RadioButton();
            tbp_tickets = new TableLayoutPanel();
            lbl_function = new Label();
            lbl_price2 = new Label();
            lbl_seat = new Label();
            lbl_area2 = new Label();
            txt_orderID = new Label();
            tbp_total = new TableLayoutPanel();
            txt_total = new Label();
            lbl_total = new Label();
            txt_amount = new Label();
            lbl_amount2 = new Label();
            btn_cancel = new Button();
            btn_pay = new Button();
            panelBottom = new Panel();
            timer1 = new System.Windows.Forms.Timer(components);
            panelTop.SuspendLayout();
            tbp_title.SuspendLayout();
            tbp_event2.SuspendLayout();
            panelAdd.SuspendLayout();
            tbp_label.SuspendLayout();
            tbp_orderDetail.SuspendLayout();
            panelCart.SuspendLayout();
            flp_order.SuspendLayout();
            tbp_memberInfo.SuspendLayout();
            tbp_tickets.SuspendLayout();
            tbp_total.SuspendLayout();
            SuspendLayout();
            // 
            // panelTop
            // 
            panelTop.Controls.Add(txt_timer);
            panelTop.Controls.Add(tbp_title);
            panelTop.Controls.Add(tbp_event2);
            panelTop.Dock = DockStyle.Top;
            panelTop.Location = new Point(0, 0);
            panelTop.Name = "panelTop";
            panelTop.Size = new Size(1264, 142);
            panelTop.TabIndex = 0;
            // 
            // txt_timer
            // 
            txt_timer.Anchor = AnchorStyles.None;
            txt_timer.AutoSize = true;
            txt_timer.BackColor = Color.Firebrick;
            txt_timer.Font = new Font("微軟正黑體", 24F, FontStyle.Bold, GraphicsUnit.Point, 136);
            txt_timer.ForeColor = SystemColors.Info;
            txt_timer.Location = new Point(609, 76);
            txt_timer.Name = "txt_timer";
            txt_timer.Size = new Size(603, 40);
            txt_timer.TabIndex = 4;
            txt_timer.Text = "請於---內完成資料填寫，並選擇付款方式";
            txt_timer.TextAlign = ContentAlignment.MiddleCenter;
            txt_timer.Visible = false;
            // 
            // tbp_title
            // 
            tbp_title.AutoSize = true;
            tbp_title.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tbp_title.ColumnCount = 1;
            tbp_title.ColumnStyles.Add(new ColumnStyle());
            tbp_title.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 20F));
            tbp_title.Controls.Add(txt_eventTitle, 0, 0);
            tbp_title.Location = new Point(22, 23);
            tbp_title.Name = "tbp_title";
            tbp_title.RowCount = 1;
            tbp_title.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tbp_title.Size = new Size(129, 35);
            tbp_title.TabIndex = 1;
            // 
            // txt_eventTitle
            // 
            txt_eventTitle.AutoSize = true;
            txt_eventTitle.Dock = DockStyle.Fill;
            txt_eventTitle.Font = new Font("微軟正黑體", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 136);
            txt_eventTitle.Location = new Point(3, 0);
            txt_eventTitle.Name = "txt_eventTitle";
            txt_eventTitle.Size = new Size(123, 35);
            txt_eventTitle.TabIndex = 2;
            txt_eventTitle.Text = "活動名稱";
            txt_eventTitle.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // tbp_event2
            // 
            tbp_event2.ColumnCount = 2;
            tbp_event2.ColumnStyles.Add(new ColumnStyle());
            tbp_event2.ColumnStyles.Add(new ColumnStyle());
            tbp_event2.Controls.Add(txt_eventField, 1, 0);
            tbp_event2.Controls.Add(txt_eventSession, 0, 0);
            tbp_event2.Location = new Point(22, 75);
            tbp_event2.Name = "tbp_event2";
            tbp_event2.RowCount = 1;
            tbp_event2.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tbp_event2.Size = new Size(444, 37);
            tbp_event2.TabIndex = 0;
            // 
            // txt_eventField
            // 
            txt_eventField.AutoSize = true;
            txt_eventField.Dock = DockStyle.Fill;
            txt_eventField.Font = new Font("微軟正黑體", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 136);
            txt_eventField.Location = new Point(57, 0);
            txt_eventField.Name = "txt_eventField";
            txt_eventField.Size = new Size(384, 37);
            txt_eventField.TabIndex = 4;
            txt_eventField.Text = "場地";
            txt_eventField.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txt_eventSession
            // 
            txt_eventSession.AutoSize = true;
            txt_eventSession.Dock = DockStyle.Fill;
            txt_eventSession.Font = new Font("微軟正黑體", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 136);
            txt_eventSession.Location = new Point(3, 0);
            txt_eventSession.Name = "txt_eventSession";
            txt_eventSession.Size = new Size(48, 37);
            txt_eventSession.TabIndex = 3;
            txt_eventSession.Text = "時間";
            txt_eventSession.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // panelAdd
            // 
            panelAdd.Controls.Add(btn_ok);
            panelAdd.Controls.Add(tbp_label);
            panelAdd.Controls.Add(tbp_orderDetail);
            panelAdd.Dock = DockStyle.Fill;
            panelAdd.Location = new Point(0, 142);
            panelAdd.Name = "panelAdd";
            panelAdd.Size = new Size(1264, 492);
            panelAdd.TabIndex = 1;
            // 
            // btn_ok
            // 
            btn_ok.BackColor = Color.SeaGreen;
            btn_ok.Font = new Font("微軟正黑體", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 136);
            btn_ok.ForeColor = SystemColors.Info;
            btn_ok.Location = new Point(545, 356);
            btn_ok.Name = "btn_ok";
            btn_ok.Size = new Size(174, 40);
            btn_ok.TabIndex = 6;
            btn_ok.Text = "確認張數";
            btn_ok.UseVisualStyleBackColor = false;
            btn_ok.Click += btn_ok_Click;
            // 
            // tbp_label
            // 
            tbp_label.ColumnCount = 3;
            tbp_label.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 27.1137028F));
            tbp_label.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 43.73178F));
            tbp_label.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 29.1545181F));
            tbp_label.Controls.Add(txt_area, 1, 0);
            tbp_label.Controls.Add(lbl_area, 0, 0);
            tbp_label.Controls.Add(lbl_4, 2, 0);
            tbp_label.Location = new Point(435, 98);
            tbp_label.Name = "tbp_label";
            tbp_label.RowCount = 1;
            tbp_label.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tbp_label.Size = new Size(444, 37);
            tbp_label.TabIndex = 5;
            // 
            // txt_area
            // 
            txt_area.AutoSize = true;
            txt_area.BackColor = SystemColors.Info;
            txt_area.Dock = DockStyle.Left;
            txt_area.Font = new Font("微軟正黑體", 12F, FontStyle.Bold, GraphicsUnit.Point, 136);
            txt_area.ForeColor = SystemColors.ControlText;
            txt_area.Location = new Point(123, 0);
            txt_area.Name = "txt_area";
            txt_area.Size = new Size(42, 37);
            txt_area.TabIndex = 5;
            txt_area.Text = "區域";
            txt_area.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lbl_area
            // 
            lbl_area.AutoSize = true;
            lbl_area.Dock = DockStyle.Fill;
            lbl_area.Location = new Point(3, 0);
            lbl_area.Name = "lbl_area";
            lbl_area.Size = new Size(114, 37);
            lbl_area.TabIndex = 3;
            lbl_area.Text = "所選擇區域";
            lbl_area.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lbl_4
            // 
            lbl_4.AutoSize = true;
            lbl_4.Dock = DockStyle.Fill;
            lbl_4.Location = new Point(317, 0);
            lbl_4.Name = "lbl_4";
            lbl_4.Size = new Size(124, 37);
            lbl_4.TabIndex = 4;
            lbl_4.Text = "最多可選 4 張";
            lbl_4.TextAlign = ContentAlignment.MiddleRight;
            // 
            // tbp_orderDetail
            // 
            tbp_orderDetail.ColumnCount = 3;
            tbp_orderDetail.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33333F));
            tbp_orderDetail.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333321F));
            tbp_orderDetail.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333321F));
            tbp_orderDetail.Controls.Add(txt_price, 0, 1);
            tbp_orderDetail.Controls.Add(lbl_note, 2, 0);
            tbp_orderDetail.Controls.Add(lbl_amount, 1, 0);
            tbp_orderDetail.Controls.Add(lbl_price, 0, 0);
            tbp_orderDetail.Controls.Add(cbox_amount, 1, 1);
            tbp_orderDetail.Location = new Point(148, 174);
            tbp_orderDetail.Name = "tbp_orderDetail";
            tbp_orderDetail.RowCount = 2;
            tbp_orderDetail.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tbp_orderDetail.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tbp_orderDetail.Size = new Size(963, 142);
            tbp_orderDetail.TabIndex = 2;
            // 
            // txt_price
            // 
            txt_price.AutoSize = true;
            txt_price.Dock = DockStyle.Fill;
            txt_price.Font = new Font("微軟正黑體", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 136);
            txt_price.ForeColor = SystemColors.HotTrack;
            txt_price.Location = new Point(3, 71);
            txt_price.Name = "txt_price";
            txt_price.Size = new Size(315, 71);
            txt_price.TabIndex = 7;
            txt_price.Text = "票價";
            txt_price.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lbl_note
            // 
            lbl_note.AutoSize = true;
            lbl_note.Dock = DockStyle.Fill;
            lbl_note.Font = new Font("微軟正黑體", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 136);
            lbl_note.Location = new Point(645, 0);
            lbl_note.Name = "lbl_note";
            lbl_note.Size = new Size(315, 71);
            lbl_note.TabIndex = 6;
            lbl_note.Text = "備註";
            lbl_note.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lbl_amount
            // 
            lbl_amount.AutoSize = true;
            lbl_amount.Dock = DockStyle.Fill;
            lbl_amount.Font = new Font("微軟正黑體", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 136);
            lbl_amount.Location = new Point(324, 0);
            lbl_amount.Name = "lbl_amount";
            lbl_amount.Size = new Size(315, 71);
            lbl_amount.TabIndex = 5;
            lbl_amount.Text = "數量選擇";
            lbl_amount.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lbl_price
            // 
            lbl_price.AutoSize = true;
            lbl_price.Dock = DockStyle.Fill;
            lbl_price.Font = new Font("微軟正黑體", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 136);
            lbl_price.Location = new Point(3, 0);
            lbl_price.Name = "lbl_price";
            lbl_price.Size = new Size(315, 71);
            lbl_price.TabIndex = 4;
            lbl_price.Text = "票價";
            lbl_price.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // cbox_amount
            // 
            cbox_amount.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            cbox_amount.FormattingEnabled = true;
            cbox_amount.Location = new Point(421, 91);
            cbox_amount.Margin = new Padding(100, 20, 3, 3);
            cbox_amount.Name = "cbox_amount";
            cbox_amount.Size = new Size(121, 28);
            cbox_amount.TabIndex = 8;
            // 
            // panelCart
            // 
            panelCart.AutoScroll = true;
            panelCart.Controls.Add(flp_order);
            panelCart.Dock = DockStyle.Fill;
            panelCart.Location = new Point(0, 142);
            panelCart.Name = "panelCart";
            panelCart.Size = new Size(1264, 492);
            panelCart.TabIndex = 2;
            // 
            // flp_order
            // 
            flp_order.AutoScroll = true;
            flp_order.AutoSize = true;
            flp_order.Controls.Add(tbp_memberInfo);
            flp_order.Controls.Add(tbp_tickets);
            flp_order.Controls.Add(tbp_total);
            flp_order.Controls.Add(btn_cancel);
            flp_order.Controls.Add(btn_pay);
            flp_order.Dock = DockStyle.Fill;
            flp_order.Location = new Point(0, 0);
            flp_order.Name = "flp_order";
            flp_order.Size = new Size(1264, 492);
            flp_order.TabIndex = 3;
            // 
            // tbp_memberInfo
            // 
            tbp_memberInfo.BackColor = SystemColors.ScrollBar;
            tbp_memberInfo.ColumnCount = 2;
            tbp_memberInfo.ColumnStyles.Add(new ColumnStyle());
            tbp_memberInfo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tbp_memberInfo.Controls.Add(rbtn_atm, 1, 5);
            tbp_memberInfo.Controls.Add(lbl_pay, 0, 4);
            tbp_memberInfo.Controls.Add(txt_phone, 1, 3);
            tbp_memberInfo.Controls.Add(txt_email, 1, 2);
            tbp_memberInfo.Controls.Add(txt_name, 1, 1);
            tbp_memberInfo.Controls.Add(lbl_phone, 0, 3);
            tbp_memberInfo.Controls.Add(lbl_email, 0, 2);
            tbp_memberInfo.Controls.Add(lbl_name, 0, 1);
            tbp_memberInfo.Controls.Add(lbl_info, 0, 0);
            tbp_memberInfo.Controls.Add(rbtn_card, 0, 5);
            tbp_memberInfo.Location = new Point(3, 3);
            tbp_memberInfo.Name = "tbp_memberInfo";
            tbp_memberInfo.RowCount = 6;
            tbp_memberInfo.RowStyles.Add(new RowStyle(SizeType.Percent, 16.6666679F));
            tbp_memberInfo.RowStyles.Add(new RowStyle(SizeType.Percent, 16.6666679F));
            tbp_memberInfo.RowStyles.Add(new RowStyle(SizeType.Percent, 16.6666679F));
            tbp_memberInfo.RowStyles.Add(new RowStyle(SizeType.Percent, 16.6666679F));
            tbp_memberInfo.RowStyles.Add(new RowStyle(SizeType.Percent, 16.6666679F));
            tbp_memberInfo.RowStyles.Add(new RowStyle(SizeType.Percent, 16.6666679F));
            tbp_memberInfo.Size = new Size(1261, 188);
            tbp_memberInfo.TabIndex = 1;
            // 
            // rbtn_atm
            // 
            rbtn_atm.AutoSize = true;
            rbtn_atm.Dock = DockStyle.Fill;
            rbtn_atm.Location = new Point(171, 158);
            rbtn_atm.Name = "rbtn_atm";
            rbtn_atm.Size = new Size(1087, 27);
            rbtn_atm.TabIndex = 20;
            rbtn_atm.TabStop = true;
            rbtn_atm.Text = "ATM 虛擬帳號轉帳";
            rbtn_atm.UseVisualStyleBackColor = true;
            // 
            // lbl_pay
            // 
            lbl_pay.AutoSize = true;
            lbl_pay.Dock = DockStyle.Fill;
            lbl_pay.Font = new Font("微軟正黑體", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 136);
            lbl_pay.ForeColor = Color.Blue;
            lbl_pay.Location = new Point(3, 124);
            lbl_pay.Name = "lbl_pay";
            lbl_pay.Size = new Size(162, 31);
            lbl_pay.TabIndex = 16;
            lbl_pay.Text = "付款方式";
            lbl_pay.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txt_phone
            // 
            txt_phone.AutoSize = true;
            txt_phone.Dock = DockStyle.Fill;
            txt_phone.Font = new Font("微軟正黑體", 12F);
            txt_phone.Location = new Point(171, 93);
            txt_phone.Name = "txt_phone";
            txt_phone.Size = new Size(1087, 31);
            txt_phone.TabIndex = 14;
            txt_phone.Text = "電話";
            txt_phone.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txt_email
            // 
            txt_email.AutoSize = true;
            txt_email.Dock = DockStyle.Fill;
            txt_email.Font = new Font("微軟正黑體", 12F);
            txt_email.Location = new Point(171, 62);
            txt_email.Name = "txt_email";
            txt_email.Size = new Size(1087, 31);
            txt_email.TabIndex = 13;
            txt_email.Text = "Email";
            txt_email.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txt_name
            // 
            txt_name.AutoSize = true;
            txt_name.Dock = DockStyle.Fill;
            txt_name.Font = new Font("微軟正黑體", 12F);
            txt_name.Location = new Point(171, 31);
            txt_name.Name = "txt_name";
            txt_name.Size = new Size(1087, 31);
            txt_name.TabIndex = 12;
            txt_name.Text = "姓名";
            txt_name.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lbl_phone
            // 
            lbl_phone.AutoSize = true;
            lbl_phone.Dock = DockStyle.Fill;
            lbl_phone.Font = new Font("微軟正黑體", 12F, FontStyle.Bold, GraphicsUnit.Point, 136);
            lbl_phone.Location = new Point(3, 93);
            lbl_phone.Name = "lbl_phone";
            lbl_phone.Size = new Size(162, 31);
            lbl_phone.TabIndex = 9;
            lbl_phone.Text = "電話";
            lbl_phone.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lbl_email
            // 
            lbl_email.AutoSize = true;
            lbl_email.Dock = DockStyle.Fill;
            lbl_email.Font = new Font("微軟正黑體", 12F, FontStyle.Bold, GraphicsUnit.Point, 136);
            lbl_email.Location = new Point(3, 62);
            lbl_email.Name = "lbl_email";
            lbl_email.Size = new Size(162, 31);
            lbl_email.TabIndex = 7;
            lbl_email.Text = "Email";
            lbl_email.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lbl_name
            // 
            lbl_name.AutoSize = true;
            lbl_name.Dock = DockStyle.Fill;
            lbl_name.Font = new Font("微軟正黑體", 12F, FontStyle.Bold, GraphicsUnit.Point, 136);
            lbl_name.Location = new Point(3, 31);
            lbl_name.Name = "lbl_name";
            lbl_name.Size = new Size(162, 31);
            lbl_name.TabIndex = 5;
            lbl_name.Text = "姓名";
            lbl_name.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lbl_info
            // 
            lbl_info.AutoSize = true;
            lbl_info.Dock = DockStyle.Fill;
            lbl_info.Font = new Font("微軟正黑體", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 136);
            lbl_info.ForeColor = Color.Blue;
            lbl_info.Location = new Point(3, 0);
            lbl_info.Name = "lbl_info";
            lbl_info.Size = new Size(162, 31);
            lbl_info.TabIndex = 3;
            lbl_info.Text = "購票會員聯絡資訊";
            lbl_info.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // rbtn_card
            // 
            rbtn_card.AutoSize = true;
            rbtn_card.Dock = DockStyle.Fill;
            rbtn_card.Location = new Point(3, 158);
            rbtn_card.Name = "rbtn_card";
            rbtn_card.Size = new Size(162, 27);
            rbtn_card.TabIndex = 17;
            rbtn_card.TabStop = true;
            rbtn_card.Text = "信用卡";
            rbtn_card.UseVisualStyleBackColor = true;
            // 
            // tbp_tickets
            // 
            tbp_tickets.AutoSize = true;
            tbp_tickets.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tbp_tickets.ColumnCount = 4;
            tbp_tickets.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 24.32432F));
            tbp_tickets.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 24.3243256F));
            tbp_tickets.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 24.3243256F));
            tbp_tickets.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 27.02703F));
            tbp_tickets.Controls.Add(lbl_function, 3, 1);
            tbp_tickets.Controls.Add(lbl_price2, 2, 1);
            tbp_tickets.Controls.Add(lbl_seat, 1, 1);
            tbp_tickets.Controls.Add(lbl_area2, 0, 1);
            tbp_tickets.Controls.Add(txt_orderID, 0, 0);
            tbp_tickets.Location = new Point(3, 197);
            tbp_tickets.MinimumSize = new Size(1264, 0);
            tbp_tickets.Name = "tbp_tickets";
            tbp_tickets.RowCount = 2;
            tbp_tickets.RowStyles.Add(new RowStyle());
            tbp_tickets.RowStyles.Add(new RowStyle());
            tbp_tickets.Size = new Size(1264, 47);
            tbp_tickets.TabIndex = 2;
            // 
            // lbl_function
            // 
            lbl_function.AutoSize = true;
            lbl_function.BackColor = SystemColors.HotTrack;
            lbl_function.Dock = DockStyle.Fill;
            lbl_function.Font = new Font("微軟正黑體", 15.75F, FontStyle.Bold);
            lbl_function.ForeColor = SystemColors.Info;
            lbl_function.Location = new Point(924, 21);
            lbl_function.Name = "lbl_function";
            lbl_function.Size = new Size(337, 26);
            lbl_function.TabIndex = 13;
            lbl_function.Text = "功能";
            lbl_function.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lbl_price2
            // 
            lbl_price2.AutoSize = true;
            lbl_price2.BackColor = SystemColors.HotTrack;
            lbl_price2.Dock = DockStyle.Fill;
            lbl_price2.Font = new Font("微軟正黑體", 15.75F, FontStyle.Bold);
            lbl_price2.ForeColor = SystemColors.Info;
            lbl_price2.Location = new Point(617, 21);
            lbl_price2.Name = "lbl_price2";
            lbl_price2.Size = new Size(301, 26);
            lbl_price2.TabIndex = 12;
            lbl_price2.Text = "票價";
            lbl_price2.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lbl_seat
            // 
            lbl_seat.AutoSize = true;
            lbl_seat.BackColor = SystemColors.HotTrack;
            lbl_seat.Dock = DockStyle.Fill;
            lbl_seat.Font = new Font("微軟正黑體", 15.75F, FontStyle.Bold);
            lbl_seat.ForeColor = SystemColors.Info;
            lbl_seat.Location = new Point(310, 21);
            lbl_seat.Name = "lbl_seat";
            lbl_seat.Size = new Size(301, 26);
            lbl_seat.TabIndex = 11;
            lbl_seat.Text = "座位";
            lbl_seat.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lbl_area2
            // 
            lbl_area2.AutoSize = true;
            lbl_area2.BackColor = SystemColors.HotTrack;
            lbl_area2.Dock = DockStyle.Fill;
            lbl_area2.Font = new Font("微軟正黑體", 15.75F, FontStyle.Bold);
            lbl_area2.ForeColor = SystemColors.Info;
            lbl_area2.Location = new Point(3, 21);
            lbl_area2.Name = "lbl_area2";
            lbl_area2.Size = new Size(301, 26);
            lbl_area2.TabIndex = 10;
            lbl_area2.Text = "區域";
            lbl_area2.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // txt_orderID
            // 
            txt_orderID.AutoSize = true;
            txt_orderID.Dock = DockStyle.Fill;
            txt_orderID.Font = new Font("微軟正黑體", 12F, FontStyle.Bold, GraphicsUnit.Point, 136);
            txt_orderID.Location = new Point(3, 0);
            txt_orderID.Name = "txt_orderID";
            txt_orderID.Size = new Size(301, 21);
            txt_orderID.TabIndex = 6;
            txt_orderID.Text = "訂單編號";
            txt_orderID.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // tbp_total
            // 
            tbp_total.BackColor = SystemColors.ScrollBar;
            tbp_total.ColumnCount = 2;
            tbp_total.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 80F));
            tbp_total.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            tbp_total.Controls.Add(txt_total, 1, 1);
            tbp_total.Controls.Add(lbl_total, 0, 1);
            tbp_total.Controls.Add(txt_amount, 1, 0);
            tbp_total.Controls.Add(lbl_amount2, 0, 0);
            tbp_total.Location = new Point(3, 250);
            tbp_total.Name = "tbp_total";
            tbp_total.RowCount = 2;
            tbp_total.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tbp_total.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tbp_total.Size = new Size(1264, 74);
            tbp_total.TabIndex = 3;
            // 
            // txt_total
            // 
            txt_total.AutoSize = true;
            txt_total.BackColor = SystemColors.ScrollBar;
            txt_total.Dock = DockStyle.Fill;
            txt_total.Font = new Font("微軟正黑體", 14.25F, FontStyle.Bold);
            txt_total.ForeColor = Color.Firebrick;
            txt_total.Location = new Point(1014, 37);
            txt_total.Name = "txt_total";
            txt_total.Size = new Size(247, 37);
            txt_total.TabIndex = 9;
            txt_total.Text = "元";
            txt_total.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lbl_total
            // 
            lbl_total.AutoSize = true;
            lbl_total.BackColor = SystemColors.ScrollBar;
            lbl_total.Dock = DockStyle.Fill;
            lbl_total.Font = new Font("微軟正黑體", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 136);
            lbl_total.Location = new Point(3, 37);
            lbl_total.Name = "lbl_total";
            lbl_total.Padding = new Padding(0, 0, 10, 0);
            lbl_total.Size = new Size(1005, 37);
            lbl_total.TabIndex = 7;
            lbl_total.Text = "總計";
            lbl_total.TextAlign = ContentAlignment.MiddleRight;
            // 
            // txt_amount
            // 
            txt_amount.AutoSize = true;
            txt_amount.BackColor = SystemColors.ScrollBar;
            txt_amount.Dock = DockStyle.Fill;
            txt_amount.Font = new Font("微軟正黑體", 14.25F, FontStyle.Bold);
            txt_amount.ForeColor = SystemColors.HotTrack;
            txt_amount.Location = new Point(1014, 0);
            txt_amount.Name = "txt_amount";
            txt_amount.Size = new Size(247, 37);
            txt_amount.TabIndex = 4;
            txt_amount.Text = "張";
            txt_amount.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lbl_amount2
            // 
            lbl_amount2.AutoSize = true;
            lbl_amount2.BackColor = SystemColors.ScrollBar;
            lbl_amount2.Dock = DockStyle.Fill;
            lbl_amount2.Font = new Font("微軟正黑體", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 136);
            lbl_amount2.Location = new Point(3, 0);
            lbl_amount2.Name = "lbl_amount2";
            lbl_amount2.Padding = new Padding(0, 0, 10, 0);
            lbl_amount2.Size = new Size(1005, 37);
            lbl_amount2.TabIndex = 3;
            lbl_amount2.Text = "訂購張數";
            lbl_amount2.TextAlign = ContentAlignment.MiddleRight;
            // 
            // btn_cancel
            // 
            btn_cancel.Font = new Font("微軟正黑體", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 136);
            btn_cancel.Location = new Point(480, 330);
            btn_cancel.Margin = new Padding(480, 3, 3, 3);
            btn_cancel.Name = "btn_cancel";
            btn_cancel.Size = new Size(104, 50);
            btn_cancel.TabIndex = 4;
            btn_cancel.Text = "取消訂單";
            btn_cancel.UseVisualStyleBackColor = true;
            btn_cancel.Click += btn_cancel_Click;
            // 
            // btn_pay
            // 
            btn_pay.BackColor = Color.Green;
            btn_pay.Font = new Font("微軟正黑體", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 136);
            btn_pay.ForeColor = SystemColors.Info;
            btn_pay.Location = new Point(590, 330);
            btn_pay.Name = "btn_pay";
            btn_pay.Size = new Size(258, 50);
            btn_pay.TabIndex = 5;
            btn_pay.Text = "確認，進入付款頁面";
            btn_pay.UseVisualStyleBackColor = false;
            btn_pay.Click += btn_pay_Click;
            // 
            // panelBottom
            // 
            panelBottom.Dock = DockStyle.Bottom;
            panelBottom.Location = new Point(0, 634);
            panelBottom.Name = "panelBottom";
            panelBottom.Size = new Size(1264, 47);
            panelBottom.TabIndex = 1;
            // 
            // timer1
            // 
            timer1.Interval = 1000;
            timer1.Tick += timer1_Tick;
            // 
            // Form_Ordering
            // 
            AutoScaleDimensions = new SizeF(10F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.GradientInactiveCaption;
            ClientSize = new Size(1264, 681);
            Controls.Add(panelAdd);
            Controls.Add(panelCart);
            Controls.Add(panelBottom);
            Controls.Add(panelTop);
            Font = new Font("微軟正黑體", 12F);
            Margin = new Padding(4);
            Name = "Form_Ordering";
            Text = "石阮售票系統：購票";
            FormClosing += Form_Ordering_FormClosing_1;
            Load += Form_Ordering_Load;
            panelTop.ResumeLayout(false);
            panelTop.PerformLayout();
            tbp_title.ResumeLayout(false);
            tbp_title.PerformLayout();
            tbp_event2.ResumeLayout(false);
            tbp_event2.PerformLayout();
            panelAdd.ResumeLayout(false);
            tbp_label.ResumeLayout(false);
            tbp_label.PerformLayout();
            tbp_orderDetail.ResumeLayout(false);
            tbp_orderDetail.PerformLayout();
            panelCart.ResumeLayout(false);
            panelCart.PerformLayout();
            flp_order.ResumeLayout(false);
            flp_order.PerformLayout();
            tbp_memberInfo.ResumeLayout(false);
            tbp_memberInfo.PerformLayout();
            tbp_tickets.ResumeLayout(false);
            tbp_tickets.PerformLayout();
            tbp_total.ResumeLayout(false);
            tbp_total.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelTop;
        private Panel panelAdd;
        private Panel panelCart;
        private TableLayoutPanel tbp_title;
        private Label txt_eventTitle;
        private TableLayoutPanel tbp_event2;
        private Label txt_eventField;
        private Label txt_eventSession;
        private Label lbl_4;
        private Label lbl_area;
        private TableLayoutPanel tbp_orderDetail;
        private TableLayoutPanel tbp_label;
        private Label txt_area;
        private Label lbl_price;
        private Label txt_price;
        private Label lbl_note;
        private Label lbl_amount;
        private ComboBox cbox_amount;
        private Button btn_ok;
        private Panel panelBottom;
        private TableLayoutPanel tbp_memberInfo;
        private Label txt_name;
        private Label lbl_phone;
        private Label lbl_email;
        private Label lbl_name;
        private Label lbl_info;
        private Label txt_phone;
        private Label txt_email;
        private Label txt_timer;
        private RadioButton rbtn_atm;
        private Label lbl_pay;
        private RadioButton rbtn_card;
        private TableLayoutPanel tbp_tickets;
        private Label lbl_function;
        private Label lbl_price2;
        private Label lbl_seat;
        private Label lbl_area2;
        private Label txt_orderID;
        private System.Windows.Forms.Timer timer1;
        private TableLayoutPanel tbp_total;
        private Label txt_amount;
        private Label lbl_amount2;
        private Label txt_total;
        private Label lbl_total;
        private FlowLayoutPanel flp_order;
        private Button btn_cancel;
        private Button btn_pay;
    }
}