using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TipsFrm
{
    public class CreateAlarmInfo :CreateInfo<AlarmInfo >
    {
        //必须要实现构造函数。因为父类只有一个有参数的构造函数，所以这里也要实现一个同类型的有参数的构造函数
        public CreateAlarmInfo(IShow<AlarmInfo, DataGridView> show,
                               IConfigRead<AlarmInfo> readConfig,
                               IConfigSave<AlarmInfo> saveConfig) : base(show, readConfig, saveConfig)
        {
            ShowView = show;  //因为继承了子类，所以子类的成员变量也被继承过来了，但是要确保成员变量是public类型的
            ReadConfig = readConfig;
            SaveConfig = saveConfig;
        }

        /// <summary>
        /// 根据选择的条件，显示数据
        /// </summary>
        /// <param name="select"></param>
        /// <param name="emLevel"></param>
        /// <param name="curPage"></param>
        /// <param name="dgv"></param>
        /// <returns></returns>
        public ModelResult<int> ShowSeach(string select, EmLevel emLevel, int curPage, DataGridView dgv)
        {
            ShowView.Config();
            var models = CurModels;
            if (emLevel != EmLevel.None)
            {
                models = CurModels.FindAll(s => s.Level == emLevel);
            }
            return ShowView.Show(select, curPage, dgv, models);
        }
    }
}
