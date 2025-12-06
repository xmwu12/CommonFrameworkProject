using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Drawing;

namespace HZH_Controls.Controls.LabelPlc
{
    public partial class BoolPicture : UserControl
    {
        #region 私有变量
        /// <summary>
        /// 读取状态(bool)
        /// </summary>
        private string _ReadStatueAdr;
        /// <summary>
        /// 读取状态地址类型
        /// </summary>
        private PlcDataType _ReadStatueType;
        /// <summary>
        /// 控件隐藏地址(bool)
        /// </summary>
        private string _VisiableAdr;
        /// <summary>
        /// 控件隐藏地址类型
        /// </summary>
        private PlcDataType _VisiableType;
        /// <summary>
        /// 是否为真时隐藏(0:假时隐藏 1:真时隐藏)
        /// </summary>
        private bool _IsTrueVisiable;
        /// <summary>
        /// 当前按钮需要读取数据列表
        /// </summary>
        private List<BaseReadPlcData> _BtnPlcData = new List<BaseReadPlcData>();
        /// <summary>
        /// 通讯品牌
        /// </summary>
        private Bland _Bland = new Bland();
        /// <summary>
        /// 0时图片
        /// </summary>
        private Bitmap _FalseBitmap;
        /// <summary>
        /// 1时图片
        /// </summary>
        private Bitmap _TrueBitmap;

        /// <summary>
        /// 是否使用隐藏功能
        /// </summary>
        private bool _IsUseVisiable;

        /// <summary>
        /// 是否禁止使能
        /// </summary>
        private bool _IsEnableFalse;
        #endregion

        #region 字属性

        [Description("通讯品牌"), Category("通讯品牌")]
        public Bland CurrentBland
        {
            get { return _Bland; }
            set { _Bland = value; }
        }

        [Description("读取状态(bool)"), Category("PLC读取")]
        public string ReadStatueAdr
        {
            get { return _ReadStatueAdr; }
            set { _ReadStatueAdr = value; }
        }

        [Description("读取状态地址类型"), Category("PLC读取")]
        public PlcDataType ReadStatueType
        {
            get { return _ReadStatueType; }
            set { _ReadStatueType = value; }
        }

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


        [Description("控件隐藏地址(bool)"), Category("PLC隐藏")]
        public string VisiableAdr
        {
            get { return _VisiableAdr; }
            set { _VisiableAdr = value; }
        }

        [Description("控件隐藏地址类型"), Category("PLC隐藏")]
        public PlcDataType VisiableType
        {
            get { return _VisiableType; }
            set { _VisiableType = value; }
        }

        [Description("是否为真时隐藏(0:假时隐藏 1:真时隐藏)"), Category("PLC隐藏")]
        public bool IsTrueVisiable
        {
            get { return _IsTrueVisiable; }
            set { _IsTrueVisiable = value; }
        }

        [Description("是否使用隐藏功能)"), Category("PLC隐藏")]
        public bool IsUseVisiable
        {
            get { return _IsUseVisiable; }
            set { _IsUseVisiable = value; }
        }

        [Description("是否使用使能禁止)"), Category("PLC隐藏")]
        public bool IsEnableFalse
        {
            get { return _IsEnableFalse; }
            set { _IsEnableFalse = value; }
        }

        #endregion

        #region 公共访问器

        /// <summary>
        /// 当前按钮需要读取数据列表
        /// </summary>
        public List<BaseReadPlcData> BtnPlcData
        {
            get { return _BtnPlcData; }
        }


        #endregion

        public BoolPicture()
        {
            InitializeComponent();
        }

        private void BoolPictureLabel_Load(object sender, EventArgs e)
        {
            _BtnPlcData.Clear();

            BaseReadPlcData item1 = new BaseReadPlcData();//声明PLC读取项实例
            item1.PlcDataType = _ReadStatueType;//定义读取类型
            item1.adr = _ReadStatueAdr;//定义地址
            item1.ReadMode = ReadMode.Always;//定义读取模式
            item1.CurrentBland = _Bland;
            _BtnPlcData.Add(item1);

            if (IsEnableFalse || _IsUseVisiable)
            {
                BaseReadPlcData item2 = new BaseReadPlcData();//声明PLC读取项实例
                item1.PlcDataType = _VisiableType;//定义读取类型
                item1.adr = _VisiableAdr;//定义地址
                item1.ReadMode = ReadMode.Always;//定义读取模式
                item1.CurrentBland = _Bland;
                _BtnPlcData.Add(item2);
            }
        }

        #region 公共方法
        /// <summary>
        /// 刷新状态数据
        /// </summary>
        /// <param name="allPlcItem"></param>
        public void RefreshStatue(List<BaseReadPlcData> allPlcData)
        {

            if (allPlcData.Count > 0)//判断数据集合是否大于0
            {
                //历遍是否存在对应类型和地址
                foreach (BaseReadPlcData item in allPlcData)
                {
                    if (item.PlcDataType == _VisiableType && item.adr == _VisiableAdr)
                    {
                        if (_IsUseVisiable)//使用隐藏功能
                        {
                            if (_IsTrueVisiable)//判断是真隐藏还是假隐藏
                            {
                                Visible = item.value == 1 ? true : false;
                            }
                            else
                            {
                                Visible = item.value == 0 ? true : false;
                            }
                        }
                        else
                        {
                            Visible = true;
                        }

                        if (_IsEnableFalse) Enabled = item.value == 1 ? false : true;
                        else Enabled = true;


                    }
                }


                if (Visible)//如果控件不在隐藏状态
                {
                    //历遍是否存在对应类型和地址
                    foreach (BaseReadPlcData item in allPlcData)
                    {
                        if (item.PlcDataType == _ReadStatueType && item.adr == _ReadStatueAdr)
                        {
                            pictureBox1.Image = item.value == 0 ? _FalseBitmap : _TrueBitmap;
                        }
                    }
                }

            }
        }

        #endregion
    }
}
