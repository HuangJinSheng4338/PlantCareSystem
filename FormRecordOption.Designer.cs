﻿﻿﻿﻿﻿﻿﻿﻿namespace PlantCareSystem
{
    partial class FormRecordOption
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormRecordOption));
            titleLabel = new Label();
            label2 = new Label();
            plantIdBox = new ComboBox();
            maintainTypeBox = new ComboBox();
            label3 = new Label();
            label4 = new Label();
            remarkBox = new RichTextBox();
            recordOptionBtn = new Button();
            SuspendLayout();
            // 
            // titleLabel
            // 
            titleLabel.AutoSize = true;
            titleLabel.Font = new Font("华文彩云", 25.9999981F, FontStyle.Regular, GraphicsUnit.Point, 134);
            titleLabel.ForeColor = Color.FromArgb(22, 160, 133);
            titleLabel.Location = new Point(352, 43);
            titleLabel.Name = "titleLabel";
            titleLabel.Size = new Size(335, 54);
            titleLabel.TabIndex = 0;
            titleLabel.Text = "新增养护记录";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Microsoft YaHei UI", 15F, FontStyle.Regular, GraphicsUnit.Point, 134);
            label2.ForeColor = Color.FromArgb(44, 62, 80);
            label2.Location = new Point(49, 192);
            label2.Name = "label2";
            label2.Size = new Size(77, 39);
            label2.TabIndex = 1;
            label2.Text = "盆栽";
            // 
            // plantIdBox
            // 
            plantIdBox.BackColor = Color.White;
            plantIdBox.FlatStyle = FlatStyle.Flat;
            plantIdBox.Font = new Font("Microsoft YaHei UI", 16F, FontStyle.Regular, GraphicsUnit.Point, 134);
            plantIdBox.FormattingEnabled = true;
            plantIdBox.Location = new Point(132, 187);
            plantIdBox.Name = "plantIdBox";
            plantIdBox.Size = new Size(268, 49);
            plantIdBox.TabIndex = 2;
            // 
            // maintainTypeBox
            // 
            maintainTypeBox.BackColor = Color.White;
            maintainTypeBox.FlatStyle = FlatStyle.Flat;
            maintainTypeBox.Font = new Font("Microsoft YaHei UI", 16F, FontStyle.Regular, GraphicsUnit.Point, 134);
            maintainTypeBox.FormattingEnabled = true;
            maintainTypeBox.Items.AddRange(new object[] { "浇水", "施肥", "修剪", "换盆" });
            maintainTypeBox.Location = new Point(682, 182);
            maintainTypeBox.Name = "maintainTypeBox";
            maintainTypeBox.Size = new Size(268, 49);
            maintainTypeBox.TabIndex = 4;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Microsoft YaHei UI", 15F, FontStyle.Regular, GraphicsUnit.Point, 134);
            label3.ForeColor = Color.FromArgb(44, 62, 80);
            label3.Location = new Point(539, 187);
            label3.Name = "label3";
            label3.Size = new Size(137, 39);
            label3.TabIndex = 3;
            label3.Text = "养护类型";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Microsoft YaHei UI", 15F, FontStyle.Regular, GraphicsUnit.Point, 134);
            label4.ForeColor = Color.FromArgb(44, 62, 80);
            label4.Location = new Point(49, 314);
            label4.Name = "label4";
            label4.Size = new Size(77, 39);
            label4.TabIndex = 5;
            label4.Text = "备注";
            // 
            // remarkBox
            // 
            remarkBox.BackColor = Color.White;
            remarkBox.BorderStyle = BorderStyle.FixedSingle;
            remarkBox.Font = new Font("Microsoft YaHei UI", 16F, FontStyle.Regular, GraphicsUnit.Point, 134);
            remarkBox.Location = new Point(132, 314);
            remarkBox.Name = "remarkBox";
            remarkBox.Size = new Size(818, 219);
            remarkBox.TabIndex = 11;
            remarkBox.Text = "";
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
            recordOptionBtn.Location = new Point(416, 587);
            recordOptionBtn.Name = "recordOptionBtn";
            recordOptionBtn.Size = new Size(205, 75);
            recordOptionBtn.TabIndex = 12;
            recordOptionBtn.Text = "确定提交";
            recordOptionBtn.UseVisualStyleBackColor = false;
            recordOptionBtn.Click += recordOptionBtn_Click;
            // 
            // FormRecordOption
            // 
            AutoScaleDimensions = new SizeF(11F, 24F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(244, 249, 247);
            ClientSize = new Size(1011, 702);
            Controls.Add(recordOptionBtn);
            Controls.Add(remarkBox);
            Controls.Add(label4);
            Controls.Add(maintainTypeBox);
            Controls.Add(label3);
            Controls.Add(plantIdBox);
            Controls.Add(label2);
            Controls.Add(titleLabel);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormRecordOption";
            Text = "养护记录操作";
            Load += FormRecordOption_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label titleLabel;
        private Label label2;
        private ComboBox plantIdBox;
        private ComboBox maintainTypeBox;
        private Label label3;
        private Label label4;
        private RichTextBox remarkBox;
        private Button recordOptionBtn;
    }
}