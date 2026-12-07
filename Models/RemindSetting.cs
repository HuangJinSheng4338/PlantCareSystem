
namespace PlantCareSystem.Models
{
    public class RemindSetting
    {
        /*
        - 提醒设置-数据库实体类（指定固定提醒时间）
        */

        //提醒id
        public int RemindId { get; set; }

        //关联盆栽ID
        public int PlantId { get; set; }

        //提醒类型：浇水提醒/施肥提醒
        public string RemindType { get; set; }

        //目标提醒时间
        public DateTime TargetRemindTime { get; set; }

        //是否启用提醒：true启用，false关闭
        public bool IsEnable { get; set; }

        //新增：是否已经触发弹窗，true=已经弹过不再重复提醒
        public bool IsTriggered { get; set; }
    }

}
