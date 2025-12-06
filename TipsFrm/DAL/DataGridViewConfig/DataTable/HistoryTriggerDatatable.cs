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
    /// 历史触发信息数据表
    /// </summary>
    public class HistoryTriggerDatatable : IDatatable<List<ModelTriggerInfo>>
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
            dt.Columns.Add("解决时间");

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

                if (ts[i].IsFin)
                {
                    var sub = (ts[i].EndTime - ts[i].CreateTime).TotalMilliseconds;//获取时间差
                    sub = sub / 1000;//需求单位是秒
                    dr["解决时间"] = sub.ToString("0.00");
                }
                else
                {
                    dr["解决时间"] = "0.00";
                }

                dt.Rows.Add(dr);
            }
            return dt;
        }
    }
}
