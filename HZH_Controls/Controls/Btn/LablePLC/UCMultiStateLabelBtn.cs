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
     * PLC多状态按钮
     * 2021.10.28
     * YU
     ************************************************/


    public partial class UCMultiStateLabelBtn : UCLabelPlcBtnBase,IPlcControl
    {


        #region 私有变量

        /// <summary>
        /// 多状态填写项
        /// </summary>
        private List<BasePlcReadItem> _PlcReadItem = new List<BasePlcReadItem>();
        /// <summary>
        /// 按钮索引
        /// </summary>
        private int _BtnIndex;
        #endregion

        #region 字属性



        [TypeConverter(typeof(System.ComponentModel.CollectionConverter))]//指定编辑器特性
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]//设定序列化特性
        [Description("PLC多状态"), Category("PLC多状态")]
        public List<BasePlcReadItem> PlcReadItem
        {
            get { return _PlcReadItem; }
            set { _PlcReadItem = value; }
        }

        #endregion

        #region 公共访问器


        /// <summary>
        /// 当前按钮状态索引
        /// </summary>
        public int BtnIndex
        {
            get { return _BtnIndex; }
            set { _BtnIndex = value; }
        }
        #endregion

        public UCMultiStateLabelBtn()
        {
            InitializeComponent();
        }

        private void UCMultiStateBtn_Load(object sender, EventArgs e)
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

                    if (_PlcReadItem.Count > 0)
                    {
                        int statueIndex = (int)allPlcData[index].value;
                        if (allPlcData[index].value > _PlcReadItem.Count - 1) statueIndex = _PlcReadItem.Count - 1;

                        _BtnIndex = statueIndex;
                        FillColor = _PlcReadItem[statueIndex].BackColor;
                        BtnText = _PlcReadItem[statueIndex].Text;
                        BtnForeColor = _PlcReadItem[statueIndex].TextColor;
                    }

                }





            }
        }

        #endregion


    }
}
