namespace PlantCareSystem.BLL
{
    using PlantCareSystem.DAL;
    using PlantCareSystem.Models;
    using PlantCareSystem.DTO;
    using System.Collections.Generic;

    /*
     * 养护记录业务逻辑层
     */
    public class MaintainRecordBLL
    {
        private MaintainRecordDAL dal = new MaintainRecordDAL();

        //根据盆栽ID获取养护记录（时间倒序）
        public List<MaintainRecordListDTO> GetRecordByUserId(int userId)
        {
            return dal.GetRecordByUserId(userId);
        }

        // 新增养护记录，返回新增记录ID
        public int AddRecord(MaintainRecord model)
        {
            // 简单业务校验示例
            if (model.PlantId <= 0 || string.IsNullOrWhiteSpace(model.MaintainType))
            {
                return 0;
            }
            return dal.AddRecord(model);
        }

        //修改
        public int UpdateRecord(MaintainRecord record)
        {
            return dal.UpdateRecord(record);
        }

        // 删除单条养护记录
        public bool DelRecord(int recordId)
        {
            if (recordId <= 0)
                return false;
            return dal.DelRecord(recordId);
        }

        //统计养护数
        public int GetRecordCountByUserId(int userId)
        {
            return dal.GetRecordCountByUserId(userId);
        }

    }
}
