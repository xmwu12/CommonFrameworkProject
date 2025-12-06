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
    /// 触发信息数据表
    /// </summary>
    public class TriggerDatatable : IDatatable<List<ModelTriggerInfo>>
    {
        public DataTable Create(List<ModelTriggerInfo> ts)
        {
            ts = ts == null ? new List<ModelTriggerInfo>() : ts;

            DataTable dt = new DataTable();
            dt.Columns.Add("代码");
            dt.Columns.Add("等级");
            dt.Columns.Add("内容");
            dt.Columns.Add("发生时间", typeof(DateTime));
            dt.Columns.Add("结束时间", typeof(DateTime));


            for (int i = 0; i < ts.Count; i++)
            {
                DataRow dr = dt.NewRow();
                dr["代码"] = ts[i].Code;


                switch (ts[i].Level)
                {
                    case EmLevel.None: dr["等级"] = ""; break;
                    case EmLevel.Low: dr["等级"] = "轻度"; break;
                    case EmLevel.Normal: dr["等级"] = "一般"; break;
                    case EmLevel.High: dr["等级"] = "重度"; break;
                }

                dr["内容"] = ts[i].Text;
                dr["发生时间"] = ts[i].CreateTime;
                dr["结束时间"] = ts[i].EndTime;

                dt.Rows.Add(dr);
            }

            return dt;
        }
    }
}
