namespace 石阮售票系統
{
    partial class uc_myProfile
    {
        /// <summary> 
        /// 設計工具所需的變數。
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// 清除任何使用中的資源。
        /// </summary>
        /// <param name="disposing">如果應該處置受控資源則為 true，否則為 false。</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region 元件設計工具產生的程式碼

        /// <summary> 
        /// 此為設計工具支援所需的方法 - 請勿使用程式碼編輯器修改
        /// 這個方法的內容。
        /// </summary>
        private void InitializeComponent()
        {
            tbox_password = new TextBox();
            tbox_account = new TextBox();
            tbox_mail = new TextBox();
            lbl_title = new Label();
            tbox_name = new TextBox();
            lbl_password = new Label();
            lbl_account = new Label();
            lbl_password2 = new Label();
            tbox_password2 = new TextBox();
            btn_changePWD = new Button();
            btn_save = new Button();
            lbl_birthday = new Label();
            lbl_mail = new Label();
            lbl_cellphone = new Label();
            tbox_cellphone = new TextBox();
            lbl_name = new Label();
            tableLayoutPanel1 = new TableLayoutPanel();
            tbox_birthday = new TextBox();
            tableLayoutPanel1.SuspendLayout();
            SuspendLayout();
            // 
            // tbox_password
            // 
            tbox_password.Dock = DockStyle.Fill;
            tbox_password.Location = new Point(167, 213);
            tbox_password.Name = "tbox_password";
            tbox_password.ReadOnly = true;
            tbox_password.Size = new Size(420, 36);
            tbox_password.TabIndex = 27;
            tbox_password.UseSystemPasswordChar = true;
            // 
            // tbox_account
            // 
            tbox_account.Dock = DockStyle.Fill;
            tbox_account.Location = new Point(167, 171);
            tbox_account.Name = "tbox_account";
            tbox_account.ReadOnly = true;
            tbox_account.Size = new Size(420, 36);
            tbox_account.TabIndex = 26;
            // 
            // tbox_mail
            // 
            tbox_mail.Dock = DockStyle.Fill;
            tbox_mail.Location = new Point(167, 87);
            tbox_mail.Name = "tbox_mail";
            tbox_mail.ReadOnly = true;
            tbox_mail.Size = new Size(420, 36);
            tbox_mail.TabIndex = 25;
            // 
            // lbl_title
            // 
            lbl_title.AutoSize = true;
            lbl_title.Font = new Font("微軟正黑體", 26.25F, FontStyle.Bold, GraphicsUnit.Point, 136);
            lbl_title.Location = new Point(501, 52);
            lbl_title.Name = "lbl_title";
            lbl_title.Size = new Size(160, 45);
            lbl_title.TabIndex = 23;
            lbl_title.Text = "會員資料";
            // 
            // tbox_name
            // 
            tbox_name.Dock = DockStyle.Fill;
            tbox_name.Location = new Point(167, 3);
            tbox_name.Name = "tbox_name";
            tbox_name.ReadOnly = true;
            tbox_name.Size = new Size(420, 36);
            tbox_name.TabIndex = 22;
            // 
            // lbl_password
            // 
            lbl_password.Anchor = AnchorStyles.Right;
            lbl_password.AutoSize = true;
            lbl_password.Font = new Font("微軟正黑體", 20.25F, FontStyle.Bold);
            lbl_password.Location = new Point(92, 213);
            lbl_password.Name = "lbl_password";
            lbl_password.Size = new Size(69, 35);
            lbl_password.TabIndex = 20;
            lbl_password.Text = "密碼";
            // 
            // lbl_account
            // 
            lbl_account.Anchor = AnchorStyles.Right;
            lbl_account.AutoSize = true;
            lbl_account.Font = new Font("微軟正黑體", 20.25F, FontStyle.Bold);
            lbl_account.Location = new Point(92, 171);
            lbl_account.Name = "lbl_account";
            lbl_account.Size = new Size(69, 35);
            lbl_account.TabIndex = 17;
            lbl_account.Text = "帳號";
            // 
            // lbl_password2
            // 
            lbl_password2.AutoSize = true;
            lbl_password2.Dock = DockStyle.Fill;
            lbl_password2.Font = new Font("微軟正黑體", 18F, FontStyle.Bold, GraphicsUnit.Point, 136);
            lbl_password2.Location = new Point(3, 252);
            lbl_password2.Name = "lbl_password2";
            lbl_password2.Size = new Size(158, 43);
            lbl_password2.TabIndex = 30;
            lbl_password2.Text = "重複輸入密碼";
            lbl_password2.Visible = false;
            // 
            // tbox_password2
            // 
            tbox_password2.Dock = DockStyle.Fill;
            tbox_password2.Location = new Point(167, 255);
            tbox_password2.Name = "tbox_password2";
            tbox_password2.Size = new Size(420, 36);
            tbox_password2.TabIndex = 29;
            tbox_password2.UseSystemPasswordChar = true;
            tbox_password2.Visible = false;
            tbox_password2.TextChanged += tbox_password2_TextChanged;
            // 
            // btn_changePWD
            // 
            btn_changePWD.Font = new Font("微軟正黑體", 12F, FontStyle.Bold, GraphicsUnit.Point, 136);
            btn_changePWD.Location = new Point(593, 213);
            btn_changePWD.Name = "btn_changePWD";
            btn_changePWD.Size = new Size(90, 35);
            btn_changePWD.TabIndex = 31;
            btn_changePWD.Text = "變更密碼";
            btn_changePWD.UseVisualStyleBackColor = true;
            btn_changePWD.Click += btn_changePWD_Click;
            // 
            // btn_save
            // 
            btn_save.Enabled = false;
            btn_save.Font = new Font("微軟正黑體", 12F, FontStyle.Bold, GraphicsUnit.Point, 136);
            btn_save.Location = new Point(593, 255);
            btn_save.Name = "btn_save";
            btn_save.Size = new Size(90, 35);
            btn_save.TabIndex = 32;
            btn_save.Text = "儲存變更";
            btn_save.UseVisualStyleBackColor = true;
            btn_save.Visible = false;
            // 
            // lbl_birthday
            // 
            lbl_birthday.Anchor = AnchorStyles.Right;
            lbl_birthday.AutoSize = true;
            lbl_birthday.Font = new Font("微軟正黑體", 20.25F, FontStyle.Bold);
            lbl_birthday.Location = new Point(92, 129);
            lbl_birthday.Name = "lbl_birthday";
            lbl_birthday.Size = new Size(69, 35);
            lbl_birthday.TabIndex = 19;
            lbl_birthday.Text = "生日";
            // 
            // lbl_mail
            // 
            lbl_mail.Anchor = AnchorStyles.Right;
            lbl_mail.AutoSize = true;
            lbl_mail.Font = new Font("微軟正黑體", 20.25F, FontStyle.Bold);
            lbl_mail.Location = new Point(92, 87);
            lbl_mail.Name = "lbl_mail";
            lbl_mail.Size = new Size(69, 35);
            lbl_mail.TabIndex = 18;
            lbl_mail.Text = "信箱";
            // 
            // lbl_cellphone
            // 
            lbl_cellphone.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            lbl_cellphone.AutoSize = true;
            lbl_cellphone.Font = new Font("微軟正黑體", 20.25F, FontStyle.Bold);
            lbl_cellphone.Location = new Point(92, 49);
            lbl_cellphone.Name = "lbl_cellphone";
            lbl_cellphone.Size = new Size(69, 35);
            lbl_cellphone.TabIndex = 21;
            lbl_cellphone.Text = "手機";
            // 
            // tbox_cellphone
            // 
            tbox_cellphone.Dock = DockStyle.Fill;
            tbox_cellphone.Location = new Point(167, 45);
            tbox_cellphone.Name = "tbox_cellphone";
            tbox_cellphone.ReadOnly = true;
            tbox_cellphone.Size = new Size(420, 36);
            tbox_cellphone.TabIndex = 24;
            // 
            // lbl_name
            // 
            lbl_name.AutoSize = true;
            lbl_name.Dock = DockStyle.Fill;
            lbl_name.Font = new Font("微軟正黑體", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 136);
            lbl_name.Location = new Point(3, 0);
            lbl_name.Name = "lbl_name";
            lbl_name.Size = new Size(158, 42);
            lbl_name.TabIndex = 16;
            lbl_name.Text = "姓名";
            lbl_name.TextAlign = ContentAlignment.MiddleRight;
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 3;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle());
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle());
            tableLayoutPanel1.Controls.Add(lbl_name, 0, 0);
            tableLayoutPanel1.Controls.Add(btn_save, 2, 6);
            tableLayoutPanel1.Controls.Add(tbox_birthday, 1, 3);
            tableLayoutPanel1.Controls.Add(btn_changePWD, 2, 5);
            tableLayoutPanel1.Controls.Add(lbl_cellphone, 0, 1);
            tableLayoutPanel1.Controls.Add(tbox_password2, 1, 6);
            tableLayoutPanel1.Controls.Add(lbl_mail, 0, 2);
            tableLayoutPanel1.Controls.Add(tbox_password, 1, 5);
            tableLayoutPanel1.Controls.Add(lbl_birthday, 0, 3);
            tableLayoutPanel1.Controls.Add(tbox_account, 1, 4);
            tableLayoutPanel1.Controls.Add(lbl_account, 0, 4);
            tableLayoutPanel1.Controls.Add(lbl_password, 0, 5);
            tableLayoutPanel1.Controls.Add(tbox_mail, 1, 2);
            tableLayoutPanel1.Controls.Add(tbox_name, 1, 0);
            tableLayoutPanel1.Controls.Add(tbox_cellphone, 1, 1);
            tableLayoutPanel1.Controls.Add(lbl_password2, 0, 6);
            tableLayoutPanel1.Location = new Point(231, 142);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 7;
            tableLayoutPanel1.RowStyles.Add(new RowStyle());
            tableLayoutPanel1.RowStyles.Add(new RowStyle());
            tableLayoutPanel1.RowStyles.Add(new RowStyle());
            tableLayoutPanel1.RowStyles.Add(new RowStyle());
            tableLayoutPanel1.RowStyles.Add(new RowStyle());
            tableLayoutPanel1.RowStyles.Add(new RowStyle());
            tableLayoutPanel1.RowStyles.Add(new RowStyle());
            tableLayoutPanel1.Size = new Size(686, 295);
            tableLayoutPanel1.TabIndex = 34;
            // 
            // tbox_birthday
            // 
            tbox_birthday.Dock = DockStyle.Fill;
            tbox_birthday.Location = new Point(167, 129);
            tbox_birthday.Name = "tbox_birthday";
            tbox_birthday.ReadOnly = true;
            tbox_birthday.Size = new Size(420, 36);
            tbox_birthday.TabIndex = 33;
            // 
            // uc_myProfile
            // 
            AutoScaleDimensions = new SizeF(12F, 27F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            Controls.Add(tableLayoutPanel1);
            Controls.Add(lbl_title);
            Font = new Font("微軟正黑體", 16F);
            Margin = new Padding(5);
            Name = "uc_myProfile";
            Size = new Size(1264, 681);
            Load += uc_myProfile_Load;
            tableLayoutPanel1.ResumeLayout(false);
            tableLayoutPanel1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private TextBox tbox_password;
        private TextBox tbox_account;
        private TextBox tbox_mail;
        private Label lbl_title;
        private TextBox tbox_name;
        private Label lbl_password;
        private Label lbl_account;
        private Label lbl_password2;
        private TextBox tbox_password2;
        private Button btn_changePWD;
        private Button btn_save;
        private Label lbl_cellphone;
        private Label lbl_mail;
        private Label lbl_birthday;
        private TextBox tbox_cellphone;
        private Label lbl_name;
        private TableLayoutPanel tableLayoutPanel1;
        private TextBox tbox_birthday;
    }
}
