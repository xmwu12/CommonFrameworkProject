using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TcpipConnect
{
    public class ServersDatatable : IDatatable<List<ModelTcpConnectServer>, List<ModelTcpClientStatue>>
    {
        public DataTable Create(List<ModelTcpConnectServer> ts, List<ModelTcpClientStatue> t2)
        {
            ts = ts == null ? new List<ModelTcpConnectServer>() : ts;

            DataTable dt = new DataTable();

            dt.Columns.Add("序号");
            dt.Columns.Add("主键");
            dt.Columns.Add("服务名称");
            dt.Columns.Add("服务IP");
            dt.Columns.Add("端口号");
            dt.Columns.Add("连接控制");
            dt.Columns.Add("状态");

            for (int i = 0; i < ts.Count; i++)
            {
                DataRow dr = dt.NewRow();
                dr["序号"] = i + 1;
                dr["主键"] = ts[i].MainKey;
                dr["服务名称"] = ts[i].SeverName;
                dr["服务IP"] = ts[i].Ip;
                dr["端口号"] = ts[i].Dst;
                dr["连接控制"] = ts[i].IsConnect ? "启动" : "禁用";

                //查找与服务端主键 MainKey 对应的客户端状态信息。
                var model = t2.Find(s => s.KeyToClient == ts[i].MainKey);
                //如果 t2 中没有找到与 ts[i].MainKey 对应的记录，则创建一个新的 ModelTcpClientStatue 对象，并默认连接状态为失败。
                model = model == null ? new ModelTcpClientStatue() : model;
                dr["状态"] = model.ConnectStatue ? "连接成功" : "连接失败";
                dt.Rows.Add(dr);
            }
            return dt;
        }
    }
}
