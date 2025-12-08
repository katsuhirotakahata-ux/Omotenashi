using System.Web;
using System.Web.Mvc;

namespace Lexus.Web.Service.Stub.Web
{
    public class FilterConfig
    {
        public static void RegisterGlobalFilters(GlobalFilterCollection filters)
        {
            filters.Add(new HandleErrorAttribute());
        }
    }
}