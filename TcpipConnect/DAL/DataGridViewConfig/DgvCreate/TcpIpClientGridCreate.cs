using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TcpipConnect
{
    public class TcpIpClientGridCreate : DgvCreate
    {
        #region 私有字段
        /// <summary>
        /// datatable创建接口
        /// </summary>
        private IDatatable<Dictionary<string, Socket>> _datatable;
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

        public TcpIpClientGridCreate(IDatatable<Dictionary<string, Socket>> datatable,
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
        public void CreateDt(TcpIpSocketServer sever)
        {

            _curDt = _datatable.Create(sever.SocketList);//创建DT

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
        /// <param name="sever">套接字服务器对象</param>
        /// <param name="ip"></param>
        /// <returns></returns>
        public Socket GetCurRow(DataGridView dgv, TcpIpSocketServer sever, out string ip)
        {
            //out string ip 表示 ip 是一个输出参数。
            //在方法 GetCurRow 中，ip 用于返回从 DataGridView 中获取的 IP 地址值。
            //使用 out 关键字意味着调用该方法时，不需要为 ip 提供初始值，方法内部会为 ip 赋值，并且这个值会在方法执行完毕后返回给调用者。
            //在你的代码中，ip 参数在方法内部被赋值为 key，即 DataGridView 当前行的第二个单元格的值（去掉了前后空格），然后这个 IP 地址会被返回给方法的调用者。
            ip = "";

            if (dgv.CurrentCell == null || dgv.CurrentCell.RowIndex < 0) return null;
            int index = dgv.CurrentCell.RowIndex;
            var key = dgv.Rows[index].Cells[1].Value.ToString().Trim();

            var socket = sever.SocketList[key];
            ip = key;
            return socket;
        }
    }
}
