﻿﻿﻿﻿﻿﻿﻿﻿﻿namespace PlantCareSystem
{
    partial class FormMain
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
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormMain));
            panelSideBar = new Panel();
            remindSettingBtn = new Button();
            careRecordBtn = new Button();
            myPlantBtn = new Button();
            indexBtn = new Button();
            panel1 = new Panel();
            label1 = new Label();
            panelTopBar = new Panel();
            panel2 = new Panel();
            loginOutBtn = new Button();
            pictureBox1 = new PictureBox();
            usernameLabel = new Label();
            titleLabel = new Label();
            panelMainBar = new Panel();
            timerRemind = new System.Windows.Forms.Timer(components);
            notifyIcon1 = new NotifyIcon(components);
            panelSideBar.SuspendLayout();
            panel1.SuspendLayout();
            panelTopBar.SuspendLayout();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // panelSideBar
            // 
            panelSideBar.BackColor = Color.FromArgb(38, 68, 58);
            panelSideBar.Controls.Add(remindSettingBtn);
            panelSideBar.Controls.Add(careRecordBtn);
            panelSideBar.Controls.Add(myPlantBtn);
            panelSideBar.Controls.Add(indexBtn);
            panelSideBar.Controls.Add(panel1);
            panelSideBar.Dock = DockStyle.Left;
            panelSideBar.Location = new Point(0, 0);
            panelSideBar.Name = "panelSideBar";
            panelSideBar.Size = new Size(319, 894);
            panelSideBar.TabIndex = 0;
            // 
            // remindSettingBtn
            // 
            remindSettingBtn.Dock = DockStyle.Top;
            remindSettingBtn.FlatAppearance.BorderSize = 0;
            remindSettingBtn.FlatAppearance.MouseDownBackColor = Color.FromArgb(29, 53, 45);
            remindSettingBtn.FlatAppearance.MouseOverBackColor = Color.FromArgb(47, 87, 74);
            remindSettingBtn.FlatStyle = FlatStyle.Flat;
            remindSettingBtn.Font = new Font("Microsoft YaHei UI", 16F, FontStyle.Regular, GraphicsUnit.Point, 134);
            remindSettingBtn.ForeColor = Color.White;
            remindSettingBtn.ImageAlign = ContentAlignment.MiddleLeft;
            remindSettingBtn.Location = new Point(0, 363);
            remindSettingBtn.Name = "remindSettingBtn";
            remindSettingBtn.Padding = new Padding(40, 0, 0, 0);
            remindSettingBtn.Size = new Size(319, 93);
            remindSettingBtn.TabIndex = 4;
            remindSettingBtn.Text = "  提醒设置";
            remindSettingBtn.TextAlign = ContentAlignment.MiddleLeft;
            remindSettingBtn.UseVisualStyleBackColor = true;
            remindSettingBtn.Click += remindSettingBtn_Click;
            // 
            // careRecordBtn
            // 
            careRecordBtn.Dock = DockStyle.Top;
            careRecordBtn.FlatAppearance.BorderSize = 0;
            careRecordBtn.FlatAppearance.MouseDownBackColor = Color.FromArgb(29, 53, 45);
            careRecordBtn.FlatAppearance.MouseOverBackColor = Color.FromArgb(47, 87, 74);
            careRecordBtn.FlatStyle = FlatStyle.Flat;
            careRecordBtn.Font = new Font("Microsoft YaHei UI", 16F, FontStyle.Regular, GraphicsUnit.Point, 134);
            careRecordBtn.ForeColor = Color.White;
            careRecordBtn.ImageAlign = ContentAlignment.MiddleLeft;
            careRecordBtn.Location = new Point(0, 270);
            careRecordBtn.Name = "careRecordBtn";
            careRecordBtn.Padding = new Padding(40, 0, 0, 0);
            careRecordBtn.Size = new Size(319, 93);
            careRecordBtn.TabIndex = 3;
            careRecordBtn.Text = "  养护记录";
            careRecordBtn.TextAlign = ContentAlignment.MiddleLeft;
            careRecordBtn.UseVisualStyleBackColor = true;
            careRecordBtn.Click += careRecordBtn_Click;
            // 
            // myPlantBtn
            // 
            myPlantBtn.Dock = DockStyle.Top;
            myPlantBtn.FlatAppearance.BorderSize = 0;
            myPlantBtn.FlatAppearance.MouseDownBackColor = Color.FromArgb(29, 53, 45);
            myPlantBtn.FlatAppearance.MouseOverBackColor = Color.FromArgb(47, 87, 74);
            myPlantBtn.FlatStyle = FlatStyle.Flat;
            myPlantBtn.Font = new Font("Microsoft YaHei UI", 16F, FontStyle.Regular, GraphicsUnit.Point, 134);
            myPlantBtn.ForeColor = Color.White;
            myPlantBtn.ImageAlign = ContentAlignment.MiddleLeft;
            myPlantBtn.Location = new Point(0, 177);
            myPlantBtn.Name = "myPlantBtn";
            myPlantBtn.Padding = new Padding(40, 0, 0, 0);
            myPlantBtn.Size = new Size(319, 93);
            myPlantBtn.TabIndex = 2;
            myPlantBtn.Text = "  我的盆栽";
            myPlantBtn.TextAlign = ContentAlignment.MiddleLeft;
            myPlantBtn.UseVisualStyleBackColor = true;
            myPlantBtn.Click += myPlantBtn_Click;
            // 
            // indexBtn
            // 
            indexBtn.Dock = DockStyle.Top;
            indexBtn.FlatAppearance.BorderSize = 0;
            indexBtn.FlatAppearance.MouseDownBackColor = Color.FromArgb(29, 53, 45);
            indexBtn.FlatAppearance.MouseOverBackColor = Color.FromArgb(47, 87, 74);
            indexBtn.FlatStyle = FlatStyle.Flat;
            indexBtn.Font = new Font("Microsoft YaHei UI", 16F, FontStyle.Regular, GraphicsUnit.Point, 134);
            indexBtn.ForeColor = Color.White;
            indexBtn.ImageAlign = ContentAlignment.MiddleLeft;
            indexBtn.Location = new Point(0, 84);
            indexBtn.Name = "indexBtn";
            indexBtn.Padding = new Padding(40, 0, 0, 0);
            indexBtn.Size = new Size(319, 93);
            indexBtn.TabIndex = 1;
            indexBtn.Text = "  首页";
            indexBtn.TextAlign = ContentAlignment.MiddleLeft;
            indexBtn.UseVisualStyleBackColor = true;
            indexBtn.Click += indexBtn_Click;
            // 
            // panel1
            // 
            panel1.Controls.Add(label1);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(319, 84);
            panel1.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("华文彩云", 15.9999981F, FontStyle.Regular, GraphicsUnit.Point, 134);
            label1.ForeColor = SystemColors.Window;
            label1.Location = new Point(24, 28);
            label1.Name = "label1";
            label1.Size = new Size(271, 33);
            label1.TabIndex = 0;
            label1.Text = "盆栽养护管理系统";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // panelTopBar
            // 
            panelTopBar.BackColor = Color.White;
            panelTopBar.BorderStyle = BorderStyle.FixedSingle;
            panelTopBar.Controls.Add(panel2);
            panelTopBar.Controls.Add(titleLabel);
            panelTopBar.Dock = DockStyle.Top;
            panelTopBar.Location = new Point(319, 0);
            panelTopBar.Name = "panelTopBar";
            panelTopBar.Size = new Size(1252, 84);
            panelTopBar.TabIndex = 1;
            // 
            // panel2
            // 
            panel2.Controls.Add(loginOutBtn);
            panel2.Controls.Add(pictureBox1);
            panel2.Controls.Add(usernameLabel);
            panel2.Dock = DockStyle.Right;
            panel2.Location = new Point(850, 0);
            panel2.Name = "panel2";
            panel2.Size = new Size(400, 82);
            panel2.TabIndex = 3;
            // 
            // loginOutBtn
            // 
            loginOutBtn.BackColor = Color.White;
            loginOutBtn.Cursor = Cursors.Hand;
            loginOutBtn.FlatAppearance.BorderColor = Color.FromArgb(224, 224, 224);
            loginOutBtn.FlatAppearance.MouseOverBackColor = Color.FromArgb(255, 245, 245);
            loginOutBtn.FlatStyle = FlatStyle.Flat;
            loginOutBtn.ForeColor = Color.OrangeRed;
            loginOutBtn.Location = new Point(294, 22);
            loginOutBtn.Name = "loginOutBtn";
            loginOutBtn.Size = new Size(95, 38);
            loginOutBtn.TabIndex = 4;
            loginOutBtn.Text = "退出登录";
            loginOutBtn.UseVisualStyleBackColor = false;
            loginOutBtn.Click += loginOutBtn_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.Location = new Point(222, 12);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(66, 62);
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // usernameLabel
            // 
            usernameLabel.AutoEllipsis = true;
            usernameLabel.Font = new Font("Microsoft YaHei UI", 16F, FontStyle.Regular, GraphicsUnit.Point, 134);
            usernameLabel.Location = new Point(26, 20);
            usernameLabel.Name = "usernameLabel";
            usernameLabel.Size = new Size(190, 52);
            usernameLabel.TabIndex = 1;
            usernameLabel.Text = "username";
            usernameLabel.TextAlign = ContentAlignment.TopRight;
            // 
            // titleLabel
            // 
            titleLabel.AutoEllipsis = true;
            titleLabel.Font = new Font("Microsoft YaHei UI", 16F, FontStyle.Regular, GraphicsUnit.Point, 134);
            titleLabel.Location = new Point(30, 22);
            titleLabel.Name = "titleLabel";
            titleLabel.Size = new Size(361, 52);
            titleLabel.TabIndex = 2;
            titleLabel.Text = "标题";
            // 
            // panelMainBar
            // 
            panelMainBar.BackColor = Color.FromArgb(244, 249, 247);
            panelMainBar.Dock = DockStyle.Fill;
            panelMainBar.Location = new Point(319, 84);
            panelMainBar.Name = "panelMainBar";
            panelMainBar.Size = new Size(1252, 810);
            panelMainBar.TabIndex = 2;
            // 
            // timerRemind
            // 
            timerRemind.Enabled = true;
            timerRemind.Interval = 500;
            timerRemind.Tick += timerRemind_Tick;
            // 
            // notifyIcon1
            // 
            notifyIcon1.Icon = (Icon)resources.GetObject("notifyIcon1.Icon");
            notifyIcon1.Text = "notifyIcon1";
            notifyIcon1.Visible = true;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(11F, 24F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1571, 894);
            Controls.Add(panelMainBar);
            Controls.Add(panelTopBar);
            Controls.Add(panelSideBar);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "FormMain";
            Text = "盆栽养护管理系统";
            Load += FormMain_Load;
            panelSideBar.ResumeLayout(false);
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panelTopBar.ResumeLayout(false);
            panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelSideBar;
        private Panel panelTopBar;
        private Panel panelMainBar;
        private Label usernameLabel;
        private PictureBox pictureBox1;
        private Label titleLabel;
        private Button indexBtn;
        private Panel panel1;
        private Button remindSettingBtn;
        private Button careRecordBtn;
        private Button myPlantBtn;
        private Panel panel2;
        private System.Windows.Forms.Timer timerRemind;
        private NotifyIcon notifyIcon1;
        private Button loginOutBtn;
        private Label label1;
    }
}