using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    /// <summary>
    /// 输出结果
    /// </summary>
    public class ModelResult
    {
        /// <summary>
        /// 是否错误
        /// </summary>
        public bool isErr { get; set; }
        /// <summary>
        /// 是否完成
        /// </summary>
        public bool isFin { get; set; }
        /// <summary>
        /// 错误信息
        /// </summary>
        public string ErrMsg { get; set; }
    }

    /// <summary>
    /// 输出结果，约束1种类型
    /// </summary>
    public class ModelResult<T> : ModelResult
    {
        /// <summary>
        /// T获取类型设定
        /// </summary>
        public T GetT { get; set; }
    }

    /// <summary>
    /// 输出结果，约束2种类型
    /// </summary>
    public class ModelResult<T1, T2> : ModelResult
    {
        /// <summary>
        /// T获取设定
        /// </summary>
        public T1 GetT1 { get; set; }
        /// <summary>
        /// T获取设定
        /// </summary>
        public T2 GetT2 { get; set; }
    }

    /// <summary>
    /// 输出结果集合约束类型
    /// </summary>
    public class ModelResults<T> : ModelResult
    {
        /// <summary>
        /// List<T>集合
        /// </summary>
        public List<T> GetTs { get; set; }
    }



}
