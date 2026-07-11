using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace 石阮售票系統.UC
{
    public partial class uc_seatGroupHeader : UserControl
    {
        public uc_seatGroupHeader()
        {
            InitializeComponent();
        }

        public void SetHeaderInfo(string categoryName, int price)
        {
            txt_group.Text = $"{categoryName} - {price:C0}";
        }

        private void uc_seatGroupHeader_Load(object sender, EventArgs e)
        {

        }


    }
}
