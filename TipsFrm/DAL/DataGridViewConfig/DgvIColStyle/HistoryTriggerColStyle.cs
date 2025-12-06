using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TipsFrm
{
    /// <summary>
    /// 历史信息配置列表样式
    /// </summary>
    public class HistoryTriggerColStyle : IColStyle<DataGridView, DataTable>
    {
        public void ColStyle(DataGridView t, DataTable a)
        {
            int index = 0;//记忆行索引
            if (t.CurrentCell != null)
            {
                index = t.CurrentCell.RowIndex;
            }

            t.DataSource = a;

            BaseStyleFunc.ColmunStyleSet(t.Columns["代码"], DataGridViewContentAlignment.MiddleCenter, true, 100);
            BaseStyleFunc.ColmunStyleSet(t.Columns["等级"], DataGridViewContentAlignment.MiddleCenter, true, 100);
            BaseStyleFunc.ColmunStyleSet(t.Columns["内容"], DataGridViewContentAlignment.MiddleCenter, true, 500);
            BaseStyleFunc.ColmunStyleSet(t.Columns["发生时间"], DataGridViewContentAlignment.MiddleCenter, true, 200);
            t.Columns["发生时间"].DefaultCellStyle.Format = "yyyy/MM/dd HH:mm:ss";
            BaseStyleFunc.ColmunStyleSet(t.Columns["结束时间"], DataGridViewContentAlignment.MiddleCenter, true, 200);
            t.Columns["结束时间"].DefaultCellStyle.Format = "yyyy/MM/dd HH:mm:ss";
            BaseStyleFunc.ColmunStyleSet(t.Columns["解决时间"], DataGridViewContentAlignment.MiddleCenter, true, 100);

            index = index > t.Rows.Count - 1 ? t.Rows.Count - 1 : index;//记忆索引和实际行比较
            if (index > -1)
            {
                t.CurrentCell = t.Rows[index].Cells["代码"];

            }
        }
    }
}
