using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CommunicationManagerment
{
    /// <summary>
    /// 变量接口
    /// </summary>
    public interface IVal
    {
        /// <summary>
        /// 获取变量
        /// </summary>
        List<object> ValGetVals(Guid salveKey);
        /// <summary>
        /// 创建变量
        /// </summary>
        void ValCreate(Guid salveKey);
        /// <summary>
        /// 删除变量
        /// </summary>
        /// <param name="key"></param>
        void ValDelele(Guid key, Guid salveKey);
        /// <summary>
        /// 插入变量
        /// </summary>
        /// <param name="key"></param>
        void ValInsert(Guid key, Guid salveKey);
        /// <summary>
        /// 上移变量
        /// </summary>
        /// <param name="key"></param>
        void ValUpMove(Guid key, Guid salveKey);
        /// <summary>
        /// 下移变量
        /// </summary>
        /// <param name="key"></param>
        void ValDownMove(Guid key, Guid salveKey);
        /// <summary>
        /// 清除变量
        /// </summary>
        void ValClear(Guid salveKey);
        /// <summary>
        /// 导入CSV
        /// </summary>
        /// <param name="Path"></param>
        void ValImportCsv(string text, Guid salveKey);
        /// <summary>
        /// 输出CSV
        /// </summary>
        /// <returns></returns>
        string ValOutputCsv(Guid salveKey);
    }
}
