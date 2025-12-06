using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace HZH_Controls.Controls.DataShowCtrl
{
    public partial class LabelShowData : LabelShowBase
    {


        #region 私有变量
        /// <summary>
        /// 小数点位置
        /// </summary>
        private short _DecimalPoint=0;
        #endregion

        #region 字属性



        [Description("读取数据小数点"), Category("PLC读取")]
        public short DecimalPoint
        {
            get { return _DecimalPoint; }
            set
            {
                if (value > 3) value = 3;
                if (value < 0) value = 0;
                _DecimalPoint = value;
            }
        }

        [Description("输入字体"), Category("自定义")]
        public Font LabelFont
        {
            get
            {
                return this.label1.Font;
            }
            set
            {
                this.label1.Font = value;
            }
        }

        [Description("输入文字"), Category("自定义")]
        public string LabelTxt
        {
            get
            {
                return this.label1.Text;
            }
            set
            {
                this.label1.Text = value;
            }
        }
        #endregion


        public LabelShowData()
        {
            InitializeComponent();
        }


        private void PlcLabel3_Load(object sender, EventArgs e)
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

                if (index>=0)
                {
                    long value = allPlcData[index].value;
                    //获取当前数值
                    double douValue = 0;

                    //非整形处理
                    if (allPlcData[index].accuary > 0)
                    {
                        //获取当前数值
                        douValue = (double)value / Math.Pow(10, allPlcData[index].accuary);
                    }
                    //整形数据处理
                    else if(allPlcData[index].accuary ==0)
                    {
                        //获取当前数值
                        douValue = (double)value / Math.Pow(10, _DecimalPoint);
                    }

                    string codeType = "0.";
                    for (int i = 0; i < _DecimalPoint; i++)
                    {
                        codeType += "0";
                    }
                    label1.Text = douValue.ToString(codeType);//显示地址值
                }
            }
        }

        #endregion
    }
}
