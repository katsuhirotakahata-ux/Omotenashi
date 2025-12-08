using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Lexus.WebService.Stub.Business.DTO;

namespace Lexus.WebService.Stub.Web.Models
{
    public class IC9L20101Data
    {
        public List<CompanyDTO> companyList { get; set; }

        public List<GeteKameraDTO> gateKameraList { get; set; }

        public string NoRikush { get; set; }

        public string NoSyasyu { get; set; }

        public string NoGyotai { get; set; }

        public string NoSeiri { get; set; }

        public string VclPicNm { get; set; }
    }
}