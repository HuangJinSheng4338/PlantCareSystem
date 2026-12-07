using System;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace PlantCareSystem
{
    public partial class FormRemindAlert : Form
    {
        // Win32 API
        [DllImport("user32.dll")]
        private static extern bool SetWindowPos(IntPtr hWnd, IntPtr hWndInsertAfter, int X, int Y, int cx, int cy, uint uFlags);
        [DllImport("user32.dll")]
        private static extern bool SetForegroundWindow(IntPtr hWnd);

        private static readonly IntPtr HWND_TOPMOST = new IntPtr(-1);
        private const uint SWP_NOMOVE = 0x0002;
        private const uint SWP_NOSIZE = 0x0001;

        // 关闭回调，用来停止音乐
        public Action CloseAction { get; set; }
        private System.Windows.Forms.Timer _topTimer;

        public FormRemindAlert(string plantName, string remindType)
        {
            InitializeComponent();
            lblMsg.Text = $"🌿盆栽：{plantName}\n提醒类型：{remindType}，该养护啦！";

            // 窗体基础样式（也可以在设计器设置）
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.ShowInTaskbar = false;
            this.StartPosition = FormStartPosition.CenterScreen;

            // 定时刷新置顶，防止被其他窗口压下去
            _topTimer = new System.Windows.Forms.Timer();
            _topTimer.Interval = 200;
            _topTimer.Tick += (s, ev) =>
            {
                SetWindowPos(this.Handle, HWND_TOPMOST, 0, 0, 0, 0, SWP_NOMOVE | SWP_NOSIZE);
            };
        }

        private void FormRemindAlert_Load(object sender, EventArgs e)
        {
            // 加载时强制置顶 + 激活到前台
            SetWindowPos(this.Handle, HWND_TOPMOST, 0, 0, 0, 0, SWP_NOMOVE | SWP_NOSIZE);
            SetForegroundWindow(this.Handle);
            _topTimer.Start();
        }

        private void btnConfirm_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void FormRemindAlert_FormClosed(object sender, FormClosedEventArgs e)
        {
            _topTimer?.Stop();
            _topTimer?.Dispose();
            CloseAction?.Invoke();
        }
    }
}
