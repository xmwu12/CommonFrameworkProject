using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TcpipConnect
{
    /// <summary>
    /// 服务器列样式
    /// </summary>
    public class ServersColsStyle : IColStyle<DataGridView, DataTable>
    {
        public void ColStyle(DataGridView t, DataTable a)
        {
            t.DataSource = a;
            BaseStyleFunc.ColumnStyleSet(t.Columns["序号"], DataGridViewContentAlignment.MiddleCenter, true, 100);
            BaseStyleFunc.ColumnStyleSet(t.Columns["主键"], DataGridViewContentAlignment.MiddleCenter, false, 70);
            BaseStyleFunc.ColumnStyleSet(t.Columns["服务名称"], DataGridViewContentAlignment.MiddleCenter, true, 180);
            BaseStyleFunc.ColumnStyleSet(t.Columns["服务IP"], DataGridViewContentAlignment.MiddleCenter, true, 180);
            BaseStyleFunc.ColumnStyleSet(t.Columns["端口号"], DataGridViewContentAlignment.MiddleCenter, true, 100);
            BaseStyleFunc.ColumnStyleSet(t.Columns["连接控制"], DataGridViewContentAlignment.MiddleCenter, true, 100);
            BaseStyleFunc.ColumnStyleSet(t.Columns["状态"], DataGridViewContentAlignment.MiddleCenter, true, 100);
        }
    }
}
