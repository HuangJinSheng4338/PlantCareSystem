﻿﻿﻿﻿﻿﻿﻿﻿﻿namespace PlantCareSystem
{
    partial class FormMyPlant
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
            plantList = new DataGridView();
            panel2 = new Panel();
            addPlantBtn = new Button();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)plantList).BeginInit();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(244, 249, 247);
            panel1.Controls.Add(plantList);
            panel1.Controls.Add(panel2);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(1186, 744);
            panel1.TabIndex = 0;
            // 
            // plantList
            // 
            plantList.AllowUserToAddRows = false;
            plantList.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            plantList.BackgroundColor = Color.White;
            plantList.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(26, 188, 156);
            dataGridViewCellStyle1.Font = new Font("Microsoft YaHei UI", 10F, FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = Color.White;
            dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(22, 160, 133);
            dataGridViewCellStyle1.SelectionForeColor = Color.White;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            plantList.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            plantList.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.BackColor = Color.White;
            dataGridViewCellStyle2.Font = new Font("Microsoft YaHei UI", 9F);
            dataGridViewCellStyle2.ForeColor = Color.FromArgb(44, 62, 80);
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(232, 248, 245);
            dataGridViewCellStyle2.SelectionForeColor = Color.FromArgb(44, 62, 80);
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            plantList.DefaultCellStyle = dataGridViewCellStyle2;
            plantList.Dock = DockStyle.Fill;
            plantList.GridColor = Color.FromArgb(232, 236, 234);
            plantList.Location = new Point(0, 85);
            plantList.MultiSelect = false;
            plantList.Name = "plantList";
            plantList.ReadOnly = true;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle3.BackColor = Color.FromArgb(244, 249, 247);
            dataGridViewCellStyle3.Font = new Font("Microsoft YaHei UI", 9F);
            dataGridViewCellStyle3.ForeColor = Color.FromArgb(44, 62, 80);
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(232, 248, 245);
            dataGridViewCellStyle3.SelectionForeColor = Color.FromArgb(44, 62, 80);
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.True;
            plantList.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            plantList.RowHeadersVisible = false;
            plantList.RowHeadersWidth = 62;
            plantList.RowTemplate.Height = 42;
            plantList.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            plantList.Size = new Size(1186, 659);
            plantList.TabIndex = 1;
            plantList.CellContentClick += plantList_CellContentClick;
            // 
            // panel2
            // 
            panel2.BackColor = Color.White;
            panel2.Controls.Add(addPlantBtn);
            panel2.Dock = DockStyle.Top;
            panel2.Location = new Point(0, 0);
            panel2.Name = "panel2";
            panel2.Size = new Size(1186, 85);
            panel2.TabIndex = 0;
            // 
            // addPlantBtn
            // 
            addPlantBtn.BackColor = Color.FromArgb(26, 188, 156);
            addPlantBtn.Cursor = Cursors.Hand;
            addPlantBtn.FlatAppearance.BorderSize = 0;
            addPlantBtn.FlatAppearance.MouseDownBackColor = Color.FromArgb(17, 140, 116);
            addPlantBtn.FlatAppearance.MouseOverBackColor = Color.FromArgb(22, 160, 133);
            addPlantBtn.FlatStyle = FlatStyle.Flat;
            addPlantBtn.Font = new Font("Microsoft YaHei UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 134);
            addPlantBtn.ForeColor = Color.White;
            addPlantBtn.Location = new Point(19, 15);
            addPlantBtn.Name = "addPlantBtn";
            addPlantBtn.Size = new Size(166, 57);
            addPlantBtn.TabIndex = 0;
            addPlantBtn.Text = "新增盆栽";
            addPlantBtn.UseVisualStyleBackColor = false;
            addPlantBtn.Click += addPlantBtn_Click;
            // 
            // FormMyPlant
            // 
            AutoScaleDimensions = new SizeF(11F, 24F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1186, 744);
            Controls.Add(panel1);
            Name = "FormMyPlant";
            Text = "FormMyPlant";
            Load += FormMyPlant_Load;
            panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)plantList).EndInit();
            panel2.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private DataGridView plantList;
        private Panel panel2;
        private Button addPlantBtn;
    }
}