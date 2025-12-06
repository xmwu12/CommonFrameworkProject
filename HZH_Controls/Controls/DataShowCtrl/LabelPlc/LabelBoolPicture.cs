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
    public partial class LabelBoolPicture : LabelShowBase
    {
        #region 私有变量

        /// <summary>
        /// 0时图片
        /// </summary>
        private Bitmap _FalseBitmap;
        /// <summary>
        /// 1时图片
        /// </summary>
        private Bitmap _TrueBitmap;

        #endregion

        #region 字属性


        [Description("0时图片"), Category("PLC 0状态")]
        public Bitmap FalseBitmap
        {
            get { return _FalseBitmap; }
            set
            {
                _FalseBitmap = value;
                pictureBox1.Image = value;
            }
        }

        [Description("1时图片"), Category("PLC 1状态")]
        public Bitmap TrueBitmap
        {
            get { return _TrueBitmap; }
            set
            {
                _TrueBitmap = value;
            }
        }


        #endregion


        public LabelBoolPicture()
        {
            InitializeComponent();
        }

        private void BoolPictureLabel_Load(object sender, EventArgs e)
        {

        }

        #region 公共方法
        /// <summary>
        /// 刷新状态数据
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


                if (Visible)//如果控件不在隐藏状态
                {
                    //获取相同地址索引
                    index = allPlcData.FindIndex(s => s.Name == ReadStatueAdr.B_Name && s.Node == ReadStatueAdr.A_Node && s.ValName == ReadStatueAdr.C_ValName);

                    if (index >= 0)
                    {
                        //刷新图片
                        pictureBox1.Image = allPlcData[index].value == 0 ? _FalseBitmap : _TrueBitmap;
                    }

                }

            }
        }

        #endregion
    }
}
