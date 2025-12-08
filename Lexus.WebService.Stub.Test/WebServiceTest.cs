using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.WebService.Stub.Test
{
    /// <summary>
    /// WebService動作確認用アプリケーション
    /// </summary>
    class WebServiceTest
    {
        static void Main(string[] args)
        {
            try
            {
                //// UpdateNyuko動作確認テスト
                //I46C5301SoapClient client = new I46C5301SoapClient();
                //UpdateNyukoResult result = client.UpdateNyuko("a", "b", "c", 123, "d");

                //Console.WriteLine("<結果>");
                //Console.WriteLine("ResultCode:" + result.ResultCode);
                //Console.WriteLine("ErrorMessage:" + result.ErrorMessage);

                I46C5301_wsdl.I46C5301 client = new I46C5301_wsdl.I46C5301();

                Debug.WriteLine("url:" + client.Url);

                //App.configの設定値を変えることで対応
                //client.Url = "http://192.168.52.4:8002/L2/WebService/NyukoUpdates/I46C5301.asmx";

                I46C5301_wsdl.UpdateNyukoResult result = client.UpdateNyuko("a", "b", "c", 123, "d");

                Debug.WriteLine("<結果>");
                Debug.WriteLine("ResultCode:" + result.ResultCode);
                Debug.WriteLine("ErrorMessage:" + result.ErrorMessage);
            }
            catch (Exception e)
            {
                Debug.WriteLine(e.Message);
                Debug.WriteLine(e.StackTrace);
            }
        }
    }
}
