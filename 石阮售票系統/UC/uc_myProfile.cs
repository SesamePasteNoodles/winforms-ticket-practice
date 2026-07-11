using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using 石阮售票系統.DAL_BLL;
using 石阮售票系統.Model;
using 石阮售票系統.SQL;


namespace 石阮售票系統
{
    public partial class uc_myProfile : UserControl
    {
        bool pwdChanging = false;
        void updateUI()
        {
            if (pwdChanging)
            {
                lbl_password2.Visible = true;
                tbox_password2.Visible = true;
                btn_save.Visible = true;
                tbox_password.ReadOnly = false;
                tbox_password.Text = "";
            }
            else
            {
                lbl_password2.Visible = false;
                tbox_password2.Visible = false;
                btn_save.Visible = false;
                tbox_password.ReadOnly = true;
                tbox_password.Text = "AAAAAAAAAAAAAA";
            }
        }

        public uc_myProfile()
        {
            InitializeComponent();
        }




        private void btn_changePWD_Click(object sender, EventArgs e)
        {
            pwdChanging = true;
            updateUI();
        }

        private void btn_save_Click(object sender, EventArgs e)
        {


            pwdChanging = false;
            updateUI();
        }

        private void tbox_password2_TextChanged(object sender, EventArgs e)
        {
            if (tbox_password2 != null && tbox_password2.Text == tbox_password.Text)
            {
                btn_save.Enabled = true;
            }
            else
            {
                btn_save.Enabled = false;
            }
        }

        private void uc_myProfile_Load(object sender, EventArgs e)
        {
            updateUI();
            DAL dal = new DAL();
            var user = dal.GetMyProfile(LoginSession.userID);
            tbox_name.Text = user.FullName;
            tbox_mail.Text = user.Email;
            tbox_cellphone.Text = user.Cellphone;
            tbox_account.Text = user.Account;
            tbox_birthday.Text = $"{user.Birthday:d}";
        }
    }
}
