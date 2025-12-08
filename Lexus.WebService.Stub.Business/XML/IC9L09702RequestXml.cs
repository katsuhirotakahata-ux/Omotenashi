using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.WebService.Stub.Business.XML
{
    [System.Xml.Serialization.XmlRoot("Request")]
    public class IC9L09702RequestXml
    {
        /// <summary>
        /// HEADタグ
        /// </summary>
        [System.Xml.Serialization.XmlElementAttribute(ElementName = "Head", IsNullable = false)]
        public RootHead Head { get; set; }

        /// <summary>
        /// DETAILタグ
        /// </summary>
        [System.Xml.Serialization.XmlElementAttribute(ElementName = "Detail", IsNullable = false)]
        public RootDetail Detail { get; set; }

        /// <summary>
        /// Headタグ用クラス
        /// </summary>
        /// <remarks></remarks>
        public class RootHead
        {
            /// <summary>
            /// TransmissionDateタグ
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "TransmissionDate", IsNullable = false)]
            public string TransmissionDate { get; set; }
        }

        /// <summary>
        /// Detailタグ用クラス
        /// </summary>
        public class RootDetail
        {
            /// <summary>
            /// CdKaisyaタグ
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "CdKaisya", IsNullable = false)]
            public string CdKaisya { get; set; }

            /// <summary>
            /// CdCstmrタグ
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "CdCstmr", IsNullable = false)]
            public string CdCstmr { get; set; }

            /// <summary>
            /// CdOkyakuタグ
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "CdOkyaku", IsNullable = false)]
            public string CdOkyaku { get; set; }

            /// <summary>
            /// CdRttタグ
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "CdRtt", IsNullable = false)]
            public string CdRtt { get; set; }

            /// <summary>
            /// DtSyutokuタグ
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "DtSyutoku", IsNullable = false)]
            public string DtSyutoku { get; set; }
        }
    }
}
