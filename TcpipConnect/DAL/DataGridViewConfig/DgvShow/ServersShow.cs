using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TcpipConnect
{
    public class ServersShow : IDgvShow<DataGridView, DataTable>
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

            a.DefaultView.Sort = "序号 ASC";

            var dt = a.Copy();//深拷贝

            if (seachText != null)
            {

            }

            var maxPage = GetPageCount(a, maxRow);//获取最大页
            curPage = curPage > maxPage - 1 ? maxPage - 1 : curPage;//切换页
            dt = dt.Rows.Count > 0 ? dt.AsEnumerable().Skip((curPage - 1) * maxRow).Take(maxRow).CopyToDataTable<DataRow>() : dt.Copy();

            t.DataSource = dt;

            index = index > t.Rows.Count - 1 ? t.Rows.Count - 1 : index;//记忆索引和实际行比较
            if (index > -1)
            {
                t.CurrentCell = t.Rows[index].Cells[3];

            }
        }

        public void Show(DataGridView t, DataTable a, string seachText)
        {

            int index = 0;//记忆行索引
            if (t.CurrentCell != null)
            {
                index = t.CurrentCell.RowIndex;
            }

            a.DefaultView.Sort = "序号 ASC";

            if (seachText != null)
            {

            }

            t.DataSource = a;
            index = index > t.Rows.Count - 1 ? t.Rows.Count - 1 : index;//记忆索引和实际行比较
            if (index > -1)
            {
                t.CurrentCell = t.Rows[index].Cells[3];

            }
        }
    }
}

