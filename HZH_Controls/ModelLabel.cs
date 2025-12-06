using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel;

namespace HZH_Controls.Controls
{
    /// <summary>
    /// 标签Model
    /// </summary>
    [TypeConverter(typeof(ExpandableObjectConverter))]//指定类型装换器
    public class ModelLabel
    {
        #region 私有属性


        /// <summary>
        /// 服务名称
        /// </summary>
        private string _Name;

        /// <summary>
        /// 服务节点
        /// </summary>
        private string _Node;

        /// <summary>
        /// 变量名称
        /// </summary>
        private string _ValName = "";

        /// <summary>
        /// 备注
        /// </summary>
        private string _Remarks = "";
        #endregion

        #region 公共访问器

        /// <summary>
        /// 服务节点
        /// </summary>
        [Description("节点"), Category("通讯参数")]
        public string A_Node
        {
            get { return _Node; }
            set { _Node = value; }
        }

        /// <summary>
        /// 服务名字
        /// </summary>
        [Description("通道"), Category("通讯参数")]
        public string B_Name
        {
            get { return _Name; }
            set { _Name = value; }
        }

        /// <summary>
        /// 变量名称
        /// </summary>
        [Description("标签"), Category("通讯参数")]
        public string C_ValName
        {
            get { return _ValName; }
            set { _ValName = value; }
        }


        /// <summary>
        /// 备注
        /// </summary>
        [Description("注释"), Category("通讯参数")]
        public string D_Remarks
        {
            get { return _Remarks; }
            set { _Remarks = value; }
        }
        #endregion
    }


}