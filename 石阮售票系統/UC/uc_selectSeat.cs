using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using WinForm = System.Windows.Forms.Form;
using 石阮售票系統.DAL_BLL;
using 石阮售票系統.F;
using 石阮售票系統.MD;
using 石阮售票系統.Model;
using 石阮售票系統.SQL;
using static System.Collections.Specialized.BitVector32;

namespace 石阮售票系統.UC
{
    public partial class uc_selectSeat : UserControl
    {
        public uc_selectSeat()
        {
            InitializeComponent();
        }
        private Events _selectedEvent;
        DAL dal = new DAL();

        public Action OnPreviousPageButtonClick;

        public void getSelectedEvent(Events selectedEvent)
        {
            _selectedEvent = selectedEvent;
        }
        public void LoadSeatMap(int sessionId)
        {
            flp_mainContainer.Controls.Clear();
            flp_mainContainer.SuspendLayout();

            // 取得該場次所有座位
            List<SessionSeatDetail> allSeats = dal.GetSessionSeats(sessionId);

            // 依區域分組
            var categoryGroups = allSeats.GroupBy(s => new { s.CategoryName, s.Price });

            foreach (var categoryGroup in categoryGroups)
            {
                // 產生區域標籤
                uc_seatGroupHeader header = new uc_seatGroupHeader();
                header.SetHeaderInfo(categoryGroup.Key.CategoryName, categoryGroup.Key.Price);
                flp_mainContainer.Controls.Add(header);

                // 依排數分組
                var rowGroups = categoryGroup.GroupBy(s => s.RowNumber);

                foreach (var rowGroup in rowGroups)
                {
                    // 產生排數控制項
                    uc_seatRows rowControl = new uc_seatRows();

                    // 剩餘座位數
                    int remainingCount = rowGroup.Count(s => s.Status == 0);

                    rowControl.SetData($"第 {rowGroup.Key} 排", remainingCount, rowGroup);

                    // 註冊雙擊事件
                    rowControl.RowDoubleClicked += RowControl_RowDoubleClicked;

                    // 寬度自適應
                    rowControl.Width = flp_mainContainer.Width - 25;

                    flp_mainContainer.Controls.Add(rowControl);
                }
            }

            flp_mainContainer.ResumeLayout();
        }

        // 處理雙擊事件
        private void RowControl_RowDoubleClicked(object sender, EventArgs e)
        {
            uc_seatRows clickedRow = sender as uc_seatRows;

            if (clickedRow != null)
            {
                // 單選處理
                foreach (Control ctrl in flp_mainContainer.Controls)
                {
                    if (ctrl is uc_seatRows rowCtrl)
                    {
                        if (rowCtrl == clickedRow)
                        {
                            rowCtrl.SetSelection(true);
                        }
                        else
                        {
                            rowCtrl.SetSelection(false);
                        }
                    }
                }

                // 取得選取列的資料
                string rowName = clickedRow.AreaName;
                IEnumerable<SessionSeatDetail> seatsInThisRow = clickedRow.RowSeats;

                if (seatsInThisRow != null && seatsInThisRow.Any())
                {
                    SessionsDisplay selectedSession = cbox_sessions.SelectedItem as SessionsDisplay;

                    if (selectedSession == null)
                    {
                        MessageBox.Show("請選擇有效的場次！");
                        return;
                    }

                    SessionSeatDetail firstSeat = seatsInThisRow.First();

                    // 建立快照物件
                    Snapshots snapshot = new Snapshots
                    {
                        EventTitle = _selectedEvent.Title,
                        FieldName = _selectedEvent.FieldName,
                        SessionTime = selectedSession.SessionTime,
                        CategoryName = firstSeat.CategoryName,
                        RowNumber = firstSeat.RowNumber,
                        Price = firstSeat.Price,
                        SelectedSeats = seatsInThisRow.ToList(),
                        SessionId = selectedSession.SessionId
                    };

                    Form_Ordering formOrdering = new Form_Ordering(snapshot);
                    if (formOrdering.ShowDialog() == DialogResult.OK)
                    {
                        WinForm parentForm = this.FindForm();
                        if (parentForm != null)
                        {
                            parentForm.Close();
                        }
                    }
                }
            }
        }

        private void uc_selectSeat_Load(object sender, EventArgs e)
        {
            rbtn_selAuto.Checked = true;
        }
        public void cboxSessionsLoading(int sessionID)
        {
            var sessionList = dal.GetSessionsByEventId(_selectedEvent);
            cbox_sessions.DataSource = sessionList;

            cbox_sessions.DisplayMember = "SessionTime";
            cbox_sessions.ValueMember = "SessionId";
            cbox_sessions.SelectedValue = sessionID;

            // === 新增：載入場地座位圖 ===
            if (!string.IsNullOrEmpty(_selectedEvent.ImageField))
            {
                // 組合圖片的完整路徑，使用執行目錄的 Imgs 資料夾
                string ImgDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Imgs");
                string fieldPath = System.IO.Path.Combine(ImgDir, _selectedEvent.ImageField);

                if (System.IO.File.Exists(fieldPath))
                {
                    pbox_field.Image = Image.FromFile(fieldPath);
                    pbox_field.SizeMode = PictureBoxSizeMode.StretchImage; // 依需求調整圖片顯示模式
                }
            }
        }

        private void cbox_sessions_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbox_sessions.SelectedValue != null)
            {
                // 嘗試將 SelectedValue 轉換為整數的 SessionId
                if (int.TryParse(cbox_sessions.SelectedValue.ToString(), out int selectedSessionId))
                {
                    // 呼叫您之前寫好的方法，傳入選取的場次 ID 來重繪座位表
                    LoadSeatMap(selectedSessionId);
                }
            }
            else
            {
                // 如果沒有選取任何場次，清空座位表容器
                flp_mainContainer.Controls.Clear();
            }
        }

        private void btn_previousPage_Click(object sender, EventArgs e)
        {
            OnPreviousPageButtonClick.Invoke();
        }
    }
}