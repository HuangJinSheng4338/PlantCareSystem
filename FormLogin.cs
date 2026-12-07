using PlantCareSystem.Utils;
using static System.Net.Mime.MediaTypeNames;
using PlantCareSystem.Models;
using PlantCareSystem.BLL;

namespace PlantCareSystem
{
    public partial class FormLogin : Form
    {
        public FormLogin()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen; // 放在这里//居中显示
        }

        private string captchaId;//图形验证码id

        /// <summary>获取验证码</summary>
        private void RefreshCaptcha()
        {
            captchaBox.Image?.Dispose();          // 释放旧图，防止内存泄漏
            var (id, img) = CaptchaHelper.Generate(208, 100);
            captchaId = id;
            captchaBox.Image = img;
        }

        //表单校验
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
            //加载图形验证码
            RefreshCaptcha();
        }

        private void FormLogin_Load(object sender, EventArgs e)
        {
            //加载图形验证码
            RefreshCaptcha();

        }


        private void loginBtn_Click(object sender, EventArgs e)
        {

            string username = usernameBox.Text.Trim();
            string password = passwordBox.Text.Trim();
            string captcha = captchaTextBox.Text.Trim();

            //检查表单
            if (!ValidateNotEmpty(usernameBox, "用户名")) return;
            if (!ValidateNotEmpty(passwordBox, "密码")) return;
            if (!ValidateNotEmpty(captchaTextBox, "图形验证码")) return;

            //验证验证码是否正确
            var (ok, msg) = CaptchaHelper.Verify(captchaId, captchaTextBox.Text);
            if (!ok)
            {
                MessageBox.Show(msg, "提示",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                //captchaTextBox.Clear();
                captchaTextBox.Focus();
                return;
            }



            //登录
            try
            {
                UserBLL UserBLL = new UserBLL();//业务层实体类

                User userMsg = UserBLL.Login(username, password);

                // 判断是否登录成功
                if (userMsg != null)
                {
                    MessageBox.Show($"欢迎回来，{userMsg.Username}！", "登录成功", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // 保存当前登录用户的信息到全局变量
                    CurrentUser.UserId = userMsg.UserId;
                    CurrentUser.Username = userMsg.Username;
                    CurrentUser.Avatar = "https://java-web-project-13859154338.oss-cn-beijing.aliyuncs.com/RedVoyantProject/staticImage/headImage.png";

                    // 隐藏当前登录窗体并跳转到主界面
                    //this.Hide();
                    //FormMain formMain = new FormMain();
                    this.Hide();
                    FormMain formMain = new FormMain(this); //把当前登录窗体传进去
                    formMain.Show();

                    // 如果主界面关闭时，希望整个程序退出，可以加上下面两行
                    formMain.FormClosed += (s, args) => this.Close();
                    formMain.Show();
                }
                else
                {
                    MessageBox.Show("用户名或密码错误，请重试！", "登录失败", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    passwordBox.Clear();
                    passwordBox.Focus();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("注册失败：" + ex.Message, "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void toRegisterFormBtn_Click(object sender, EventArgs e)
        {
            FormRegister formRegister = new FormRegister();
            // 弹出模态窗口，接收返回结果
            DialogResult dr = formRegister.ShowDialog();

            // 只有注册成功才刷新验证码
            if (dr == DialogResult.OK)
            {
                RefreshCaptcha();
            }

        }
    }
}
