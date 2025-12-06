using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Drawing;
using System.ComponentModel;

namespace HZH_Controls.Controls
{
    public class BasePlcReadItem
    {
        private Color _BackColor;
        /// <summary>
        /// 背景颜色
        /// </summary>
        [Description("背景颜色"), Category("读取项")]
        public Color BackColor
        {
            get { return _BackColor; }
            set { _BackColor = value; }
        }

        private string _Text;
        /// <summary>
        /// 文字内容
        /// </summary>
        [Description("文字内容"), Category("读取项")]
        public string Text
        {
            get { return _Text; }
            set { _Text = value; }
        }

        private Color _TextColor;
        /// <summary>
        /// 文字颜色
        /// </summary>
        [Description("文字颜色"), Category("读取项")]
        public Color TextColor
        {
            get { return _TextColor; }
            set { _TextColor = value; }
        }

    }
}
