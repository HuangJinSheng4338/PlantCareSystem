using PlantCareSystem.DAL;
using PlantCareSystem.Models;
using System.Data;

namespace PlantCareSystem.BLL
{
    /*
     *  盆栽相关-逻辑处理（业务逻辑层）
     */
    public class PlantBLL
    {
        private PlantDAL dal = new PlantDAL();

        //新增盆栽
        public int AddPlant(Plant p)
        {
            if (string.IsNullOrWhiteSpace(p.Name)) throw new Exception("盆栽名称不能为空");
            return dal.Add(p);
        }

        //获取我的盆栽列表
        public DataTable GetMyPlant(int userId)
        {
            return dal.GetListByUserId(userId);
        }

        //获取下拉框盆栽信息
        public List<Plant> GetPlantSelectList(int userId)
        {
            return dal.GetPlantSelectList(userId);
        }

        //删除盆栽
        public bool DelPlant(int pid)
        {
            bool ok = dal.Delete(pid);
            if (!ok) throw new Exception("该盆栽不存在或已被删除");
            return true;
        }

        //更新盆栽
        public bool UpdatePlant(Plant plant)
        {
            bool ok = dal.Update(plant);
            if (!ok) throw new Exception("更新失败");
            return true;
        }

        //统计盆栽数
        public int GetPlantCountByUserId(int userId)
        {
            return dal.GetPlantCountByUserId(userId);
        }

    }
}
