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
    /// <summary>
    /// 系统信息显示
    /// </summary>
    public class SysInfoShow : IShow<ModelInfo, DataGridView>
    {
        private DgvCreate _dgvCreate;
        public ModelResult Config()
        {
            try
            {
                //策略模式创建控件
                IDatatable<List<ModelInfo>> iDatatable = new SysInfoDatatable();//table接口
                IDgvBase<DataGridView> iDgvBase = new SysInfoDgvBase();//DGV基础接口
                IDgvShow<DataGridView, DataTable> iDgvShow = new SysInfoDgvShow();//DGV显示接口
                IColStyle<DataGridView, DataTable> iColStyle = new SysInfoColStyle();//列样式接口
                _dgvCreate = new SysInfoDgvCreate(iDatatable, iDgvBase, iColStyle, iDgvShow);//创建DGV控件
                return new ModelResult() { isErr = false, isFin = true, ErrMsg = "" };
            }
            catch (Exception ex)
            {
                return new ModelResult() { isErr = true, isFin = true, ErrMsg = ex.Message };
            }
        }

        public ModelResult<int> Show(string select, int curPage, DataGridView dgv, List<ModelInfo> t)
        {
            try
            {
                var dgvCreator = _dgvCreate as SysInfoDgvCreate;
                if (dgvCreator != null)
                {
                    dgvCreator.CreateDt(t);
                    dgvCreator.DgvBase(dgv);
                    dgvCreator.DgvColStyle(dgv);
                    dgvCreator.DgvShowByPage(dgv, curPage, select);
                }
                return new ModelResult<int>() { isFin = true, GetT = (_dgvCreate as SysInfoDgvCreate).GetTotalPage() };
            }
            catch (Exception ex)
            {
                return new ModelResult<int>() { isErr = true, isFin = true, ErrMsg = ex.Message, GetT = 0 };
            }
        }
    }
}
