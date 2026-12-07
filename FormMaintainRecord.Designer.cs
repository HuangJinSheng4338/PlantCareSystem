﻿﻿﻿﻿﻿﻿﻿﻿﻿namespace PlantCareSystem
{
    partial class FormMaintainRecord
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
            recordList = new DataGridView();
            panel2 = new Panel();
            addRecordBtn = new Button();
            panel1.SuspendLayout();
            panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)recordList).BeginInit();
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
            panel1.Size = new Size(1146, 702);
            panel1.TabIndex = 0;
            // 
            // panel3
            // 
            panel3.Controls.Add(recordList);
            panel3.Dock = DockStyle.Fill;
            panel3.Location = new Point(0, 86);
            panel3.Name = "panel3";
            panel3.Size = new Size(1146, 616);
            panel3.TabIndex = 1;
            // 
            // recordList
            // 
            recordList.AllowUserToAddRows = false;
            recordList.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            recordList.BackgroundColor = Color.White;
            recordList.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(26, 188, 156);
            dataGridViewCellStyle1.Font = new Font("Microsoft YaHei UI", 10.5F, FontStyle.Bold, GraphicsUnit.Point, 134);
            dataGridViewCellStyle1.ForeColor = Color.White;
            dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(22, 160, 133);
            dataGridViewCellStyle1.SelectionForeColor = Color.White;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            recordList.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            recordList.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.BackColor = Color.White;
            dataGridViewCellStyle2.Font = new Font("Microsoft YaHei UI", 9F);
            dataGridViewCellStyle2.ForeColor = Color.FromArgb(44, 62, 80);
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(232, 248, 245);
            dataGridViewCellStyle2.SelectionForeColor = Color.FromArgb(44, 62, 80);
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            recordList.DefaultCellStyle = dataGridViewCellStyle2;
            recordList.Dock = DockStyle.Fill;
            recordList.GridColor = Color.FromArgb(232, 236, 234);
            recordList.Location = new Point(0, 0);
            recordList.MultiSelect = false;
            recordList.Name = "recordList";
            recordList.ReadOnly = true;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle3.BackColor = Color.FromArgb(244, 249, 247);
            dataGridViewCellStyle3.Font = new Font("Microsoft YaHei UI", 9F);
            dataGridViewCellStyle3.ForeColor = Color.FromArgb(44, 62, 80);
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(232, 248, 245);
            dataGridViewCellStyle3.SelectionForeColor = Color.FromArgb(44, 62, 80);
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.True;
            recordList.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            recordList.RowHeadersVisible = false;
            recordList.RowHeadersWidth = 62;
            recordList.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            recordList.Size = new Size(1146, 616);
            recordList.TabIndex = 0;
            recordList.CellContentClick += recordList_CellContentClick;
            recordList.CellPainting += RecordList_CellPainting;
            // 
            // panel2
            // 
            panel2.BackColor = Color.White;
            panel2.Controls.Add(addRecordBtn);
            panel2.Dock = DockStyle.Top;
            panel2.Location = new Point(0, 0);
            panel2.Name = "panel2";
            panel2.Size = new Size(1146, 86);
            panel2.TabIndex = 0;
            // 
            // addRecordBtn
            // 
            addRecordBtn.BackColor = Color.FromArgb(26, 188, 156);
            addRecordBtn.Cursor = Cursors.Hand;
            addRecordBtn.FlatAppearance.BorderSize = 0;
            addRecordBtn.FlatAppearance.MouseDownBackColor = Color.FromArgb(17, 140, 116);
            addRecordBtn.FlatAppearance.MouseOverBackColor = Color.FromArgb(22, 160, 133);
            addRecordBtn.FlatStyle = FlatStyle.Flat;
            addRecordBtn.Font = new Font("Microsoft YaHei UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 134);
            addRecordBtn.ForeColor = Color.White;
            addRecordBtn.Location = new Point(17, 14);
            addRecordBtn.Name = "addRecordBtn";
            addRecordBtn.Size = new Size(195, 59);
            addRecordBtn.TabIndex = 0;
            addRecordBtn.Text = "新增养护记录";
            addRecordBtn.UseVisualStyleBackColor = false;
            addRecordBtn.Click += addRecordBtn_Click;
            // 
            // FormMaintainRecord
            // 
            AutoScaleDimensions = new SizeF(11F, 24F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1146, 702);
            Controls.Add(panel1);
            Name = "FormMaintainRecord";
            Text = "FormMaintainRecord";
            Load += FormMaintainRecord_Load;
            panel1.ResumeLayout(false);
            panel3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)recordList).EndInit();
            panel2.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Panel panel3;
        private DataGridView recordList;
        private Panel panel2;
        private Button addRecordBtn;
    }
}