using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CommunicationManagerment
{
    public class DataHelper
    {
        /// <summary>
        /// 升序排列
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="ts"></param>
        /// <param name="p"></param>
        public static void AscSort<T>(List<T> ts, string p)
        {
            Comparison<T> comparison = new Comparison<T>((a, b) =>
            {
                var aValue = Convert.ToDouble(a.GetType().GetProperty(p).GetValue(a));
                var bValue = Convert.ToDouble(b.GetType().GetProperty(p).GetValue(b));
                if (aValue > bValue) return 1;
                else if (aValue < bValue) return -1;
                else return 0;
            });

            ts.Sort(comparison);
        }

        /// <summary>
        /// 降序排列
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="ts"></param>
        /// <param name="p"></param>
        public static void DecSort<T>(List<T> ts, string p)
        {
            Comparison<T> comparison = new Comparison<T>((a, b) =>
            {
                var aValue = (double)a.GetType().GetProperty(p).GetValue(a);
                var bValue = (double)b.GetType().GetProperty(p).GetValue(b);
                if (aValue > bValue) return -1;
                else if (aValue < bValue) return 1;
                else return 0;
            });

            ts.Sort(comparison);
        }

        /// <summary>
        /// 数据序列重排
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="ts"></param>
        /// <param name="p"></param>
        public static void DataSequenceRearrang<T>(List<T> ts, string p)
        {
            if (ts == null) return;

            for (int i = 0; i < ts.Count; i++)
            {
                ts[i].GetType().GetProperty(p).SetValue(ts[i], i);
            }

        }
    }
}
