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
    /// 报警信息配置列表样式
    /// </summary>
    public class AlarmInfoColStyle : IColStyle<DataGridView, DataTable>
    {
        public void ColStyle(DataGridView t, DataTable a)
        {
            int index = 0;//记忆行索引

            if (t.CurrentCell != null) //如果当前活动的行不为空
            {
                index = t.CurrentCell.RowIndex; //则记忆当前行索引
            }

            t.DataSource = a;

            BaseStyleFunc.ColmunStyleSet(t.Columns["序号"], DataGridViewContentAlignment.MiddleCenter, true, 100);
            BaseStyleFunc.ColmunStyleSet(t.Columns["代码"], DataGridViewContentAlignment.MiddleCenter, true, 100);
            BaseStyleFunc.ColmunStyleSet(t.Columns["等级"], DataGridViewContentAlignment.MiddleCenter, true, 100);
            BaseStyleFunc.ColmunStyleSet(t.Columns["内容"], DataGridViewContentAlignment.MiddleCenter, true, 600);

            index = index > t.Rows.Count - 1 ? t.Rows.Count - 1 : index;//记忆索引和实际行比较，如果记忆行索引大于实际行数，则取实际行数-1，防止索引越界

            if (index > -1) //如果记忆索引大于-1(未选择索引默认就是-1)
            {
                t.CurrentCell = t.Rows[index].Cells["序号"]; //设置当前活动单元格为序号列

            }
        }
    }
}
