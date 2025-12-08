using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.WebService.Stub.Business.XML
{
    [System.Xml.Serialization.XmlRoot("Request")]
    public class IC9L20141RequestXml
    {
        /// <summary>
        /// Headタグの定義
        /// </summary>
        [System.Xml.Serialization.XmlElementAttribute(ElementName = "Head", IsNullable = false)]
        private RootHead outHead;

        /// <summary>
        /// Detailタグの定義
        /// </summary>
        [System.Xml.Serialization.XmlElementAttribute(ElementName = "Detail", IsNullable = false)]
        private RootDetail outDetail;

        /// <summary>
        /// Headタグ用プロパティ
        /// </summary>
        [System.Xml.Serialization.XmlElementAttribute(ElementName = "Head", IsNullable = false)]
        public RootHead Head
        {
            get { return outHead; }
            set { outHead = value; }
        }

        /// <summary>
        /// Detailタグ用プロパティ
        /// </summary>
        [System.Xml.Serialization.XmlElementAttribute(ElementName = "Detail", IsNullable = false)]
        public RootDetail Detail
        {
            get { return outDetail; }
            set { outDetail = value; }
        }

        /// <summary>
        /// Headタグ用クラス
        /// </summary>
        /// <remarks></remarks>
        public class RootHead
        {
            /// <summary>
            /// TransmissionDateタグの定義
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "TransmissionDate", IsNullable = false)]
            private string outTransmissionDate;

            /// <summary>
            /// TransmissionDateタグ用のプロパティ
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "TransmissionDate", IsNullable = false)]
            public string TransmissionDate
            {
                get { return outTransmissionDate; }
                set { outTransmissionDate = value; }
            }
        }

        /// <summary>
        /// Detailタグ用クラス
        /// </summary>
        /// <remarks></remarks>
        public class RootDetail
        {
            #region 非公開変数

            /// <summary>
            /// CdKaisyaタグの定義
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "CdKaisya", IsNullable = false)]
            private string outCdKaisya;

            /// <summary>
            /// CdTenpoタグの定義
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "CdTenpo", IsNullable = false)]
            private string outCdTenpo;

            /// <summary>
            /// CdNotifyVisitタグの定義
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "CdNotifyVisit", IsNullable = false)]
            private string outCdNotifyVisit;

            /// <summary>
            /// CdRaitenMokutekiタグの定義
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "CdRaitenMokuteki", IsNullable = false)]
            private string outCdRaitenMokuteki;

            /// <summary>
            /// MjRaitenMokutekiタグの定義
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "MjRaitenMokuteki", IsNullable = false)]
            private string outMjRaitenMokuteki;

            /// <summary>
            /// KbGaisyutuタグの定義
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "KbGaisyutu", IsNullable = false)]
            private string outKbGaisyutu;

            /// <summary>
            /// DdModoriタグの定義
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "DdModori", IsNullable = false)]
            private string outDdModori;

            /// <summary>
            /// TmModoriタグの定義
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "TmModori", IsNullable = false)]
            private string outTmModori;

            /// <summary>
            /// CdSntagymeタグの定義
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "CdSntagyme", IsNullable = true)]
            private string outCdSntagyme;
            #endregion

            #region 公開プロパティ

            /// <summary>
            /// CdKaisyaタグ用のプロパティ
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "CdKaisya", IsNullable = false)]
            public string CdKaisya
            {
                get { return outCdKaisya; }
                set { outCdKaisya = value; }
            }

            /// <summary>
            /// CdTenpoタグ用のプロパティ
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "CdTenpo", IsNullable = false)]
            public string CdTenpo
            {
                get { return outCdTenpo; }
                set { outCdTenpo = value; }
            }

            /// <summary>
            /// CdNotifyVisitタグ用のプロパティ
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "CdNotifyVisit", IsNullable = false)]
            public string CdNotifyVisit
            {
                get { return outCdNotifyVisit; }
                set { outCdNotifyVisit = value; }
            }

            /// <summary>
            /// CdRaitenMokutekiタグ用のプロパティ
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "CdRaitenMokuteki", IsNullable = false)]
            public string CdRaitenMokuteki
            {
                get { return outCdRaitenMokuteki; }
                set { outCdRaitenMokuteki = value; }
            }

            /// <summary>
            /// MjRaitenMokutekiタグ用のプロパティ
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "MjRaitenMokuteki", IsNullable = false)]
            public string MjRaitenMokuteki
            {
                get { return outMjRaitenMokuteki; }
                set { outMjRaitenMokuteki = value; }
            }

            /// <summary>
            /// KbMatiazukariタグ用のプロパティ
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "KbGaisyutu", IsNullable = false)]
            public string KbGaisyutu
            {
                get { return outKbGaisyutu; }
                set { outKbGaisyutu = value; }
            }

            /// <summary>
            /// DdModoriタグ用のプロパティ
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "DdModori", IsNullable = false)]
            public string DdModori
            {
                get { return outDdModori; }
                set { outDdModori = value; }
            }

            /// <summary>
            /// TmModoriタグ用のプロパティ
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "TmModori", IsNullable = false)]
            public string TmModori
            {
                get { return outTmModori; }
                set { outTmModori = value; }
            }

            /// <summary>
            /// CdSntagymeタグ用のプロパティ
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "CdSntagyme", IsNullable = true)]
            public string CdSntagyme
            {
                get { return outCdSntagyme; }
                set { outCdSntagyme = value; }
            }

            #endregion
        }
    }
}
