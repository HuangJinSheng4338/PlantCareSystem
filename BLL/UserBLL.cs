
using PlantCareSystem.DAL;
using PlantCareSystem.Models;

namespace PlantCareSystem.BLL
{
    /*
     *  用户相关-逻辑处理（业务逻辑层）
     */
    public class UserBLL
    {
        private UserDAL dal = new UserDAL();//创建数据库层对象

        //注册
        public int Register(User user)
        {
            if (string.IsNullOrWhiteSpace(user.Username)) throw new Exception("账号不能为空");
            if (string.IsNullOrWhiteSpace(user.Password)) throw new Exception("密码不能为空");

            //调用UserDAL对象的方法实现具体功能（注意返回值类型）
            if (dal.IsUserNameExists(user.Username)) throw new Exception("账号已存在");
            return dal.Register(user);
        }

        //登录
        public User Login(string uname, string pwd)
        {
            if (string.IsNullOrWhiteSpace(uname) || string.IsNullOrWhiteSpace(pwd))
                throw new Exception("账号或密码不能为空");
            User u = dal.Login(uname, pwd);
            if (u == null) throw new Exception("账号或密码错误");
            return u;
        }
    }
}
