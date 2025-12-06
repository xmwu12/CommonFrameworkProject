using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace HZH_Controls.Controls.DataShowCtrl
{
    public partial class LabelShowBase : UserControl,IPlcControl
    {
        #region 私有属性

        /// <summary>
        /// 读取地址(bool)
        /// </summary>
        private ModelLabel _ReadStatueAdr = new ModelLabel();
        /// <summary>
        /// 控件隐藏地址(bool)
        /// </summary>
        private ModelLabel _VisiableAdr = new ModelLabel();
        /// <summary>
        /// 读取状态地址类型
        /// </summary>
        private PlcDataType _ReadStatueType= PlcDataType.Keep;
        /// <summary>
        /// 控件隐藏地址类型
        /// </summary>
        private PlcDataType _VisiableType= PlcDataType.Keep;
        /// <summary>
        /// 是否为真时隐藏(0:假时隐藏 1:真时隐藏)
        /// </summary>
        private bool _IsTrueVisiable;
        /// <summary>
        /// 当前按钮需要读取数据列表
        /// </summary>
        private List<BaseReadLabelPlcData> _BtnPlcData=new List<BaseReadLabelPlcData>();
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


        [Description("读取标签"), Category("PLC读取")]
        public ModelLabel ReadStatueAdr
        {
            get { return _ReadStatueAdr; }
            set { _ReadStatueAdr = value; }
        }

        [Description("控件隐藏地址(bool)"), Category("PLC隐藏")]
        public ModelLabel VisiableAdr
        {
            get { return _VisiableAdr; }
            set { _VisiableAdr = value; }
        }


        [Description("读取状态地址类型"), Category("PLC读取")]
        public PlcDataType ReadStatueType
        {
            get { return _ReadStatueType; }
            set { _ReadStatueType = value; }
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
        public List<BaseReadLabelPlcData> BtnPlcData
        {
            get { return _BtnPlcData; }
        }

        #endregion

        public LabelShowBase()
        {
            InitializeComponent();
        }

        private void LabelShowBase_Load(object sender, EventArgs e)
        {

        }

        #region 公共方法
        /// <summary>
        /// 登陆数据
        /// </summary>
        /// <returns></returns>
        public List<BaseReadLabelPlcData> LoginData()
        {
            List<BaseReadLabelPlcData> baseReads = new List<BaseReadLabelPlcData>();

            BaseReadLabelPlcData item1 = new BaseReadLabelPlcData();//声明PLC读取项实例
            item1.Name = ReadStatueAdr.B_Name;//定义读取类型
            item1.Node = ReadStatueAdr.A_Node;//定义读取类型
            item1.ValName = ReadStatueAdr.C_ValName;//定义读取类型
            item1.PlcDataType = ReadStatueType;
            baseReads.Add(item1);

            if (IsEnableFalse || _IsUseVisiable)
            {
                BaseReadLabelPlcData item2 = new BaseReadLabelPlcData();//声明PLC读取项实例
                item2.Name = VisiableAdr.B_Name;//定义读取类型
                item2.Node = VisiableAdr.A_Node;//定义读取类型
                item2.ValName = VisiableAdr.C_ValName;//定义读取类型
                item2.PlcDataType = VisiableType;
                baseReads.Add(item2);
            }

            return baseReads;
        }

        /// <summary>
        /// 刷新状态数据
        /// </summary>
        /// <param name="allPlcItem"></param>
        public virtual void RefreshStatue(List<BaseReadLabelPlcData> allPlcData)
        {

        }

        #endregion
    }
}
