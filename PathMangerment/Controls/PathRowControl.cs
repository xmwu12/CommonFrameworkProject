using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PathMangerment
{
    public partial class PathRowControl : UserControl
    {
        /// <summary>
        /// 标题名称
        /// </summary>
        public string TitleName
        {
            get { return TitleLb.Text; }
            set { TitleLb.Text = value; }
        }

        /// <summary>
        /// 文件路径
        /// </summary>
        public string Path
        {
            get { return PathTx.Text; }
            set { PathTx.Text = value; }
        }

        /// <summary>
        /// 令牌
        /// </summary>
        public string Token { get; set; }

        public PathRowControl()
        {
            InitializeComponent();
        }

        /// <summary>
        /// 获取路径
        /// </summary>
        /// <returns></returns>
        public ModelPath GetPath()
        {

            //ModelPath modelPath = new ModelPath();
            //modelPath.Name = TitleLb.Text;
            //modelPath .Path = PathTx.Text;
            //modelPath.Token = Token;
            //return modelPath;

            //缩写形式
            return new ModelPath()
            {
                Name = TitleLb.Text,
                Path = PathTx.Text,
                Token = Token
            };
        }

        private void FileOpenBtn_Click(object sender, EventArgs e)
        {
            //实例化文件选择对话框实例
            FolderBrowserDialog folderBrowserDialog = new FolderBrowserDialog();
            // 设置对话框的描述
            folderBrowserDialog.Description = "请选择文件夹";
            // 显示对话框并获取结果
            DialogResult result = folderBrowserDialog.ShowDialog();
            // 判断用户是否点击了确定按钮
            if (result == DialogResult.OK)
            {
                string selectedFolderPath = folderBrowserDialog.SelectedPath;
                PathTx.Text = selectedFolderPath;
            }

        }
    }
}
