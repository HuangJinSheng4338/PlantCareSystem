using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlantCareSystem.DTO
{
    public class MaintainRecordListDTO
    {
        //盆栽表字段
        public string Name { get; set; }
        public string ImageUrl { get; set; }
        //记录表字段
        public int RecordId { get; set; }
        public int PlantId { get; set; }
        public string MaintainType { get; set; }
        public DateTime OperateTime { get; set; }
        public string Remark { get; set; }

    }
}
