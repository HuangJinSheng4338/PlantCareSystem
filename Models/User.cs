
namespace PlantCareSystem.Models
{
    public class User
    {
        /*
         *  用户-数据库实体类（模型层）
         */

        //用户id
        public int UserId { get; set; }

        //用户名
        public string Username { get; set; }

        //密码
        public string Password { get; set; }

        //创建时间
        public DateTime CreateTime { get; set; }
    }
}
