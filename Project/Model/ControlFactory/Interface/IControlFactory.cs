using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing;
using System.Windows.Forms;

namespace Project
{
    public interface  IControlFactory
    {
        /// <summary>
        /// 创建控件
        /// </summary>
        /// <returns></returns>
        object CreateControl();

        /// <summary>
        /// 创建标签
        /// </summary>
        /// <returns></returns>
        Label CreateLabel();

        /// <summary>
        /// 创建容器
        /// </summary>
        /// <returns></returns>
        Panel CreatePanel();
    }
}
