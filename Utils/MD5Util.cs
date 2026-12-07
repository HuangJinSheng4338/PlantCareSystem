using System.Security.Cryptography;
using System.Text;

namespace PlantCareSystem.Utils
{
    public static class MD5Util
    {
        /*
         *  MD5密码加密
         */
        public static string GetMD5(string str)
        {
            using MD5 md5 = MD5.Create();
            byte[] bytes = Encoding.UTF8.GetBytes(str);
            byte[] res = md5.ComputeHash(bytes);
            StringBuilder sb = new StringBuilder();
            foreach (var b in res) sb.Append(b.ToString("x2"));
            return sb.ToString();
        }
    }
}
