﻿﻿﻿﻿﻿﻿﻿﻿namespace PlantCareSystem
{
    partial class FormPlantOption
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormPlantOption));
            label1 = new Label();
            plantOptionTitleBox = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            plantNameBox = new TextBox();
            varietyBox = new TextBox();
            locationBox = new TextBox();
            plantDateTimePicker = new DateTimePicker();
            remarkBox = new RichTextBox();
            plantAddSubmitBtn = new Button();
            plantImageBox = new PictureBox();
            label2 = new Label();
            uploadImageBtn = new Button();
            ((System.ComponentModel.ISupportInitialize)plantImageBox).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Microsoft YaHei UI", 14F, FontStyle.Regular, GraphicsUnit.Point, 134);
            label1.ForeColor = Color.FromArgb(44, 62, 80);
            label1.Location = new Point(559, 122);
            label1.Name = "label1";
            label1.Size = new Size(127, 36);
            label1.TabIndex = 0;
            label1.Text = "盆栽名称";
            // 
            // plantOptionTitleBox
            // 
            plantOptionTitleBox.AutoSize = true;
            plantOptionTitleBox.Font = new Font("华文彩云", 25.9999981F, FontStyle.Regular, GraphicsUnit.Point, 134);
            plantOptionTitleBox.ForeColor = Color.FromArgb(22, 160, 133);
            plantOptionTitleBox.Location = new Point(450, 26);
            plantOptionTitleBox.Name = "plantOptionTitleBox";
            plantOptionTitleBox.Size = new Size(231, 54);
            plantOptionTitleBox.TabIndex = 1;
            plantOptionTitleBox.Text = "新增盆栽";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Microsoft YaHei UI", 14F, FontStyle.Regular, GraphicsUnit.Point, 134);
            label3.ForeColor = Color.FromArgb(44, 62, 80);
            label3.Location = new Point(598, 228);
            label3.Name = "label3";
            label3.Size = new Size(87, 36);
            label3.TabIndex = 2;
            label3.Text = "品  种";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Microsoft YaHei UI", 14F, FontStyle.Regular, GraphicsUnit.Point, 134);
            label4.ForeColor = Color.FromArgb(44, 62, 80);
            label4.Location = new Point(47, 477);
            label4.Name = "label4";
            label4.Size = new Size(127, 36);
            label4.TabIndex = 3;
            label4.Text = "摆放位置";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Microsoft YaHei UI", 14F, FontStyle.Regular, GraphicsUnit.Point, 134);
            label5.ForeColor = Color.FromArgb(44, 62, 80);
            label5.Location = new Point(559, 344);
            label5.Name = "label5";
            label5.Size = new Size(127, 36);
            label5.TabIndex = 4;
            label5.Text = "购买日期";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Microsoft YaHei UI", 14F, FontStyle.Regular, GraphicsUnit.Point, 134);
            label6.ForeColor = Color.FromArgb(44, 62, 80);
            label6.Location = new Point(87, 587);
            label6.Name = "label6";
            label6.Size = new Size(87, 36);
            label6.TabIndex = 5;
            label6.Text = "备  注";
            // 
            // plantNameBox
            // 
            plantNameBox.BorderStyle = BorderStyle.FixedSingle;
            plantNameBox.Font = new Font("Microsoft YaHei UI", 15F, FontStyle.Regular, GraphicsUnit.Point, 134);
            plantNameBox.Location = new Point(700, 117);
            plantNameBox.Name = "plantNameBox";
            plantNameBox.Size = new Size(339, 46);
            plantNameBox.TabIndex = 6;
            // 
            // varietyBox
            // 
            varietyBox.BorderStyle = BorderStyle.FixedSingle;
            varietyBox.Font = new Font("Microsoft YaHei UI", 15F, FontStyle.Regular, GraphicsUnit.Point, 134);
            varietyBox.Location = new Point(700, 223);
            varietyBox.Name = "varietyBox";
            varietyBox.Size = new Size(339, 46);
            varietyBox.TabIndex = 7;
            // 
            // locationBox
            // 
            locationBox.BorderStyle = BorderStyle.FixedSingle;
            locationBox.Font = new Font("Microsoft YaHei UI", 15F, FontStyle.Regular, GraphicsUnit.Point, 134);
            locationBox.Location = new Point(188, 472);
            locationBox.Name = "locationBox";
            locationBox.Size = new Size(851, 46);
            locationBox.TabIndex = 8;
            // 
            // plantDateTimePicker
            // 
            plantDateTimePicker.CalendarFont = new Font("Microsoft YaHei UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point, 134);
            plantDateTimePicker.Font = new Font("Microsoft YaHei UI", 15F, FontStyle.Regular, GraphicsUnit.Point, 134);
            plantDateTimePicker.Location = new Point(700, 344);
            plantDateTimePicker.Name = "plantDateTimePicker";
            plantDateTimePicker.Size = new Size(339, 46);
            plantDateTimePicker.TabIndex = 9;
            // 
            // remarkBox
            // 
            remarkBox.BackColor = Color.White;
            remarkBox.BorderStyle = BorderStyle.FixedSingle;
            remarkBox.Font = new Font("Microsoft YaHei UI", 16F, FontStyle.Regular, GraphicsUnit.Point, 134);
            remarkBox.Location = new Point(188, 587);
            remarkBox.Name = "remarkBox";
            remarkBox.Size = new Size(851, 191);
            remarkBox.TabIndex = 10;
            remarkBox.Text = "";
            // 
            // plantAddSubmitBtn
            // 
            plantAddSubmitBtn.BackColor = Color.FromArgb(26, 188, 156);
            plantAddSubmitBtn.Cursor = Cursors.Hand;
            plantAddSubmitBtn.FlatAppearance.BorderSize = 0;
            plantAddSubmitBtn.FlatAppearance.MouseDownBackColor = Color.FromArgb(17, 140, 116);
            plantAddSubmitBtn.FlatAppearance.MouseOverBackColor = Color.FromArgb(22, 160, 133);
            plantAddSubmitBtn.FlatStyle = FlatStyle.Flat;
            plantAddSubmitBtn.Font = new Font("Microsoft YaHei UI", 14F, FontStyle.Bold, GraphicsUnit.Point, 134);
            plantAddSubmitBtn.ForeColor = Color.White;
            plantAddSubmitBtn.Location = new Point(454, 804);
            plantAddSubmitBtn.Name = "plantAddSubmitBtn";
            plantAddSubmitBtn.Size = new Size(231, 73);
            plantAddSubmitBtn.TabIndex = 11;
            plantAddSubmitBtn.Text = "确定提交";
            plantAddSubmitBtn.UseVisualStyleBackColor = false;
            plantAddSubmitBtn.Click += plantAddSubmitBtn_Click;
            // 
            // plantImageBox
            // 
            plantImageBox.BackColor = Color.White;
            plantImageBox.BorderStyle = BorderStyle.FixedSingle;
            plantImageBox.Location = new Point(188, 117);
            plantImageBox.Name = "plantImageBox";
            plantImageBox.Size = new Size(281, 257);
            plantImageBox.SizeMode = PictureBoxSizeMode.Zoom;
            plantImageBox.TabIndex = 12;
            plantImageBox.TabStop = false;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Microsoft YaHei UI", 14F, FontStyle.Regular, GraphicsUnit.Point, 134);
            label2.ForeColor = Color.FromArgb(44, 62, 80);
            label2.Location = new Point(47, 122);
            label2.Name = "label2";
            label2.Size = new Size(127, 36);
            label2.TabIndex = 13;
            label2.Text = "盆栽图片";
            // 
            // uploadImageBtn
            // 
            uploadImageBtn.BackColor = Color.White;
            uploadImageBtn.Cursor = Cursors.Hand;
            uploadImageBtn.FlatAppearance.BorderColor = Color.FromArgb(26, 188, 156);
            uploadImageBtn.FlatAppearance.MouseDownBackColor = Color.FromArgb(232, 248, 245);
            uploadImageBtn.FlatAppearance.MouseOverBackColor = Color.FromArgb(232, 248, 245);
            uploadImageBtn.FlatStyle = FlatStyle.Flat;
            uploadImageBtn.ForeColor = Color.FromArgb(22, 160, 133);
            uploadImageBtn.Location = new Point(252, 391);
            uploadImageBtn.Name = "uploadImageBtn";
            uploadImageBtn.Size = new Size(149, 37);
            uploadImageBtn.TabIndex = 14;
            uploadImageBtn.Text = "上传图片";
            uploadImageBtn.UseVisualStyleBackColor = false;
            uploadImageBtn.Click += uploadImageBtn_Click;
            // 
            // FormPlantOption
            // 
            AutoScaleDimensions = new SizeF(11F, 24F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(244, 249, 247);
            ClientSize = new Size(1121, 900);
            Controls.Add(uploadImageBtn);
            Controls.Add(label2);
            Controls.Add(plantImageBox);
            Controls.Add(plantAddSubmitBtn);
            Controls.Add(remarkBox);
            Controls.Add(plantDateTimePicker);
            Controls.Add(locationBox);
            Controls.Add(varietyBox);
            Controls.Add(plantNameBox);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(plantOptionTitleBox);
            Controls.Add(label1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormPlantOption";
            Text = "盆栽维护操作";
            Load += FormOptionPlant_Load;
            ((System.ComponentModel.ISupportInitialize)plantImageBox).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label plantOptionTitleBox;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private TextBox plantNameBox;
        private TextBox varietyBox;
        private TextBox locationBox;
        private DateTimePicker plantDateTimePicker;
        private RichTextBox remarkBox;
        private Button plantAddSubmitBtn;
        private PictureBox plantImageBox;
        private Label label2;
        private Button uploadImageBtn;
    }
}