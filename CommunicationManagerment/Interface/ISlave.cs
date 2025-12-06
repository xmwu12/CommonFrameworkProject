using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CommunicationManagerment
{
    /// <summary>
    /// 从站接口
    /// </summary>
    public interface ISlave
    {
        /// <summary>
        /// 创建从站
        /// </summary>
        void SlaveCreate(string address, int port);

        /// <summary>
        /// 删除从站
        /// </summary>
        /// <param name="key"></param>
        void SlaveDelete(Guid key);

        /// <summary>
        /// 重命名从站
        /// </summary>
        /// <param name="key"></param>
        /// <param name="name"></param>
        void SlaveChangeName(Guid key, string name);

        /// <summary>
        /// 获取从站信息
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        object SlaveGetSlave(Guid key);

        /// <summary>
        /// 更新从站
        /// </summary>
        /// <param name="key"></param>
        /// <param name="address"></param>
        /// <param name="port"></param>
        /// <param name="overTime"></param>
        void UpdateSlave(Guid key, string address, int port, int overTime);
    }
}
