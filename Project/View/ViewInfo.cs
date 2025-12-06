using PurviewManagement;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Project
{

    #region 公共委托

    public delegate void CallBackEnter(object sender, EventArgs e);
    public delegate void CallBackCancel(object sender, EventArgs e);

    #endregion

    public enum InfoType
    {
        Info, Question
    }

    public interface IShowInfo
    {
        void ShowMsg(string text);

        void ShowMsg(string text, Font TextFont);

        void ShowMsg(string text, Font TextFont, CallBackEnter backEnter);

        void ShowEnterCancel(string text, Font TextFont, CallBackEnter backEnter, CallBackCancel backCancel);
    }


    public partial class ViewInfo : Form
    {
        public ViewInfo()
        {
            InitializeComponent();
        }

        #region 公共属性
        /// <summary>
        /// 信息内容
        /// </summary>
        public string MsgText { get; set; }

        /// <summary>
        /// 信息字体
        /// </summary>
        public Font MsgTextFont { get; set; } = new Font("宋体", 10f);

        /// <summary>
        /// 信息类型
        /// </summary>
        public InfoType Type { get; set; }

        #endregion

        #region 公共事件
        public event CallBackEnter EnterEventage;
        public event CallBackCancel CancelEventage;
        #endregion

        #region 公共方法

        public void EnterClick(object sender, EventArgs e)
        {
            if (EnterEventage != null) EnterEventage(sender, e);
            this.Close();
        }

        public void CancelClick(object sender, EventArgs e)
        {
            if (CancelEventage != null) CancelEventage(sender, e);
            this.Close();
        }

        #endregion

        private void ViewInfo_Load(object sender, EventArgs e)
        {
            bool isUseCancel = false; //是否使用取消按钮
            int enterLocation = 0; //确定按钮位置

            switch (Type)
            {
                case InfoType.Info:
                    enterLocation = guna2Panel3.Width / 2 - 115 / 2;
                    isUseCancel = false;
                    break;
                case InfoType.Question:
                    enterLocation = guna2Panel3.Width / 2 / 2 - 115 / 2;
                    isUseCancel = true;
                    break;
            }

            Guna.UI2.WinForms.Guna2Button btn1 = new Guna.UI2.WinForms.Guna2Button();
            btn1.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            btn1.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            btn1.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            btn1.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            btn1.Font = new System.Drawing.Font("Segoe UI", 12F);
            btn1.ForeColor = System.Drawing.Color.White;
            //btn1.Image = global::PersonelMangerment.Properties.Resources.正确;
            btn1.Location = new System.Drawing.Point(enterLocation, 9);
            btn1.Name = "guna2Button1";
            btn1.Size = new System.Drawing.Size(115, 45);
            btn1.TabIndex = 6;
            btn1.Text = "确认";
            btn1.Click += new EventHandler(EnterClick);

            guna2Panel3.Controls.Add(btn1);

            if (isUseCancel)
            {
                Guna.UI2.WinForms.Guna2Button btn2 = new Guna.UI2.WinForms.Guna2Button();
                btn2.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
                btn2.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
                btn2.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
                btn2.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
                btn2.Font = new System.Drawing.Font("Segoe UI", 12F);
                btn2.ForeColor = System.Drawing.Color.White;
                //btn2.Image = global::PersonelMangerment.Properties.Resources.icon_清空;
                btn2.Location = new System.Drawing.Point(guna2Panel3.Width / 2 + guna2Panel3.Width / 2 / 2 - 115 / 2, 9);
                btn2.Name = "guna2Button2";
                btn2.Size = new System.Drawing.Size(115, 45);
                btn2.TabIndex = 6;
                btn2.Text = "取消";
                btn2.Click += new EventHandler(CancelClick);

                guna2Panel3.Controls.Add(btn2);
            }

            TextInfo.Text = MsgText;      //信息内容
            TextInfo.Font = MsgTextFont;  //信息字体

        }

        public class ShowInfo : IShowInfo
        {
            public ViewInfo View1 = new ViewInfo();

            public void ShowMsg(string text)
            {
                View1.Type = InfoType.Info;
                View1.MsgText = text;
                View1.ShowDialog();
            }

            public void ShowMsg(string text, Font TextFont)
            {
                View1.Type = InfoType.Info;
                View1.MsgText = text;
                View1.MsgTextFont = TextFont;
                View1.ShowDialog();
            }

            public void ShowMsg(string text, Font TextFont, CallBackEnter backEnter)
            {
                View1.Type = InfoType.Info;
                View1.MsgText = text;
                View1.MsgTextFont = TextFont;
                View1.EnterEventage = backEnter;
                View1.ShowDialog();
            }

            public void ShowEnterCancel(string text, Font TextFont, CallBackEnter backEnter, CallBackCancel backCancel)
            {
                View1.Type = InfoType.Question;
                View1.MsgText = text;
                View1.MsgTextFont = TextFont;
                View1.EnterEventage = backEnter;
                View1.CancelEventage = backCancel;
                View1.ShowDialog();
            }
        }
    }
}
