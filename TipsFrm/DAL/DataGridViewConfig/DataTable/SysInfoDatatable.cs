using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TipsFrm
{
    /// <summary>
    /// 系统信息数据表
    /// </summary>
    public class SysInfoDatatable : IDatatable<List<ModelInfo>>
    {
        public DataTable Create(List<ModelInfo> ts)
        {
            ts = ts == null ? new List<ModelInfo>() : ts; //判断ts的集合是否为空，为空则初始化一个空集合

            DataTable dt = new DataTable();

            dt.Columns.Add("序号", typeof(int));
            dt.Columns.Add("代码");
            dt.Columns.Add("内容");

            for (int i = 0; i < ts.Count; i++)
            {
                DataRow dr = dt.NewRow(); //数据表中新建一行
                dr["序号"] = i + 1;
                dr["代码"] = ts[i].Code;
                dr["内容"] = ts[i].Text;

                dt.Rows.Add(dr);
            }
            return dt;
        }
    }
}
