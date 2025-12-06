using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TcpipConnect
{

    public interface IDatatable
    {
        DataTable Create();
    }


    public interface IDatatable<T>
    {
        DataTable Create(T t);
    }

    /// <summary>
    /// 创建数据表接口
    /// </summary>
    /// <typeparam name="T1">服务端的信息</typeparam>
    /// <typeparam name="T2">客户端的状态信息</typeparam>
    public interface IDatatable<T1, T2>
    {
        DataTable Create(T1 t1, T2 t2);
    }
}
