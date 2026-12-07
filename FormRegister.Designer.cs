﻿﻿﻿﻿﻿﻿﻿﻿namespace PlantCareSystem
{
    partial class FormRegister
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormRegister));
            againLinkLabel = new LinkLabel();
            label5 = new Label();
            label4 = new Label();
            captchaTextBox = new TextBox();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            passwordBox = new TextBox();
            usernameBox = new TextBox();
            label6 = new Label();
            againPasswordBox = new TextBox();
            registerBtn = new Button();
            captchaBox = new PictureBox();
            backLoginBtn = new Button();
            ((System.ComponentModel.ISupportInitialize)captchaBox).BeginInit();
            SuspendLayout();
            // 
            // againLinkLabel
            // 
            againLinkLabel.ActiveLinkColor = Color.FromArgb(17, 140, 116);
            againLinkLabel.AutoSize = true;
            againLinkLabel.LinkColor = Color.FromArgb(26, 188, 156);
            againLinkLabel.VisitedLinkColor = Color.FromArgb(26, 188, 156);
            againLinkLabel.Location = new Point(648, 532);
            againLinkLabel.Name = "againLinkLabel";
            againLinkLabel.Size = new Size(64, 24);
            againLinkLabel.TabIndex = 20;
            againLinkLabel.TabStop = true;
            againLinkLabel.Text = "换一张";
            againLinkLabel.LinkClicked += againLinkLabel_LinkClicked;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.ForeColor = Color.FromArgb(127, 140, 141);
            label5.Location = new Point(578, 532);
            label5.Name = "label5";
            label5.Size = new Size(82, 24);
            label5.TabIndex = 21;
            label5.Text = "看不清？";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Microsoft YaHei UI", 16F, FontStyle.Regular, GraphicsUnit.Point, 134);
            label4.ForeColor = Color.FromArgb(44, 62, 80);
            label4.Location = new Point(176, 472);
            label4.Name = "label4";
            label4.Size = new Size(146, 41);
            label4.TabIndex = 19;
            label4.Text = "验证码：";
            // 
            // captchaTextBox
            // 
            captchaTextBox.BorderStyle = BorderStyle.FixedSingle;
            captchaTextBox.Font = new Font("Microsoft YaHei UI", 16F, FontStyle.Regular, GraphicsUnit.Point, 134);
            captchaTextBox.Location = new Point(328, 469);
            captchaTextBox.Name = "captchaTextBox";
            captchaTextBox.Size = new Size(207, 48);
            captchaTextBox.TabIndex = 18;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Microsoft YaHei UI", 16F, FontStyle.Regular, GraphicsUnit.Point, 134);
            label3.ForeColor = Color.FromArgb(44, 62, 80);
            label3.Location = new Point(176, 299);
            label3.Name = "label3";
            label3.Size = new Size(150, 41);
            label3.TabIndex = 16;
            label3.Text = "密    码：";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Microsoft YaHei UI", 16F, FontStyle.Regular, GraphicsUnit.Point, 134);
            label2.ForeColor = Color.FromArgb(44, 62, 80);
            label2.Location = new Point(176, 223);
            label2.Name = "label2";
            label2.Size = new Size(146, 41);
            label2.TabIndex = 15;
            label2.Text = "用户名：";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("华文彩云", 41.9999962F, FontStyle.Regular, GraphicsUnit.Point, 134);
            label1.ForeColor = Color.FromArgb(22, 160, 133);
            label1.Location = new Point(328, 61);
            label1.Name = "label1";
            label1.Size = new Size(373, 87);
            label1.TabIndex = 14;
            label1.Text = "欢迎注册";
            // 
            // passwordBox
            // 
            passwordBox.BorderStyle = BorderStyle.FixedSingle;
            passwordBox.Font = new Font("Microsoft YaHei UI", 16F, FontStyle.Regular, GraphicsUnit.Point, 134);
            passwordBox.Location = new Point(328, 296);
            passwordBox.Name = "passwordBox";
            passwordBox.PasswordChar = '*';
            passwordBox.Size = new Size(413, 48);
            passwordBox.TabIndex = 12;
            // 
            // usernameBox
            // 
            usernameBox.BorderStyle = BorderStyle.FixedSingle;
            usernameBox.Font = new Font("Microsoft YaHei UI", 16F, FontStyle.Regular, GraphicsUnit.Point, 134);
            usernameBox.Location = new Point(328, 220);
            usernameBox.Name = "usernameBox";
            usernameBox.Size = new Size(413, 48);
            usernameBox.TabIndex = 11;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Microsoft YaHei UI", 16F, FontStyle.Regular, GraphicsUnit.Point, 134);
            label6.ForeColor = Color.FromArgb(44, 62, 80);
            label6.Location = new Point(80, 375);
            label6.Name = "label6";
            label6.Size = new Size(242, 41);
            label6.TabIndex = 23;
            label6.Text = "再次输入密码：";
            // 
            // againPasswordBox
            // 
            againPasswordBox.BorderStyle = BorderStyle.FixedSingle;
            againPasswordBox.Font = new Font("Microsoft YaHei UI", 16F, FontStyle.Regular, GraphicsUnit.Point, 134);
            againPasswordBox.Location = new Point(328, 375);
            againPasswordBox.Name = "againPasswordBox";
            againPasswordBox.PasswordChar = '*';
            againPasswordBox.Size = new Size(413, 48);
            againPasswordBox.TabIndex = 22;
            // 
            // registerBtn
            // 
            registerBtn.BackColor = Color.FromArgb(26, 188, 156);
            registerBtn.Cursor = Cursors.Hand;
            registerBtn.FlatAppearance.BorderSize = 0;
            registerBtn.FlatAppearance.MouseDownBackColor = Color.FromArgb(17, 140, 116);
            registerBtn.FlatAppearance.MouseOverBackColor = Color.FromArgb(22, 160, 133);
            registerBtn.FlatStyle = FlatStyle.Flat;
            registerBtn.Font = new Font("Microsoft YaHei UI", 14F, FontStyle.Bold, GraphicsUnit.Point, 134);
            registerBtn.ForeColor = Color.White;
            registerBtn.Location = new Point(782, 614);
            registerBtn.Name = "registerBtn";
            registerBtn.Size = new Size(156, 65);
            registerBtn.TabIndex = 24;
            registerBtn.Text = "确定注册";
            registerBtn.UseVisualStyleBackColor = false;
            registerBtn.Click += registerBtn_Click;
            // 
            // captchaBox
            // 
            captchaBox.BackColor = Color.White;
            captchaBox.BorderStyle = BorderStyle.FixedSingle;
            captchaBox.Location = new Point(545, 435);
            captchaBox.Name = "captchaBox";
            captchaBox.Size = new Size(195, 88);
            captchaBox.TabIndex = 25;
            captchaBox.TabStop = false;
            // 
            // backLoginBtn
            // 
            backLoginBtn.BackColor = Color.White;
            backLoginBtn.Cursor = Cursors.Hand;
            backLoginBtn.FlatAppearance.BorderColor = Color.FromArgb(26, 188, 156);
            backLoginBtn.FlatAppearance.MouseDownBackColor = Color.FromArgb(232, 248, 245);
            backLoginBtn.FlatAppearance.MouseOverBackColor = Color.FromArgb(232, 248, 245);
            backLoginBtn.FlatStyle = FlatStyle.Flat;
            backLoginBtn.Font = new Font("Microsoft YaHei UI", 14F, FontStyle.Bold, GraphicsUnit.Point, 134);
            backLoginBtn.ForeColor = Color.FromArgb(22, 160, 133);
            backLoginBtn.Location = new Point(576, 614);
            backLoginBtn.Name = "backLoginBtn";
            backLoginBtn.Size = new Size(156, 65);
            backLoginBtn.TabIndex = 26;
            backLoginBtn.Text = "去登录";
            backLoginBtn.UseVisualStyleBackColor = false;
            backLoginBtn.Click += backLoginBtn_Click;
            // 
            // FormRegister
            // 
            AutoScaleDimensions = new SizeF(11F, 24F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(244, 249, 247);
            ClientSize = new Size(1007, 727);
            Controls.Add(backLoginBtn);
            Controls.Add(captchaBox);
            Controls.Add(registerBtn);
            Controls.Add(label6);
            Controls.Add(againPasswordBox);
            Controls.Add(againLinkLabel);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(captchaTextBox);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(passwordBox);
            Controls.Add(usernameBox);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            Name = "FormRegister";
            Text = "注册";
            Load += FormRegister_Load;
            ((System.ComponentModel.ISupportInitialize)captchaBox).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private LinkLabel againLinkLabel;
        private Label label5;
        private Label label4;
        private TextBox captchaTextBox;
        private Label label3;
        private Label label2;
        private Label label1;
        private TextBox passwordBox;
        private TextBox usernameBox;
        private Label label6;
        private TextBox againPasswordBox;
        private Button registerBtn;
        private PictureBox captchaBox;
        private Button backLoginBtn;
    }
}