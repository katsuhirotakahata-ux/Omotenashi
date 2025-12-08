using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Lexus.WebService.Stub.Business.DTO;

namespace Lexus.WebService.Stub.Web.Models
{
    public class IC9L20137Data
    {
        public List<CompanyDTO> companyList { get; set; }

        public string IdKaoTouroku { get; set; }
        public string IdCustomer { get; set; }
        public string IdNonNotification { get; set; }
        public string IdKaoTuuti { get; set; }
        public string ResultCode { get; set; }
    }
}