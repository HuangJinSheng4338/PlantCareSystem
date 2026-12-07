using MySqlConnector;
using System.Configuration;

namespace PlantCareSystem.Utils
{
    /*
     *  static 类：不能被实例化（不能 new DBHelper()），所有成员都必须静态，适合做纯工具类。
     *  public：允许其他项目（如 BLL、UI 层）调用。
     */
    public static class DBHelper
    {
        /*
         *  数据库连接帮助类，全局共用
         */

        //private static readonly：私有、静态、只读。只在类加载时读取一次，性能好，也防止被外部或代码意外修改。
        //从配置文件（App.config）的<appSettings> 节点读取名为 connStr 的键值。
        private static readonly string ConnStr = ConfigurationManager.AppSettings["connStr"] ?? throw new InvalidOperationException("未能在配置文件中找到 connStr。");

        //创建 MySqlConnection 对象，传入连接字符串。
        //判断连接状态：如果当前是关闭的（Closed），就打开连接。
        //返回这个已经打开的连接对象。
        public static MySqlConnection GetConn()
        {
            MySqlConnection conn = new MySqlConnection(ConnStr);
            if (conn.State == System.Data.ConnectionState.Closed)
                conn.Open();
            return conn;
        }
    }
}
