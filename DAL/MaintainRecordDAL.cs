namespace PlantCareSystem.DAL
{
    using MySqlConnector;
    using PlantCareSystem.Models;
    using PlantCareSystem.DTO;
    using PlantCareSystem.Utils;
    using System.Collections.Generic;
    using System.Data;

    /*
     *  养护记录相关-数据库操作逻辑
     */
    public class MaintainRecordDAL
    {
        // 根据用户id查询该用户所有盆栽下的全部养护记录列表，带出盆栽名称、图片url
        public List<MaintainRecordListDTO> GetRecordByUserId(int userId)
        {
            string sql = @"SELECT mr.record_id,
                        mr.plant_id,
                        p.name,
                        p.image_url,
                        mr.maintain_type,
                        mr.operate_time,
                        mr.remark
                    FROM maintain_records mr
                    INNER JOIN plants p ON mr.plant_id = p.plant_id
                    WHERE p.user_id = @uid 
                    ORDER BY mr.operate_time DESC";

            MySqlParameter[] paras = { new MySqlParameter("@uid", userId) };

            List<MaintainRecordListDTO> list = new List<MaintainRecordListDTO>();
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
                    MaintainRecordListDTO item = new MaintainRecordListDTO
                    {
                        RecordId = Convert.ToInt32(row["record_id"]),
                        PlantId = Convert.ToInt32(row["plant_id"]),
                        MaintainType = row["maintain_type"].ToString(),
                        OperateTime = Convert.ToDateTime(row["operate_time"]),
                        Remark = row["remark"] == DBNull.Value ? "" : row["remark"].ToString(),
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


        // 根据盆栽id查询养护记录列表
        public List<MaintainRecordListDTO> GetRecordByPlantId(int plantId)
        {
            string sql = @"SELECT record_id,plant_id,maintain_type,operate_time,remark 
                           FROM maintain_records 
                           WHERE plant_id = @pid 
                           ORDER BY operate_time DESC";
            MySqlParameter[] paras = { new MySqlParameter("@pid", plantId) };

            List<MaintainRecordListDTO> list = new List<MaintainRecordListDTO>();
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
                    MaintainRecordListDTO item = new MaintainRecordListDTO
                    {
                        RecordId = Convert.ToInt32(row["record_id"]),
                        PlantId = Convert.ToInt32(row["plant_id"]),
                        MaintainType = row["maintain_type"].ToString(),
                        OperateTime = Convert.ToDateTime(row["operate_time"]),
                        Remark = row["remark"] == DBNull.Value ? "" : row["remark"].ToString(),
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

        // 新增养护记录，返回自增主键
        public int AddRecord(MaintainRecord model)
        {
            string sql = @"INSERT INTO maintain_records(plant_id,maintain_type,operate_time,remark)
                           VALUES(@pid,@type,@optTime,@remark)";
            MySqlParameter[] paras =
            {
                new MySqlParameter("@pid",model.PlantId),
                new MySqlParameter("@type",model.MaintainType),
                new MySqlParameter("@optTime",model.OperateTime),
                new MySqlParameter("@remark",model.Remark)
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

        // 删除单条养护记录
        public bool DelRecord(int recordId)
        {
            string sql = "DELETE FROM maintain_records WHERE record_id=@rid";
            MySqlParameter[] paras = { new MySqlParameter("@rid", recordId) };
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

        //修改
        public int UpdateRecord(MaintainRecord record)
        {
            string sql = @"UPDATE maintain_records
                   SET plant_id=@plant_id, maintain_type=@maintain_type, operate_time=@operate_time, remark=@remark
                   WHERE record_id=@record_id";
            MySqlParameter[] paras =
            {
        new MySqlParameter("@record_id", record.RecordId),
        new MySqlParameter("@plant_id", record.PlantId),
        new MySqlParameter("@maintain_type", record.MaintainType),
        new MySqlParameter("@operate_time", record.OperateTime),
        new MySqlParameter("@remark", record.Remark)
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

        //统计养护数
        public int GetRecordCountByUserId(int userId)
        {
            string sql = @"SELECT COUNT(*)
                   FROM maintain_records mr
                   INNER JOIN plants p ON mr.plant_id = p.plant_id
                   WHERE p.user_id=@uid";
            using (MySqlConnection conn = DBHelper.GetConn())
            {
                MySqlCommand cmd = new MySqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@uid", userId);
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

    }
}
