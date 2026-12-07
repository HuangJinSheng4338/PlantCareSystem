using AlibabaCloud.OSS.V2;
using AlibabaCloud.OSS.V2.Credentials;
using AlibabaCloud.OSS.V2.Models;
using System;
using System.Configuration;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PlantCareSystem.Utils
{
    public class OssHelper
    {
        private readonly string _endpoint;
        private readonly string _accessKeyId;
        private readonly string _accessKeySecret;
        private readonly string _bucketName;
        private readonly string _region = "cn-beijing";

        // 实例类
        public OssHelper()
        {
            _endpoint = ConfigurationManager.AppSettings["OssEndpoint"]?.Trim();
            _accessKeyId = ConfigurationManager.AppSettings["OssAccessKeyId"]?.Trim();
            _accessKeySecret = ConfigurationManager.AppSettings["OssAccessKeySecret"]?.Trim();
            _bucketName = ConfigurationManager.AppSettings["OssBucketName"]?.Trim();
        }

        /// <summary>
        /// 校验配置是否齐全
        /// </summary>
        public bool CheckConfig()
        {
            return !string.IsNullOrWhiteSpace(_endpoint)
                   && !string.IsNullOrWhiteSpace(_accessKeyId)
                   && !string.IsNullOrWhiteSpace(_accessKeySecret)
                   && !string.IsNullOrWhiteSpace(_bucketName);
        }

        /// <summary>
        /// 上传本地图片到OSS
        /// </summary>
        /// <param name="localFilePath">本地文件全路径</param>
        /// <param name="fileName">oss内文件名</param>
        /// <returns>文件访问URL，失败返回null</returns>
        public async Task<string> UploadImageAsync(string localFilePath, string fileName)
        {
            if (!CheckConfig())
            {
                MessageBox.Show("OSS 配置读取失败！请检查 app.config。", "配置错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }

            if (!File.Exists(localFilePath))
            {
                MessageBox.Show("本地文件不存在：" + localFilePath, "文件错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }

            try
            {
                var cfg = new AlibabaCloud.OSS.V2.Configuration
                {
                    CredentialsProvider = new StaticCredentialsProvider(_accessKeyId, _accessKeySecret),
                    Region = _region,
                    Endpoint = _endpoint
                };


                using var client = new Client(cfg);
                string objectKey = $"PlantCareSystem/{fileName}";

                var putResp = await client.PutObjectFromFileAsync(new PutObjectRequest
                {
                    Bucket = _bucketName,
                    Key = objectKey
                }, localFilePath);

                if (putResp.StatusCode == 200)
                {
                    // 标准外网访问地址：bucket.endpoint/key
                    string url = $"https://{_bucketName}.{_endpoint}/{objectKey}";
                    return url;
                }

                MessageBox.Show($"上传失败，HTTP状态码：{putResp.StatusCode}", "OSS上传失败", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return null;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"OSS异常：\n{ex.Message}", "异常", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }
        }

        // ========== 继续用静态版本，用下面这个静态包装 ==========
        private static OssHelper _instance = new OssHelper();
        public static Task<string> UploadImageStaticAsync(string localFilePath, string fileName)
        {
            return _instance.UploadImageAsync(localFilePath, fileName);
        }
    }
}
