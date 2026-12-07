﻿﻿﻿﻿﻿﻿﻿﻿﻿﻿using PlantCareSystem.BLL;
using PlantCareSystem.Models;
using PlantCareSystem.Utils;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PlantCareSystem
{
    public partial class FormMyPlant : Form
    {
        public FormMyPlant()
        {
            InitializeComponent();

            //删除全部列（包括后端返回却没用的）
            plantList.AutoGenerateColumns = false;
            plantList.Columns.Clear();

            // 1.图片列
            DataGridViewImageColumn colImage = new DataGridViewImageColumn();
            colImage.Name = "colImage";
            colImage.HeaderText = "图片";
            colImage.ImageLayout = DataGridViewImageCellLayout.Zoom;
            colImage.Width = 80;
            colImage.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            plantList.Columns.Add(colImage);

            // 2.盆栽名称
            DataGridViewTextBoxColumn colName = new DataGridViewTextBoxColumn();
            colName.Name = "name";
            colName.HeaderText = "盆栽名称";
            colName.DataPropertyName = "name";
            plantList.Columns.Add(colName);

            // 3.品种
            DataGridViewTextBoxColumn colVariety = new DataGridViewTextBoxColumn();
            colVariety.Name = "variety";
            colVariety.HeaderText = "品种";
            colVariety.DataPropertyName = "variety";
            plantList.Columns.Add(colVariety);

            // 4.摆放位置
            DataGridViewTextBoxColumn colLocation = new DataGridViewTextBoxColumn();
            colLocation.Name = "location";
            colLocation.HeaderText = "摆放位置";
            colLocation.DataPropertyName = "location";
            plantList.Columns.Add(colLocation);

            // 5.购入时间
            DataGridViewTextBoxColumn colBuyDate = new DataGridViewTextBoxColumn();
            colBuyDate.Name = "buy_date";
            colBuyDate.HeaderText = "购入时间";
            colBuyDate.DataPropertyName = "buy_date";
            plantList.Columns.Add(colBuyDate);

            // 6.备注
            DataGridViewTextBoxColumn colRemark = new DataGridViewTextBoxColumn();
            colRemark.Name = "remark";
            colRemark.HeaderText = "备注";
            colRemark.DataPropertyName = "remark";
            plantList.Columns.Add(colRemark);

            // 7.创建时间
            DataGridViewTextBoxColumn colCreateTime = new DataGridViewTextBoxColumn();
            colCreateTime.Name = "create_time";
            colCreateTime.HeaderText = "创建时间";
            colCreateTime.DataPropertyName = "create_time";
            plantList.Columns.Add(colCreateTime);

            // 8.编辑按钮列
            DataGridViewButtonColumn colEdit = new DataGridViewButtonColumn();
            colEdit.Name = "plantEdit";
            colEdit.HeaderText = "操作1";
            colEdit.Text = "编辑";
            colEdit.UseColumnTextForButtonValue = true;
            colEdit.FlatStyle = FlatStyle.Flat;
            colEdit.DefaultCellStyle.BackColor = Color.FromArgb(26, 188, 156);
            colEdit.DefaultCellStyle.ForeColor = Color.White;
            colEdit.DefaultCellStyle.SelectionBackColor = Color.FromArgb(22, 160, 133);
            colEdit.DefaultCellStyle.SelectionForeColor = Color.White;
            plantList.Columns.Add(colEdit);

            // 9.删除按钮列
            DataGridViewButtonColumn colDel = new DataGridViewButtonColumn();
            colDel.Name = "plantDelete";
            colDel.HeaderText = "操作2";
            colDel.Text = "删除";
            colDel.UseColumnTextForButtonValue = true;
            colDel.FlatStyle = FlatStyle.Flat;
            colDel.DefaultCellStyle.BackColor = Color.FromArgb(231, 76, 60);
            colDel.DefaultCellStyle.ForeColor = Color.White;
            colDel.DefaultCellStyle.SelectionBackColor = Color.FromArgb(192, 57, 43);
            colDel.DefaultCellStyle.SelectionForeColor = Color.White;
            plantList.Columns.Add(colDel);
        }


        //图片列加载
        private async void PlantList_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.ColumnIndex != plantList.Columns["colImage"].Index || e.RowIndex < 0)
                return;

            DataGridViewRow row = plantList.Rows[e.RowIndex];
            if (row.Tag != null)
                return;
            row.Tag = true;

            try
            {
                DataRowView rowView = row.DataBoundItem as DataRowView;
                if (rowView == null) return;

                string url = rowView["image_url"]?.ToString();
                if (string.IsNullOrWhiteSpace(url))
                {
                    row.Cells["colImage"].Value = null;
                    return;
                }

                Image img = await ImageHelper.LoadImageFromUrlAsync(url);
                if (img != null)
                {
                    row.Cells["colImage"].Value = img;
                }
            }
            catch
            {
                if (e.ColumnIndex >= 0 && e.RowIndex >= 0)
                {
                    var cell = plantList.Rows[e.RowIndex].Cells[e.ColumnIndex];
                    if (cell is DataGridViewImageCell)
                    {
                        cell.Value = null;
                    }
                }
            }
        }

        //加载盆栽
        private void LoadData()
        {
            try
            {
                PlantBLL bll = new PlantBLL();
                DataTable dt = bll.GetMyPlant(CurrentUser.UserId);

                plantList.DataSource = null;
                plantList.DataSource = dt;

                plantList.RowTemplate.Height = 60;

                plantList.CellPainting -= PlantList_CellPainting;
                plantList.CellPainting += PlantList_CellPainting;
            }
            catch (Exception ex)
            {
                MessageBox.Show("加载盆栽列表失败：" + ex.Message);
            }
        }

        private void FormMyPlant_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        //单击列方法
        private void plantList_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataRowView rowView = plantList.Rows[e.RowIndex].DataBoundItem as DataRowView;
            if (rowView == null) return;

            int plantId = Convert.ToInt32(rowView["plant_id"]);
            string plantName = rowView["name"].ToString();

            // 删除逻辑
            if (plantList.Columns[e.ColumnIndex].Name == "plantDelete")
            {
                if (MessageBox.Show($"确定要删除【{plantName}】吗？", "提示", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    PlantBLL bll = new PlantBLL();
                    if (bll.DelPlant(plantId))
                    {
                        MessageBox.Show("删除成功！");
                        LoadData();
                    }
                    else
                    {
                        MessageBox.Show("删除失败！");
                    }
                }
            }

            // 编辑逻辑
            if (plantList.Columns[e.ColumnIndex].Name == "plantEdit")
            {
                Plant p = new Plant();
                p.PlantId = Convert.ToInt32(rowView["plant_id"]);
                p.Name = rowView["name"].ToString();
                p.Variety = rowView["variety"].ToString();
                p.Location = rowView["location"].ToString();
                p.BuyDate = rowView["buy_date"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(rowView["buy_date"]);
                p.Remark = rowView["remark"].ToString();
                p.ImageUrl = rowView["image_url"].ToString();

                FormPlantOption editForm = new FormPlantOption(p);
                if (editForm.ShowDialog() == DialogResult.OK)
                {
                    LoadData();
                }
            }
        }

        private void addPlantBtn_Click(object sender, EventArgs e)
        {
            FormPlantOption formPlantOption = new FormPlantOption();
            if (formPlantOption.ShowDialog() == DialogResult.OK)
            {
                LoadData();
            }
        }
    }
}
