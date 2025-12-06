using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace HZH_Controls.Controls.Checkbox
{
    /// <summary>
    /// PLC多状态CheckBox(Label)
    /// </summary>
    public partial class UCLabelPlcMuliStatueCheckBox : UCLabelPlcCheckBoxBase
    {
        #region 私有属性

        /// <summary>
        /// 确认数值
        /// </summary>
        private int _CheckValue;

        #endregion

        #region 字属性

        [Description("确认数值"), Category("PLC")]
        public int CheckValue
        {
            get { return _CheckValue; }
            set { _CheckValue = value; }
        }


        #endregion

        public UCLabelPlcMuliStatueCheckBox()
        {
            InitializeComponent();
        }

        /// <summary>
        /// 重写刷新状态
        /// </summary>
        /// <param name="allPlcData"></param>
        public override void RefreshStatue(List<BaseReadLabelPlcData> allPlcData)
        {
            if (allPlcData.Count > 0)//判断数据集合是否大于0
            {
                //获取相同地址索引
                int index = allPlcData.FindIndex(s => s.Name == VisiableAdr.B_Name && s.Node == VisiableAdr.A_Node && s.ValName == VisiableAdr.C_ValName);

                if (IsUseVisiable)//使用隐藏功能
                {
                    if (IsTrueVisiable)//判断是真隐藏还是假隐藏
                    {
                        Visible = allPlcData[index].value == 1 ? true : false;
                    }
                    else
                    {
                        Visible = allPlcData[index].value == 0 ? true : false;
                    }
                }
                else
                {
                    Visible = true;
                }


                if (IsEnableFalse) Enabled = allPlcData[index].value == 1 ? false : true;
                else Enabled = true;


                //获取相同地址索引
                index = allPlcData.FindIndex(s => s.Name == ReadStatueAdr.B_Name && s.Node == ReadStatueAdr.A_Node && s.ValName == ReadStatueAdr.C_ValName);

                if (index >= 0)
                {
                    //PLC读取值与预设值相同
                    if(allPlcData[index].value== _CheckValue)
                    {
                        Checked = true;
                    }
                    else
                    {
                        Checked = false;
                    }
                }
            }
        }
    }
}
