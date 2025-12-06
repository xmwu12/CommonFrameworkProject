using Model;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TipsFrm
{
    /// <summary>
    /// 历史触发信息显示
    /// </summary>
    public class HistoryTriggerDgvShow : IDgvShow<DataGridView, DataTable>
    {
        /// <summary>
        /// 获取当前行页数
        /// </summary>
        /// <param name="a">数据表</param>
        /// <param name="maxRow">每一页可以显示的最大行数</param>
        /// <returns></returns>
        public int GetPageCount(DataTable a, int maxRow)
        {
            return (a.Rows.Count - 1) / maxRow + 1;
        }

        /// <summary>
        /// 显示页
        /// </summary>
        /// <param name="t"></param>
        /// <param name="a"></param>
        /// <param name="curPage"></param>
        /// <param name="maxRow"></param>
        /// <param name="seachText"></param>
        public void PageShow(DataGridView t, DataTable a, int curPage, int maxRow, string seachText)
        {
            int index = 0;//记忆行索引
            if (t.CurrentCell != null) index = t.CurrentCell.RowIndex; //如果选择了某一行，记住当前行索引

            //先复制表数据，然后根据这个表查找数据，然后在克隆一张新表，把查找到的数据添加到新表中 
            var dt = a.Copy();//复制表的所有数据

            if (seachText != "")
            {
                var drs = dt.Select("代码 LIKE '%" + seachText + "%' OR 名称 LIKE '%" + seachText + "%'");//模糊查询
                dt = a.Clone();//克隆表的结构
                for (int i = 0; i < drs.Length; i++)
                {
                    dt.Rows.Add(drs[i].ItemArray);
                }
            }

            dt.DefaultView.Sort = "结束时间 ASC";
            dt = dt.DefaultView.ToTable().Copy();//排序后复制表

            var maxPage = GetPageCount(a, maxRow);//获取最大页数
            curPage = curPage > maxPage ? maxPage : curPage;//防止页数越界
            // 该代码片段用于根据当前页码和每页最大行数对数据表进行分页处理
            // 如果数据表中有数据，则跳过(curPage - 1) * maxRow行，并取接下来的maxRow行数据
            // 如果数据表中没有数据，则直接复制整个数据表
            dt = dt.Rows.Count > 0 ? dt.AsEnumerable().Skip((curPage - 1) * maxRow).Take(maxRow).CopyToDataTable<DataRow>() : dt.Copy();
            //将分页后的数据显示到DataGridView控件中
            t.DataSource = dt;

            bool judge = true;//这里定义了一个布尔变量 judge，并将其初始值设为 true。这个变量用于判断 DataGridView 中是否存在列头为“指示”的列。

            //遍历 DataGridView 控件的每一列（t.Columns），检查每一列的 HeaderText 属性是否等于“指示”。如果找到了这样的列，judge 被设置为 false，表示已经存在该列。
            for (int i = 0; i < t.Columns.Count; i++)
            {
                if (t.Columns[i].HeaderText == "指示")
                {
                    judge = false;
                }
            }
            //如果在前面的循环中没有找到列头为“指示”的列（即 judge 仍为 true），则执行这里插入新列的操作。
            //首先创建一个新的 DataGridViewImageColumn 对象 dataGridViewImage，然后设置该列的 HeaderText 为“指示”，Width 为 100。
            //最后，使用 t.Columns.Insert(0, dataGridViewImage) 将这个新列插入到 DataGridView 的最前面（索引为 0）。
            if (judge)
            {
                DataGridViewImageColumn dataGridViewImage = new DataGridViewImageColumn();
                dataGridViewImage.HeaderText = "指示";
                dataGridViewImage.Width = 100;
                t.Columns.Insert(0, dataGridViewImage);
            }


            for (int i = 0; i < t.Rows.Count; i++)
            {
                // 根据“等级”单元格的值设置第一列的单元格内容
                if (t.Rows[i].Cells["等级"].Value.ToString().Trim() == "")
                {
                    t.Rows[i].Cells[0].Value = Properties.Resources.警告_5_;
                }
                else
                {
                    t.Rows[i].Cells[0].Value = Properties.Resources.终止异常;
                }

                // 根据“结束时间”单元格的值设置整行的背景颜色和字体颜色
                if (Convert.ToDateTime(t.Rows[i].Cells["结束时间"].Value).Equals(Convert.ToDateTime("0001/1/1 0:00:00")))
                {
                    for (int j = 0; j < t.Rows[i].Cells.Count; j++)
                    {
                        t.Rows[i].Cells[j].Style.BackColor = Color.LightPink;
                    }
                }
                else
                {
                    for (int j = 0; j < t.Rows[i].Cells.Count; j++)
                    {
                        t.Rows[i].Cells[j].Style.BackColor = Color.White;
                        t.Rows[i].Cells[j].Style.ForeColor = Color.Silver;
                    }
                }
            }

            //记忆索引和实际行比较
            index = index > t.Rows.Count - 1 ? t.Rows.Count - 1 : index;
            //如果记忆索引大于-1，则设置当前选中单元个为当前行索引为代码的单元格
            if (index > -1)
            {
                t.CurrentCell = t.Rows[index].Cells["代码"];
            }

        }

        public void Show(DataGridView t, DataTable a, string seachText)
        {
            int index = 0;//记忆行索引
            if (t.CurrentCell != null)
            {
                index = t.CurrentCell.RowIndex;
            }

            var dt = a.Copy();//深拷贝

            if (seachText != "")
            {
                var drs = dt.Select("代码 LIKE '%" + seachText + "%' OR 内容 LIKE '%" + seachText + "%'");
                dt = a.Clone();
                for (int i = 0; i < drs.Length; i++)
                {
                    dt.Rows.Add(drs[i].ItemArray);
                }
            }

            dt.DefaultView.Sort = "结束时间 ASC";
            dt = dt.DefaultView.ToTable().Copy();//深拷贝

            t.DataSource = dt;
            index = index > t.Rows.Count - 1 ? t.Rows.Count - 1 : index;//记忆索引和实际行比较
            if (index > -1)
            {
                t.CurrentCell = t.Rows[index].Cells["代码"];

            }

        }
    }
}
