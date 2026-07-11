using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using 石阮售票系統.DAL_BLL;
using 石阮售票系統.MD;
using 石阮售票系統.Model;
using 石阮售票系統.SQL;
using static 石阮售票系統.MD.Enums;

namespace 石阮售票系統.F
{
    public partial class Form_Ordering : System.Windows.Forms.Form
    {
        public Form_Ordering()
        {
            InitializeComponent();
        }

        private Snapshots _orderSnapshot;
        private int _timeLeft = 60;     // 倒數 60 秒
        private Orders _currentOrder;   // 當前訂單實體

        // 加入一個清單用來記錄本次被選中的座位 ID
        private List<int> _lockedSeatIds = new List<int>();
        private BLL bll = new BLL();
        private DAL dal = new DAL();

        private List<SessionSeatDetail> _seatsToBuy = new List<SessionSeatDetail>();

        public Form_Ordering(Snapshots snapshot)
        {
            InitializeComponent();
            _orderSnapshot = snapshot;

            // CheckAmount 初始化
            txt_eventTitle.Text = snapshot.EventTitle;
            txt_eventSession.Text = $"📅 {snapshot.SessionTime:g}";
            txt_eventField.Text = $"📍 {snapshot.FieldName}";
            txt_area.Text = snapshot.CategoryName;
            txt_price.Text = $"{snapshot.Price:C0}";
            cbox_amount.Items.AddRange(1, 2, 3, 4);
            cbox_amount.SelectedIndex = 0;
            panelAdd.BringToFront();
            // Cart 初始化
            var user = dal.GetMyProfile(LoginSession.userID);
            txt_name.Text = user.FullName;
            txt_email.Text = user.Email;
            txt_phone.Text = user.Cellphone;
            rbtn_card.Checked = true;
        }

        void SwitchView(ViewStage stage)
        {
            switch (stage)
            {
                case ViewStage.CheckAmount:
                    panelAdd.Visible = true;
                    panelCart.Visible = false;
                    txt_timer.Visible = false;
                    break;
                case ViewStage.Cart:
                    panelAdd.Visible = false;
                    panelCart.Visible = true;
                    txt_timer.Visible = true;
                    break;
            }
        }
        enum ViewStage
        {
            CheckAmount, // 張數
            Cart // 購物車，開始計時
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            _timeLeft--;
            UpdateTimerText();

            if (_timeLeft <= 0)
            {
                timer1.Stop();
                HandleTimeout();
            }
        }
        private void UpdateTimerText()
        {
            // 將剩餘秒數格式化為 mm:ss 顯示，例如 01:00 或 00:59
            TimeSpan ts = TimeSpan.FromSeconds(_timeLeft);
            txt_timer.Text = $"請於 {ts:mm\\:ss} 內完成資料填寫，並選擇付款方式";
        }

        // 處理超時邏輯
        private void HandleTimeout()
        {
            if (_currentOrder != null)
            {
                _currentOrder.Status = OrderStatus.Cancelled; // 狀態設為 2: 已取消

                // 呼叫 BLL 取消訂單與釋放座位
                bll.CancelOrderProcess(_currentOrder.Id, _lockedSeatIds, out _);
            }

            MessageBox.Show("已超過1分鐘未完成付款，訂單已取消並釋放座位。", "超時提醒", MessageBoxButtons.OK, MessageBoxIcon.Warning);

            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void Form_Ordering_Load(object sender, EventArgs e)
        {

        }

        private void btn_ok_Click(object sender, EventArgs e)
        {
            int selectedAmount = (int)cbox_amount.SelectedItem;

            // 篩選可售座位
            _seatsToBuy = _orderSnapshot.SelectedSeats.Where(s => s.Status == 0).Take(selectedAmount).ToList();

            if (_seatsToBuy.Count < selectedAmount)
            {
                MessageBox.Show("該區域剩餘連續座位不足，請重新選擇！");
                return;
            }

            // 儲存選取的座位 ID
            _lockedSeatIds = _seatsToBuy.Select(s => s.SessionSeatId).ToList();

            _currentOrder = new Orders
            {
                UsersId = LoginSession.userID,
                SessionsId = _orderSnapshot.SessionId,
                OrderTime = DateTime.Now,
                Amount = selectedAmount,
                TotalPrice = selectedAmount * _orderSnapshot.Price,
                Status = OrderStatus.PendingPayment
            };

            // 建立訂單與鎖定座位
            if (bll.CreateOrderProcess(_currentOrder, _lockedSeatIds, out string msg))
            {
                SwitchView(ViewStage.Cart);
                _timeLeft = 60;
                UpdateTimerText();
                timer1.Start();
            }
            else
            {
                MessageBox.Show(msg, "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            txt_orderID.Text = $"訂單編號 {_currentOrder.Id}";
            GenerateTicketRows(_seatsToBuy);
        }

        private void btn_cancel_Click(object sender, EventArgs e)
        {
            // 關閉確認提示
            DialogResult result = MessageBox.Show("確定要取消並離開嗎？若已進入付款階段，座位將會被釋放。", "取消確認", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                // 設定表單回傳結果為 Cancel，並關閉視窗
                this.DialogResult = DialogResult.Cancel;
                this.Close();
            }
        }

        private void btn_pay_Click(object sender, EventArgs e)
        {
            // 停止計時器
            timer1.Stop();

            if (_currentOrder != null)
            {
                // 呼叫 BLL 將訂單狀態轉為已付款，座位狀態轉為已售出
                if (bll.PayOrderProcess(_currentOrder.Id, _lockedSeatIds, out string msg))
                {
                    MessageBox.Show(msg, "系統提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    MessageBox.Show(msg);
                    timer1.Start(); // 如果資料庫更新失敗，恢復計時
                }
            }
        }
        private void GenerateTicketRows(List<SessionSeatDetail> seatsToBuy)
        {
            tbp_tickets.SuspendLayout();
            tbp_tickets.Controls.Clear();
            tbp_tickets.RowStyles.Clear();

            // 設定總列數與總欄數 (4個欄位：區域/排數、座位、票價、功能)
            tbp_tickets.RowCount = seatsToBuy.Count + 1;
            tbp_tickets.ColumnCount = 4;

            // --- 建立第 0 列 (標題列) ---
            tbp_tickets.RowStyles.Add(new RowStyle(SizeType.Absolute, 35F));
            Font headerFont = new Font("微軟正黑體", 10, FontStyle.Bold);
            Color headerBackColor = Color.LightGray;

            Label h1 = new Label { Text = "區域 / 排數", Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleCenter, Font = headerFont, BackColor = headerBackColor };
            Label h2 = new Label { Text = "座位", Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleCenter, Font = headerFont, BackColor = headerBackColor };
            Label h3 = new Label { Text = "票價", Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleCenter, Font = headerFont, BackColor = headerBackColor };
            Label h4 = new Label { Text = "功能", Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleCenter, Font = headerFont, BackColor = headerBackColor };

            tbp_tickets.Controls.Add(h1, 0, 0);
            tbp_tickets.Controls.Add(h2, 1, 0);
            tbp_tickets.Controls.Add(h3, 2, 0);
            tbp_tickets.Controls.Add(h4, 3, 0);

            // --- 動態生成座位資料列 (第 1 列開始) ---
            int currentRow = 1;
            Font dataFont = new Font("微軟正黑體", 10);

            // 使用 .ToList() 複製一份來跑迴圈，避免在刪除項目時發生錯誤
            foreach (var seat in seatsToBuy.ToList())
            {
                tbp_tickets.RowStyles.Add(new RowStyle(SizeType.Absolute, 35F));

                // 合併區域與排數
                Label lblAreaRow = new Label { Text = $"{seat.CategoryName} / {seat.RowNumber}排", Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleCenter, Font = dataFont };
                Label lblNumber = new Label { Text = $"{seat.SeatNumber} 號", Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleCenter, Font = dataFont };
                Label lblPrice = new Label { Text = $"{seat.Price:C0}", Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleCenter, Font = dataFont };

                // 建立刪除按鈕
                Button btnDelete = new Button
                {
                    Text = "刪除",
                    Dock = DockStyle.Fill,
                    Margin = new Padding(3),
                    BackColor = Color.IndianRed,
                    ForeColor = Color.White,
                    FlatStyle = FlatStyle.Flat,
                    Font = new Font("微軟正黑體", 9),
                    Tag = seat // 綁定座位資料
                };

                // 綁定刪除事件
                btnDelete.Click += (sender, e) =>
                {
                    Button btn = (Button)sender;
                    SessionSeatDetail seatToRemove = (SessionSeatDetail)btn.Tag;

                    if (seatsToBuy.Count <= 1)
                    {
                        MessageBox.Show("訂單至少需保留一張票券！若不想購買請直接點選下方取消。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }

                    DialogResult result = MessageBox.Show($"確定要取消購買 {seatToRemove.CategoryName} {seatToRemove.RowNumber}排 {seatToRemove.SeatNumber}號 嗎？", "刪除確認", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                    if (result == DialogResult.Yes)
                    {
                        // 從記憶體資料清單中移除
                        seatsToBuy.Remove(seatToRemove);

                        // 從鎖定 ID 清單中移除
                        _lockedSeatIds.Remove(seatToRemove.SessionSeatId);

                        // 更新訂單總價與數量
                        _currentOrder.Amount -= 1;
                        _currentOrder.TotalPrice -= seatToRemove.Price;

                        // 重繪
                        GenerateTicketRows(seatsToBuy);
                    }
                };

                tbp_tickets.Controls.Add(lblAreaRow, 0, currentRow);
                tbp_tickets.Controls.Add(lblNumber, 1, currentRow);
                tbp_tickets.Controls.Add(lblPrice, 2, currentRow);
                tbp_tickets.Controls.Add(btnDelete, 3, currentRow);

                currentRow++;
            }

            tbp_tickets.ResumeLayout(true);

            int totalAmount = 0;
            int totalPrice = 0;
            totalAmount = _seatsToBuy.Count;
            foreach (var seat in _seatsToBuy)
            {
                totalPrice += seat.Price;
            }
            txt_amount.Text = $"{totalAmount} 張";
            txt_total.Text = $"{totalPrice:C0}";
        }

        // Form_Ordering_FormClosing (防呆關閉)
        private void Form_Ordering_FormClosing_1(object sender, FormClosingEventArgs e)
        {
            if (timer1 != null && timer1.Enabled)
            {
                timer1.Stop();
            }

            if (_currentOrder != null && _currentOrder.Status == OrderStatus.PendingPayment && this.DialogResult != DialogResult.OK)
            {
                // 若中途關閉視窗，呼叫 BLL 釋放座位
                bll.CancelOrderProcess(_currentOrder.Id, _lockedSeatIds, out _);
            }
        }
    }
}
