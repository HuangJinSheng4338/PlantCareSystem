﻿﻿﻿﻿﻿﻿﻿﻿namespace PlantCareSystem
{
    partial class FormRemindAlert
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormRemindAlert));
            lblMsg = new Label();
            btnConfirm = new Button();
            SuspendLayout();
            // 
            // lblMsg
            // 
            lblMsg.Font = new Font("Microsoft YaHei UI", 14F, FontStyle.Bold, GraphicsUnit.Point, 134);
            lblMsg.ForeColor = Color.FromArgb(22, 160, 133);
            lblMsg.Location = new Point(12, 9);
            lblMsg.Name = "lblMsg";
            lblMsg.Size = new Size(471, 238);
            lblMsg.TabIndex = 0;
            lblMsg.Text = "盆栽：{plantName}提醒类型：{remindType}，该养护啦！";
            lblMsg.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnConfirm
            // 
            btnConfirm.BackColor = Color.FromArgb(26, 188, 156);
            btnConfirm.Cursor = Cursors.Hand;
            btnConfirm.FlatAppearance.BorderSize = 0;
            btnConfirm.FlatAppearance.MouseDownBackColor = Color.FromArgb(17, 140, 116);
            btnConfirm.FlatAppearance.MouseOverBackColor = Color.FromArgb(22, 160, 133);
            btnConfirm.FlatStyle = FlatStyle.Flat;
            btnConfirm.ForeColor = Color.White;
            btnConfirm.Location = new Point(176, 260);
            btnConfirm.Name = "btnConfirm";
            btnConfirm.Size = new Size(138, 57);
            btnConfirm.TabIndex = 1;
            btnConfirm.Text = "知道了";
            btnConfirm.UseVisualStyleBackColor = false;
            btnConfirm.Click += btnConfirm_Click;
            // 
            // FormRemindAlert
            // 
            AutoScaleDimensions = new SizeF(17F, 36F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(244, 249, 247);
            ClientSize = new Size(495, 347);
            Controls.Add(btnConfirm);
            Controls.Add(lblMsg);
            Font = new Font("Microsoft YaHei UI", 14F, FontStyle.Regular, GraphicsUnit.Point, 134);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Margin = new Padding(5, 4, 5, 4);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormRemindAlert";
            Text = "养护提醒";
            FormClosed += FormRemindAlert_FormClosed;
            Load += FormRemindAlert_Load;
            ResumeLayout(false);
        }

        #endregion

        private Label lblMsg;
        private Button btnConfirm;
    }
}