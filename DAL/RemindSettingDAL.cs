namespace PlantCareSystem.DAL
{
    using MySqlConnector;
    using PlantCareSystem.Models;
    using PlantCareSystem.DTO;
    using PlantCareSystem.Utils;
    using System.Collections.Generic;
    using System.Data;

    /*
     *  提醒设置相关-数据库操作逻辑
     */
    public class RemindSettingDAL
    {
        // 根据用户id查询该用户所有提醒设置列表，带出盆栽名称、图片url
        public List<RemindSettingListDTO> GetSettingByUserId(int userId)
        {
            string sql = @"SELECT rs.remind_id,
                rs.plant_id,
                p.name,
                p.image_url,
                rs.remind_type,
                rs.target_remind_time,
                rs.is_enable,
                rs.is_triggered
            FROM remind_settings rs
            INNER JOIN plants p ON rs.plant_id = p.plant_id
            WHERE p.user_id = @uid 
            ORDER BY rs.target_remind_time DESC";

            MySqlParameter[] paras = { new MySqlParameter("@uid", userId) };

            List<RemindSettingListDTO> list = new List<RemindSettingListDTO>();
            MySqlConnection conn = DBHelper.GetConn();
            try
            {
                MySqlCommand cmd = new MySqlCommand(sql, conn);
                cmd.Parameters.AddRange(paras);
                DataTable dt = new DataTable();
                MySqlDataAdapter adapter = new MySqlDataAdapter(cmd);
                adapter.Fill(dt);

                foreach (DataRow row in dt.Rows)
                {
                    RemindSettingListDTO item = new RemindSettingListDTO
                    {
                        RemindId = Convert.ToInt32(row["remind_id"]),
                        PlantId = Convert.ToInt32(row["plant_id"]),
                        RemindType = row["remind_type"].ToString(),
                        TargetRemindTime = Convert.ToDateTime(row["target_remind_time"]),
                        IsEnable = Convert.ToBoolean(row["is_enable"]),
                        IsTriggered = Convert.ToBoolean(row["is_triggered"]),
                        Name = row["name"] == DBNull.Value ? "" : row["name"].ToString(),
                        ImageUrl = row["image_url"] == DBNull.Value ? "" : row["image_url"].ToString()
                    };
                    list.Add(item);
                }
            }
            finally
            {
                conn.Close();
            }
            return list;
        }


        // 获取到点、启用、未触发的提醒（给主窗体Timer轮询）
        public List<RemindSetting> GetNeedRemindList(int userId)
        {
            string sql = @"SELECT rs.remind_id,
                        rs.plant_id,
                        rs.remind_type,
                        rs.target_remind_time,
                        rs.is_enable,
                        rs.is_triggered
                    FROM remind_settings rs
                    INNER JOIN plants p ON rs.plant_id = p.plant_id
                    WHERE p.user_id = @uid 
                      AND rs.is_enable = 1 
                      AND rs.is_triggered = 0
                      AND rs.target_remind_time <= NOW()";

            MySqlParameter[] paras = { new MySqlParameter("@uid", userId) };

            List<RemindSetting> list = new List<RemindSetting>();
            MySqlConnection conn = DBHelper.GetConn();
            try
            {
                MySqlCommand cmd = new MySqlCommand(sql, conn);
                cmd.Parameters.AddRange(paras);
                DataTable dt = new DataTable();
                MySqlDataAdapter adapter = new MySqlDataAdapter(cmd);
                adapter.Fill(dt);

                foreach (DataRow row in dt.Rows)
                {
                    RemindSetting item = new RemindSetting
                    {
                        RemindId = Convert.ToInt32(row["remind_id"]),
                        PlantId = Convert.ToInt32(row["plant_id"]),
                        RemindType = row["remind_type"].ToString(),
                        TargetRemindTime = Convert.ToDateTime(row["target_remind_time"]),
                        IsEnable = Convert.ToBoolean(row["is_enable"]),
                        IsTriggered = Convert.ToBoolean(row["is_triggered"])
                    };
                    list.Add(item);
                }
            }
            finally
            {
                conn.Close();
            }
            return list;
        }

        // 新增提醒设置，返回自增主键
        public int AddSetting(RemindSetting model)
        {
            string sql = @"INSERT INTO remind_settings(plant_id,remind_type,target_remind_time,is_enable,is_triggered)
                           VALUES(@pid,@rtype,@tt,@enable,@triggered)";
            MySqlParameter[] paras =
            {
                new MySqlParameter("@pid",model.PlantId),
                new MySqlParameter("@rtype",model.RemindType),
                new MySqlParameter("@tt",model.TargetRemindTime),
                new MySqlParameter("@enable",model.IsEnable ? 1 : 0),
                new MySqlParameter("@triggered",model.IsTriggered ? 1 : 0)
            };
            int newId = 0;
            MySqlConnection conn = DBHelper.GetConn();
            try
            {
                MySqlCommand cmd = new MySqlCommand(sql, conn);
                cmd.Parameters.AddRange(paras);
                cmd.ExecuteNonQuery();
                newId = (int)cmd.LastInsertedId;
            }
            finally
            {
                conn.Close();
            }
            return newId;
        }

        // 删除单条提醒设置
        public bool DelSetting(int remindId)
        {
            string sql = "DELETE FROM remind_settings WHERE remind_id=@rid";
            MySqlParameter[] paras = { new MySqlParameter("@rid", remindId) };
            int rows = 0;
            MySqlConnection conn = DBHelper.GetConn();
            try
            {
                MySqlCommand cmd = new MySqlCommand(sql, conn);
                cmd.Parameters.AddRange(paras);
                rows = cmd.ExecuteNonQuery();
            }
            finally
            {
                conn.Close();
            }
            return rows > 0;
        }

        // 修改提醒设置
        public int UpdateSetting(RemindSetting model)
        {
            string sql = @"UPDATE remind_settings
                   SET plant_id=@plant_id, remind_type=@remind_type, target_remind_time=@tt, is_enable=@enable, is_triggered=@triggered
                   WHERE remind_id=@remind_id";
            MySqlParameter[] paras =
            {
                new MySqlParameter("@remind_id", model.RemindId),
                new MySqlParameter("@plant_id", model.PlantId),
                new MySqlParameter("@remind_type", model.RemindType),
                new MySqlParameter("@tt", model.TargetRemindTime),
                new MySqlParameter("@enable", model.IsEnable ? 1 : 0),
                new MySqlParameter("@triggered", model.IsTriggered ? 1 : 0)
            };
            MySqlConnection conn = DBHelper.GetConn();
            try
            {
                MySqlCommand cmd = new MySqlCommand(sql, conn);
                cmd.Parameters.AddRange(paras);
                return cmd.ExecuteNonQuery();
            }
            finally
            {
                conn.Close();
            }
        }

        //标记为已触发（弹窗后调用）
        public int MarkTriggered(int remindId)
        {
            string sql = @"UPDATE remind_settings SET is_triggered=1 WHERE remind_id=@rid";
            MySqlParameter[] paras =
            {
                new MySqlParameter("@rid", remindId)
            };
            MySqlConnection conn = DBHelper.GetConn();
            try
            {
                MySqlCommand cmd = new MySqlCommand(sql, conn);
                cmd.Parameters.AddRange(paras);
                return cmd.ExecuteNonQuery();
            }
            finally
            {
                conn.Close();
            }
        }

        // 根据盆栽id获取盆栽名称
        public string GetPlantName(int plantId)
        {
            string sql = "SELECT name FROM plants WHERE plant_id = @pid";
            MySqlParameter[] paras = { new MySqlParameter("@pid", plantId) };

            string name = "";
            MySqlConnection conn = DBHelper.GetConn();
            try
            {
                MySqlCommand cmd = new MySqlCommand(sql, conn);
                cmd.Parameters.AddRange(paras);
                object obj = cmd.ExecuteScalar();
                if (obj != null && obj != DBNull.Value)
                {
                    name = obj.ToString();
                }
            }
            finally
            {
                conn.Close();
            }
            return name;
        }

        //查找启用且未提醒的数量
        public int GetUnTriggeredRemindCount(int userId)
        {
            string sql = @"SELECT COUNT(*)
                   FROM remind_settings rs
                   INNER JOIN plants p ON rs.plant_id = p.plant_id
                   WHERE p.user_id=@uid AND rs.is_enable=1 AND rs.is_triggered=0";
            using (MySqlConnection conn = DBHelper.GetConn())
            {
                MySqlCommand cmd = new MySqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@uid", userId);
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

    }
}
