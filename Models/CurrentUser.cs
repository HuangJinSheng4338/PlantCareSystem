using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlantCareSystem.Models
{
    // 全局当前登录用户信息
    public static class CurrentUser
    {
        //用户 ID
        public static int UserId { get; set; }

        //用户名
        public static string Username { get; set; }

        //头像
        public static string Avatar { get; set; }

        // 如果后续需要保存其他信息，比如角色、头像等，都可以往这里加
        // public static string Role { get; set; }
    }
}
