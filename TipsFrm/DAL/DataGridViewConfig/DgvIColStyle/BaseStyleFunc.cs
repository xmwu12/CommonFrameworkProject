using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TipsFrm
{
    /// <summary>
    /// 基础样式设置
    /// </summary>
    public class BaseStyleFunc
    {
        /// <summary>
        /// 设置列样式
        /// </summary>
        /// <param name="d">列名称</param>
        /// <param name="cellStyle">列显示样式</param>
        /// <param name="isVisable">是否可见</param>
        /// <param name="width">宽度</param>
        public static void ColmunStyleSet(DataGridViewColumn d, DataGridViewContentAlignment cellStyle, bool isVisable, int width)
        {
            d.DefaultCellStyle.Alignment = cellStyle;
            d.Visible = isVisable;
            d.Width = width;
        }
    }
}
