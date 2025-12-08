using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.WebService.Stub.Business.XML
{
    [System.Xml.Serialization.XmlRoot("Request")]
    public class IC9L20134RequestXml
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
            /// CdWelcomeStaffタグの定義
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "CdWelcomeStaff", IsNullable = false)]
            private string outCdWelcomeStaff;

            /// <summary>
            /// MjWelcomeStaffタグの定義
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "MjWelcomeStaff", IsNullable = false)]
            private string outMjWelcomeStaff;

            /// <summary>
            /// FgCancelタグの定義
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "FgCancel", IsNullable = false)]
            private string outFgCancel;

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
            /// CdWelcomeStaffタグ用のプロパティ
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "CdWelcomeStaff", IsNullable = false)]
            public string CdWelcomeStaff
            {
                get { return outCdWelcomeStaff; }
                set { outCdWelcomeStaff = value; }
            }

            /// <summary>
            /// MjWelcomeStaffタグ用のプロパティ
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "MjWelcomeStaff", IsNullable = false)]
            public string MjWelcomeStaff
            {
                get { return outMjWelcomeStaff; }
                set { outMjWelcomeStaff = value; }
            }

            /// <summary>
            /// FgCancelタグ用のプロパティ
            /// </summary>
            [System.Xml.Serialization.XmlElementAttribute(ElementName = "FgCancel", IsNullable = false)]
            public string FgCancel
            {
                get { return outFgCancel; }
                set { outFgCancel = value; }
            }

            #endregion
        }
    }
}
