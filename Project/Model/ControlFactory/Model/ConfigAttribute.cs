using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project
{
    /// <summary>
    /// 控件类型
    /// </summary>
    public enum EmControlType
    {
        TextBox, CheckBox, Combobox
    }

    [AttributeUsage(AttributeTargets.All, Inherited = false, AllowMultiple = false)]
    public sealed class ConfigAttribute : Attribute
    {
        // 中文描述
        public string Description { get; }

        // 是否隐藏
        public bool IsHide { get; }

        // 索引顺序
        public int Order { get; }
        /// <summary>
        /// 类型 1:
        /// </summary>
        public EmControlType ControlType { get; }

        public ConfigAttribute(string description, bool isHide, int order, EmControlType controlType)
        {
            Description = description;
            IsHide = isHide;
            Order = order;
            ControlType = controlType;
        }
    }
}
