using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Xml;
using System.Xml.Linq;
using System.Xml.Serialization;
using System.Data;
using System.Data.Common;
using Lexus.WebService.Stub.Business.XML;
using Lexus.WebService.Stub.Business.DTO;
using Lexus.WebService.Stub.DataAccess.DataAccess;

namespace Lexus.WebService.Stub.Business.Service
{
    public class IC9L20137Service : BaseService
    {
        #region コンストラクタ

        public IC9L20137Service(string methodName, string tenpoCode)
            : base(methodName, tenpoCode)
        {
        }

        public IC9L20137Service(string methodName, string serverHost, string dbUserId, string dbPassWord)
            : base(methodName, serverHost, dbUserId, dbPassWord)
        {
        }
        #endregion

        #region 公開関数

        public string CreateRequestXML(string CdKaisya, string CdTenpo, string IdKaoTouroku, string IdNonNotification, string IdCustomer, string IdKaoTuuti, string ResultCode)
        {
            IC9L20137RequestXml xml = new IC9L20137RequestXml();

            // Headerクラス生成
            IC9L20137RequestXml.RootHead createRespHead = new IC9L20137RequestXml.RootHead()
            {
                TransmissionDate = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss")
            };

            // Detailクラス生成
            IC9L20137RequestXml.KaoTourokuResultInformationList kaoTourokuResultInformation = new IC9L20137RequestXml.KaoTourokuResultInformationList();
            kaoTourokuResultInformation.KaoTourokuResultInformation = new List<IC9L20137RequestXml.KaoTourokuResultInformation>();
            kaoTourokuResultInformation.KaoTourokuResultInformation.Add(new IC9L20137RequestXml.KaoTourokuResultInformation()
            {
                CdKaisya = CdKaisya,
                CdTenpo = CdTenpo,
                IdKaoTouroku = IdKaoTouroku,
                IdCustomer = IdCustomer,
                IdNonNotification = IdNonNotification,
                IdKaoTuuti = IdKaoTuuti,
                ResultCode = ResultCode
            });

            IC9L20137RequestXml.RootDetail createRespDetail = new IC9L20137RequestXml.RootDetail()
            {
                KaoTourokuResultInformationList = kaoTourokuResultInformation
            };

            //Header,Detailにセットした値をResponseに反映
            xml.Head = createRespHead;
            xml.Detail = createRespDetail;

            string xmlString = string.Empty;
            using (StringWriter writer = new StringWriter())
            {
                XmlSerializer outXml = new XmlSerializer(typeof(IC9L20137RequestXml));
                outXml.Serialize(writer, xml);
                xmlString = writer.ToString();
            }

            return xmlString;
        }

        public string Send(IC9L20137RequestXml xml)
        {
            string uri = base.GetWebServiceUrl();
            string xmlString = string.Empty;

            using (StringWriter writer = new StringWriter())
            {
                XmlSerializer outXml = new XmlSerializer(typeof(IC9L20137RequestXml));
                outXml.Serialize(writer, xml);
                xmlString = writer.ToString();
            }

            return base.CallWebService(xmlString, uri);
        }

        #endregion
    }
}
