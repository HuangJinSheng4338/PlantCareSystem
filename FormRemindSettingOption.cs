using PlantCareSystem.BLL;
using PlantCareSystem.Models;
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
    public partial class FormRemindSettingOption : Form
    {
        RemindSettingBLL remindBll = new RemindSettingBLL();
        PlantBLL plantBll = new PlantBLL();

        public FormRemindSettingOption()
        {
            InitializeComponent();
        }

        private void FormReminSettingOption_Load(object sender, EventArgs e)
        {
            // 加载用户盆栽下拉
            List<Plant> dtPlant = plantBll.GetPlantSelectList(CurrentUser.UserId);
            // 绑定下拉框
            plantIdBox.DataSource = dtPlant;
            plantIdBox.DisplayMember = "Name";       // 界面显示：盆栽名称
            plantIdBox.ValueMember = "PlantId";      // 选中值：盆栽ID

            // 时间控件配置
            // dtpTargetRemindTime：年月日
            dtpTargetRemindTime.Format = DateTimePickerFormat.Short;
            // dtpTargetRemindTime2：时分秒
            dtpTargetRemindTime2.Format = DateTimePickerFormat.Custom;
            dtpTargetRemindTime2.CustomFormat = "HH:mm:ss";
            dtpTargetRemindTime2.ShowUpDown = true;

            // 新增默认：当前时间一小时后
            DateTime defaultTime = DateTime.Now.AddHours(1);
            dtpTargetRemindTime.Value = defaultTime;
            dtpTargetRemindTime2.Value = defaultTime;
        }

        private void recordOptionBtn_Click(object sender, EventArgs e)
        {
            // 合并日期+时间（带上秒）
            DateTime selectFullTime = new DateTime(
                dtpTargetRemindTime.Value.Year,
                dtpTargetRemindTime.Value.Month,
                dtpTargetRemindTime.Value.Day,
                dtpTargetRemindTime2.Value.Hour,
                dtpTargetRemindTime2.Value.Minute,
                dtpTargetRemindTime2.Value.Second);

            // 校验：提醒时间必须大于当前时间
            if (selectFullTime <= DateTime.Now)
            {
                MessageBox.Show("提醒时间必须大于当前时间，请重新选择！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            RemindSetting model = new RemindSetting
            {
                PlantId = Convert.ToInt32(plantIdBox.SelectedValue),
                RemindType = remindTypeBox.Text,
                TargetRemindTime = selectFullTime,
                IsEnable = true,
                IsTriggered = false
            };

            // 仅新增逻辑
            int newId = remindBll.AddSetting(model);
            if (newId > 0)
            {
                DialogResult = DialogResult.OK;
                Close();
            }
            else
            {
                MessageBox.Show("新增失败");
            }
        }
    }
}
