//
// 更新履歴      更新日           内容
// 00.01.00      20141220         新規作成
//
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace Lexus.WebService.Stub.Business.DTO
{
    public class SiteInfo
    {
        /// <summary>
        /// 名称
        /// </summary>
        [XmlElement("SiteName")]
        public string SiteName { get; set; }

        /// <summary>
        /// 会社コード
        /// </summary>
        [XmlElement("CdKaisya")]
        public string CdKaisya { get; set; }

        /// <summary>
        /// 店舗コード
        /// </summary>
        [XmlElement("CdTenpo")]
        public string CdTenpo { get; set; }

        /// <summary>
        /// 販売店コード
        /// </summary>
        [XmlElement("CdHanbaiten")]
        public string CdHanbaiten { get; set; }

        /// <summary>
        /// サーバーHost
        /// </summary>
        [XmlElement("ServerHost")]
        public string ServerHost { get; set; }

        /// <summary>
        /// DBUserId
        /// </summary>
        [XmlElement("DbUserId")]
        public string DbUserId { get; set; }

        /// <summary>
        /// DBPassWord
        /// </summary>
        [XmlElement("DbPassWord")]
        public string DbPassWord { get; set; }

        /// <summary>
        /// DBInstance
        /// </summary>
        [XmlElement("DbInstance")]
        public string DbInstance { get; set; }
    }
}
