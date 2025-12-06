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


    public partial class UCMultiStateBtn : UCBtnExt
    {
        #region 公共枚举

        public enum length
        {
            SHORT=1,INT=2
        }

        #endregion

        #region 私有变量
        /// <summary>
        /// 写入地址(DATA)
        /// </summary>
        private string _WriteStatueAdr;
        /// <summary>
        /// 读取地址(DATA)
        /// </summary>
        private string _ReadStatueAdr ;
        /// <summary>
        /// 控件隐藏地址(DATA)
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
        /// 0时需要填写项
        /// </summary>
        private BasePlcReadItem _FalseItem = new BasePlcReadItem();
        /// <summary>
        /// 1时需要填写项
        /// </summary>
        private BasePlcReadItem _TrueItem = new BasePlcReadItem();

        /// <summary>
        /// 多状态填写项
        /// </summary>
        private List<BasePlcReadItem> _PlcReadItem = new List<BasePlcReadItem>();
        /// <summary>
        /// 读取数据长度
        /// </summary>
        private length _ReadDataLength;
        /// <summary>
        /// 写入数据长度
        /// </summary>
        private length _WriteDataLength;
        /// <summary>
        /// 是否使用隐藏功能
        /// </summary>
        private bool _IsUseVisiable;
        /// <summary>
        /// 是否禁止使能
        /// </summary>
        private bool _IsEnableFalse;
        /// 写入地址类型
        /// </summary>
        private PlcDataType _WriteStatueType;
        /// <summary>
        /// 读取状态地址类型
        /// </summary>
        private PlcDataType _ReadStatueType;
        /// <summary>
        /// 按钮索引
        /// </summary>
        private int _BtnIndex;
        #endregion

        #region 字属性
        [Description("通讯品牌"), Category("通讯品牌")]
        public Bland CurrentBland
        {
            get { return _Bland; }
            set { _Bland = value; }
        }


        [Description("写入地址(DATA)"), Category("PLC写入")]
        public string WriteStatueAdr
        {
            get { return _WriteStatueAdr; }
            set { _WriteStatueAdr = value; }
        }

        [Description("写入地址类型"), Category("PLC写入")]
        public PlcDataType WriteStatueType
        {
            get { return _WriteStatueType; }
            set
            {
                if (value == PlcDataType.DataInt || value == PlcDataType.DataShort)
                    _WriteStatueType = value;
                else
                    _WriteStatueType = PlcDataType.DataShort;
            }
        }

        [Description("读取地址(DATA)"), Category("PLC读取")]
        public string ReadStatueAdr
        {
            get { return _ReadStatueAdr; }
            set { _ReadStatueAdr = value; }
        }

        [Description("读取状态地址类型"), Category("PLC读取")]
        public PlcDataType ReadStatueType
        {
            get { return _ReadStatueType; }
            set
            {
                if (value == PlcDataType.DataInt || value == PlcDataType.DataShort)
                    _ReadStatueType = value;
                else
                    _ReadStatueType = PlcDataType.DataShort;
            }
        }

        [TypeConverter(typeof(System.ComponentModel.CollectionConverter))]//指定编辑器特性
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]//设定序列化特性
        [Description("PLC多状态"), Category("PLC多状态")]
        public List<BasePlcReadItem> PlcReadItem
        {
            get { return _PlcReadItem; }
            set { _PlcReadItem = value; }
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
        /// <summary>
        /// 当前按钮状态索引
        /// </summary>
        public int BtnIndex
        {
            get { return _BtnIndex; }
            set { _BtnIndex = value; }
        }
        #endregion

        public UCMultiStateBtn()
        {
            InitializeComponent();
        }

        private void UCMultiStateBtn_Load(object sender, EventArgs e)
        {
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
                    foreach (BaseReadPlcData data in allPlcData)
                    {
                        if (data.PlcDataType == _ReadStatueType && data.adr == _ReadStatueAdr)
                        {

                            if (_PlcReadItem.Count > 0)
                            {
                                int index = data.value;
                                if (data.value > _PlcReadItem.Count - 1) index = _PlcReadItem.Count - 1;

                                _BtnIndex = index;
                                FillColor = _PlcReadItem[index].BackColor;
                                BtnText = _PlcReadItem[index].Text;
                                BtnForeColor = _PlcReadItem[index].TextColor;
                            }
                        }
                    }
                }

            }
        }

        #endregion


    }
}
