using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Xml;
using System.Xml.Linq;
using System.Xml.Serialization;
using Lexus.WebService.Stub.Business.XML;

namespace Lexus.WebService.Stub.Business.Service
{
    public class IC9L20101Service : BaseService
    {
        #region コンストラクタ

        public IC9L20101Service(string methodName, string tenpoCode)
            : base(methodName, tenpoCode)
        {
        }

        public IC9L20101Service(string methodName, string serverHost, string dbUserId, string dbPassWord)
            : base(methodName, serverHost, dbUserId, dbPassWord)
        {
        }
        #endregion

        #region 公開関数

        public string CreateRequestXML(string CdKaisya, string CdTenpo, string CdHanbaiten, string CdKamera, string NoRikush
            , string NoSyasyu, string NoGyotai, string NoSeiri, string KbSyasyu, string KbInOut, string VclPicNm)
        {
            IC9L20101RequestXml xml = new IC9L20101RequestXml();

            // Headerクラス生成
            IC9L20101RequestXml.RootHead createRespHead = new IC9L20101RequestXml.RootHead()
            {
                TransmissionDate = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss")
            };

            // Detailクラス生成
            IC9L20101RequestXml.RootDetail createRespDetail = new IC9L20101RequestXml.RootDetail()
            {
                DdKenchi = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss"),
                CdKaisya = CdKaisya,
                CdTenpo = CdTenpo,
                CdHanbaitn = CdHanbaiten,
                CdKamera = CdKamera,
                NoRikush = NoRikush,
                NoSyasyu = NoSyasyu,
                NoGyotai = NoGyotai,
                NoSeiri = NoSeiri,
                KbSyasyu = KbSyasyu,
                KbInOut = KbInOut,
                VclPicNm = VclPicNm
            };

            //Header,Detailにセットした値をResponseに反映
            xml.Head = createRespHead;
            xml.Detail = createRespDetail;

            string xmlString = string.Empty;
            using (StringWriter writer = new StringWriter())
            {
                XmlSerializer outXml = new XmlSerializer(typeof(IC9L20101RequestXml));
                outXml.Serialize(writer, xml);
                xmlString = writer.ToString();
            }

            return xmlString;
        }

        public string Send(IC9L20101RequestXml xml)
        {
            string uri = base.GetWebServiceUrl();
            string xmlString = string.Empty;

            using (StringWriter writer = new StringWriter())
            {
                XmlSerializer outXml = new XmlSerializer(typeof(IC9L20101RequestXml));
                outXml.Serialize(writer, xml);
                xmlString = writer.ToString();
            }
            return base.CallWebService(xmlString, uri);
        }

        #endregion
    }
}
