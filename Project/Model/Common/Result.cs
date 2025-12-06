using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project
{
    public class Result
    {
        // 响应状态
        public bool Success { get; set; }

        // 如果失败，返回的错误信息
        public string ErrorMessage { get; set; }

        // 错误代码
        public int ErrorCode { get; set; }
        /// <summary>
        /// 运行时间
        /// </summary>
        public double ProcessTime { get; set; }     
    }
    public class Result<T> : Result
    {
        // 如果成功，返回的数据
        public T Val { get; set; }
    }

    public class DataResult<T> : Result
    {
        // 如果成功，返回的数据
        public List<T> Vals { get; set; }
    }
}
