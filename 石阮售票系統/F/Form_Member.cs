using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using 石阮售票系統.DAL_BLL;

namespace 石阮售票系統
{
    public partial class Form_Member : System.Windows.Forms.Form
    {
        public void LoadUC(UserControl uc) // 載入 usercontrol
        {
            panelLogin.Visible = false;
            panelMain.Controls.Clear(); // 清除舊有的內容
            uc.Dock = DockStyle.Fill;   // 填滿面板
            panelMain.Controls.Add(uc); // 加入新的 UC
            panelMain.Visible = true;
        }

        public Form_Member()
        {
            InitializeComponent();
        }

        private void Form_Login_Load(object sender, EventArgs e)
        {

        }

        private void btn_login_Click(object sender, EventArgs e) // 登入
        {
            if (tbox_account.Text != "" && tbox_password.Text != "")
            {
                BLL bll = new BLL();
                if (bll.LoginProcess(tbox_account.Text, tbox_password.Text, out string msg))
                {
                    this.DialogResult = DialogResult.OK;
                }
                else
                {
                    MessageBox.Show(msg, "登入失敗", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("請輸入帳號與密碼！", "提醒", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btn_signUp_Click(object sender, EventArgs e) // UI:註冊
        {
            uc_signUp form_signUp = new uc_signUp();
            LoadUC(form_signUp);
            MessageBox.Show("請確認個人資訊正確\n註冊成功後僅能更改密碼", "提醒", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
