using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.Web.Services.Protocols;

namespace Lexus.Web.Service.Stub.Web.WebService.NyukoUpdates
{
    /// <summary>
    /// I46C5301 の概要の説明です
    /// </summary>
    //[WebService(Namespace = "http://tempuri.org/")]
    [WebService(Namespace = "http://ecrb.toyota.jp/WebService/NyukoUpdates/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [System.ComponentModel.ToolboxItem(false)]
    // この Web サービスを、スクリプトから ASP.NET AJAX を使用して呼び出せるようにするには、次の行のコメントを解除します。
    // [System.Web.Script.Services.ScriptService]
    public class I46C5301 : System.Web.Services.WebService, II46C5301Soap
    {

        UpdateNyukoResult II46C5301Soap.UpdateNyuko(string hanbaitenCode, string kaisyaCode, string tenpoCode, long yoyakuId, string userId)
        {
            UpdateNyukoResult result = new UpdateNyukoResult();
            result.ResultCode = "0";
            result.ErrorMessage = "Error Message.";

            return result;
        }
    }
}
