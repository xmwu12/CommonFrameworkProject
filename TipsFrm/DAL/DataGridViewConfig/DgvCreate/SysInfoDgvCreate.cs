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
    /// 系统信息DataGridView创建
    /// </summary>
    public class SysInfoDgvCreate : DgvCreate
    {
        #region 私有字段
        /// <summary>
        /// datatable创建接口
        /// </summary>
        private IDatatable<List<ModelInfo>> _datatable;
        /// <summary>
        /// DGV基础配置接口
        /// </summary>
        private IDgvBase<DataGridView> _dgvBase;
        /// <summary>
        /// 列样式接口
        /// </summary>
        private IColStyle<DataGridView, DataTable> _colStyle;
        /// <summary>
        /// 显示接口
        /// </summary>
        private IDgvShow<DataGridView, DataTable> _dgvShow;
        /// <summary>
        /// 最大显示行数
        /// </summary>
        protected const int maxShowRow = 10;
        /// <summary>
        /// 当前数据表
        /// </summary>
        private DataTable _curDt = new DataTable();
        #endregion
        
        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="datatable">数据表接口</param>
        /// <param name="dgvBase">DGV基础数据接口</param>
        /// <param name="colStyle">样式列表接口</param>
        /// <param name="dgvShow">DGV显示接口</param>
        public SysInfoDgvCreate(IDatatable<List<ModelInfo>> datatable,
                                IDgvBase<DataGridView> dgvBase,
                                IColStyle<DataGridView, DataTable> colStyle,
                                IDgvShow<DataGridView, DataTable> dgvShow)
        {
            _datatable = datatable;
            _dgvBase = dgvBase;
            _colStyle = colStyle;
            _dgvShow = dgvShow;
        }

        /// <summary>
        /// 创建数据表
        /// </summary>
        /// <param name="materials">物料集合</param>
        public void CreateDt(List<ModelInfo> ts)
        {
            _curDt = _datatable.Create(ts);//创建DT
        }

        /// <summary>
        /// DGV基础配置
        /// </summary>
        /// <param name="dgv"></param>
        public void DgvBase(DataGridView dgv)
        {
            _dgvBase.Base(dgv);
        }

        /// <summary>
        /// DGV列样式
        /// </summary>
        /// <param name="dgv"></param>
        public void DgvColStyle(DataGridView dgv)
        {
            _colStyle.ColStyle(dgv, _curDt);
        }

        /// <summary>
        /// DGV显示
        /// </summary>
        /// <param name="dgv"></param>
        /// <param name="curPage"></param>
        public void DgvShowByPage(DataGridView dgv, int curPage, string secachText)
        {
            _dgvShow.PageShow(dgv, _curDt, curPage, maxShowRow, secachText);
        }

        /// <summary>
        /// 获取总页面数
        /// </summary>
        /// <returns></returns>
        public int GetTotalPage()
        {
            return _dgvShow.GetPageCount(_curDt, maxShowRow);
        }

        /// <summary>
        /// 获取当前信息
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        public ModelInfo GetCurInfo(ref DataGridView dgv, List<ModelInfo> models)
        {
            if (dgv.CurrentCell == null || dgv.CurrentCell.RowIndex == -1) return null;//没有行选中跳出

            int rowIndex = dgv.CurrentCell.RowIndex;//行索引
            var code = dgv.Rows[rowIndex].Cells["代码"].Value.ToString();//获取物料编码

            var model = models.Find(s => s.Code == code);

            return model;
        }
    }
}
