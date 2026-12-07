namespace PlantCareSystem.BLL
{
    using PlantCareSystem.DAL;
    using PlantCareSystem.DTO;
    using PlantCareSystem.Models;
    using System.Collections.Generic;

    /*
     *  提醒设置相关-业务逻辑层
     */
    public class RemindSettingBLL
    {
        RemindSettingDAL dal = new RemindSettingDAL();

        // 根据用户id查询该用户所有提醒设置列表，带出盆栽名称、图片url
        public List<RemindSettingListDTO> GetSettingByUserId(int userId)
        {
            return dal.GetSettingByUserId(userId);
        }

        // 获取到点、启用、未触发的提醒（主窗体Timer轮询检测）
        public List<RemindSetting> GetNeedRemindList(int userId)
        {
            return dal.GetNeedRemindList(userId);
        }

        //根据盆栽id获取盆栽名称
        public string GetPlantName(int pId)
        {
            return dal.GetPlantName(pId);
        }


        // 新增提醒设置
        public int AddSetting(RemindSetting model)
        {
            return dal.AddSetting(model);
        }

        // 删除单条提醒设置
        public bool DelSetting(int remindId)
        {
            return dal.DelSetting(remindId);
        }

        // 修改提醒设置
        public int UpdateSetting(RemindSetting model)
        {
            return dal.UpdateSetting(model);
        }

        // 标记提醒为已触发，防止重复弹窗
        public int MarkTriggered(int remindId)
        {
            return dal.MarkTriggered(remindId);
        }

        //查找启用且未提醒的数量
        public int GetUnTriggeredRemindCount(int userId)
        {
            return dal.GetUnTriggeredRemindCount(userId);
        }

    }
}
