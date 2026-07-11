namespace 石阮售票系統.UC
{
    partial class uc_seatGroupHeader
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
            txt_group = new Label();
            lbl_bulletin = new Label();
            tableLayoutPanel1.SuspendLayout();
            SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 2;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 18.181818F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 81.8181839F));
            tableLayoutPanel1.Controls.Add(txt_group, 1, 0);
            tableLayoutPanel1.Controls.Add(lbl_bulletin, 0, 0);
            tableLayoutPanel1.Dock = DockStyle.Fill;
            tableLayoutPanel1.Location = new Point(0, 0);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 1;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.Size = new Size(340, 40);
            tableLayoutPanel1.TabIndex = 0;
            // 
            // txt_group
            // 
            txt_group.AutoSize = true;
            txt_group.Dock = DockStyle.Fill;
            txt_group.Font = new Font("微軟正黑體", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 136);
            txt_group.ForeColor = SystemColors.Desktop;
            txt_group.Location = new Point(64, 0);
            txt_group.Name = "txt_group";
            txt_group.Size = new Size(273, 40);
            txt_group.TabIndex = 1;
            txt_group.Text = "區域";
            txt_group.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lbl_bulletin
            // 
            lbl_bulletin.AutoSize = true;
            lbl_bulletin.Dock = DockStyle.Fill;
            lbl_bulletin.Font = new Font("Microsoft JhengHei UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 136);
            lbl_bulletin.ForeColor = SystemColors.HotTrack;
            lbl_bulletin.Location = new Point(3, 0);
            lbl_bulletin.Name = "lbl_bulletin";
            lbl_bulletin.Size = new Size(55, 40);
            lbl_bulletin.TabIndex = 0;
            lbl_bulletin.Text = "●";
            lbl_bulletin.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // uc_seatGroupHeader
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.AppWorkspace;
            Controls.Add(tableLayoutPanel1);
            Name = "uc_seatGroupHeader";
            Size = new Size(340, 40);
            Load += uc_seatGroupHeader_Load;
            tableLayoutPanel1.ResumeLayout(false);
            tableLayoutPanel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tableLayoutPanel1;
        private Label lbl_bulletin;
        private Label txt_group;
    }
}
