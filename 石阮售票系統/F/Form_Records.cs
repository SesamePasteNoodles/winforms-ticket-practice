using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using 石阮售票系統.Model;
using 石阮售票系統.SQL;
using 石阮售票系統.MD;

namespace 石阮售票系統.F
{
    public partial class Form_Records : System.Windows.Forms.Form
    {
        public Form_Records()
        {
            InitializeComponent();
        }
        public Form_Records(ViewStage Stage)
        {
            InitializeComponent();
            SwitchView(Stage);
        }

        private void SwitchView(ViewStage Stage)
        {
            switch (Stage)
            {
                case ViewStage.history:
                    panelHistory.Visible = true;
                    panelTickets.Visible = false;
                    txt_title.Text = "訂購紀錄";
                    btn_switch.Text = "我的票券";
                    break;
                case ViewStage.tickets:
                    panelHistory.Visible = false;
                    panelTickets.Visible = true;
                    txt_title.Text = "我的票券";
                    btn_switch.Text = "訂購紀錄";
                    break;
            }
        }
        public enum ViewStage
        {
            history,
            tickets
        }

        private DAL dal = new DAL();


        private void LoadOrderList()
        {
            flp_history.Controls.Clear();

            // 假設 LoginSession.userID 存放當前登入者的 ID
            List<OrderDisplay> myOrders = dal.GetMemberOrdersWithSeats(LoginSession.userID);

            foreach (var order in myOrders)
            {
                Panel card = GenerateOrderCard(order);
                flp_history.Controls.Add(card);
            }
        }

        // 動態生成單筆訂單的 UI 卡片
        private Panel GenerateOrderCard(OrderDisplay order)
        {
            // 1. 建立外層卡片容器
            Panel pnlCard = new Panel
            {
                Width = flp_history.Width - 30, // 預留滾動條寬度
                Height = 250,
                AutoSize = true,
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.White,
                Margin = new Padding(5, 5, 5, 15)
            };

            // 2. 訂單基本資訊標籤
            Label lblOrderId = new Label { Text = $"訂單編號: {order.OrderId:D6}", Location = new Point(15, 15), AutoSize = true, Font = new Font("微軟正黑體", 10, FontStyle.Bold) };
            Label lblOrderTime = new Label { Text = $"成立時間: {order.OrderTime:yyyy/MM/dd HH:mm}", Location = new Point(15, 40), AutoSize = true, ForeColor = Color.Gray };
            Label lblEventInfo = new Label { Text = $"活動: {order.EventTitle}\n場次: {order.SessionTime:yyyy/MM/dd HH:mm}", Location = new Point(15, 65), AutoSize = true, Font = new Font("微軟正黑體", 11) };
            Label lblPrice = new Label { Text = $"總金額: {order.TotalPrice:C0}", Location = new Point(15, 140), AutoSize = true, Font = new Font("微軟正黑體", 11, FontStyle.Bold), ForeColor = Color.DarkRed };

            // 狀態標籤 (依照狀態給予不同顏色)
            Label lblStatus = new Label { Text = order.StatusText, Location = new Point(pnlCard.Width - 100, 15), AutoSize = true, Font = new Font("微軟正黑體", 10, FontStyle.Bold) };
            lblStatus.ForeColor = order.Status == 0 ? Color.DarkOrange : (order.Status == 1 ? Color.Green : Color.DimGray);

            // 3. 內部再建立一個 FlowLayoutPanel，專門用來「分開顯示」座位
            FlowLayoutPanel flpSeats = new FlowLayoutPanel
            {
                Location = new Point(15, 105),
                Width = pnlCard.Width - 30,
                Height = 35,
                AutoScroll = false // 座位不多可不開滾動條
            };

            // 將該筆訂單的每個座位都變成一個小標籤
            foreach (string seatStr in order.SeatDetails)
            {
                Label lblSeat = new Label
                {
                    Text = seatStr,
                    AutoSize = true,
                    BackColor = Color.AliceBlue, // 給座位標籤一點底色區分
                    BorderStyle = BorderStyle.FixedSingle,
                    Padding = new Padding(3),
                    Margin = new Padding(0, 0, 10, 0),
                    Font = new Font("微軟正黑體", 9)
                };
                flpSeats.Controls.Add(lblSeat);
            }

            // 4. 將所有控制項加入卡片
            pnlCard.Controls.Add(lblOrderId);
            pnlCard.Controls.Add(lblOrderTime);
            pnlCard.Controls.Add(lblEventInfo);
            pnlCard.Controls.Add(lblPrice);
            pnlCard.Controls.Add(lblStatus);
            pnlCard.Controls.Add(flpSeats);

            // 5. 補充操作按鈕：若狀態為「待付款」，動態生成前往付款按鈕
            if (order.Status == 0)
            {
                Button btnPay = new Button
                {
                    Text = "前往付款",
                    Location = new Point(pnlCard.Width - 110, 135),
                    Size = new Size(90, 30),
                    BackColor = Color.SteelBlue,
                    ForeColor = Color.White,
                    FlatStyle = FlatStyle.Flat,
                    Tag = order.OrderId // 利用 Tag 紀錄此按鈕對應的訂單編號
                };
                // 綁定點擊事件
                btnPay.Click += (s, e) =>
                {
                    int clickedOrderId = (int)((Button)s).Tag;
                    // TODO: 開啟付款畫面或呼叫付款邏輯
                    MessageBox.Show($"即將為訂單 {clickedOrderId} 進行付款");
                };
                pnlCard.Controls.Add(btnPay);
            }
            else if (order.Status == 1) // 1: 已付款
            {
                Button btnRefund = new Button
                {
                    Text = "申請退款",
                    Location = new Point(pnlCard.Width - 110, 135),
                    Size = new Size(90, 30),
                    BackColor = Color.IndianRed,
                    ForeColor = Color.White,
                    FlatStyle = FlatStyle.Flat,
                    Tag = order.OrderId
                };
                btnRefund.Click += (s, e) =>
                {
                    int clickedOrderId = (int)((Button)s).Tag;

                    DialogResult result = MessageBox.Show($"確定要為訂單 {clickedOrderId} 申請退款嗎？\n退款後相關座位將被釋出。", "退款確認", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                    if (result == DialogResult.Yes)
                    {
                        // TODO: 呼叫 BLL 將訂單狀態更新為「退款中(3)」或「已退款(4)」
                        // TODO: 呼叫 BLL 將關聯的座位狀態改回「可售(0)」，並將 Tickets 票券註銷
                        MessageBox.Show("退款申請已完成！");

                        // 重新載入訂單列表以刷新畫面狀態
                        LoadOrderList();
                    }
                };
                pnlCard.Controls.Add(btnRefund);
            }
            return pnlCard;
        }

        private void Form_Records_Load(object sender, EventArgs e)
        {
            LoadOrderList();
            LoadTicketList();
        }

        private void LoadTicketList()
        {
            panelTickets.Controls.Clear();

            FlowLayoutPanel flpTickets = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                Padding = new Padding(15),
                BackColor = SystemColors.GradientInactiveCaption
            };
            panelTickets.Controls.Add(flpTickets);

            List<Ticket> myTickets = dal.GetMemberTickets(LoginSession.userID);

            foreach (var ticket in myTickets)
            {
                Panel card = GenerateTicketCard(ticket);
                flpTickets.Controls.Add(card);
            }
        }

        private Panel GenerateTicketCard(Ticket ticket)
        {
            Panel pnlCard = new Panel
            {
                Width = 380,
                Height = 180,
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.White,
                Margin = new Padding(10)
            };

            Label lblTitle = new Label { Text = ticket.EventTitle, Location = new Point(15, 15), Width = 350, Height = 40, Font = new Font("微軟正黑體", 12, FontStyle.Bold) };
            Label lblTime = new Label { Text = $"📅 {ticket.SessionTime:yyyy/MM/dd HH:mm}", Location = new Point(15, 60), AutoSize = true, ForeColor = Color.Gray };
            Label lblSeat = new Label { Text = $"📍 {ticket.FullSeatInfo}", Location = new Point(15, 85), AutoSize = true, Font = new Font("微軟正黑體", 10) };
            Label lblPrice = new Label { Text = $"票價: {ticket.PurchasedPrice:C0}", Location = new Point(15, 110), AutoSize = true, Font = new Font("微軟正黑體", 10, FontStyle.Bold), ForeColor = Color.DarkCyan };
            
            Panel pnlQr = new Panel
            {
                Location = new Point(270, 60),
                Size = new Size(90, 90),
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.LightGray
            };
            
            Label lblQrText = new Label
            {
                Text = "QR CODE",
                Font = new Font("Arial", 8, FontStyle.Bold),
                Location = new Point(15, 30),
                AutoSize = true,
                ForeColor = Color.DarkGray
            };
            pnlQr.Controls.Add(lblQrText);

            Label lblToken = new Label 
            { 
                Text = $"Token: {ticket.QrToken.ToString().Substring(0, 8)}...", 
                Location = new Point(15, 140), 
                Width = 240,
                Font = new Font("Consolas", 8), 
                ForeColor = Color.DarkGray 
            };

            pnlCard.Controls.Add(lblTitle);
            pnlCard.Controls.Add(lblTime);
            pnlCard.Controls.Add(lblSeat);
            pnlCard.Controls.Add(lblPrice);
            pnlCard.Controls.Add(pnlQr);
            pnlCard.Controls.Add(lblToken);

            return pnlCard;
        }

        private void btn_switch_Click(object sender, EventArgs e)
        {
            if (panelHistory.Visible)
            {
                SwitchView(ViewStage.tickets);
            }
            else { SwitchView(ViewStage.history); }
        }
    }
}
