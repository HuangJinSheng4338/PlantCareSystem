﻿﻿﻿﻿﻿﻿﻿﻿﻿﻿using PlantCareSystem.BLL;
using PlantCareSystem.Models;
using PlantCareSystem.Utils;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Media;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PlantCareSystem
{
    public partial class FormMain : Form
    {
        // 定义字段存登录窗体
        private FormLogin _loginForm;

        // 窗体类内部，定义播放器
        private SoundPlayer _notifyPlayer;

        // 防止重复提示弹窗
        private bool _isReminding = false;
        public FormMain(FormLogin loginForm)
        {
            InitializeComponent();
            _loginForm = loginForm;
            this.StartPosition = FormStartPosition.CenterParent;
        }

        private Button currentBtn = null; // 记录当前选中的按钮

        // 打开并嵌套子窗体的通用方法
        private void OpenChildForm(Form childForm)
        {
            // 1. 先清空容器里原有的内容（防止多个窗体叠在一起）
            panelMainBar.Controls.Clear();

            // 2. 设置子窗体的关键属性
            childForm.TopLevel = false;             // 重点：取消顶级窗口（让它变成普通控件）
            childForm.FormBorderStyle = FormBorderStyle.None; // 去掉子窗体的边框和标题栏
            childForm.Dock = DockStyle.Fill;        // 让子窗体填满整个 panelMainBar

            // 3. 将子窗体加入到主面板中
            panelMainBar.Controls.Add(childForm);

            // 4. 显示子窗体
            childForm.Show();
        }

        // 按钮高亮逻辑
        private void HighlightButton(Button btn)
        {
            // 恢复上一个按钮的默认样式
            if (currentBtn != null)
            {
                currentBtn.ForeColor = Color.White;
                currentBtn.Font = new Font("Microsoft YaHei UI", 16f, FontStyle.Regular);
                currentBtn.BackColor = ColorTranslator.FromHtml("#26443A");
            }

            // 设置当前按钮为高亮状态
            currentBtn = btn;

            // 设置标题文字
            titleLabel.Text = currentBtn.Text.Trim();

            // 字体设为翠绿色、粗体，背景色浅翠绿色
            currentBtn.ForeColor = ColorTranslator.FromHtml("#1ABC9C");
            currentBtn.Font = new Font("Microsoft YaHei UI", 16f, FontStyle.Bold);
            currentBtn.BackColor = ColorTranslator.FromHtml("#331ABC9C");
        }



        private async void FormMain_Load(object sender, EventArgs e)
        {
            //加载图标
            // 侧边栏按钮和图标字典
            var btnDict = new Dictionary<Button, string>
            {
                { indexBtn, "side1.png" },
                { myPlantBtn, "side2.png" },
                { careRecordBtn, "side3.png" },
                { remindSettingBtn, "side4.png" }
            };

            int iconSize = 32; // 统一图标大小

            // 加载并设置
            foreach (var item in btnDict)
            {
                Button btn = item.Key;
                string fileName = item.Value;

                // 拼接绝对路径：程序运行目录 + Images + 文件名
                string imgPath = Path.Combine(Application.StartupPath, "Images", fileName);

                // 如果文件存在，就读取、缩放并赋值
                if (File.Exists(imgPath))
                {
                    using (Image originalImage = Image.FromFile(imgPath))
                    {
                        Bitmap resizedImage = new Bitmap(iconSize, iconSize);
                        using (Graphics g = Graphics.FromImage(resizedImage))
                        {
                            g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                            g.DrawImage(originalImage, 0, 0, iconSize, iconSize);
                        }
                        btn.Image = resizedImage;
                    }
                }

                // 统一设置图标和文字的排版
                btn.ImageAlign = ContentAlignment.MiddleLeft;
                btn.TextImageRelation = TextImageRelation.ImageBeforeText;
                btn.Padding = new Padding(40, 0, 0, 0);
            }

            usernameLabel.Text = CurrentUser.Username;

            // 异步等待下载
            Image img = await ImageHelper.LoadImageFromUrlAsync(CurrentUser.Avatar);

            if (img != null)
            {
                pictureBox1.Image = img;
                pictureBox1.SizeMode = PictureBoxSizeMode.Zoom; // 让图片等比例缩放填满 PictureBox
            }
            else
            {
                MessageBox.Show("头像加载失败！");
            }


            //加载首页
            OpenChildForm(new FormIndex());
            HighlightButton(indexBtn);

        }

        private void indexBtn_Click(object sender, EventArgs e)
        {
            OpenChildForm(new FormIndex());
            HighlightButton(indexBtn);
        }

        private void myPlantBtn_Click(object sender, EventArgs e)
        {
            OpenChildForm(new FormMyPlant());
            HighlightButton(myPlantBtn);
        }

        private void careRecordBtn_Click(object sender, EventArgs e)
        {
            OpenChildForm(new FormMaintainRecord());
            HighlightButton(careRecordBtn);
        }

        private void remindSettingBtn_Click(object sender, EventArgs e)
        {
            OpenChildForm(new FormRemindSetting());
            HighlightButton(remindSettingBtn);
        }


        private void timerRemind_Tick(object sender, EventArgs e)
        {
            if (_isReminding) return;
            if (CurrentUser.UserId <= 0)
                return;
            try
            {
                RemindSettingBLL bll = new RemindSettingBLL();
                var remindList = bll.GetNeedRemindList(CurrentUser.UserId);
                if (remindList.Count == 0) return;

                _isReminding = true;

                foreach (var item in remindList)
                {
                    string plantName = bll.GetPlantName(item.PlantId);
                    plantName = string.IsNullOrWhiteSpace(plantName) ? "未知盆栽" : plantName;
                    string remindTypeText = string.IsNullOrWhiteSpace(item.RemindType) ? "养护操作" : item.RemindType;

                    bll.MarkTriggered(item.RemindId);

                    PlayNotifySoundLoop();

                    // 托盘气泡
                    notifyIcon1.BalloonTipTitle = "🌿 盆栽养护提醒";
                    notifyIcon1.BalloonTipText = $"盆栽：{plantName}\n提醒类型：{remindTypeText}，该养护啦！";
                    notifyIcon1.BalloonTipIcon = ToolTipIcon.Info;
                    notifyIcon1.ShowBalloonTip(3000);

                    FormRemindAlert alertWin = new FormRemindAlert(plantName, remindTypeText);
                    alertWin.CloseAction = () =>
                    {
                        StopNotifySound();
                    };
                    alertWin.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                StopNotifySound();
                // MessageBox.Show("提醒错误：" + ex.Message);
            }
            finally
            {
                _isReminding = false;
            }
        }



        //循环播放提醒音
        public void PlayNotifySoundLoop()
        {
            try
            {
                string soundPath = Path.Combine(Application.StartupPath, @"Sound\notify.wav");
                _notifyPlayer = new SoundPlayer(soundPath);
                _notifyPlayer.PlayLooping();
            }
            catch (FileNotFoundException)
            {
                // MessageBox.Show("找不到铃声文件！检查Sounds文件夹和wav文件属性");
            }
            catch
            {
            }
        }

        //停止声音并且释放资源
        public void StopNotifySound()
        {
            if (_notifyPlayer != null)
            {
                _notifyPlayer.Stop();
                _notifyPlayer.Dispose();
                _notifyPlayer = null;
            }
        }



        //退出登录
        private void loginOutBtn_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("确定要退出登录吗？", "提示", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                // 清空全局用户信息
                CurrentUser.UserId = 0;
                CurrentUser.Username = "";

                // 登录窗体实例，显示出来
                _loginForm.Show();

                // 关闭当前主窗体
                this.Close();
            }
        }
    }
}
