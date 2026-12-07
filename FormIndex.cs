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
    public partial class FormIndex : Form
    {
        public FormIndex()
        {
            InitializeComponent();
        }

        private void FormIndex_Load(object sender, EventArgs e)
        {
            int uid = CurrentUser.UserId;

            PlantBLL plantBll = new PlantBLL();
            MaintainRecordBLL recordBll = new MaintainRecordBLL();
            RemindSettingBLL remindBll = new RemindSettingBLL();

            int plantTotal = plantBll.GetPlantCountByUserId(uid);
            int recordTotal = recordBll.GetRecordCountByUserId(uid);
            int unRemindCount = remindBll.GetUnTriggeredRemindCount(uid);

            HelloLabel.Text = "你好，" + CurrentUser.Username + "!";//替换标题

            plantNum.Text = plantTotal.ToString();
            maintainNum.Text = recordTotal.ToString();
            remindNum.Text = unRemindCount.ToString();
        }
    }
}
