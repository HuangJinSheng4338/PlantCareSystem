﻿﻿﻿﻿﻿﻿﻿﻿namespace PlantCareSystem
{
    partial class FormIndex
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
            panel1 = new Panel();
            panel4 = new Panel();
            remindNum = new Label();
            label3 = new Label();
            panel3 = new Panel();
            maintainNum = new Label();
            label2 = new Label();
            panel2 = new Panel();
            plantNum = new Label();
            label1 = new Label();
            label7 = new Label();
            HelloLabel = new Label();
            panel1.SuspendLayout();
            panel4.SuspendLayout();
            panel3.SuspendLayout();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(244, 249, 247);
            panel1.Controls.Add(panel4);
            panel1.Controls.Add(panel3);
            panel1.Controls.Add(panel2);
            panel1.Controls.Add(label7);
            panel1.Controls.Add(HelloLabel);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(1310, 796);
            panel1.TabIndex = 0;
            // 
            // panel4
            // 
            panel4.BackColor = Color.White;
            panel4.Controls.Add(remindNum);
            panel4.Controls.Add(label3);
            panel4.Location = new Point(871, 255);
            panel4.Name = "panel4";
            panel4.Size = new Size(272, 252);
            panel4.TabIndex = 17;
            // 
            // remindNum
            // 
            remindNum.Font = new Font("Microsoft YaHei UI", 42F, FontStyle.Bold, GraphicsUnit.Point, 134);
            remindNum.ForeColor = Color.FromArgb(22, 160, 133);
            remindNum.Location = new Point(3, 89);
            remindNum.Name = "remindNum";
            remindNum.Size = new Size(268, 110);
            remindNum.TabIndex = 13;
            remindNum.Text = "0";
            remindNum.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Microsoft YaHei UI", 16F, FontStyle.Regular, GraphicsUnit.Point, 134);
            label3.ForeColor = Color.FromArgb(44, 62, 80);
            label3.Location = new Point(29, 33);
            label3.Name = "label3";
            label3.Size = new Size(210, 41);
            label3.TabIndex = 10;
            label3.Text = "未提醒养护数";
            // 
            // panel3
            // 
            panel3.BackColor = Color.White;
            panel3.Controls.Add(maintainNum);
            panel3.Controls.Add(label2);
            panel3.Location = new Point(512, 258);
            panel3.Name = "panel3";
            panel3.Size = new Size(280, 249);
            panel3.TabIndex = 16;
            // 
            // maintainNum
            // 
            maintainNum.Font = new Font("Microsoft YaHei UI", 42F, FontStyle.Bold, GraphicsUnit.Point, 134);
            maintainNum.ForeColor = Color.FromArgb(22, 160, 133);
            maintainNum.Location = new Point(3, 86);
            maintainNum.Name = "maintainNum";
            maintainNum.Size = new Size(274, 110);
            maintainNum.TabIndex = 12;
            maintainNum.Text = "0";
            maintainNum.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Microsoft YaHei UI", 16F, FontStyle.Regular, GraphicsUnit.Point, 134);
            label2.ForeColor = Color.FromArgb(44, 62, 80);
            label2.Location = new Point(63, 30);
            label2.Name = "label2";
            label2.Size = new Size(146, 41);
            label2.TabIndex = 9;
            label2.Text = "养护次数";
            // 
            // panel2
            // 
            panel2.BackColor = Color.White;
            panel2.Controls.Add(plantNum);
            panel2.Controls.Add(label1);
            panel2.Location = new Point(146, 255);
            panel2.Name = "panel2";
            panel2.Size = new Size(290, 252);
            panel2.TabIndex = 15;
            // 
            // plantNum
            // 
            plantNum.Font = new Font("Microsoft YaHei UI", 42F, FontStyle.Bold, GraphicsUnit.Point, 134);
            plantNum.ForeColor = Color.FromArgb(22, 160, 133);
            plantNum.Location = new Point(3, 83);
            plantNum.Name = "plantNum";
            plantNum.Size = new Size(284, 110);
            plantNum.TabIndex = 11;
            plantNum.Text = "0";
            plantNum.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Microsoft YaHei UI", 16F, FontStyle.Regular, GraphicsUnit.Point, 134);
            label1.ForeColor = Color.FromArgb(44, 62, 80);
            label1.Location = new Point(43, 27);
            label1.Name = "label1";
            label1.Size = new Size(178, 41);
            label1.TabIndex = 8;
            label1.Text = "我的盆栽数";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Microsoft YaHei UI", 16F, FontStyle.Regular, GraphicsUnit.Point, 134);
            label7.ForeColor = Color.FromArgb(127, 140, 141);
            label7.Location = new Point(27, 107);
            label7.Name = "label7";
            label7.Size = new Size(402, 41);
            label7.TabIndex = 14;
            label7.Text = "欢迎登录盆栽养护管理系统";
            // 
            // HelloLabel
            // 
            HelloLabel.AutoSize = true;
            HelloLabel.Font = new Font("Microsoft YaHei UI", 22F, FontStyle.Bold, GraphicsUnit.Point, 134);
            HelloLabel.ForeColor = Color.FromArgb(22, 160, 133);
            HelloLabel.Location = new Point(27, 30);
            HelloLabel.Name = "HelloLabel";
            HelloLabel.Size = new Size(289, 57);
            HelloLabel.TabIndex = 7;
            HelloLabel.Text = "你好，用户！";
            // 
            // FormIndex
            // 
            AutoScaleDimensions = new SizeF(11F, 24F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1310, 796);
            Controls.Add(panel1);
            Name = "FormIndex";
            Text = "FormIndex";
            Load += FormIndex_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel4.ResumeLayout(false);
            panel4.PerformLayout();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Panel panel4;
        private Label remindNum;
        private Label label3;
        private Panel panel3;
        private Label maintainNum;
        private Label label2;
        private Panel panel2;
        private Label plantNum;
        private Label label1;
        private Label label7;
        private Label HelloLabel;
    }
}