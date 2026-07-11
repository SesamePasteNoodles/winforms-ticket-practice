using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using 石阮售票系統.MD;

namespace 石阮售票系統.UC
{
    public partial class uc_seatRows : UserControl
    {
        public uc_seatRows()
        {
            InitializeComponent();

            // 綁定雙擊事件
            this.DoubleClick += Control_DoubleClick;
            tableLayoutPanel1.DoubleClick += Control_DoubleClick;
            txt_row.DoubleClick += Control_DoubleClick;
            txt_status.DoubleClick += Control_DoubleClick;
            flp_seatsInRow.DoubleClick += Control_DoubleClick;
        }

        // 自訂雙擊事件
        public event EventHandler RowDoubleClicked;

        // 暫存資料
        public string AreaName { get; private set; }
        public IEnumerable<SessionSeatDetail> RowSeats { get; private set; }
        public bool IsSelected { get; private set; }

        public void SetData(string areaName, int remainingCount, IEnumerable<SessionSeatDetail> seats = null)
        {
            AreaName = areaName;
            RowSeats = seats;

            txt_row.Text = areaName;

            if (remainingCount >= 100)
            {
                txt_status.Text = "熱賣中";
                txt_status.ForeColor = Color.Red;
                tableLayoutPanel1.Enabled = true;
            }
            else if (remainingCount > 0 && remainingCount < 100)
            {
                txt_status.Text = $"剩餘 {remainingCount}";
                txt_status.ForeColor = Color.Red;
                tableLayoutPanel1.Enabled = true;
            }
            else
            {
                txt_status.Text = "已售完";
                txt_status.ForeColor = Color.Gray;
                txt_row.ForeColor = Color.Gray;
                tableLayoutPanel1.Enabled = false; // 售完不能雙擊
            }
        }

        public void SetSelection(bool isSelected)
        {
            IsSelected = isSelected;
            if (IsSelected)
                this.BackColor = Color.LightGreen; // 選取時的顏色
            else
                this.BackColor = SystemColors.GradientInactiveCaption; // 未選取時恢復預設顏色
        }

        //統一處理雙擊事件
        private void Control_DoubleClick(object sender, EventArgs e)
        {
            // 若為停用狀態 (如已售完) 則不執行
            if (!tableLayoutPanel1.Enabled) return;

            // 這裡不再自己改變顏色，直接通知母表單
            RowDoubleClicked?.Invoke(this, EventArgs.Empty);
        }
    }
}
