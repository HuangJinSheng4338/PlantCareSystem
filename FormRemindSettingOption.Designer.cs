﻿﻿﻿﻿﻿﻿﻿﻿namespace PlantCareSystem
{
    partial class FormRemindSettingOption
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormRemindSettingOption));
            label4 = new Label();
            remindTypeBox = new ComboBox();
            label3 = new Label();
            plantIdBox = new ComboBox();
            label2 = new Label();
            titleLabel = new Label();
            recordOptionBtn = new Button();
            dtpTargetRemindTime = new DateTimePicker();
            dtpTargetRemindTime2 = new DateTimePicker();
            SuspendLayout();
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Microsoft YaHei UI", 15F, FontStyle.Regular, GraphicsUnit.Point, 134);
            label4.ForeColor = Color.FromArgb(44, 62, 80);
            label4.Location = new Point(18, 300);
            label4.Name = "label4";
            label4.Size = new Size(137, 39);
            label4.TabIndex = 18;
            label4.Text = "提醒时间";
            // 
            // remindTypeBox
            // 
            remindTypeBox.BackColor = Color.White;
            remindTypeBox.FlatStyle = FlatStyle.Flat;
            remindTypeBox.Font = new Font("Microsoft YaHei UI", 16F, FontStyle.Regular, GraphicsUnit.Point, 134);
            remindTypeBox.FormattingEnabled = true;
            remindTypeBox.Items.AddRange(new object[] { "浇水", "施肥", "修剪", "换盆" });
            remindTypeBox.Location = new Point(667, 157);
            remindTypeBox.Name = "remindTypeBox";
            remindTypeBox.Size = new Size(268, 49);
            remindTypeBox.TabIndex = 17;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Microsoft YaHei UI", 15F, FontStyle.Regular, GraphicsUnit.Point, 134);
            label3.ForeColor = Color.FromArgb(44, 62, 80);
            label3.Location = new Point(524, 162);
            label3.Name = "label3";
            label3.Size = new Size(137, 39);
            label3.TabIndex = 16;
            label3.Text = "养护类型";
            // 
            // plantIdBox
            // 
            plantIdBox.BackColor = Color.White;
            plantIdBox.FlatStyle = FlatStyle.Flat;
            plantIdBox.Font = new Font("Microsoft YaHei UI", 16F, FontStyle.Regular, GraphicsUnit.Point, 134);
            plantIdBox.FormattingEnabled = true;
            plantIdBox.Location = new Point(161, 157);
            plantIdBox.Name = "plantIdBox";
            plantIdBox.Size = new Size(268, 49);
            plantIdBox.TabIndex = 15;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Microsoft YaHei UI", 15F, FontStyle.Regular, GraphicsUnit.Point, 134);
            label2.ForeColor = Color.FromArgb(44, 62, 80);
            label2.Location = new Point(78, 162);
            label2.Name = "label2";
            label2.Size = new Size(77, 39);
            label2.TabIndex = 14;
            label2.Text = "盆栽";
            // 
            // titleLabel
            // 
            titleLabel.AutoSize = true;
            titleLabel.Font = new Font("华文彩云", 25.9999981F, FontStyle.Regular, GraphicsUnit.Point, 134);
            titleLabel.ForeColor = Color.FromArgb(22, 160, 133);
            titleLabel.Location = new Point(377, 38);
            titleLabel.Name = "titleLabel";
            titleLabel.Size = new Size(231, 54);
            titleLabel.TabIndex = 13;
            titleLabel.Text = "新增提醒";
            // 
            // recordOptionBtn
            // 
            recordOptionBtn.BackColor = Color.FromArgb(26, 188, 156);
            recordOptionBtn.Cursor = Cursors.Hand;
            recordOptionBtn.FlatAppearance.BorderSize = 0;
            recordOptionBtn.FlatAppearance.MouseDownBackColor = Color.FromArgb(17, 140, 116);
            recordOptionBtn.FlatAppearance.MouseOverBackColor = Color.FromArgb(22, 160, 133);
            recordOptionBtn.FlatStyle = FlatStyle.Flat;
            recordOptionBtn.Font = new Font("Microsoft YaHei UI", 16F, FontStyle.Bold, GraphicsUnit.Point, 134);
            recordOptionBtn.ForeColor = Color.White;
            recordOptionBtn.Location = new Point(721, 455);
            recordOptionBtn.Name = "recordOptionBtn";
            recordOptionBtn.Size = new Size(205, 75);
            recordOptionBtn.TabIndex = 20;
            recordOptionBtn.Text = "确定提交";
            recordOptionBtn.UseVisualStyleBackColor = false;
            recordOptionBtn.Click += recordOptionBtn_Click;
            // 
            // dtpTargetRemindTime
            // 
            dtpTargetRemindTime.BackColor = Color.White;
            dtpTargetRemindTime.CalendarFont = new Font("Microsoft YaHei UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 134);
            dtpTargetRemindTime.CustomFormat = "\"yyyy-MM-dd HH:mm\"";
            dtpTargetRemindTime.Font = new Font("Microsoft YaHei UI", 16F, FontStyle.Regular, GraphicsUnit.Point, 134);
            dtpTargetRemindTime.Format = DateTimePickerFormat.Short;
            dtpTargetRemindTime.Location = new Point(161, 292);
            dtpTargetRemindTime.Name = "dtpTargetRemindTime";
            dtpTargetRemindTime.Size = new Size(252, 48);
            dtpTargetRemindTime.TabIndex = 21;
            // 
            // dtpTargetRemindTime2
            // 
            dtpTargetRemindTime2.BackColor = Color.White;
            dtpTargetRemindTime2.CalendarFont = new Font("Microsoft YaHei UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 134);
            dtpTargetRemindTime2.CustomFormat = "\"HH:mm:ss\"";
            dtpTargetRemindTime2.Font = new Font("Microsoft YaHei UI", 16F, FontStyle.Regular, GraphicsUnit.Point, 134);
            dtpTargetRemindTime2.Format = DateTimePickerFormat.Custom;
            dtpTargetRemindTime2.Location = new Point(409, 292);
            dtpTargetRemindTime2.Name = "dtpTargetRemindTime2";
            dtpTargetRemindTime2.ShowUpDown = true;
            dtpTargetRemindTime2.Size = new Size(252, 48);
            dtpTargetRemindTime2.TabIndex = 22;
            // 
            // FormRemindSettingOption
            // 
            AutoScaleDimensions = new SizeF(11F, 24F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(244, 249, 247);
            ClientSize = new Size(989, 574);
            Controls.Add(dtpTargetRemindTime2);
            Controls.Add(dtpTargetRemindTime);
            Controls.Add(recordOptionBtn);
            Controls.Add(label4);
            Controls.Add(remindTypeBox);
            Controls.Add(label3);
            Controls.Add(plantIdBox);
            Controls.Add(label2);
            Controls.Add(titleLabel);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormRemindSettingOption";
            Text = "提醒设置操作";
            Load += FormReminSettingOption_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label label4;
        private ComboBox remindTypeBox;
        private Label label3;
        private ComboBox plantIdBox;
        private Label label2;
        private Label titleLabel;
        private Button recordOptionBtn;
        private DateTimePicker dtpTargetRemindTime;
        private DateTimePicker dtpTargetRemindTime2;
    }
}