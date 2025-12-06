using Model;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TipsFrm
{
    /// <summary>
    /// 报警信息数据表
    /// </summary>
    public class AlarmInfoDatatable : IDatatable<List<AlarmInfo>>
    {
        public DataTable Create(List<AlarmInfo> ts)
        {
            ts = ts == null ? new List<AlarmInfo>() : ts;

            DataTable dt = new DataTable();

            dt.Columns.Add("序号", typeof(int));
            dt.Columns.Add("代码");
            dt.Columns.Add("等级");
            dt.Columns.Add("内容");

            for (int i = 0; i < ts.Count; i++)
            {
                DataRow dr = dt.NewRow();
                dr["序号"] = i + 1;
                dr["代码"] = ts[i].Code;              
                dr["内容"] = ts[i].Text;

                switch (ts[i].Level)
                {
                    case EmLevel.Low:
                        dr["等级"] = "轻度";
                        break;
                    case EmLevel.Normal:
                        dr["等级"] = "一般";
                        break;
                    case EmLevel.High:
                        dr["等级"] = "重度";
                        break;
                }

                dt.Rows.Add(dr);
            }
            return dt;
        }
    }
}
