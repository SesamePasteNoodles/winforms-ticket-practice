using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using 石阮售票系統.F;
using 石阮售票系統.MD;
using 石阮售票系統.Model;
using 石阮售票系統.SQL;
using 石阮售票系統.UC;

namespace 石阮售票系統.Form
{
    public partial class Form_Events : System.Windows.Forms.Form
    {
        DAL dal = new DAL();
        Events _selectedEvent = new Events();
        uc_eventSession ucEventSession = new uc_eventSession();
        uc_selectSeat ucSelectSeat = new uc_selectSeat();


        public Form_Events(Events selectedEvent)
        {
            InitializeComponent();
            _selectedEvent = selectedEvent;
            ucSelectSeat.getSelectedEvent(_selectedEvent);
        }



        void updateUI()
        {
            if (LoginSession.userID == -1)
            {
                btn_memberInfo.Enabled = false;
                btn_memberInfo.Visible = false;
                panelMember.Visible = false;
                panelMember.Enabled = false;
                btn_manageEvents.Visible = false;
                btn_manageEvents.Enabled = false;
                btn_login.Enabled = true;
                btn_login.Visible = true;
            }
            else
            {
                btn_memberInfo.Enabled = true;
                btn_memberInfo.Visible = true;
                btn_login.Enabled = false;
                btn_login.Visible = false;
                if (LoginSession.isAdmin)
                {
                    btn_manageEvents.Visible = true;
                    btn_manageEvents.Enabled = true;
                }
            }

            // 新增：如果使用者已經在看場次列表了，登入後立即刷亮按鈕
            if (ucEventSession.Visible)
            {
                ucEventSession.RenderSessions(_selectedEvent, LoginSession.isLoggedIn);
            }
        } // 更新畫面

        public Form_Events()
        {
            InitializeComponent();
        }

        private void Form_Events_Load(object sender, EventArgs e)
        {
            updateUI();
            var sessions = dal.GetSessionsByEventId(_selectedEvent);
            if (sessions != null && sessions.Count > 0)
            {
                var ev = sessions[0];
                txt_eventTitle.Text = ev.EventTitle.ToString();
                txt_eventFiled.Text = ev.FieldName.ToString();
                txt_saleDate.Text = $"售票時間：{ev.SalesStartAt}～{ev.SalesEndAt}";
                rtbox_eventDescription.Text = ev.EventDescription.ToString();

                // 載入活動封面圖
                if (!string.IsNullOrEmpty(ev.ImageCover))
                {
                    string ImgDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Imgs");
                    string coverPath = System.IO.Path.Combine(ImgDir, ev.ImageCover);

                    if (System.IO.File.Exists(coverPath))
                    {
                        pbox_event.Image = Image.FromFile(coverPath);
                        pbox_event.SizeMode = PictureBoxSizeMode.AutoSize;
                    }
                }
            }

            // 訂閱 ucEventSession 的訂購點擊事件
            ucEventSession.OnOrderButtonClicked += UcEventSession_OnOrderButtonClicked;
            // 在 Form_Events_Load 訂閱 ucEventSession 的返回事件
            ucEventSession.OnPreviousPageButtonClick += () =>
            {
                SwitchView(ViewStage.Main);
            };
            ucSelectSeat.OnPreviousPageButtonClick += () =>
            {
                SwitchView(ViewStage.Sessions);
            };

            ucEventSession.Dock = DockStyle.Fill;
            panelOrdering.Controls.Clear();
            panelOrdering.Controls.Add(ucEventSession);
        }

        private void UcEventSession_OnOrderButtonClicked(int sessionId)
        {
            // 若 panelOrdering 還沒有加入 ucSelectSeat，則將其加入
            if (!panelOrdering.Controls.Contains(ucSelectSeat))
            {
                ucSelectSeat.Dock = DockStyle.Fill;
                panelOrdering.Controls.Add(ucSelectSeat);
            }

            // 呼叫 uc_selectSeat 中的方法來載入座位資料 (如前次討論的 LoadSeatMap)
            // 這裡請確保 uc_selectSeat 內有建立對應的公開方法
            ucSelectSeat.LoadSeatMap(sessionId);
            ucSelectSeat.cboxSessionsLoading(sessionId);

            SwitchView(ViewStage.SelectSeat);
        }

        private void btn_memberInfo_Click(object sender, EventArgs e)
        {
            panelMember.Visible = true;
            panelMember.Enabled = true;
        }

        private void btn_login_Click(object sender, EventArgs e)
        {
            using (Form_Member formLogin = new Form_Member())
            {
                if (formLogin.ShowDialog() == DialogResult.OK)
                {
                    updateUI();
                }
            }
        }


        private void panelMember_MouseLeave(object sender, EventArgs e)
        {
            // 1. 取得目前滑鼠在螢幕上的絕對座標
            Point mousePosition = Control.MousePosition;

            // 2. 將螢幕座標轉換為相對於這個 Panel 內部區域的座標
            // 這樣我們才能判斷滑鼠是否還在 Panel 的格子裡
            Point clientPosition = panelMember.PointToClient(mousePosition);

            // 3. 檢查轉換後的座標，是否「不在」 Panel 的矩形範圍內
            if (panelMember.ClientRectangle.Contains(clientPosition) == false)
            {
                // 只有當滑鼠真的移出了 Panel 的四周邊界，才隱藏面板
                panelMember.Visible = false;
                panelMember.Enabled = false;
            }
        }

        private void SwitchView(ViewStage stage)
        {
            // 預設全關
            panelMain.Visible = false;
            panelOrdering.Visible = false;
            ucEventSession.Visible = false;
            ucSelectSeat.Visible = false;

            switch (stage)
            {
                case ViewStage.Main:
                    panelMain.Visible = true;
                    break;

                case ViewStage.Sessions:
                    panelOrdering.Visible = true;
                    ucEventSession.Visible = true;
                    ucEventSession.BringToFront();
                    break;

                case ViewStage.SelectSeat:
                    panelOrdering.Visible = true;
                    ucSelectSeat.Visible = true;
                    ucSelectSeat.BringToFront();
                    break;
            }
        }
        enum ViewStage
        {
            Main, // 活動詳情 (panelMain)
            Sessions,    // 場次列表 (ucEventSession)
            SelectSeat   // 選位頁面 (ucSelectSeat)
        }

        private void btn_buy_Click(object sender, EventArgs e)
        {
            SwitchView(ViewStage.Sessions);
            ucEventSession.DisplaySessions(_selectedEvent);
        }

        private void btn_logout_Click(object sender, EventArgs e)
        {
            LoginSession.Logout();
            updateUI();
        }

        private void btn_myProfile_Click(object sender, EventArgs e)
        {
            using (Form_Member formMember = new Form_Member())
            {
                uc_myProfile myProfile = new uc_myProfile();
                formMember.LoadUC(myProfile);
                formMember.ShowDialog();
            }
        }

        private void btn_myOrders_Click(object sender, EventArgs e)
        {
            Form_Records formRecords = new Form_Records(Form_Records.ViewStage.history);
            formRecords.ShowDialog();
        }

        private void btn_myTickets_Click(object sender, EventArgs e)
        {
            Form_Records formRecords = new Form_Records(Form_Records.ViewStage.tickets);
            formRecords.ShowDialog();
        }

        private void btn_manageEvents_Click(object sender, EventArgs e)
        {

        }
    }
}
