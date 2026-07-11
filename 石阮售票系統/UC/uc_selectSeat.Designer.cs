namespace 石阮售票系統.UC
{
    partial class uc_selectSeat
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
            rbtn_selAuto = new RadioButton();
            rbtn_selManual = new RadioButton();
            flp_mainContainer = new FlowLayoutPanel();
            pbox_field = new PictureBox();
            cbox_sessions = new ComboBox();
            btn_previousPage = new Button();
            ((System.ComponentModel.ISupportInitialize)pbox_field).BeginInit();
            SuspendLayout();
            // 
            // rbtn_selAuto
            // 
            rbtn_selAuto.AutoSize = true;
            rbtn_selAuto.Font = new Font("微軟正黑體", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 136);
            rbtn_selAuto.ForeColor = SystemColors.ActiveCaptionText;
            rbtn_selAuto.Location = new Point(687, 8);
            rbtn_selAuto.Name = "rbtn_selAuto";
            rbtn_selAuto.Size = new Size(114, 30);
            rbtn_selAuto.TabIndex = 0;
            rbtn_selAuto.TabStop = true;
            rbtn_selAuto.Text = "電腦配位";
            rbtn_selAuto.UseVisualStyleBackColor = true;
            // 
            // rbtn_selManual
            // 
            rbtn_selManual.AutoSize = true;
            rbtn_selManual.Font = new Font("微軟正黑體", 15.75F, FontStyle.Bold);
            rbtn_selManual.ForeColor = SystemColors.ActiveCaptionText;
            rbtn_selManual.Location = new Point(919, 8);
            rbtn_selManual.Name = "rbtn_selManual";
            rbtn_selManual.Size = new Size(114, 30);
            rbtn_selManual.TabIndex = 1;
            rbtn_selManual.TabStop = true;
            rbtn_selManual.Text = "自行選位";
            rbtn_selManual.UseVisualStyleBackColor = true;
            // 
            // flp_mainContainer
            // 
            flp_mainContainer.Location = new Point(687, 43);
            flp_mainContainer.Name = "flp_mainContainer";
            flp_mainContainer.Size = new Size(346, 548);
            flp_mainContainer.TabIndex = 2;
            // 
            // pbox_field
            // 
            pbox_field.Location = new Point(201, 52);
            pbox_field.Name = "pbox_field";
            pbox_field.Size = new Size(480, 539);
            pbox_field.TabIndex = 3;
            pbox_field.TabStop = false;
            // 
            // cbox_sessions
            // 
            cbox_sessions.Font = new Font("微軟正黑體", 15.75F, FontStyle.Bold);
            cbox_sessions.FormattingEnabled = true;
            cbox_sessions.Location = new Point(201, 12);
            cbox_sessions.Name = "cbox_sessions";
            cbox_sessions.Size = new Size(480, 34);
            cbox_sessions.TabIndex = 5;
            cbox_sessions.SelectedIndexChanged += cbox_sessions_SelectedIndexChanged;
            // 
            // btn_previousPage
            // 
            btn_previousPage.Font = new Font("微軟正黑體", 24F, FontStyle.Bold, GraphicsUnit.Point, 136);
            btn_previousPage.ForeColor = SystemColors.ControlText;
            btn_previousPage.Location = new Point(0, 0);
            btn_previousPage.Name = "btn_previousPage";
            btn_previousPage.Size = new Size(93, 46);
            btn_previousPage.TabIndex = 2;
            btn_previousPage.Text = "返回";
            btn_previousPage.UseVisualStyleBackColor = true;
            btn_previousPage.Click += btn_previousPage_Click;
            // 
            // uc_selectSeat
            // 
            AutoScaleDimensions = new SizeF(10F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoScroll = true;
            AutoValidate = AutoValidate.EnablePreventFocusChange;
            BackColor = SystemColors.GradientInactiveCaption;
            Controls.Add(btn_previousPage);
            Controls.Add(cbox_sessions);
            Controls.Add(pbox_field);
            Controls.Add(flp_mainContainer);
            Controls.Add(rbtn_selManual);
            Controls.Add(rbtn_selAuto);
            Font = new Font("微軟正黑體", 12F);
            ForeColor = SystemColors.GradientActiveCaption;
            Margin = new Padding(4);
            Name = "uc_selectSeat";
            Size = new Size(1264, 591);
            Load += uc_selectSeat_Load;
            ((System.ComponentModel.ISupportInitialize)pbox_field).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private RadioButton rbtn_selAuto;
        private RadioButton rbtn_selManual;
        private FlowLayoutPanel flp_mainContainer;
        private PictureBox pbox_field;
        private ComboBox cbox_sessions;
        private Button btn_previousPage;
    }
}
