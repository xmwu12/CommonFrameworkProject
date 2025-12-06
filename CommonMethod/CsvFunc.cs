using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CommonMethod
{
    public class CsvFunc
    {
        public string ModelToCsv<T>(List<T> ts)
        {
            //以半角逗号（即,）作分隔符，列为空也要表达其存在。  
            //列内容如存在半角逗号（即,）则用半角引号（即""）将该字段值包含起来。  
            //列内容如存在半角引号（即"）则应替换成半角双引号（""）转义，并用半角引号（即""）将该字段值包含起来。  
            StringBuilder sb = new StringBuilder();
            if (ts == null || ts.Count == 0) return "";
            //实例化T
            // T t = Activator.CreateInstance<T>();
            var properties = ts[0].GetType().GetProperties();


            for (int i = 0; i < properties.Length; i++)
            {
                if (i != 0) sb.Append(",");
                sb.Append("\"" + properties[i].Name.ToString().Replace("\"", "\"\"") + "\"");

            }
            sb.AppendLine();

            for (int i = 0; i < ts.Count; i++)
            {
                for (int j = 0; j < properties.Length; j++)
                {
                    foreach (var p in ts[i].GetType().GetProperties())
                    {

                        if (properties[j].Name.ToString() == p.Name)
                        {
                            if (j != 0) sb.Append(",");
                            if (p.GetValue(ts[i]).ToString().Contains(","))
                            {
                                sb.Append("\"" + p.GetValue(ts[i]).ToString().Replace("\"", "\"\"") + "\"");
                            }
                            else sb.Append(p.GetValue(ts[i]).ToString());
                        }

                    }
                }
                sb.AppendLine();
            }

            return sb.ToString();
        }

        public List<T> CsvToModel<T>(string csvText)
        {
            var lines = csvText.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
            if (lines.Length < 2) return new List<T>(); // Assuming the first line is headers, and there should be at least one data line.

            var headers = lines.First().Replace("\"", "").Split(',');
            var dataList = new List<T>();

            foreach (var line in lines.Skip(1))
            {
                var data = line.Split(',');
                var item = Activator.CreateInstance<T>();
                for (int i = 0; i < headers.Length; i++)
                {
                    var property = item.GetType().GetProperty(headers[i]);
                    if (property != null && i < data.Length)
                    {
                        var value = Convert.ChangeType(data[i], property.PropertyType);
                        // Check if the property is of type Enum and then convert string to Enum value
                        if (property.PropertyType.IsEnum)
                        {
                            value = Enum.Parse(property.PropertyType, data[i]);
                        }
                        else
                        {
                            value = Convert.ChangeType(data[i], property.PropertyType);
                        }
                        property.SetValue(item, value);
                    }
                }
                dataList.Add(item);
            }

            return dataList;
        }

        /// <summary>
        /// 将datatable转换成csv格式
        /// </summary>
        /// <param name="table"></param>
        /// <returns></returns>
        public string DataTableToCsv(DataTable table)
        {
            //以半角逗号（即,）作分隔符，列为空也要表达其存在。  
            //列内容如存在半角逗号（即,）则用半角引号（即""）将该字段值包含起来。  
            //列内容如存在半角引号（即"）则应替换成半角双引号（""）转义，并用半角引号（即""）将该字段值包含起来。  
            StringBuilder sb = new StringBuilder();
            DataColumn colum;


            for (int i = 0; i < table.Columns.Count; i++)
            {
                colum = table.Columns[i];
                if (i != 0) sb.Append(",");
                sb.Append("\"" + table.Columns[i].ColumnName.ToString().Replace("\"", "\"\"") + "\"");

            }

            sb.AppendLine();

            foreach (DataRow row in table.Rows)
            {
                for (int i = 0; i < table.Columns.Count; i++)
                {
                    colum = table.Columns[i];
                    if (i != 0) sb.Append(",");
                    if (colum.DataType == typeof(string) && row[colum].ToString().Contains(","))
                    {
                        sb.Append("\"" + row[colum].ToString().Replace("\"", "\"\"") + "\"");
                    }
                    else sb.Append(row[colum].ToString());
                }
                sb.AppendLine();
            }
            return sb.ToString();
        }

        /// <summary>
        /// 读取csv文件
        /// </summary>
        /// <param name="aryLine">读取行数组</param>
        /// <returns></returns>
        public DataTable CsvToDataTable(string[] aryLine)
        {
            DataTable dt = new DataTable();
            string[] tableHead = null;
            int columnCount = 0;
            bool IsFirst = true;
            for (int i = 0; i < aryLine.Length; i++)
            {

                if (IsFirst == true)
                {
                    tableHead = aryLine[i].Split(',');
                    IsFirst = false;
                    columnCount = tableHead.Length;
                    for (int j = 0; j < columnCount; j++)
                    {
                        DataColumn dc = new DataColumn(tableHead[j].Replace("\"", ""));
                        if (dt.Columns.Contains(dc.ColumnName))
                        {
                            dc.ColumnName = dc.ColumnName + j.ToString("0000");
                            dt.Columns.Add(dc);
                        }
                        else
                        {
                            dt.Columns.Add(dc);
                        }

                    }
                }
                else
                {
                    aryLine[i] = aryLine[i].Replace("\"", "");

                    int index1 = aryLine[i].IndexOf('[');
                    int index2 = aryLine[i].IndexOf(']');
                    if (index1 > 0 && index2 > 2)
                    {
                        string scope = aryLine[i].Substring(index1, index2 - index1 + 1);
                        string scope1 = scope.Replace(',', '&');
                        aryLine[i] = aryLine[i].Replace(scope, scope1);
                    }
                    string[] split = aryLine[i].Split(',');

                    if (split.Length == columnCount)
                    {
                        DataRow dr = dt.NewRow();
                        for (int j = 0; j < columnCount; j++)
                        {
                            dr[j] = split[j].Replace("&", ",");
                        }
                        dt.Rows.Add(dr);
                    }
                }

            }
            return dt;
        }
    }
}
