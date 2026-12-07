﻿﻿﻿﻿﻿﻿﻿﻿﻿﻿using PlantCareSystem.BLL;
using PlantCareSystem.DAL;
using PlantCareSystem.DTO;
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
    public partial class FormRemindSetting : Form
    {
        RemindSettingBLL bll = new RemindSettingBLL();
        public FormRemindSetting()
        {
            InitializeComponent();

            //删除全部列（包括后端返回却没用的）
            remindSettingList.AutoGenerateColumns = false;
            remindSettingList.Columns.Clear();

            // 1.图片列
            DataGridViewImageColumn imgCol = new DataGridViewImageColumn();
            imgCol.Name = "colImage";
            imgCol.HeaderText = "图片";
            imgCol.ImageLayout = DataGridViewImageCellLayout.Zoom;
            imgCol.Width = 80;
            imgCol.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            remindSettingList.Columns.Add(imgCol);

            // 2.盆栽名称
            DataGridViewTextBoxColumn colName = new DataGridViewTextBoxColumn();
            colName.Name = "Name";
            colName.HeaderText = "盆栽名称";
            colName.DataPropertyName = "Name"; //绑定DTO字段
            remindSettingList.Columns.Add(colName);

            // 3.提醒类型
            DataGridViewTextBoxColumn colRemindType = new DataGridViewTextBoxColumn();
            colRemindType.Name = "RemindType";
            colRemindType.HeaderText = "提醒类型";
            colRemindType.DataPropertyName = "RemindType";
            remindSettingList.Columns.Add(colRemindType);

            // 4.提醒时间
            DataGridViewTextBoxColumn colTime = new DataGridViewTextBoxColumn();
            colTime.Name = "TargetRemindTime";
            colTime.HeaderText = "提醒时间";
            colTime.DataPropertyName = "TargetRemindTime";
            remindSettingList.Columns.Add(colTime);

            // 5.提醒状态
            DataGridViewTextBoxColumn colState = new DataGridViewTextBoxColumn();
            colState.Name = "IsTriggered";
            colState.HeaderText = "提醒状态";
            colState.DataPropertyName = "IsTriggered";
            remindSettingList.Columns.Add(colState);

            // 6.删除按钮列
            DataGridViewButtonColumn colDel = new DataGridViewButtonColumn();
            colDel.Name = "remindDelete";
            colDel.HeaderText = "操作";
            colDel.Text = "删除";
            colDel.UseColumnTextForButtonValue = true;
            colDel.FlatStyle = FlatStyle.Flat;
            colDel.DefaultCellStyle.BackColor = Color.FromArgb(231, 76, 60);
            colDel.DefaultCellStyle.ForeColor = Color.White;
            colDel.DefaultCellStyle.SelectionBackColor = Color.FromArgb(192, 57, 43);
            colDel.DefaultCellStyle.SelectionForeColor = Color.White;
            remindSettingList.Columns.Add(colDel);
        }

        //图片列加载
        private async void RemindSettingList_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < 0 || remindSettingList.Columns[e.ColumnIndex].Name != "colImage")
                return;

            DataGridViewRow row = remindSettingList.Rows[e.RowIndex];
            if (row.Tag != null)
                return;
            row.Tag = true;

            try
            {
                var rowData = row.DataBoundItem as RemindSettingListDTO;
                if (rowData == null) return;

                string url = rowData.ImageUrl;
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
                    var cell = remindSettingList.Rows[e.RowIndex].Cells[e.ColumnIndex];
                    if (cell is DataGridViewImageCell)
                    {
                        cell.Value = null;
                    }
                }
            }
        }

        //加载列表
        private void LoadData()
        {
            try
            {
                RemindSettingBLL bll = new RemindSettingBLL();
                var dataList = bll.GetSettingByUserId(CurrentUser.UserId);

                // AutoGenerateColumns=false，绑定不会新增任何列，只会填充数据
                remindSettingList.DataSource = null;
                remindSettingList.DataSource = dataList;

                remindSettingList.RowTemplate.Height = 60;

                remindSettingList.CellPainting -= RemindSettingList_CellPainting;
                remindSettingList.CellPainting += RemindSettingList_CellPainting;
            }
            catch (Exception ex)
            {
                MessageBox.Show("加载提醒列表失败：" + ex.Message);
            }
        }

        private void FormRemindSetting_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        private void timerRefreshList_Tick(object sender, EventArgs e)
        {
            LoadData();
        }

        //新增按钮
        private void addRemindBtn_Click(object sender, EventArgs e)
        {
            FormRemindSettingOption frm = new FormRemindSettingOption();
            if (frm.ShowDialog() == DialogResult.OK)
            {
                LoadData();
            }
        }

        // 单元格点击：只保留删除逻辑
        private void remindSettingList_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var rowData = remindSettingList.Rows[e.RowIndex].DataBoundItem as RemindSettingListDTO;
            if (rowData == null) return;

            if (remindSettingList.Columns[e.ColumnIndex].Name == "remindDelete")
            {
                if (MessageBox.Show($"确定删除盆栽【{rowData.Name}】的这条提醒吗？", "提示", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    if (bll.DelSetting(rowData.RemindId))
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
        }


        private void remindSettingList_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            string colName = remindSettingList.Columns[e.ColumnIndex].Name;
            if (colName == "IsTriggered")
            {
                if (e.Value is bool val)
                {
                    e.Value = val ? "已提醒" : "";
                    e.FormattingApplied = true;
                }
            }
            else if (colName == "TargetRemindTime")
            {
                if (e.Value is DateTime dt)
                {
                    e.Value = dt.ToString("yyyy-MM-dd HH:mm:ss");
                    e.FormattingApplied = true;
                }
            }
        }

    }
}
