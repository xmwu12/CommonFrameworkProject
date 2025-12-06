using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project
{
    /// <summary>
    /// 工厂模式创建控件
    /// </summary>
    public class FactoryControlCreate
    {
        public static IControlFactory Product(EmControlType type)
        {
            switch (type)
            {
                case EmControlType.TextBox:
                    return new ProductTextbox();
                case EmControlType.CheckBox:
                    return new ProductCheckBox();
                case EmControlType.Combobox:
                    return new ProductCombobox();
                default:
                    return new ProductTextbox();


            }
        }
    }
}
