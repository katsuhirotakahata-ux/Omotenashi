using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Net;
using System.IO;
using System.Configuration;

namespace Lexus.WebService.Stub.Business.Service
{
    public class BaseService
    {
        protected string _MethodName;
        protected string _ServerHost;
        protected string _DbUserId;
        protected string _DbPassWord;
        protected bool _IsDbAccess;

        #region コンストラクタ

        public BaseService(string methodName, string tenpoCode) 
        {
            this._MethodName = methodName;
            switch (tenpoCode)
            {
                case "108":
                    this._ServerHost = ConfigurationManager.AppSettings["Lexus.WebService.Stub.ServerHostTaka"];
                    break;
                case "77":
                    this._ServerHost = ConfigurationManager.AppSettings["Lexus.WebService.Stub.ServerHostHosi"];
                    break;
                case "50":
                    this._ServerHost = ConfigurationManager.AppSettings["Lexus.WebService.Stub.ServerHostKasi"];
                    break;
                default:
                    this._ServerHost = ConfigurationManager.AppSettings["Lexus.WebService.Stub.ServerHostTaka"];
                    break;
            }
            string IsDb = ConfigurationManager.AppSettings["Lexus.WebService.Stub.IsDbAccess"];
            this._IsDbAccess = (IsDb == "True");
        }

        public BaseService(string methodName, string serverHost, string dbUserId, string dbPassWord)
        {
            this._MethodName = methodName;
            this._ServerHost = serverHost;
            this._DbUserId = dbUserId;
            this._DbPassWord = dbPassWord;
        }
        #endregion

        #region 公開関数

        /// <summary>
        /// WebServiceのURLを取得
        /// </summary>
        /// <param name="blockCode">対象のWebServiceのブロックコード(未指定の場合はL2)</param>
        /// <returns></returns>
        public string GetWebServiceUrl(string blockCode = "L2")
        {
            string url = "https://" + _ServerHost + "/" + blockCode + "/WebService/WebServices.asmx/" + _MethodName;

            if (blockCode == "L0")
            {
                url = "https://" + _ServerHost + "/" + blockCode + "/WebService/WebService.asmx/" + _MethodName;
            }

            return url;
        }

        /// <summary>
        /// WebServiceを実行する
        /// </summary>
        /// <param name="postData">ポストデータ</param>
        /// <param name="webServiceUrl">実行するWebServiceのURL</param>
        /// <returns></returns>
        public string CallWebService(string postData, string webServiceUrl) 
        {
            string resStr = string.Empty;
            string postxml = "paraXml=" + WebUtility.UrlEncode(postData) + "";

            Encoding enc = Encoding.GetEncoding("UTF-8");
            byte[] postDataBytes = Encoding.ASCII.GetBytes(postxml);

            try
            {
                string path = new Uri(webServiceUrl).ToString();
                HttpWebRequest req = (HttpWebRequest)WebRequest.Create(new Uri(path));
                
                req.Method = "POST";
                req.ContentType = "application/x-www-form-urlencoded;";
                req.ContentLength = postDataBytes.Length;
                Stream reqStream = req.GetRequestStream();
                reqStream.Write(postDataBytes, 0, postDataBytes.Length);
                reqStream.Close();

                WebResponse res = req.GetResponse();
                Stream resStream = res.GetResponseStream();
                StreamReader sr = new StreamReader(resStream, enc);
                resStr = sr.ReadToEnd();
                sr.Close();
            }
            catch (Exception)
            {  
                throw;
            }

            return resStr;
        }

        #endregion

        #region 非公開関数
        
        #endregion
    }
}
