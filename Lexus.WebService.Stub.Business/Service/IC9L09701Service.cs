using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Xml;
using System.Xml.Linq;
using System.Xml.Serialization;
using Lexus.WebService.Stub.Business.XML;
using System;

namespace Lexus.WebService.Stub.Business.Service
{
    public class IC9L09701Service : BaseService
    {
        #region コンストラクタ

        public IC9L09701Service(string methodName, string tenpoCode)
            : base(methodName, tenpoCode)
        {
        }

        public IC9L09701Service(string methodName, string serverHost, string dbUserId, string dbPassWord)
            : base(methodName, serverHost, dbUserId, dbPassWord)
        {
        }
        #endregion

        #region 公開関数

        public string CreateRequestXML(string CdKaisya, string CdCstmr, string CdOkyaku, string CdRtt, string MjOnseiMemo, string CdStaff, string DtToroku)
        {
            IC9L09701RequestXml xml = new IC9L09701RequestXml();

            // Headerクラス生成
            IC9L09701RequestXml.RootHead createRespHead = new IC9L09701RequestXml.RootHead()
            {
                TransmissionDate = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss")
            };

            // Detailクラス生成
            IC9L09701RequestXml.RootDetail createRespDetail = new IC9L09701RequestXml.RootDetail()
            {
                CdKaisya = CdKaisya,
                CdCstmr = CdCstmr,
                CdOkyaku = CdOkyaku,
                CdRtt = CdRtt,
                MjOnseiMemo = MjOnseiMemo,
                CdStaff = CdStaff,
                DtToroku = DtToroku
            };

            //Header,Detailにセットした値をResponseに反映
            xml.Head = createRespHead;
            xml.Detail = createRespDetail;

            string xmlString = string.Empty;
            using (StringWriter writer = new StringWriter())
            {
                XmlSerializer outXml = new XmlSerializer(typeof(IC9L09701RequestXml));
                outXml.Serialize(writer, xml);
                xmlString = writer.ToString();
            }

            return xmlString;
        }

        public string Send(IC9L09701RequestXml xml)
        {
            string uri = base.GetWebServiceUrl("L0");
            string xmlString = string.Empty;

            using (StringWriter writer = new StringWriter())
            {
                XmlSerializer outXml = new XmlSerializer(typeof(IC9L09701RequestXml));
                outXml.Serialize(writer, xml);
                xmlString = writer.ToString();
            }
            return base.CallWebService(xmlString, uri);
        }
        
        #endregion
    }
}
