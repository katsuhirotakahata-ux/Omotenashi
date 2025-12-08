using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Lexus.WebService.Stub.Business.DTO;

namespace Lexus.WebService.Stub.Web.Models
{
    public class IC9L20130Data
    {
        public List<CompanyDTO> companyList { get; set; }

        public string IdKaoTouroku { get; set; }

        public string MjKaoImageBaseName { get; set; }

        public string MjKaoImageExt { get; set; }

        public string CameraCode { get; set; }

        public string GroupId { get; set; }

        public string VerifyScore { get; set; }
    }
}