using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TcpipConnect
{
    /// <summary>
    /// DGV列样式接口
    /// </summary>
    /// <typeparam name="T">DataGridView</typeparam>
    /// <typeparam name="A">DataTable</typeparam>
    public interface IColStyle <T,A>
    {
        void ColStyle(T t, A a);
    }
}
