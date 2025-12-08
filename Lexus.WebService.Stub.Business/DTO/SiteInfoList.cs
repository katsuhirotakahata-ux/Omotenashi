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
    [XmlRoot("SiteInfos")]
    public class SiteInfoList
    {
        [XmlElement("SiteInfo")]
        public List<SiteInfo> SiteInfo { get; set; }
    }
}
