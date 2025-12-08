using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Lexus.WebService.Stub.Business.DTO;

namespace Lexus.WebService.Stub.Web.Models
{
    public class IC9L20134Data
    {
        public List<CompanyDTO> companyList { get; set; }

        public List<string> raitenTutiList { get; set; }

        public string CdWelcomeStaff { get; set; }

        public string MjWelcomeStaff { get; set; }
    }
}