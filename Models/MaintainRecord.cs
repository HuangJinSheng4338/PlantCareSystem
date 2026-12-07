
namespace PlantCareSystem.Models
{
    public class MaintainRecord
    {
        /*
         *  养护记录-数据库实体类
         */

        //记录id
        public int RecordId { get; set; }

        //被养护的盆栽id
        public int PlantId { get; set; }

        //养护类型：浇水/施肥/修剪/换盆
        public string MaintainType { get; set; }

        //养护操作时间
        public DateTime OperateTime { get; set; }

        //本次操作备注
        public string Remark { get; set; }
    }
}
