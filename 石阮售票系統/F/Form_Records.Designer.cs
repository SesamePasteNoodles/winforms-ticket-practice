namespace 石阮售票系統.F
{
    partial class Form_Records
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            panelTop = new Panel();
            txt_title = new Label();
            btn_switch = new Button();
            panelBottom = new Panel();
            panelHistory = new Panel();
            flp_history = new FlowLayoutPanel();
            panelTickets = new Panel();
            panelTop.SuspendLayout();
            panelHistory.SuspendLayout();
            SuspendLayout();
            // 
            // panelTop
            // 
            panelTop.Controls.Add(txt_title);
            panelTop.Controls.Add(btn_switch);
            panelTop.Dock = DockStyle.Top;
            panelTop.Location = new Point(0, 0);
            panelTop.Name = "panelTop";
            panelTop.Size = new Size(1264, 68);
            panelTop.TabIndex = 0;
            // 
            // txt_title
            // 
            txt_title.AutoSize = true;
            txt_title.Font = new Font("微軟正黑體", 26.25F, FontStyle.Bold, GraphicsUnit.Point, 136);
            txt_title.ForeColor = Color.FromArgb(0, 192, 0);
            txt_title.Location = new Point(555, 10);
            txt_title.Name = "txt_title";
            txt_title.Size = new Size(160, 45);
            txt_title.TabIndex = 1;
            txt_title.Text = "訂購紀錄";
            // 
            // btn_switch
            // 
            btn_switch.BackColor = SystemColors.MenuHighlight;
            btn_switch.Font = new Font("微軟正黑體", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 136);
            btn_switch.ForeColor = SystemColors.Info;
            btn_switch.Location = new Point(1137, 12);
            btn_switch.Name = "btn_switch";
            btn_switch.Size = new Size(115, 43);
            btn_switch.TabIndex = 0;
            btn_switch.Text = "我的票券";
            btn_switch.UseVisualStyleBackColor = false;
            btn_switch.Click += btn_switch_Click;
            // 
            // panelBottom
            // 
            panelBottom.Dock = DockStyle.Bottom;
            panelBottom.Location = new Point(0, 613);
            panelBottom.Name = "panelBottom";
            panelBottom.Size = new Size(1264, 68);
            panelBottom.TabIndex = 1;
            // 
            // panelHistory
            // 
            panelHistory.Controls.Add(flp_history);
            panelHistory.Dock = DockStyle.Fill;
            panelHistory.Location = new Point(0, 68);
            panelHistory.Name = "panelHistory";
            panelHistory.Size = new Size(1264, 545);
            panelHistory.TabIndex = 2;
            // 
            // flp_history
            // 
            flp_history.AutoScroll = true;
            flp_history.Dock = DockStyle.Fill;
            flp_history.Location = new Point(0, 0);
            flp_history.Name = "flp_history";
            flp_history.Size = new Size(1264, 545);
            flp_history.TabIndex = 0;
            // 
            // panelTickets
            // 
            panelTickets.AutoScroll = true;
            panelTickets.Dock = DockStyle.Fill;
            panelTickets.Location = new Point(0, 68);
            panelTickets.Name = "panelTickets";
            panelTickets.Size = new Size(1264, 545);
            panelTickets.TabIndex = 3;
            // 
            // Form_Records
            // 
            AutoScaleDimensions = new SizeF(10F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.GradientInactiveCaption;
            ClientSize = new Size(1264, 681);
            Controls.Add(panelTickets);
            Controls.Add(panelHistory);
            Controls.Add(panelBottom);
            Controls.Add(panelTop);
            Font = new Font("微軟正黑體", 12F);
            Margin = new Padding(4);
            Name = "Form_Records";
            Text = "石阮售票系統：紀錄";
            Load += Form_Records_Load;
            panelTop.ResumeLayout(false);
            panelTop.PerformLayout();
            panelHistory.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel panelTop;
        private Panel panelBottom;
        private Label txt_title;
        private Button btn_switch;
        private Panel panelHistory;
        private Panel panelTickets;
        private FlowLayoutPanel flp_history;
    }
}