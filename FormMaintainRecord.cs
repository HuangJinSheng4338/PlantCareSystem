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
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace PlantCareSystem
{
    public partial class FormMaintainRecord : Form
    {
        public FormMaintainRecord()
        {
            InitializeComponent();

            //删除全部列（包括后端返回却没用的）
            recordList.AutoGenerateColumns = false;
            recordList.Columns.Clear();

            // 1.图片列
            DataGridViewImageColumn colImage = new DataGridViewImageColumn();
            colImage.Name = "colImage";
            colImage.HeaderText = "图片";
            colImage.ImageLayout = DataGridViewImageCellLayout.Zoom;
            colImage.Width = 80;
            colImage.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            recordList.Columns.Add(colImage);

            // 2.盆栽名称
            DataGridViewTextBoxColumn colName = new DataGridViewTextBoxColumn();
            colName.Name = "Name";
            colName.HeaderText = "盆栽名称";
            colName.DataPropertyName = "Name";
            recordList.Columns.Add(colName);

            // 3.养护类型
            DataGridViewTextBoxColumn colMaintainType = new DataGridViewTextBoxColumn();
            colMaintainType.Name = "MaintainType";
            colMaintainType.HeaderText = "养护类型";
            colMaintainType.DataPropertyName = "MaintainType";
            recordList.Columns.Add(colMaintainType);

            // 4.养护操作时间
            DataGridViewTextBoxColumn colOperateTime = new DataGridViewTextBoxColumn();
            colOperateTime.Name = "OperateTime";
            colOperateTime.HeaderText = "养护操作时间";
            colOperateTime.DataPropertyName = "OperateTime";
            recordList.Columns.Add(colOperateTime);

            // 5.备注
            DataGridViewTextBoxColumn colRemark = new DataGridViewTextBoxColumn();
            colRemark.Name = "Remark";
            colRemark.HeaderText = "备注";
            colRemark.DataPropertyName = "Remark";
            recordList.Columns.Add(colRemark);

            // 6.编辑按钮
            DataGridViewButtonColumn colEdit = new DataGridViewButtonColumn();
            colEdit.Name = "recordEdit";
            colEdit.HeaderText = "操作1";
            colEdit.Text = "编辑";
            colEdit.UseColumnTextForButtonValue = true;
            colEdit.FlatStyle = FlatStyle.Flat;
            colEdit.DefaultCellStyle.BackColor = Color.FromArgb(26, 188, 156);
            colEdit.DefaultCellStyle.ForeColor = Color.White;
            colEdit.DefaultCellStyle.SelectionBackColor = Color.FromArgb(22, 160, 133);
            colEdit.DefaultCellStyle.SelectionForeColor = Color.White;
            recordList.Columns.Add(colEdit);

            // 7.删除按钮
            DataGridViewButtonColumn colDel = new DataGridViewButtonColumn();
            colDel.Name = "recordDelete";
            colDel.HeaderText = "操作2";
            colDel.Text = "删除";
            colDel.UseColumnTextForButtonValue = true;
            colDel.FlatStyle = FlatStyle.Flat;
            colDel.DefaultCellStyle.BackColor = Color.FromArgb(231, 76, 60);
            colDel.DefaultCellStyle.ForeColor = Color.White;
            colDel.DefaultCellStyle.SelectionBackColor = Color.FromArgb(192, 57, 43);
            colDel.DefaultCellStyle.SelectionForeColor = Color.White;
            recordList.Columns.Add(colDel);
        }

        //图片列加载
        private async void RecordList_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < 0 || recordList.Columns[e.ColumnIndex].Name != "colImage")
                return;

            DataGridViewRow row = recordList.Rows[e.RowIndex];
            if (row.Tag != null)
                return;
            row.Tag = true;

            try
            {
                var rowData = row.DataBoundItem as MaintainRecordListDTO;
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
                    var cell = recordList.Rows[e.RowIndex].Cells[e.ColumnIndex];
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
                MaintainRecordBLL bll = new MaintainRecordBLL();
                var dataList = bll.GetRecordByUserId(CurrentUser.UserId);

                recordList.DataSource = null;
                recordList.DataSource = dataList;

                recordList.RowTemplate.Height = 60;

                recordList.CellPainting -= RecordList_CellPainting;
                recordList.CellPainting += RecordList_CellPainting;
            }
            catch (Exception ex)
            {
                MessageBox.Show("加载养护记录列表失败：" + ex.Message);
            }
        }

        private void FormMaintainRecord_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        //单击单元格方法
        private void recordList_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            MaintainRecordListDTO rowData = recordList.Rows[e.RowIndex].DataBoundItem as MaintainRecordListDTO;
            if (rowData == null) return;

            int recordId = rowData.RecordId;
            string plantName = rowData.Name;

            // 删除养护记录
            if (recordList.Columns[e.ColumnIndex].Name == "recordDelete")
            {
                if (MessageBox.Show($"确定要删除盆栽【{plantName}】的这条养护记录吗？", "提示", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    MaintainRecordBLL bll = new MaintainRecordBLL();
                    if (bll.DelRecord(recordId))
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

            // 编辑养护记录
            if (recordList.Columns[e.ColumnIndex].Name == "recordEdit")
            {
                MaintainRecord record = new MaintainRecord();
                record.RecordId = rowData.RecordId;
                record.PlantId = rowData.PlantId;
                record.MaintainType = rowData.MaintainType;
                record.OperateTime = rowData.OperateTime;
                record.Remark = rowData.Remark;

                FormRecordOption editForm = new FormRecordOption(record);
                if (editForm.ShowDialog() == DialogResult.OK)
                {
                    LoadData();
                }
            }
        }

        private void addRecordBtn_Click(object sender, EventArgs e)
        {
            FormRecordOption form = new FormRecordOption();
            if (form.ShowDialog() == DialogResult.OK)
            {
                LoadData();
            }
        }
    }
}
