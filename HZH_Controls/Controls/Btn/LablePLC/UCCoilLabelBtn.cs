using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace HZH_Controls.Controls.Btn
{
    /************************************************
     * PLC线圈按钮
     * 2021.10.28
     * YU
     ************************************************/

    public partial class UCCoilLabelBtn : UCLabelPlcBtnBase,IPlcControl
    {
        #region 私有变量
        /// <summary>
        /// 0时需要填写项
        /// </summary>
        private BasePlcReadItem _FalseItem = new BasePlcReadItem();
        /// <summary>
        /// 1时需要填写项
        /// </summary>
        private BasePlcReadItem _TrueItem = new BasePlcReadItem();
        /// <summary>
        /// 写入模式
        /// </summary>
        private WriteMode _WriteMode;
        #endregion

        #region 字属性

        [Description("写入模式"), Category("PLC写入")]
        public WriteMode WriteModeItem
        {
            get { return _WriteMode; }
            set { _WriteMode = value; }
        }

        [Description("0时背景颜色"), Category("PLC 0状态")]
        public Color FalseBackColor
        {
            get { return _FalseItem.BackColor; }
            set { _FalseItem.BackColor = value; }
        }

        [Description("0时文字"), Category("PLC 0状态")]
        public string FalseText
        {
            get { return _FalseItem.Text; }
            set { _FalseItem.Text = value; }
        }

        [Description("0时文字颜色"), Category("PLC 0状态")]
        public Color FalseTextColor
        {
            get { return _FalseItem.TextColor; }
            set { _FalseItem.TextColor = value; }
        }

 

        [Description("1时背景颜色"), Category("PLC 1状态")]
        public Color TrueBackColor
        {
            get { return _TrueItem.BackColor; }
            set { _TrueItem.BackColor = value; }
        }

        [Description("1时文字"), Category("PLC 1状态")]
        public string TrueText
        {
            get { return _TrueItem.Text; }
            set { _TrueItem.Text = value; }
        }

        [Description("1时文字颜色"), Category("PLC 1状态")]
        public Color TrueTextColor
        {
            get { return _TrueItem.TextColor; }
            set { _TrueItem.TextColor = value; }
        }



        #endregion
        public UCCoilLabelBtn()
        {
            InitializeComponent();
;
        }

        private void UCCoilBtn_Load(object sender, EventArgs e)
        {

        }

        #region 公共方法
        /// <summary>
        /// 重写刷新状态数据
        /// </summary>
        /// <param name="allPlcItem"></param>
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

                if (Visible)//如果控件不在隐藏状态
                {

                    Tag = allPlcData[index].value == 0 ? 0 : 1;
                    FillColor = allPlcData[index].value == 0 ? _FalseItem.BackColor : _TrueItem.BackColor;
                    BtnText = allPlcData[index].value == 0 ? _FalseItem.Text : _TrueItem.Text;
                    BtnForeColor = allPlcData[index].value == 0 ? _FalseItem.TextColor : _TrueItem.TextColor;

                }

            }
        }

        #endregion

        #region 私有方法

        #endregion
    }
}
