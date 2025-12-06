using Config;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TcpipConnect
{
    public class TcpIpServerGridCreate : DgvCreate
    {
        #region 私有字段
        /// <summary>
        /// datatable创建接口
        /// </summary>
        private IDatatable<List<ModelTcpConnectServer>, List<ModelTcpClientStatue>> _datatable;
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

        public TcpIpServerGridCreate(IDatatable<List<ModelTcpConnectServer>, List<ModelTcpClientStatue>> datatable,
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
        public void CreateDt(List<ModelTcpConnectServer> modelTcpConnects)
        {

            _curDt = _datatable.Create(modelTcpConnects, TcpIpSocketClients.ClientStatues);//创建DT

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
        public void DgvShow(DataGridView dgv, string secachText)
        {
            _dgvShow.Show(dgv, _curDt, secachText);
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
        /// 获取当前行数据
        /// </summary>
        /// <param name="dgv">datagridview容器</param>
        /// <param name="path">路径</param>
        /// <returns></returns>
        public ModelTcpConnectServer GetCurRow(DataGridView dgv, string path)
        {
            if (dgv.CurrentCell == null || dgv.CurrentCell.RowIndex < 0) return null;
            int index = dgv.CurrentCell.RowIndex;
            var key = dgv.Rows[index].Cells[1].Value.ToString().Trim();

            IConfig<ModelConfig> config = new JsonConfig<ModelConfig>();
            var curConfig = config.ReadConfig(path);

            return curConfig.Servers.Find(s => s.MainKey.ToString() == key);
        }


    }
}
