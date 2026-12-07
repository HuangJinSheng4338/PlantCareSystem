using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlantCareSystem.DTO
{
    // 提醒设置列表DTO：页面展示用，关联带出盆栽名称、图片
    public class RemindSettingListDTO
    {

        // 提醒配置ID
        public int RemindId { get; set; }

        // 关联盆栽ID
        public int PlantId { get; set; }

        // 提醒类型：浇水提醒 / 施肥提醒
        public string RemindType { get; set; }

        // 指定的目标提醒时间
        public DateTime TargetRemindTime { get; set; }

        // 是否启用该提醒：true启用，false关闭
        public bool IsEnable { get; set; }

        // 是否已触发弹窗：true已提醒过，false未提醒
        public bool IsTriggered { get; set; }

        // 盆栽名称
        public string Name { get; set; }

        // 盆栽图片地址url
        public string ImageUrl { get; set; }
    }
}

