using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace TcpipConnect
{
    public class ClientsDatatable : IDatatable<Dictionary<string, Socket>>
    {
        public DataTable Create(Dictionary<string, Socket> t)
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("序号");
            dt.Columns.Add("客户端IP");

            int count = 0;
            foreach (var v in t.Keys)
            {
                DataRow dr = dt.NewRow();
                dr["序号"] = count + 1;
                dr["客户端IP"] = v;

                dt.Rows.Add(dr);
                count++;
            }
            return dt;
        }
    }
}

