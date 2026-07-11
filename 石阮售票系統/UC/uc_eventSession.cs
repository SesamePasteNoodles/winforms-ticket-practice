using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using 石阮售票系統.Model;
using 石阮售票系統.DAL_BLL;
using 石阮售票系統.SQL;
using 石阮售票系統.MD;

namespace 石阮售票系統.UC
{
    public partial class uc_eventSession : UserControl
    {
        public uc_eventSession()
        {
            InitializeComponent();
            // 減少動態生成控制項時的閃爍
            typeof(TableLayoutPanel).GetProperty("DoubleBuffered",
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                ?.SetValue(tableLayoutPanel1, true, null);
        }

        private DAL dal = new DAL();
        private Events _selectedEvent;
        
        public event Action<int> OnOrderButtonClicked;
        public event Action OnPreviousPageButtonClick;
        private void BtnOrder_Click(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            if (btn != null && btn.Tag != null)
            {
                int sessionId = (int)btn.Tag;

                OnOrderButtonClicked?.Invoke(sessionId);
            }
        }

        private void uc_eventSession_Load(object sender, EventArgs e)
        {
            
        }

        public void RenderSessions(Events selectedEvent, bool isLoggedIn)
        {
            List<SessionsDisplay> sessions = dal.GetSessionsByEventId(selectedEvent);

            // 清除標題列以外的舊資料
            for (int i = tableLayoutPanel1.Controls.Count - 1; i >= 0; i--)
            {
                Control ctrl = tableLayoutPanel1.Controls[i];
                if (tableLayoutPanel1.GetRow(ctrl) > 0)
                {
                    tableLayoutPanel1.Controls.Remove(ctrl);
                    ctrl.Dispose();
                }
            }

            // 重置資料列
            tableLayoutPanel1.RowCount = 1;
            while (tableLayoutPanel1.RowStyles.Count > 1)
            {
                tableLayoutPanel1.RowStyles.RemoveAt(1);
            }

            // 動態加載場次清單
            foreach (var session in sessions)
            {
                tableLayoutPanel1.RowCount++;
                tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 80F));

                int currentRow = tableLayoutPanel1.RowCount - 1;

                Label lblTime = new Label
                {
                    Text = session.SessionTime.ToString("yyyy/MM/dd (ddd)\nHH:mm"),
                    Dock = DockStyle.Fill,
                    TextAlign = ContentAlignment.MiddleCenter
                };

                Label lblTitle = new Label
                {
                    Text = session.EventTitle,
                    Dock = DockStyle.Fill,
                    TextAlign = ContentAlignment.MiddleCenter
                };

                Label lblField = new Label
                {
                    Text = session.FieldName,
                    Dock = DockStyle.Fill,
                    TextAlign = ContentAlignment.MiddleCenter
                };

                Control ctrlStatus = GenerateStatusControl(session, LoginSession.isLoggedIn);
                ctrlStatus.Dock = DockStyle.Fill;
                if (ctrlStatus is Label lblStatus)
                {
                    lblStatus.TextAlign = ContentAlignment.MiddleCenter;
                }

                tableLayoutPanel1.Controls.Add(lblTime, 0, currentRow);
                tableLayoutPanel1.Controls.Add(lblTitle, 1, currentRow);
                tableLayoutPanel1.Controls.Add(lblField, 2, currentRow);
                tableLayoutPanel1.Controls.Add(ctrlStatus, 3, currentRow);
            }
        }

        // 將判斷邏輯獨立出來
        private Control GenerateStatusControl(SessionsDisplay session, bool isLoggedIn)
        {
            DateTime now = DateTime.Now;

            // 尚未開賣
            if (session.SalesStartAt.HasValue && now < session.SalesStartAt.Value)
            {
                return new Label
                {
                    Text = $"販售開始於\n{session.SalesStartAt.Value:MM/dd HH:mm}",
                    ForeColor = Color.Gray,
                    TextAlign = ContentAlignment.MiddleCenter
                };
            }

            // 已售罄
            if (session.AvailableSeats <= 0)
            {
                return new Label
                {
                    Text = "已售罄",
                    ForeColor = Color.Red,
                    Font = new Font(this.Font, FontStyle.Bold),
                    TextAlign = ContentAlignment.MiddleCenter
                };
            }

            // 立即訂購按鈕
            Button btnOrder = new Button
            {
                Text = isLoggedIn ? "立即訂購" : "請先登入",
                Enabled = isLoggedIn,
                Tag = session.SessionId,
                Cursor = isLoggedIn ? Cursors.Hand : Cursors.Default,
                BackColor = isLoggedIn ? Color.LightGreen : Color.LightGray
            };

            if (isLoggedIn)
            {
                btnOrder.Click += BtnOrder_Click;
            }

            return btnOrder;
        } // 根據狀態生成場次訂購控制項



        private void btn_previousPage_Click(object sender, EventArgs e)
        {
            OnPreviousPageButtonClick.Invoke();
        }

        public void DisplaySessions(Events selectedEvent)
        {
            this.Visible = true;
            RenderSessions(selectedEvent, LoginSession.isLoggedIn);
        }
    }
}
