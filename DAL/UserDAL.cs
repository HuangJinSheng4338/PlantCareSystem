using MySqlConnector;
using PlantCareSystem.Models;
using PlantCareSystem.Utils;

namespace PlantCareSystem.DAL
{
    /*
     *  用户相关-数据库操作逻辑（数据访问层/数据库层）
     */
    public class UserDAL
    {
        //注册,返回user_id
        public int Register(User user)
        {
            //sql模板：参数化SQL
            string sql = "INSERT INTO user_info(username,password) VALUES(@uname,@pwd)";

            //MySqlConnection 是数据库连接，属于非托管资源（操作系统的网络通道），用完必须释放、关闭。
            //using的作用：出了这个大括号范围，自动帮你释放、关闭 conn，不用手动写 conn.Close()、conn.Dispose()。
            using (MySqlConnection conn = DBHelper.GetConn())//创建数据库引擎conn
            {
                //使用 数据引擎conn 和 sql语句模板 创建 cmd 对象
                //作用：封装一条要发给 MySQL 执行的 SQL 命令
                MySqlCommand cmd = new MySqlCommand(sql, conn);

                //密码加密
                string encryptPassword = MD5Util.GetMD5(user.Password);


                //为cmd对象的sql模板语句添加具体值
                cmd.Parameters.AddWithValue("@uname", user.Username);
                cmd.Parameters.AddWithValue("@pwd", encryptPassword);

                //执行：执行增、删、改的 SQL，不返回查询结果集，返回【受影响的行数】
                cmd.ExecuteNonQuery();

                //CommandText就是cmd对象里面存放SQL语句的属性，覆盖掉刚才INSERT那条 SQL
                //LAST_INSERT_ID()是MySQL内置函数：拿到当前这条连接里，刚刚自动生成的自增主键id
                cmd.CommandText = "SELECT LAST_INSERT_ID()";
                return Convert.ToInt32(cmd.ExecuteScalar());//返回主键user_id
            }
        }

        //登录查询-方法
        public User Login(string username, string pwd)
        {
            string sql = "SELECT * FROM user_info WHERE username=@uname AND password=@pwd";
            using (MySqlConnection conn = DBHelper.GetConn())
            {
                MySqlCommand cmd = new MySqlCommand(sql, conn);

                //密码加密
                string encryptPassword = MD5Util.GetMD5(pwd);

                cmd.Parameters.AddWithValue("@uname", username);
                cmd.Parameters.AddWithValue("@pwd", encryptPassword);

                //创建数据读取器对象接收返回数据：dr是MySqlDataReader对象，用来逐行读取数据库查询返回的数据。
                MySqlDataReader dr = cmd.ExecuteReader();//查询语句会返回具体的数据

                if (dr.Read())//如果查询到了具体数据
                {
                    //C# 的对象初始化器
                    //new User()先创建一个User对象；
                    //大括号{ }里面，给这个对象的各个属性直接赋值。
                    User u = new User()
                    {
                        UserId = Convert.ToInt32(dr["user_id"]),
                        Username = dr["username"]?.ToString() ?? string.Empty,
                        Password = dr["password"]?.ToString() ?? string.Empty,
                    };

                    //dr.Close()的作用：关闭这个数据读取器，释放它占用的数据库资源。
                    dr.Close();
                    return u;
                }
                dr.Close();
                return null;
            }
        }

        //账号是否存在
        public bool IsUserNameExists(string username)
        {
            string sql = "SELECT COUNT(*) FROM user_info WHERE username=@uname";
            using (MySqlConnection conn = DBHelper.GetConn())
            {
                MySqlCommand cmd = new MySqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@uname", username);
                int cnt = Convert.ToInt32(cmd.ExecuteScalar());
                return cnt > 0;
            }
        }
    }
}
