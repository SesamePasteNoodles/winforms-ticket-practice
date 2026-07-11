using System.Data.SqlClient;
using 石阮售票系統.DAL_BLL;
using 石阮售票系統.F;
using 石阮售票系統.Form;
using 石阮售票系統.Model;
using 石阮售票系統.SQL;
namespace 石阮售票系統
{
    public partial class Form_Main : System.Windows.Forms.Form
    {
        DAL dal = new DAL();
        private ImageList imageList1;
        private List<Events> searchList;

        public Form_Main()
        {
            InitializeComponent();
            InitializeImageList();
        }
        void InitializeImageList()
        {
            imageList1 = new ImageList();
            imageList1.ImageSize = new Size(256, 128);
            imageList1.ColorDepth = ColorDepth.Depth32Bit;
        }

        //圖片模式
        void listView_modeImage(List<Events> eventList)
        {

            // 設定 ListView 為大圖示模式
            lv_events.View = View.LargeIcon;
            lv_events.LargeImageList = imageList1;

            lv_events.Items.Clear();
            imageList1.Images.Clear();

            int index = 0;
            string Dir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Imgs") + Path.DirectorySeparatorChar;
            string Blank = Dir + "blank.png";
            foreach (var ev in eventList)
            {
                string fullPath = Dir + ev.ImageCover;
                // 載入與處理圖片
                // 使用 MemoryStream 避免檔案鎖定
                try
                {
                    using (FileStream fs = new FileStream(fullPath, FileMode.Open, FileAccess.Read))
                    {
                        using (MemoryStream ms = new MemoryStream())
                        {
                            fs.CopyTo(ms);
                            Image img = Image.FromStream(ms);
                            imageList1.Images.Add(index.ToString(), img);
                        }
                    }
                }
                catch
                {
                    // 載入預設圖片
                    using (FileStream fs = new FileStream(Blank, FileMode.Open, FileAccess.Read))
                    {
                        using (MemoryStream ms = new MemoryStream())
                        {
                            fs.CopyTo(ms);
                            Image img = Image.FromStream(ms);
                            imageList1.Images.Add(index.ToString(), img);
                        }
                    }
                }
                // 建立列表項
                ListViewItem item = new ListViewItem();
                item.Text = $"{ev.Title}\n{ev.DateRangeString}";

                if (imageList1.Images.ContainsKey(index.ToString()))
                {
                    item.ImageKey = index.ToString();
                }

                // 儲存活動物件
                item.Tag = ev;

                lv_events.Items.Add(item);
                index++;
            }
        }
        // 列表模式
        void listView_modeList(List<Events> eventList)
        {
            lv_events.View = View.Details;
            lv_events.GridLines = true;
            lv_events.FullRowSelect = true;

            // 建立標題列
            lv_events.Columns.Clear();
            lv_events.Columns.Add("", 50);
            lv_events.Columns.Add("活動名稱", 300);
            lv_events.Columns.Add("藝人", 200);
            lv_events.Columns.Add("場地", 200);
            lv_events.Columns.Add("活動日期", 500);

            lv_events.Items.Clear();

            int index = 1;
            foreach (var ev in eventList)
            {
                // 序號
                ListViewItem item = new ListViewItem(index.ToString());

                // 欄位內容
                item.SubItems.Add(ev.Title);
                item.SubItems.Add(ev.ArtistName);
                item.SubItems.Add(ev.FieldName);

                // 活動日期區間
                item.SubItems.Add(ev.DateRangeString);

                // 儲存活動物件
                item.Tag = ev;

                // 將該列加入 ListView 中
                lv_events.Items.Add(item);
                index++;
            }
        }

        private void Form_Main_Load(object sender, EventArgs e)
        {
            listView_modeImage(dal.GetAllEventsWithDateRange());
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
        } // 更新畫面

        private void btn_login_Click(object sender, EventArgs e)//登入
        {
            using (Form_Member formLogin = new Form_Member())
            {
                if (formLogin.ShowDialog() == DialogResult.OK)
                {
                    updateUI();
                }
            }

        }

        private void btn_logout_Click(object sender, EventArgs e)
        {
            LoginSession.Logout();
            updateUI();
        }//登出

        private void panelMember_MouseLeave(object sender, EventArgs e) //會員資訊列表
        {
            // 1. 取得目前滑鼠在螢幕上的絕對座標
            Point mousePosition = Control.MousePosition;

            // 2. 將螢幕座標轉換為相對於這個 Panel 內部區域的座標
            Point clientPosition = panelMember.PointToClient(mousePosition);

            // 3. 檢查轉換後的座標，是否「不在」 Panel 的矩形範圍內
            if (panelMember.ClientRectangle.Contains(clientPosition) == false)
            {
                // 只有當滑鼠真的移出了 Panel 的四周邊界，才隱藏面板
                panelMember.Visible = false;
                panelMember.Enabled = false;
            }
        }

        private void btn_memberInfo_Click(object sender, EventArgs e) //會員資訊按鈕
        {
            panelMember.Visible = true;
            panelMember.Enabled = true;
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

        private void btn_search_Click(object sender, EventArgs e)
        {
            string search = tbox_search.Text.Trim().ToLower();
            if (!string.IsNullOrWhiteSpace(search))
            {
                searchList = dal.GetAllEventsWithDateRange().Where(s => (s.Title?.ToLower().Contains(search) ?? false) || (s.ArtistName?.ToLower().Contains(search) ?? false) || (s.FieldName?.ToLower().Contains(search) ?? false)).ToList();
                listView_modeImage(searchList);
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

        private void lv_events_ItemActivate(object sender, EventArgs e)
        {
            if (lv_events.SelectedItems.Count != 0)
            {
                Events selectedEvent = lv_events.SelectedItems[0].Tag as Events;
                if (selectedEvent != null)
                {
                    Form_Events formEvents = new Form_Events(selectedEvent);
                    formEvents.ShowDialog();
                    updateUI();
                }
            }
        }

        private void tbox_search_MouseClick(object sender, MouseEventArgs e)
        {
            tbox_search.Text = "";
        }

        private void btn_showAll_Click(object sender, EventArgs e)
        {
            searchList = null;
            listView_modeImage(dal.GetAllEventsWithDateRange());
            tbox_search.Text = "搜尋活動";
        }

        private void btn_modeImage_Click(object sender, EventArgs e)
        {
            if (searchList != null)
            {
                listView_modeImage(searchList);
            }
            else { listView_modeImage(dal.GetAllEventsWithDateRange()); }
        }

        private void btn_modeList_Click(object sender, EventArgs e)
        {
            if (searchList != null)
            {
                listView_modeList(searchList);
            }
            else { listView_modeList(dal.GetAllEventsWithDateRange()); }
        }
    }
}
