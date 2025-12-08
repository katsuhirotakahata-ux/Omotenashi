using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Lexus.WebService.Stub.Business.DTO;

namespace Lexus.WebService.Stub.Web.Models
{
    public class IC9L20141Data
    {
        public List<CompanyDTO> companyList { get; set; }

        public List<string> raitenTutiList { get; set; }

        public List<RaitenMokutekiDTO> raitenList { get; set; }

        public string DdModori { get; set; }

        public string TmModori { get; set; }

        public string CdSntagyme { get; set; }
    }
}