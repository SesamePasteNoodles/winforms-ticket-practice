namespace 石阮售票系統.UC
{
    partial class uc_seatRows
    {
        /// <summary> 
        /// 設計工具所需的變數。
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// 清除任何使用中的資源。
        /// </summary>
        /// <param name="disposing">如果應該處置受控資源則為 true，否則為 false。</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region 元件設計工具產生的程式碼

        /// <summary> 
        /// 此為設計工具支援所需的方法 - 請勿使用程式碼編輯器修改
        /// 這個方法的內容。
        /// </summary>
        private void InitializeComponent()
        {
            tableLayoutPanel1 = new TableLayoutPanel();
            txt_status = new Label();
            txt_row = new Label();
            flp_seatsInRow = new FlowLayoutPanel();
            tableLayoutPanel1.SuspendLayout();
            SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 3;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle());
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle());
            tableLayoutPanel1.Controls.Add(txt_status, 2, 0);
            tableLayoutPanel1.Controls.Add(txt_row, 0, 0);
            tableLayoutPanel1.Controls.Add(flp_seatsInRow, 1, 0);
            tableLayoutPanel1.Dock = DockStyle.Fill;
            tableLayoutPanel1.Location = new Point(0, 0);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 1;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableLayoutPanel1.Size = new Size(340, 30);
            tableLayoutPanel1.TabIndex = 1;
            // 
            // txt_status
            // 
            txt_status.AutoSize = true;
            txt_status.Dock = DockStyle.Fill;
            txt_status.Font = new Font("微軟正黑體", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 136);
            txt_status.ForeColor = Color.Red;
            txt_status.Location = new Point(290, 0);
            txt_status.Name = "txt_status";
            txt_status.Size = new Size(47, 30);
            txt_status.TabIndex = 3;
            txt_status.Text = "熱賣中";
            txt_status.TextAlign = ContentAlignment.MiddleRight;
            // 
            // txt_row
            // 
            txt_row.AutoSize = true;
            txt_row.Dock = DockStyle.Fill;
            txt_row.Font = new Font("微軟正黑體", 12F, FontStyle.Bold, GraphicsUnit.Point, 136);
            txt_row.ForeColor = SystemColors.Desktop;
            txt_row.Location = new Point(3, 0);
            txt_row.Name = "txt_row";
            txt_row.Size = new Size(42, 30);
            txt_row.TabIndex = 2;
            txt_row.Text = "排數";
            txt_row.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // flp_seatsInRow
            // 
            flp_seatsInRow.AutoScroll = true;
            flp_seatsInRow.Dock = DockStyle.Fill;
            flp_seatsInRow.Location = new Point(51, 3);
            flp_seatsInRow.Name = "flp_seatsInRow";
            flp_seatsInRow.Size = new Size(233, 24);
            flp_seatsInRow.TabIndex = 4;
            flp_seatsInRow.WrapContents = false;
            // 
            // uc_seatRows
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(tableLayoutPanel1);
            Name = "uc_seatRows";
            Size = new Size(340, 30);
            tableLayoutPanel1.ResumeLayout(false);
            tableLayoutPanel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tableLayoutPanel1;
        private Label txt_row;
        private Label txt_status;
        private FlowLayoutPanel flp_seatsInRow;
    }
}
