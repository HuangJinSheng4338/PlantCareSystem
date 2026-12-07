using StackExchange.Redis;
using System;
using System.Collections.Concurrent;
using System.Configuration;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using System.Security.Cryptography;

namespace PlantCareSystem.Utils
{
    /// <summary>
    /// 图形验证码工具
    /// </summary>
    public static class CaptchaHelper
    {
        // ==================== 配置 & 存储 ====================
        public static bool UseRedis { get; private set; }//是否使用redis
        public static ConnectionMultiplexer Redis { get; private set; }//redis引擎对象

        //初始化定义
        private const string Chars = "23456789ABCDEFGHJKLMNPQRSTUVWXYZ";//字符集
        private const int ExpireSeconds = 180;   // 有效期 180 秒
        private const int MaxFailCount = 3;     // 最多错 3 次
        private const string KeyPrefix = "captcha:";//密钥前缀

        // 内存存储（UseRedis=false时用）
        private static readonly ConcurrentDictionary<string, (string Answer, int Fail, DateTime Expire)> _mem
            = new ConcurrentDictionary<string, (string, int, DateTime)>();

        // ==================== 静态构造方法：自动读配置并连 Redis ====================
        static CaptchaHelper()
        {
            try
            {
                bool useRedis = bool.TryParse(ConfigurationManager.AppSettings["UseRedis"], out var b) && b;
                string conn = ConfigurationManager.AppSettings["RedisConn"];

                if (useRedis && !string.IsNullOrWhiteSpace(conn))
                {
                    Redis = ConnectionMultiplexer.Connect(conn);
                    UseRedis = Redis != null && Redis.IsConnected;
                }
            }
            catch (Exception ex)
            {
                // 静态构造内绝不向外抛异常，失败自动降级为内存
                UseRedis = false;
                Redis = null;
                System.Diagnostics.Debug.WriteLine("[CaptchaHelper] Redis 连接失败，使用内存存储：" + ex.Message);
            }
        }

        // ==================== 生成验证码 ====================
        /// <summary>
        /// 生成验证码，返回 (id, 图片)
        /// </summary>
        public static (string Id, Bitmap Img) Generate(int w = 160, int h = 45, int len = 4)
        {
            string id = Guid.NewGuid().ToString("N");
            string answer = RandomCode(len);//生成随机字符
            Bitmap bmp = Draw(answer, w, h);//画出图片

            if (UseRedis && Redis != null && Redis.IsConnected)
            {
                try
                {
                    var db = Redis.GetDatabase();
                    string key = KeyPrefix + id;

                    // 确保 key 不为空
                    if (string.IsNullOrEmpty(key))
                        throw new ArgumentException("Redis key 不能为空");

                    // 使用正确的 HashSet 重载，确保参数合法
                    var entries = new HashEntry[]
                    {
                        new HashEntry("a", answer),
                        new HashEntry("f", "0")
                    };

                    db.HashSet(key, entries);
                    db.KeyExpire(key, TimeSpan.FromSeconds(ExpireSeconds));
                }
                catch (Exception ex)
                {
                    // 如果 Redis 写入失败，降级到内存存储，保证业务不中断
                    System.Diagnostics.Debug.WriteLine("Redis 写入失败，降级内存：" + ex.Message);
                    _mem[id] = (answer, 0, DateTime.Now.AddSeconds(ExpireSeconds));
                }
            }
            else
            {
                _mem[id] = (answer, 0, DateTime.Now.AddSeconds(ExpireSeconds));
            }

            return (id, bmp);
        }

        // ==================== 验证 ====================
        /// <summary>
        /// 验证用户输入，返回 (是否通过, 提示消息)
        /// </summary>
        /// 
        public static (bool Ok, string Msg) Verify(string id, string input)
        {
            if (string.IsNullOrWhiteSpace(id))
                return (false, "验证码无效");

            return UseRedis ? VerifyByRedis(id, input) : VerifyByMemory(id, input);
        }

        //redis验证
        private static (bool, string) VerifyByRedis(string id, string input)
        {
            var db = Redis.GetDatabase();
            string key = KeyPrefix + id;

            if (!db.KeyExists(key))
                return (false, "验证码已过期");

            string answer = db.HashGet(key, "a");//从redis中取出key对应的答案
            int fail = (int)db.HashGet(key, "f");//从redis中取出key对应的错误次数

            if (fail >= MaxFailCount)
            {
                db.KeyDelete(key);
                return (false, "错误次数过多，请刷新");
            }

            if (string.Equals(input?.Trim(), answer, StringComparison.OrdinalIgnoreCase))
            {
                db.KeyDelete(key);   // 一次性使用
                return (true, "验证通过");
            }

            db.HashIncrement(key, "f", 1);
            return (false, $"验证码错误（剩余 {MaxFailCount - fail - 1} 次）");
        }

        //内存验证
        private static (bool, string) VerifyByMemory(string id, string input)
        {
            if (!_mem.TryGetValue(id, out var e) || DateTime.Now > e.Expire)
            {
                _mem.TryRemove(id, out _);
                return (false, "验证码已过期");
            }

            if (e.Fail >= MaxFailCount)
            {
                _mem.TryRemove(id, out _);
                return (false, "错误次数过多，请刷新");
            }

            if (string.Equals(input?.Trim(), e.Answer, StringComparison.OrdinalIgnoreCase))
            {
                _mem.TryRemove(id, out _);
                return (true, "验证通过");
            }

            _mem[id] = (e.Answer, e.Fail + 1, e.Expire);
            return (false, $"验证码错误（剩余 {MaxFailCount - e.Fail - 1} 次）");
        }


        
        //创建图片所需的相关方法
        // ==================== 生成随机字符 ====================
        private static string RandomCode(int len)
        {
            var arr = new char[len];
            using (var rng = RandomNumberGenerator.Create())
            {
                var buf = new byte[4];
                for (int i = 0; i < len; i++)
                {
                    rng.GetBytes(buf);
                    arr[i] = Chars[(int)(BitConverter.ToUInt32(buf, 0) % (uint)Chars.Length)];
                }
            }
            return new string(arr);
        }

        // ==================== 画图 ====================
        private static Bitmap Draw(string code, int w, int h)
        {
            const int pad = 5;   // 四边内边距 5px

            var bmp = new Bitmap(w, h);
            var rand = new Random(Guid.NewGuid().GetHashCode());

            // 单字符临时画布边长（足够大，避免旋转被裁）
            int boxSize = Math.Max(w, h) + 40;

            using (var g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAlias;
                g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                g.PixelOffsetMode = PixelOffsetMode.HighQuality;

                // 背景渐变
                using (var bg = new LinearGradientBrush(
                    new Rectangle(0, 0, w, h),
                    Color.FromArgb(240, 245, 255),
                    Color.FromArgb(210, 225, 250),
                    LinearGradientMode.Vertical))
                {
                    g.FillRectangle(bg, 0, 0, w, h);
                }

                // 可用区域 = 四边 5px 内
                var usableRect = new Rectangle(pad, pad, w - pad * 2, h - pad * 2);
                float slotW = (float)usableRect.Width / code.Length;

                for (int i = 0; i < code.Length; i++)
                {
                    // 1. 独立画布渲染单字符（大字号 + 随机旋转）
                    using (var glyphBmp = RenderGlyph(code[i], boxSize, rand))
                    {
                        // 2. 像素扫描，找真实墨迹边界
                        Rectangle ink = FindInkBounds(glyphBmp);
                        if (ink.Width <= 0 || ink.Height <= 0)
                            continue;

                        // 3. 槽位（内边距内，再留 1px 余量防抗锯齿外扩）
                        float slotLeft = pad + i * slotW;
                        float slotTop = pad;
                        float slotHeight = usableRect.Height;

                        float targetW = slotW - 2;
                        float targetH = slotHeight - 2;

                        // 4. 等比缩放
                        float scale = Math.Min(targetW / ink.Width, targetH / ink.Height);
                        int drawW = Math.Max(1, (int)(ink.Width * scale));
                        int drawH = Math.Max(1, (int)(ink.Height * scale));

                        // 5. 水平居中于槽位，垂直居中于可用高度
                        float dstX = slotLeft + (slotW - drawW) / 2f;
                        float dstY = slotTop + (slotHeight - drawH) / 2f;

                        // 6. 贴图：源矩形=墨迹边界，目标矩形=计算位置
                        var srcRect = new Rectangle(ink.X, ink.Y, ink.Width, ink.Height);
                        var dstRect = new RectangleF(dstX, dstY, drawW, drawH);
                        g.DrawImage(glyphBmp, dstRect, srcRect, GraphicsUnit.Pixel);
                    }
                }

                // 干扰曲线
                for (int i = 0; i < 4; i++)
                    using (var pen = new Pen(RandomColor(rand, 100, 200), rand.Next(1, 3)))
                        g.DrawBezier(pen,
                            new Point(0, rand.Next(h)),
                            new Point(w / 3, rand.Next(h)),
                            new Point(w * 2 / 3, rand.Next(h)),
                            new Point(w, rand.Next(h)));

                // 噪点
                for (int i = 0; i < 150; i++)
                    using (var b = new SolidBrush(RandomColor(rand, 80, 220)))
                        g.FillRectangle(b, rand.Next(w), rand.Next(h), 1, 1);
            }
            return bmp;
        }

        // ==================== 在独立透明画布上渲染单字符 ====================
        private static Bitmap RenderGlyph(char ch, int boxSize, Random rand)
        {
            var bmp = new Bitmap(boxSize, boxSize, PixelFormat.Format32bppArgb);
            using (var g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAlias;
                g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                g.PixelOffsetMode = PixelOffsetMode.HighQuality;
                g.Clear(Color.Transparent);

                int fs = rand.Next((int)(boxSize * 0.55), (int)(boxSize * 0.70));
                var style = rand.Next(2) == 0 ? FontStyle.Bold : FontStyle.Regular;

                using (var font = new Font("Arial", fs, style))
                using (var brush = new SolidBrush(RandomColor(rand, 30, 130)))
                using (var path = new GraphicsPath())
                {
                    // 关键：emSize 用点单位（px * 72/96），与 Font 像素字号对齐
                    float emSizeInPoints = fs * 72f / 96f;
                    path.AddString(ch.ToString(), font.FontFamily, (int)font.Style, emSizeInPoints,
                        new PointF(0, 0), StringFormat.GenericTypographic);

                    float angle = rand.Next(-15, 16);
                    var bounds = path.GetBounds();

                    using (var matrix = new Matrix())
                    {
                        matrix.Translate(-(bounds.Left + bounds.Width / 2f), -(bounds.Top + bounds.Height / 2f));
                        matrix.Rotate(angle);
                        matrix.Translate(boxSize / 2f, boxSize / 2f);
                        path.Transform(matrix);
                    }

                    g.FillPath(brush, path);
                }
            }
            return bmp;
        }

        // ==================== 像素扫描：找非透明像素边界（安全代码）====================
        private static Rectangle FindInkBounds(Bitmap bmp)
        {
            int w = bmp.Width, h = bmp.Height;
            int left = w, top = h, right = -1, bottom = -1;

            // 锁定位图，把整块像素拷到托管数组（避免 GetPixel 的极慢逐点调用）
            BitmapData data = bmp.LockBits(
                new Rectangle(0, 0, w, h),
                ImageLockMode.ReadOnly,
                PixelFormat.Format32bppArgb);

            try
            {
                int stride = data.Stride;
                int byteCount = stride * h;
                byte[] buffer = new byte[byteCount];
                Marshal.Copy(data.Scan0, buffer, 0, byteCount);

                const byte AlphaThreshold = 10;   // 忽略极淡的抗锯齿边缘

                for (int y = 0; y < h; y++)
                {
                    int rowStart = y * stride;
                    for (int x = 0; x < w; x++)
                    {
                        // ARGB 小端：B,G,R,A → A 在偏移 3
                        byte a = buffer[rowStart + x * 4 + 3];
                        if (a > AlphaThreshold)
                        {
                            if (x < left) left = x;
                            if (x > right) right = x;
                            if (y < top) top = y;
                            if (y > bottom) bottom = y;
                        }
                    }
                }
            }
            finally
            {
                bmp.UnlockBits(data);
            }

            if (right < left || bottom < top)
                return Rectangle.Empty;

            return new Rectangle(left, top, right - left + 1, bottom - top + 1);
        }

        //===============生成随机颜色方法====================
        private static Color RandomColor(Random r, int min, int max)
            => Color.FromArgb(r.Next(min, max), r.Next(min, max), r.Next(min, max));
    }
}
