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
    /// 客户端列样式  
    /// </summary>
    public class ClientsColsStyle : IColStyle<DataGridView, DataTable>
    {
        public void ColStyle(DataGridView t, DataTable a)
        {
            t.DataSource = a;
            BaseStyleFunc.ColumnStyleSet(t.Columns["序号"], DataGridViewContentAlignment.MiddleCenter, true, 100);
            BaseStyleFunc.ColumnStyleSet(t.Columns["客户端IP"], DataGridViewContentAlignment.MiddleCenter, true, 500);
        }
    }
}
