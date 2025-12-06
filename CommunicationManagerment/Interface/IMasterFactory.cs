using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CommunicationManagerment
{
    public interface IMasterFactory:IMaster ,ISlave ,IVal 
    {
        /// <summary>
        /// 主站
        /// </summary>
        object Master { get; set; }

        /// <summary>
        /// 从站集合
        /// </summary>
        List<object> Slaves { get; set; }

        /// <summary>
        /// 变量集合
        /// </summary>
        List<object> Vals { get; set; }

        /// <summary>
        /// 主站标签
        /// </summary>
        string TitleMaster { get; }

        /// <summary>
        /// 从站标签
        /// </summary>
        string TitleSalve { get; }

        /// <summary>
        /// 变量标签
        /// </summary>
        string TitleVal { get; }
    }
}
