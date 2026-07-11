namespace 石阮售票系統
{
    partial class Form_Member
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
            panelLogin = new Panel();
            btn_forgetPWD = new Button();
            btn_signUp = new Button();
            lbl_login = new Label();
            btn_login = new Button();
            lbl_account = new Label();
            lbl_password = new Label();
            tbox_password = new TextBox();
            tbox_account = new TextBox();
            panelMain = new Panel();
            panelLogin.SuspendLayout();
            SuspendLayout();
            // 
            // panelLogin
            // 
            panelLogin.Controls.Add(btn_forgetPWD);
            panelLogin.Controls.Add(btn_signUp);
            panelLogin.Controls.Add(lbl_login);
            panelLogin.Controls.Add(btn_login);
            panelLogin.Controls.Add(lbl_account);
            panelLogin.Controls.Add(lbl_password);
            panelLogin.Controls.Add(tbox_password);
            panelLogin.Controls.Add(tbox_account);
            panelLogin.Dock = DockStyle.Fill;
            panelLogin.Location = new Point(0, 0);
            panelLogin.Name = "panelLogin";
            panelLogin.Size = new Size(1264, 681);
            panelLogin.TabIndex = 9;
            // 
            // btn_forgetPWD
            // 
            btn_forgetPWD.FlatAppearance.BorderSize = 0;
            btn_forgetPWD.FlatStyle = FlatStyle.Popup;
            btn_forgetPWD.Font = new Font("微軟正黑體", 12F, FontStyle.Bold, GraphicsUnit.Point, 136);
            btn_forgetPWD.ForeColor = Color.Blue;
            btn_forgetPWD.Location = new Point(487, 401);
            btn_forgetPWD.Name = "btn_forgetPWD";
            btn_forgetPWD.Size = new Size(189, 40);
            btn_forgetPWD.TabIndex = 8;
            btn_forgetPWD.Text = "忘記密碼？";
            btn_forgetPWD.UseVisualStyleBackColor = true;
            // 
            // btn_signUp
            // 
            btn_signUp.FlatAppearance.BorderSize = 0;
            btn_signUp.FlatStyle = FlatStyle.Popup;
            btn_signUp.Font = new Font("微軟正黑體", 12F, FontStyle.Bold, GraphicsUnit.Point, 136);
            btn_signUp.ForeColor = Color.Blue;
            btn_signUp.Location = new Point(682, 401);
            btn_signUp.Name = "btn_signUp";
            btn_signUp.Size = new Size(169, 40);
            btn_signUp.TabIndex = 7;
            btn_signUp.Text = "註冊";
            btn_signUp.UseVisualStyleBackColor = true;
            btn_signUp.Click += btn_signUp_Click;
            // 
            // lbl_login
            // 
            lbl_login.AutoSize = true;
            lbl_login.Font = new Font("微軟正黑體", 36F, FontStyle.Bold, GraphicsUnit.Point, 136);
            lbl_login.Location = new Point(497, 88);
            lbl_login.Name = "lbl_login";
            lbl_login.Size = new Size(219, 61);
            lbl_login.TabIndex = 0;
            lbl_login.Text = "會員登入";
            // 
            // btn_login
            // 
            btn_login.FlatStyle = FlatStyle.Popup;
            btn_login.Font = new Font("微軟正黑體", 24F, FontStyle.Bold);
            btn_login.Location = new Point(487, 474);
            btn_login.Name = "btn_login";
            btn_login.Size = new Size(364, 64);
            btn_login.TabIndex = 6;
            btn_login.Text = "登入";
            btn_login.UseVisualStyleBackColor = true;
            btn_login.Click += btn_login_Click;
            // 
            // lbl_account
            // 
            lbl_account.AutoSize = true;
            lbl_account.Font = new Font("微軟正黑體", 24F, FontStyle.Bold);
            lbl_account.Location = new Point(365, 223);
            lbl_account.Name = "lbl_account";
            lbl_account.Size = new Size(81, 40);
            lbl_account.TabIndex = 1;
            lbl_account.Text = "帳號";
            // 
            // lbl_password
            // 
            lbl_password.AutoSize = true;
            lbl_password.Font = new Font("微軟正黑體", 24F, FontStyle.Bold);
            lbl_password.Location = new Point(365, 333);
            lbl_password.Name = "lbl_password";
            lbl_password.Size = new Size(81, 40);
            lbl_password.TabIndex = 2;
            lbl_password.Text = "密碼";
            // 
            // tbox_password
            // 
            tbox_password.Font = new Font("微軟正黑體", 20F, FontStyle.Regular, GraphicsUnit.Point, 136);
            tbox_password.Location = new Point(487, 333);
            tbox_password.Name = "tbox_password";
            tbox_password.Size = new Size(364, 43);
            tbox_password.TabIndex = 4;
            tbox_password.UseSystemPasswordChar = true;
            // 
            // tbox_account
            // 
            tbox_account.Font = new Font("微軟正黑體", 20F, FontStyle.Regular, GraphicsUnit.Point, 136);
            tbox_account.Location = new Point(487, 223);
            tbox_account.Name = "tbox_account";
            tbox_account.Size = new Size(364, 43);
            tbox_account.TabIndex = 3;
            // 
            // panelMain
            // 
            panelMain.Dock = DockStyle.Fill;
            panelMain.Location = new Point(0, 0);
            panelMain.Name = "panelMain";
            panelMain.Size = new Size(1264, 681);
            panelMain.TabIndex = 10;
            // 
            // Form_Member
            // 
            AutoScaleDimensions = new SizeF(12F, 27F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoScroll = true;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(1264, 681);
            Controls.Add(panelLogin);
            Controls.Add(panelMain);
            Font = new Font("微軟正黑體", 16F);
            Margin = new Padding(5);
            Name = "Form_Member";
            Text = "石阮售票系統：會員";
            Load += Form_Login_Load;
            panelLogin.ResumeLayout(false);
            panelLogin.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelLogin;
        private Label lbl_login;
        private Button btn_login;
        private Label lbl_account;
        private Label lbl_password;
        private TextBox tbox_password;
        private TextBox tbox_account;
        private Panel panelMain;
        private Button btn_signUp;
        private Button btn_forgetPWD;
    }
}