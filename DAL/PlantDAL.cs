using MySqlConnector;
using PlantCareSystem.Models;
using PlantCareSystem.Utils;
using System.Data;

namespace PlantCareSystem.DAL
{
    /*
     *  盆栽相关-数据库操作逻辑
     */
    public class PlantDAL
    {
        //新增盆栽，绑定用户id，返回plant_id
        public int Add(Plant plant)
        {
            string sql = "INSERT INTO plants(user_id,name,variety,location,buy_date,remark,image_url) VALUES(@uid,@name,@var,@loc,@buy,@rem,@img)";
            using (MySqlConnection conn = DBHelper.GetConn())
            {
                MySqlCommand cmd = new MySqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@uid", plant.UserId);
                cmd.Parameters.AddWithValue("@name", plant.Name);
                cmd.Parameters.AddWithValue("@var", plant.Variety);
                cmd.Parameters.AddWithValue("@loc", plant.Location);
                cmd.Parameters.AddWithValue("@buy", plant.BuyDate);
                cmd.Parameters.AddWithValue("@rem", plant.Remark);
                cmd.Parameters.AddWithValue("@img", plant.ImageUrl ?? (object)DBNull.Value);
                cmd.ExecuteNonQuery();
                cmd.CommandText = "SELECT LAST_INSERT_ID()";
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        //查询该用户所有盆栽
        public DataTable GetListByUserId(int userId)
        {
            string sql = "SELECT * FROM plants WHERE user_id=@uid ORDER BY create_time DESC";
            using (MySqlConnection conn = DBHelper.GetConn())
            {
                //MySqlDataAdapter是多个MySqlCommand的上层封装（离线数据）
                //MySqlDataAdapter da = new MySqlDataAdapter(sql, conn);
                //等价于
                //MySqlDataAdapter da = new MySqlDataAdapter();
                //da.SelectCommand = new MySqlCommand(sql, conn);
                MySqlDataAdapter da = new MySqlDataAdapter(sql, conn);

                //MySqlDataAdapter 内部持有一个或多个 MySqlCommand：
                //MySqlDataAdapter
                //    ├── SelectCommand(MySqlCommand) ← 查询用
                //    ├── InsertCommand(MySqlCommand) ← 回写插入用
                //    ├── UpdateCommand(MySqlCommand) ← 回写更新用
                //    └── DeleteCommand(MySqlCommand) ← 回写删除用
                da.SelectCommand.Parameters.AddWithValue("@uid", userId);

                //DataTable是System.Data命名空间下的类，表示内存中的一张二维表（有列、有行、有约束）。
                //new DataTable()创建一个空表：此时它没有任何列、没有任何行。
                //它不依赖数据库连接，是纯内存对象，可以脱离数据库独立存在（这就是"离线数据"的含义）。
                DataTable dt = new DataTable();//创建内存空表

                //da是一个MySqlDataAdapter，构造时已经带上了SELECT语句和连接。
                //Fill(dt)做了一连串动作：
                //1.打开连接（如果还没打开）
                //2.执行 SelectCommand 里的 SELECT 语句
                //3.读取结果集的元数据（列名、列类型）
                //4.如果 dt 是空表 → 自动根据结果集创建列
                //5.逐行把数据写入 dt
                //6.关闭连接（如果 Fill 之前是关闭的）
                //7.返回本次填充的行数（int）
                da.Fill(dt);//把da查询到的数据集填充到dt中

                return dt;
            }
        }

        //删除盆栽
        public bool Delete(int plantId)
        {
            string sql = "DELETE FROM plants WHERE plant_id=@pid";
            using (MySqlConnection conn = DBHelper.GetConn())
            {
                MySqlCommand cmd = new MySqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@pid", plantId);
                return cmd.ExecuteNonQuery() > 0;   // 删到至少 1 行才返回 true
            }
        }

        //修改盆栽信息
        public bool Update(Plant plant)
        {
            string sql = @"UPDATE plants 
               SET name = @name, variety = @var, location = @loc, buy_date = @buy, remark = @rem, image_url = @img
               WHERE plant_id = @pid AND user_id = @uid";

            using (MySqlConnection conn = DBHelper.GetConn())
            {
                MySqlCommand cmd = new MySqlCommand(sql, conn);

                // 传入修改后的数据
                cmd.Parameters.AddWithValue("@name", plant.Name);
                cmd.Parameters.AddWithValue("@var", plant.Variety);
                cmd.Parameters.AddWithValue("@loc", plant.Location);
                cmd.Parameters.AddWithValue("@buy", plant.BuyDate);
                cmd.Parameters.AddWithValue("@rem", plant.Remark);
                cmd.Parameters.AddWithValue("@img", plant.ImageUrl ?? (object)DBNull.Value);

                // 传入定位条件：盆栽ID和所属用户ID（防止用户恶意修改别人的盆栽）
                cmd.Parameters.AddWithValue("@pid", plant.PlantId);
                cmd.Parameters.AddWithValue("@uid", plant.UserId);

                // 如果受影响行数大于0，说明修改成功
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        //获取下拉框盆栽信息
        public List<Plant> GetPlantSelectList(int userId)
        {
            string sql = @"SELECT plant_id, name FROM plants WHERE user_id = @uid";
            MySqlParameter[] paras = { new MySqlParameter("@uid", userId) };
            List<Plant> list = new List<Plant>();
            MySqlConnection conn = DBHelper.GetConn();
            try
            {
                MySqlCommand cmd = new MySqlCommand(sql, conn);
                cmd.Parameters.AddRange(paras);
                MySqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    list.Add(new Plant
                    {
                        PlantId = Convert.ToInt32(reader["plant_id"]),
                        Name = reader["name"].ToString()
                    });
                }
                reader.Close();
            }
            finally
            {
                conn.Close();
            }
            return list;
        }


        //统计当前用户盆栽总数
        public int GetPlantCountByUserId(int userId)
        {
            string sql = "SELECT COUNT(*) FROM plants WHERE user_id=@uid";
            using (MySqlConnection conn = DBHelper.GetConn())
            {
                MySqlCommand cmd = new MySqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@uid", userId);
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

    }
}
