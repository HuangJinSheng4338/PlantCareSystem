using Microsoft.Win32;
using PlantCareSystem.BLL;
using PlantCareSystem.Utils;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using PlantCareSystem.Models;

namespace PlantCareSystem
{
    public partial class FormRegister : Form
    {
        public FormRegister()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterParent;
        }

        private string captchaId;

        private void RefreshCaptcha()
        {
            captchaBox.Image?.Dispose();
            var (id, img) = CaptchaHelper.Generate(208, 100);
            captchaId = id;
            captchaBox.Image = img;
        }

        private bool ValidateNotEmpty(TextBox box, string fieldName)
        {
            if (!string.IsNullOrWhiteSpace(box.Text))
                return true;

            MessageBox.Show($"请输入{fieldName}", "提示",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            box.Focus();
            return false;
        }

        private void againLinkLabel_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            RefreshCaptcha();
        }

        private void FormRegister_Load(object sender, EventArgs e)
        {
            RefreshCaptcha();
        }

        private void registerBtn_Click(object sender, EventArgs e)
        {
            string username = usernameBox.Text.Trim();
            string password = passwordBox.Text.Trim();
            string againPassword = againPasswordBox.Text.Trim();
            string captcha = captchaTextBox.Text.Trim();

            //检查表单非空
            if (!ValidateNotEmpty(usernameBox, "用户名")) return;
            if (!ValidateNotEmpty(passwordBox, "密码")) return;
            if (!ValidateNotEmpty(againPasswordBox, "再次密码")) return;
            if (!ValidateNotEmpty(captchaTextBox, "图形验证码")) return;

            //判断密码一致
            if (password != againPassword)
            {
                MessageBox.Show("两次密码不一致", "提示",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                againPasswordBox.Focus();
                againPasswordBox.SelectAll();
                return;
            }

            //验证验证码
            var (ok, msg) = CaptchaHelper.Verify(captchaId, captchaTextBox.Text);
            if (!ok)
            {
                MessageBox.Show(msg, "提示",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                captchaTextBox.Focus();
                captchaTextBox.SelectAll();
                return;
            }

            //注册逻辑
            try
            {
                UserBLL userBLL = new UserBLL();
                User userData = new User();
                userData.Username = username;
                userData.Password = password;

                int userId = userBLL.Register(userData);

                if (userId > 0)
                {
                    MessageBox.Show("注册成功！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.DialogResult = DialogResult.OK;//报告登录页面成注册功
                    this.Close();
                }
                else
                {
                    MessageBox.Show("注册失败，用户名已存在！", "提示",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    usernameBox.Focus();
                    usernameBox.SelectAll();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("注册异常：" + ex.Message, "系统错误",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void backLoginBtn_Click(object sender, EventArgs e)
        {
            // 返回登录设置为 Cancel，和登录窗体的判断配套
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

    }
}
