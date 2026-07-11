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
    public partial class uc_signUp : UserControl
    {
        public uc_signUp()
        {
            InitializeComponent();

            dtp_birthday.Value = DateTime.Now.AddYears(-18);
        }

        BLL bll = new BLL();



        private void btn_signUp_Click(object sender, EventArgs e)
        {
            string name = tbox_name.Text.Trim();
            string phone = tbox_cellphone.Text.Trim();
            string email = tbox_mail.Text.Trim();
            DateTime birthday = dtp_birthday.Value;
            string account = tbox_account.Text.Trim();
            string password = tbox_password.Text.Trim();
            bool is18 = birthday <= DateTime.Now.AddYears(-18);
            bool isEmail = email.Contains("@");
            string msg = "";
            bool isSuccess = false;

            if (!string.IsNullOrEmpty(name) && !string.IsNullOrEmpty(phone) && !string.IsNullOrEmpty(email) && !string.IsNullOrEmpty(account) && !string.IsNullOrEmpty(password) && is18 && isEmail)
            {
                isSuccess = bll.SignUpProcess(name, phone, email, birthday, account, password, out msg);
            }
            else if (!is18) { msg = "須年滿18歲方可註冊"; }
            else if (!isEmail) { msg = "請輸入正確的Email"; }
            else { msg = "請填入所有欄位！"; }

            MessageBox.Show(msg, "註冊提示", MessageBoxButtons.OK, MessageBoxIcon.Information);

            System.Windows.Forms.Form parentForm = this.FindForm();
            if (parentForm != null && isSuccess)
            {
                // 回傳 OK 代表註冊並登入成功
                parentForm.DialogResult = DialogResult.OK;
                parentForm.Close();
            }
        }
        private void chk_rule_CheckedChanged(object sender, EventArgs e)
        {
            if (tbox_password.Text == tbox_password2.Text && chk_rule.Checked)
            {
                btn_signUp.Enabled = true;
            }
            else
            {
                btn_signUp.Enabled = false;
            }
        }
    }
}
