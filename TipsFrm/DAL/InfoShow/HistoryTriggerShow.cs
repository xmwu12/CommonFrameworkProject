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
    public class HistoryTriggerShow : IShow<ModelTriggerInfo, DataGridView>
    {
        private DgvCreate _dgvCreate;

        public ModelResult Config()
        {
            try
            {
                //策略模式
                IDatatable<List<ModelTriggerInfo>> iDatatable = new HistoryTriggerDatatable();//table接口
                IDgvBase<DataGridView> iDgvBase = new HistoryTriggerDgvBase();//DGV基础接口
                IDgvShow<DataGridView, DataTable> iDgvShow = new HistoryTriggerDgvShow();//DGV显示接口
                IColStyle<DataGridView, DataTable> iColStyle = new HistoryTriggerColStyle();//列样式接口          
                _dgvCreate = new TriggerDgvCreate<ModelTriggerInfo>(iDatatable, iDgvBase, iColStyle, iDgvShow);

                return new ModelResult() { isErr = false, isFin = true, ErrMsg = "" };
            }
            catch (Exception ex)
            {
                return new ModelResult() { isErr = false, isFin = true, ErrMsg = ex.Message };
            }
        }

        public ModelResult<int> Show(string select, int curPage, DataGridView dgv, List<ModelTriggerInfo> t)
        {
            try
            {
                (_dgvCreate as TriggerDgvCreate<ModelTriggerInfo>).CreateDt(t);
                (_dgvCreate as TriggerDgvCreate<ModelTriggerInfo>).DgvBase(dgv);
                (_dgvCreate as TriggerDgvCreate<ModelTriggerInfo>).DgvColStyle(dgv);
                (_dgvCreate as TriggerDgvCreate<ModelTriggerInfo>).DgvShowByPage(dgv, curPage, select);

                return new ModelResult<int>() { isFin = true, GetT = (_dgvCreate as TriggerDgvCreate<ModelTriggerInfo>).GetTotalPage() };
            }
            catch (Exception ex)
            {
                return new ModelResult<int>() { isErr = true, isFin = true, ErrMsg = ex.Message, GetT = 0 };
            }
        }
    }
}
