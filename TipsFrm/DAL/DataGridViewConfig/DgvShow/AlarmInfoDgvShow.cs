using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TipsFrm
{
    public class AlarmInfoDgvShow : IDgvShow<DataGridView, DataTable>
    {
        public int GetPageCount(DataTable a, int maxRow)
        {
            return (a.Rows.Count - 1) / maxRow + 1;//获取当前行页数
        }

        public void PageShow(DataGridView t, DataTable a, int curPage, int maxRow, string seachText)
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

            dt.DefaultView.Sort = "序号 ASC";
            dt = dt.DefaultView.ToTable().Copy();//深拷贝

            var maxPage = GetPageCount(a, maxRow);//获取最大也
            curPage = curPage > maxPage ? maxPage : curPage;//切换页
            dt = dt.Rows.Count > 0 ? dt.AsEnumerable().Skip((curPage - 1) * maxRow).Take(maxRow).CopyToDataTable<DataRow>() : dt.Copy();

            t.DataSource = dt;

            index = index > t.Rows.Count - 1 ? t.Rows.Count - 1 : index;//记忆索引和实际行比较
            if (index > -1)
            {
                t.CurrentCell = t.Rows[index].Cells["序号"];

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

            dt.DefaultView.Sort = "序号 ASC";
            dt = dt.DefaultView.ToTable().Copy();//深拷贝

            t.DataSource = dt;
            index = index > t.Rows.Count - 1 ? t.Rows.Count - 1 : index;//记忆索引和实际行比较
            if (index > -1)
            {
                t.CurrentCell = t.Rows[index].Cells["序号"];

            }
        }
    }
}
