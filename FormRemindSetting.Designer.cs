﻿﻿﻿﻿﻿﻿﻿﻿﻿namespace PlantCareSystem
{
    partial class FormRemindSetting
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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            panel1 = new Panel();
            panel3 = new Panel();
            remindSettingList = new DataGridView();
            panel2 = new Panel();
            addRemindBtn = new Button();
            panel1.SuspendLayout();
            panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)remindSettingList).BeginInit();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(244, 249, 247);
            panel1.Controls.Add(panel3);
            panel1.Controls.Add(panel2);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(1229, 746);
            panel1.TabIndex = 0;
            // 
            // panel3
            // 
            panel3.Controls.Add(remindSettingList);
            panel3.Dock = DockStyle.Fill;
            panel3.Location = new Point(0, 83);
            panel3.Name = "panel3";
            panel3.Size = new Size(1229, 663);
            panel3.TabIndex = 1;
            // 
            // remindSettingList
            // 
            remindSettingList.AllowUserToAddRows = false;
            remindSettingList.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            remindSettingList.BackgroundColor = Color.White;
            remindSettingList.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(26, 188, 156);
            dataGridViewCellStyle1.Font = new Font("Microsoft YaHei UI", 10.5F, FontStyle.Bold, GraphicsUnit.Point, 134);
            dataGridViewCellStyle1.ForeColor = Color.White;
            dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(22, 160, 133);
            dataGridViewCellStyle1.SelectionForeColor = Color.White;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            remindSettingList.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            remindSettingList.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.BackColor = Color.White;
            dataGridViewCellStyle2.Font = new Font("Microsoft YaHei UI", 9F);
            dataGridViewCellStyle2.ForeColor = Color.FromArgb(44, 62, 80);
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(232, 248, 245);
            dataGridViewCellStyle2.SelectionForeColor = Color.FromArgb(44, 62, 80);
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            remindSettingList.DefaultCellStyle = dataGridViewCellStyle2;
            remindSettingList.Dock = DockStyle.Fill;
            remindSettingList.GridColor = Color.FromArgb(232, 236, 234);
            remindSettingList.Location = new Point(0, 0);
            remindSettingList.MultiSelect = false;
            remindSettingList.Name = "remindSettingList";
            remindSettingList.ReadOnly = true;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle3.BackColor = Color.FromArgb(244, 249, 247);
            dataGridViewCellStyle3.Font = new Font("Microsoft YaHei UI", 9F);
            dataGridViewCellStyle3.ForeColor = Color.FromArgb(44, 62, 80);
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(232, 248, 245);
            dataGridViewCellStyle3.SelectionForeColor = Color.FromArgb(44, 62, 80);
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.True;
            remindSettingList.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            remindSettingList.RowHeadersVisible = false;
            remindSettingList.RowHeadersWidth = 62;
            remindSettingList.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            remindSettingList.Size = new Size(1229, 663);
            remindSettingList.TabIndex = 1;
            remindSettingList.CellContentClick += remindSettingList_CellContentClick;
            remindSettingList.CellFormatting += remindSettingList_CellFormatting;
            remindSettingList.CellPainting += RemindSettingList_CellPainting;
            // 
            // panel2
            // 
            panel2.BackColor = Color.White;
            panel2.Controls.Add(addRemindBtn);
            panel2.Dock = DockStyle.Top;
            panel2.Location = new Point(0, 0);
            panel2.Name = "panel2";
            panel2.Size = new Size(1229, 83);
            panel2.TabIndex = 0;
            // 
            // addRemindBtn
            // 
            addRemindBtn.BackColor = Color.FromArgb(26, 188, 156);
            addRemindBtn.Cursor = Cursors.Hand;
            addRemindBtn.FlatAppearance.BorderSize = 0;
            addRemindBtn.FlatAppearance.MouseDownBackColor = Color.FromArgb(17, 140, 116);
            addRemindBtn.FlatAppearance.MouseOverBackColor = Color.FromArgb(22, 160, 133);
            addRemindBtn.FlatStyle = FlatStyle.Flat;
            addRemindBtn.Font = new Font("Microsoft YaHei UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 134);
            addRemindBtn.ForeColor = Color.White;
            addRemindBtn.Location = new Point(12, 12);
            addRemindBtn.Name = "addRemindBtn";
            addRemindBtn.Size = new Size(180, 62);
            addRemindBtn.TabIndex = 0;
            addRemindBtn.Text = "新增提醒";
            addRemindBtn.UseVisualStyleBackColor = false;
            addRemindBtn.Click += addRemindBtn_Click;
            // 
            // FormRemindSetting
            // 
            AutoScaleDimensions = new SizeF(11F, 24F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1229, 746);
            Controls.Add(panel1);
            Name = "FormRemindSetting";
            Text = "FormRemindSetting";
            Load += FormRemindSetting_Load;
            panel1.ResumeLayout(false);
            panel3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)remindSettingList).EndInit();
            panel2.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Panel panel3;
        private Panel panel2;
        private Button addRemindBtn;
        private DataGridView remindSettingList;
    }
}