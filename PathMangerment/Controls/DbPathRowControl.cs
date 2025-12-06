using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PathMangerment
{
    public partial class DbPathRowControl : UserControl
    {
        public DbPathRowControl()
        {
            InitializeComponent();
        }

        public void SetModel(ModelDbPath modelDb)
        {
            TitleLb.Text = modelDb.Name;
            DatabaseNameTx.Text = modelDb.DataBaseName;
            PasswordTx.Text = modelDb.Password;
            TableTx.Text = modelDb.Table;
            PathTx.Text = modelDb.Path;
        }

        public ModelDbPath GetModel()
        {
            ModelDbPath modelDb = new ModelDbPath()
            {
                Name=TitleLb.Text,
                DataBaseName=DatabaseNameTx.Text,
                Password=PasswordTx.Text,
                Table=TableTx.Text,
                Path=PathTx.Text
            };

            return modelDb;
        }

        private void FileOpenBtn_Click(object sender, EventArgs e)
        {
            FolderBrowserDialog folderBrowserDialog = new FolderBrowserDialog();

            // 设置对话框的描述
            folderBrowserDialog.Description = "请选择文件夹";

            // 显示对话框并获取结果
            DialogResult result = folderBrowserDialog.ShowDialog();

            // 判断用户是否点击了确定按钮
            if (result == DialogResult.OK)
            {
                // 获取用户选择的文件夹路径
                string selectedFolderPath = folderBrowserDialog.SelectedPath;
                PathTx.Text = selectedFolderPath;
            }
        }
    }
}
