﻿﻿﻿﻿﻿﻿﻿﻿namespace PlantCareSystem
{
    partial class FormLogin
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormLogin));
            usernameBox = new TextBox();
            passwordBox = new TextBox();
            loginBtn = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            toRegisterFormBtn = new Button();
            label4 = new Label();
            captchaTextBox = new TextBox();
            againLinkLabel = new LinkLabel();
            label5 = new Label();
            captchaBox = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)captchaBox).BeginInit();
            SuspendLayout();
            // 
            // usernameBox
            // 
            usernameBox.BorderStyle = BorderStyle.FixedSingle;
            usernameBox.Font = new Font("Microsoft YaHei UI", 16F, FontStyle.Regular, GraphicsUnit.Point, 134);
            usernameBox.Location = new Point(334, 233);
            usernameBox.Name = "usernameBox";
            usernameBox.Size = new Size(424, 48);
            usernameBox.TabIndex = 0;
            // 
            // passwordBox
            // 
            passwordBox.BorderStyle = BorderStyle.FixedSingle;
            passwordBox.Font = new Font("Microsoft YaHei UI", 16F, FontStyle.Regular, GraphicsUnit.Point, 134);
            passwordBox.Location = new Point(334, 323);
            passwordBox.Name = "passwordBox";
            passwordBox.PasswordChar = '*';
            passwordBox.Size = new Size(424, 48);
            passwordBox.TabIndex = 1;
            // 
            // loginBtn
            // 
            loginBtn.BackColor = Color.FromArgb(26, 188, 156);
            loginBtn.Cursor = Cursors.Hand;
            loginBtn.FlatAppearance.BorderSize = 0;
            loginBtn.FlatAppearance.MouseDownBackColor = Color.FromArgb(17, 140, 116);
            loginBtn.FlatAppearance.MouseOverBackColor = Color.FromArgb(22, 160, 133);
            loginBtn.FlatStyle = FlatStyle.Flat;
            loginBtn.Font = new Font("Microsoft YaHei UI", 14F, FontStyle.Bold, GraphicsUnit.Point, 134);
            loginBtn.ForeColor = Color.White;
            loginBtn.Location = new Point(788, 609);
            loginBtn.Name = "loginBtn";
            loginBtn.Size = new Size(156, 65);
            loginBtn.TabIndex = 2;
            loginBtn.Text = "登录";
            loginBtn.UseVisualStyleBackColor = false;
            loginBtn.Click += loginBtn_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("华文彩云", 41.9999962F, FontStyle.Regular, GraphicsUnit.Point, 134);
            label1.ForeColor = Color.FromArgb(22, 160, 133);
            label1.Location = new Point(324, 55);
            label1.Name = "label1";
            label1.Size = new Size(373, 87);
            label1.TabIndex = 3;
            label1.Text = "欢迎登录";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Microsoft YaHei UI", 16F, FontStyle.Regular, GraphicsUnit.Point, 134);
            label2.ForeColor = Color.FromArgb(44, 62, 80);
            label2.Location = new Point(182, 236);
            label2.Name = "label2";
            label2.Size = new Size(146, 41);
            label2.TabIndex = 4;
            label2.Text = "用户名：";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Microsoft YaHei UI", 16F, FontStyle.Regular, GraphicsUnit.Point, 134);
            label3.ForeColor = Color.FromArgb(44, 62, 80);
            label3.Location = new Point(182, 326);
            label3.Name = "label3";
            label3.Size = new Size(150, 41);
            label3.TabIndex = 5;
            label3.Text = "密    码：";
            // 
            // toRegisterFormBtn
            // 
            toRegisterFormBtn.BackColor = Color.White;
            toRegisterFormBtn.Cursor = Cursors.Hand;
            toRegisterFormBtn.FlatAppearance.BorderColor = Color.FromArgb(26, 188, 156);
            toRegisterFormBtn.FlatAppearance.MouseDownBackColor = Color.FromArgb(232, 248, 245);
            toRegisterFormBtn.FlatAppearance.MouseOverBackColor = Color.FromArgb(232, 248, 245);
            toRegisterFormBtn.FlatStyle = FlatStyle.Flat;
            toRegisterFormBtn.Font = new Font("Microsoft YaHei UI", 14F, FontStyle.Bold, GraphicsUnit.Point, 134);
            toRegisterFormBtn.ForeColor = Color.FromArgb(22, 160, 133);
            toRegisterFormBtn.Location = new Point(586, 609);
            toRegisterFormBtn.Name = "toRegisterFormBtn";
            toRegisterFormBtn.Size = new Size(156, 65);
            toRegisterFormBtn.TabIndex = 6;
            toRegisterFormBtn.Text = "前往注册";
            toRegisterFormBtn.UseVisualStyleBackColor = false;
            toRegisterFormBtn.Click += toRegisterFormBtn_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Microsoft YaHei UI", 16F, FontStyle.Regular, GraphicsUnit.Point, 134);
            label4.ForeColor = Color.FromArgb(44, 62, 80);
            label4.Location = new Point(182, 442);
            label4.Name = "label4";
            label4.Size = new Size(146, 41);
            label4.TabIndex = 8;
            label4.Text = "验证码：";
            // 
            // captchaTextBox
            // 
            captchaTextBox.BorderStyle = BorderStyle.FixedSingle;
            captchaTextBox.Font = new Font("Microsoft YaHei UI", 16F, FontStyle.Regular, GraphicsUnit.Point, 134);
            captchaTextBox.Location = new Point(334, 439);
            captchaTextBox.MaxLength = 4;
            captchaTextBox.Name = "captchaTextBox";
            captchaTextBox.Size = new Size(198, 48);
            captchaTextBox.TabIndex = 7;
            // 
            // againLinkLabel
            // 
            againLinkLabel.ActiveLinkColor = Color.FromArgb(17, 140, 116);
            againLinkLabel.AutoSize = true;
            againLinkLabel.LinkColor = Color.FromArgb(26, 188, 156);
            againLinkLabel.VisitedLinkColor = Color.FromArgb(26, 188, 156);
            againLinkLabel.Location = new Point(656, 508);
            againLinkLabel.Name = "againLinkLabel";
            againLinkLabel.Size = new Size(64, 24);
            againLinkLabel.TabIndex = 9;
            againLinkLabel.TabStop = true;
            againLinkLabel.Text = "换一张";
            againLinkLabel.LinkClicked += againLinkLabel_LinkClicked;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.ForeColor = Color.FromArgb(127, 140, 141);
            label5.Location = new Point(586, 508);
            label5.Name = "label5";
            label5.Size = new Size(82, 24);
            label5.TabIndex = 10;
            label5.Text = "看不清？";
            // 
            // captchaBox
            // 
            captchaBox.BackColor = Color.White;
            captchaBox.BorderStyle = BorderStyle.FixedSingle;
            captchaBox.Location = new Point(550, 399);
            captchaBox.Name = "captchaBox";
            captchaBox.Size = new Size(208, 100);
            captchaBox.SizeMode = PictureBoxSizeMode.AutoSize;
            captchaBox.TabIndex = 11;
            captchaBox.TabStop = false;
            // 
            // FormLogin
            // 
            AutoScaleDimensions = new SizeF(11F, 24F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(244, 249, 247);
            ClientSize = new Size(1007, 727);
            Controls.Add(captchaBox);
            Controls.Add(againLinkLabel);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(captchaTextBox);
            Controls.Add(toRegisterFormBtn);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(loginBtn);
            Controls.Add(passwordBox);
            Controls.Add(usernameBox);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            Name = "FormLogin";
            StartPosition = FormStartPosition.CenterParent;
            Text = "盆栽养护管理系统";
            Load += FormLogin_Load;
            ((System.ComponentModel.ISupportInitialize)captchaBox).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox usernameBox;
        private TextBox passwordBox;
        private Button loginBtn;
        private Label label1;
        private Label label2;
        private Label label3;
        private Button toRegisterFormBtn;
        private Label label4;
        private TextBox captchaTextBox;
        private LinkLabel againLinkLabel;
        private Label label5;
        private PictureBox captchaBox;
    }
}
