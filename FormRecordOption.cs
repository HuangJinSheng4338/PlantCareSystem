using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using PlantCareSystem.BLL;
using PlantCareSystem.Models;

namespace PlantCareSystem
{
    public partial class FormRecordOption : Form
    {
        private MaintainRecord editModel; //保存编辑对象

        public FormRecordOption()
        {
            InitializeComponent();
        }

        // 编辑：传入要修改的养护记录
        public FormRecordOption(MaintainRecord model)
        {
            InitializeComponent();
            editModel = model;
            titleLabel.Text = "编辑养护记录";
        }


        private void FormRecordOption_Load(object sender, EventArgs e)
        {
            PlantBLL plantbll = new PlantBLL();
            try
            {
                // 获取当前用户所有盆栽（id+名称）
                List<Plant> plantList = plantbll.GetPlantSelectList(CurrentUser.UserId);

                // 绑定下拉框
                plantIdBox.DataSource = plantList;
                plantIdBox.DisplayMember = "Name";       // 界面显示：盆栽名称
                plantIdBox.ValueMember = "PlantId";      // 选中值：盆栽ID

                // 如果是编辑模式，回填数据
                if (editModel != null)
                {
                    plantIdBox.SelectedValue = editModel.PlantId;
                    maintainTypeBox.Text = editModel.MaintainType;
                    remarkBox.Text = editModel.Remark;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("加载盆栽下拉列表失败：" + ex.Message);
            }
        }

        private void recordOptionBtn_Click(object sender, EventArgs e)
        {
            // 下拉框选中的盆栽ID
            if (plantIdBox.SelectedValue == null)
            {
                MessageBox.Show("请选择盆栽！");
                return;
            }
            if (string.IsNullOrWhiteSpace(maintainTypeBox.Text))
            {
                MessageBox.Show("请填写养护类型！");
                return;
            }

            int pid = Convert.ToInt32(plantIdBox.SelectedValue);

            MaintainRecord record = new MaintainRecord();
            record.PlantId = pid;
            record.MaintainType = maintainTypeBox.Text.Trim();
            record.Remark = remarkBox.Text.Trim();

            MaintainRecordBLL bll = new MaintainRecordBLL();
            int affectRows;

            if (editModel == null)
            {
                // 新增：赋值当前时间
                record.OperateTime = DateTime.Now;
                affectRows = bll.AddRecord(record);
            }
            else
            {
                // 编辑：保留原来的养护时间，不更新
                record.RecordId = editModel.RecordId;
                record.OperateTime = editModel.OperateTime;
                affectRows = bll.UpdateRecord(record);
            }

            if (affectRows > 0)
            {
                MessageBox.Show(editModel == null ? "添加养护记录成功" : "修改养护记录成功");
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                MessageBox.Show(editModel == null ? "添加失败" : "修改失败");
            }
        }
    }
}
