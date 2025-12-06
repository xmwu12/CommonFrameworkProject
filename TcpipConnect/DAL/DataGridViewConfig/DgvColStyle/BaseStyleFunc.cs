using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TcpipConnect
{
    public class BaseStyleFunc
    {
        public static void ColumnStyleSet(DataGridViewColumn d, DataGridViewContentAlignment cellStyle, bool isViasble, int width)
        {
            d.DefaultCellStyle.Alignment = cellStyle;
            d.Visible = isViasble;
            d.Width = width;
        }
    }
}
