using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project
{
    /// <summary>
    /// 产线类
    /// </summary>
    public class ModelDevice
    {
        /// <summary>
        /// 生产基地编码
        /// </summary>
        public string BaseCode { get; set; }

        /// <summary>
        /// 生产基地
        /// </summary>
        public string BaseLabel { get; set; }

        /// <summary>
        /// 部门编码    
        /// </summary>      
        public string Department { get; set; }

        /// <summary>
        /// 分厂编码
        /// </summary>
        public string FactoryCode { get; set; }

        /// <summary>
        /// 分厂
        /// </summary>
        public  string  FactoryLabel { get; set; }

        /// <summary>
        /// 组织ID
        /// </summary>
        public  string  OrgId { get; set; }

        /// <summary>
        /// 组织编码
        /// </summary>
        public  string  OrganizationCode { get; set; }

        /// <summary>
        /// 半成品编码
        /// </summary>
        public  string   ProductCode { get; set; }

        /// <summary>
        /// 仓库编码
        /// </summary>
        public  string StoreCode { get; set; }

        /// <summary>
        /// 仓库名称
        /// </summary>
        public  string StoreName { get; set; }

        /// <summary>
        /// 班组
        /// </summary>
        public string TeamGroup { get; set; }

        /// <summary>
        /// 班组编号
        /// </summary>
        public string TeamGroupCode { get; set; }

        /// <summary>
        /// 线号编码
        /// </summary>
        public string WireCode { get; set; }

        /// <summary>
        /// 线号名称
        /// </summary>
        public string WireName { get; set; }

        /// <summary>
        /// 车间名称
        /// </summary>
        public string WorkShop { get; set; }

        /// <summary>
        /// 车间编号
        /// </summary>
        public string WorkShopCode { get; set; }
    }
}
