using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlantCareSystem.Utils
{
    //链接图片下载显示工具
    public static class ImageHelper
    {
        public static async Task<Image> LoadImageFromUrlAsync(string url)
        {
            if (string.IsNullOrWhiteSpace(url)) return null;
            try
            {
                using (var client = new HttpClient())
                {
                    // 下载图片的字节数据
                    byte[] data = await client.GetByteArrayAsync(url);
                    using (var ms = new System.IO.MemoryStream(data))
                    {
                        // 把字节流转换为 Image 对象
                        return Image.FromStream(ms);
                    }
                }
            }
            catch (Exception ex)
            {
                // 下载失败返回 null（可以在调试输出里看看原因）
                System.Diagnostics.Debug.WriteLine("图片下载失败：" + ex.Message);
                return null;
            }
        }
    }
}
