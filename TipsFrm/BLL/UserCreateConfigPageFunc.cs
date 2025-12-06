using Guna.UI2.WinForms;
using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.UI.WebControls;
using System.Windows.Forms;

namespace TipsFrm
{
    public class UserCreateConfigPageFunc : IUserCreateConfigPageFunc<Guna.UI2.WinForms.Guna2TabControl>
    {
        private List<Tuple<string, string>> _sysInfos;
        private List<Tuple<string, string>> _alarmInfos;

        /// <summary>
        /// Tab页字典(Tab页，路径)
        /// </summary>
        public static Dictionary<TabPage, string> TabKeyValues { get; set; } = new Dictionary<TabPage, string>();

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="sysInfos">元组(Tab页名称,保存路径)</param>
        /// <param name="AlarmInfos">元组(Tab页名称,保存路径)</param>
        public UserCreateConfigPageFunc(List<Tuple<string, string>> sysInfos,
                                        List<Tuple<string, string>> alarmInfos)
        {
            _sysInfos = sysInfos;
            _alarmInfos = alarmInfos;
        }

        public ModelResult Create(Guna2TabControl t)
        {
            TabKeyValues.Clear();
            try
            {
                _sysInfos = _sysInfos == null ? new List<Tuple<string, string>>() : _sysInfos;
                _alarmInfos = _alarmInfos == null ? new List<Tuple<string, string>>() : _alarmInfos;

                t.TabPages.Clear();

                int count = 0; //选项卡数量
                count += _sysInfos.Count;
                count += _alarmInfos.Count;
                int curTabCount = t.TabCount;

                int tabIndex = 0; //选项卡索引
                for (int i = 0; i < _sysInfos.Count; i++)
                {
                    var page = new TabPage();
                    page.Tag = i;
                    t.TabPages.Add(new TabPage());
                    TabKeyValues.Add(t.TabPages[i], _sysInfos[i].Item2);

                    t.TabPages[i].Text = _sysInfos[i].Item1;
                    ConfigCotrol config = new ConfigCotrol(ConfigCotrol.EmShowMode.SysInfo);
                    config.Dock = DockStyle.Fill;
                    t.TabPages[i].Controls.Add(config);
                    tabIndex = i;
                }

                if (_sysInfos.Count > 0)
                    tabIndex = tabIndex + 1;

                for (int i = 0; i < _alarmInfos.Count; i++)
                {
                    var page = new TabPage();
                    page.Tag = i;
                    t.TabPages.Add(new TabPage());
                    TabKeyValues.Add(t.TabPages[tabIndex + i], _alarmInfos[i].Item2);

                    t.TabPages[tabIndex + i].Text = _alarmInfos[i].Item1;
                    ConfigCotrol config = new ConfigCotrol(ConfigCotrol.EmShowMode.AlarmInfo);
                    config.Dock = DockStyle.Fill;
                    t.TabPages[tabIndex + i].Controls.Add(config);


                }
                return new ModelResult() { isFin = true };
            }
            catch (Exception ex)
            {
                return new ModelResult() { isErr = true, isFin = true, ErrMsg = ex.Message };
            }
        }
    }
}
