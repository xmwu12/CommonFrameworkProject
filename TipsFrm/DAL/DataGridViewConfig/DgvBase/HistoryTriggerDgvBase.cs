using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TipsFrm
{
    /// <summary>
    /// 历史触发信息基础配置
    /// </summary>
    public class HistoryTriggerDgvBase : IDgvBase<DataGridView>
    {
        public void Base(DataGridView t)
        {
            t.AllowUserToAddRows = false;//禁止手动新增行
            t.AllowUserToDeleteRows = false;//禁止手动删除行
            t.AllowUserToResizeColumns = true;//禁止用户控制列大小
            t.AllowUserToResizeRows = false;//禁止用户控制行大小
            t.ReadOnly = true;//只读状态
            t.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;//布满单元格
            t.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;//禁止自动调整列
            t.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;//列标题居中


            t.ColumnHeadersHeight = 25;//设置列高度
            t.ColumnHeadersDefaultCellStyle.Font = new Font("阿里巴巴普惠体", 9f);//设置列字体

            //FigureShowDgv.RowsDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;//单元格居中
            t.RowsDefaultCellStyle.Font = new Font("阿里巴巴普惠体", 9f);//设置列字体
            t.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None;
            t.RowTemplate.Height = 25;//设置行高
        }
    }
}
