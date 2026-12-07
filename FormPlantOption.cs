using Microsoft.VisualBasic.ApplicationServices;
using PlantCareSystem.BLL;
using PlantCareSystem.Models;
using PlantCareSystem.Utils;
using System;
using System.Drawing;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PlantCareSystem
{
    public partial class FormPlantOption : Form
    {
        private Plant p;
        private PlantBLL bll;
        private string currentImageUrl = string.Empty; //当前显示图片url，初始化为空

        public FormPlantOption(Plant plant)
        {
            InitializeComponent();
            p = plant;
            bll = new PlantBLL();
            this.StartPosition = FormStartPosition.CenterParent;
        }

        public FormPlantOption()
        {
            InitializeComponent();
            bll = new PlantBLL();
            this.StartPosition = FormStartPosition.CenterParent;
        }

        private async void FormOptionPlant_Load(object sender, EventArgs e)
        {
            if (p != null)
            {
                // 编辑模式
                plantOptionTitleBox.Text = "盆栽编辑";

                plantNameBox.Text = p.Name;
                varietyBox.Text = p.Variety;
                locationBox.Text = p.Location;
                plantDateTimePicker.Text = p.BuyDate.HasValue ? p.BuyDate.Value.ToString("yyyy-MM-dd") : string.Empty;
                remarkBox.Text = p.Remark;

                // 保存原有的URL，防止用户不换图直接点保存时图片丢失
                currentImageUrl = p.ImageUrl;

                if (!string.IsNullOrEmpty(p.ImageUrl))
                {
                    Image img = await ImageHelper.LoadImageFromUrlAsync(p.ImageUrl);
                    if (img != null)
                    {
                        plantImageBox.Image = img;
                        plantImageBox.SizeMode = PictureBoxSizeMode.Zoom;
                    }
                }
            }
            else
            {
                // 新增模式
                plantOptionTitleBox.Text = "新增盆栽";
            }
        }



        private void plantAddSubmitBtn_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(plantNameBox.Text))
            {
                MessageBox.Show("盆栽名称不能为空！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (p != null)
            {
                // ================= 编辑逻辑 =================
                p.UserId = CurrentUser.UserId;
                p.Name = plantNameBox.Text.Trim();
                p.Variety = varietyBox.Text.Trim();
                p.Location = locationBox.Text.Trim();

                if (DateTime.TryParse(plantDateTimePicker.Text, out DateTime buyDate))
                    p.BuyDate = buyDate;
                else
                    p.BuyDate = null;

                p.Remark = remarkBox.Text.Trim();
                p.ImageUrl = currentImageUrl; // ★ 赋值保存

                bool ok = bll.UpdatePlant(p);
                if (ok)
                {
                    MessageBox.Show("修改成功！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    MessageBox.Show("修改失败！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                // ================= 新增逻辑 =================
                Plant pData = new Plant();
                pData.UserId = CurrentUser.UserId;
                pData.Name = plantNameBox.Text.Trim();
                pData.Variety = varietyBox.Text.Trim();
                pData.Location = locationBox.Text.Trim();

                if (DateTime.TryParse(plantDateTimePicker.Text, out DateTime buyDate))
                    pData.BuyDate = buyDate;
                else
                    pData.BuyDate = null;

                pData.Remark = remarkBox.Text.Trim();
                pData.ImageUrl = currentImageUrl;

                int pid = bll.AddPlant(pData);
                if (pid > 0)
                {
                    MessageBox.Show("新增成功！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    MessageBox.Show("新增失败！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private async void uploadImageBtn_Click(object sender, EventArgs e)
        {
            OpenFileDialog dialog = new OpenFileDialog();
            dialog.Filter = "所有图片|*.jpg;*.jpeg;*.png;*.bmp;*.gif;*.webp;*.tiff;*.ico|" +
                 "JPEG 图片|*.jpg;*.jpeg|" +
                 "PNG 图片|*.png|" +
                 "BMP 图片|*.bmp|" +
                 "GIF 图片|*.gif|" +
                 "所有文件|*.*";
            dialog.Title = "请选择要上传的盆栽图片";

            if (dialog.ShowDialog() == DialogResult.OK)
            {
                string localPath = dialog.FileName;

                // 修复内存溢出问题：用 FileStream 安全读取
                try
                {
                    if (plantImageBox.Image != null)
                    {
                        plantImageBox.Image.Dispose(); // 释放旧图
                    }

                    using (FileStream fs = new FileStream(localPath, FileMode.Open, FileAccess.Read))
                    {
                        plantImageBox.Image = new Bitmap(fs);
                    }
                    plantImageBox.SizeMode = PictureBoxSizeMode.Zoom;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("预览图片失败，格式不支持或已损坏！\n" + ex.Message, "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return; // 如果读取失败，直接终止上传
                }

                // 开始上传 OSS
                uploadImageBtn.Enabled = false;
                uploadImageBtn.Text = "上传中...";

                try
                {
                    string ext = Path.GetExtension(localPath);
                    string fileName = $"{DateTime.Now:yyyyMMddHHmmss}_{Guid.NewGuid().ToString("N").Substring(0, 6)}{ext}";

                    // 直接await OssHelper.UploadImageStaticAsync
                    string imageUrl = await OssHelper.UploadImageStaticAsync(localPath, fileName);

                    if (!string.IsNullOrEmpty(imageUrl))
                    {
                        currentImageUrl = imageUrl; // 暂存新地址
                        MessageBox.Show("图片上传成功！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show("上传失败，请检查网络或 OSS 配置！", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("上传发生异常：" + ex.Message, "异常", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                finally
                {
                    uploadImageBtn.Enabled = true;
                    uploadImageBtn.Text = "上传图片";
                }
            }
        }

        
    }
}