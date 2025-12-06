using Model;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TipsFrm
{
    public class AlarmInfoShow : IShow<AlarmInfo, DataGridView>
    {
        private DgvCreate _dgvCreate;
        public ModelResult Config()
        {
            try
            {
                //策略模式
                IDatatable<List<AlarmInfo>> iDatatable = new AlarmInfoDatatable();//table接口
                IDgvBase<DataGridView> iDgvBase = new AlarmInfoDgvBase();//DGV基础接口
                IDgvShow<DataGridView, DataTable> iDgvShow = new AlarmInfoDgvShow();//DGV显示接口
                IColStyle<DataGridView, DataTable> iColStyle = new AlarmInfoColStyle();//列样式接口          
                _dgvCreate = new AlarmInfoDgvCreate(iDatatable, iDgvBase, iColStyle, iDgvShow);

                return new ModelResult() { isErr = false, isFin = true, ErrMsg = "" };
            }
            catch (Exception ex)
            {
                return new ModelResult() { isErr = false, isFin = true, ErrMsg = ex.Message };
            }
        }

        public ModelResult<int> Show(string select, int curPage, DataGridView dgv, List<AlarmInfo> t)
        {
            try
            {
                (_dgvCreate as AlarmInfoDgvCreate).CreateDt(t);
                (_dgvCreate as AlarmInfoDgvCreate).DgvBase(dgv);
                (_dgvCreate as AlarmInfoDgvCreate).DgvColStyle(dgv);
                (_dgvCreate as AlarmInfoDgvCreate).DgvShowByPage(dgv, curPage, select);

                return new ModelResult<int>() { isFin = true, GetT = (_dgvCreate as AlarmInfoDgvCreate).GetTotalPage() };
            }
            catch (Exception ex)
            {
                return new ModelResult<int>() { isErr = true, isFin = true, ErrMsg = ex.Message, GetT = 0 };
            }
        }
    }
}
