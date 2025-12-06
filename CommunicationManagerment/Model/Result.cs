using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CommunicationManagerment
{
    public class Result
    {

        /// <summary>
        /// 响应状态
        /// </summary>
        public bool Success { get; set; }

       /// <summary>
       /// 错误信息
       /// </summary>
        public string ErrorMessage { get; set; }

        /// <summary>
        /// 错误代码
        /// </summary>
        public int ErrorCode { get; set; }
    }

    public class Result<T> : Result
    {
        /// <summary>
        /// 如果成功，返回约束类型的值
        /// </summary>
        public T Val { get; set; }

    }

    public class DataResult<T> : Result
    {
        /// <summary>
        /// 如果成功，返回的数据集
        /// </summary>
        public List<T> Vals { get; set; }

    }
}
