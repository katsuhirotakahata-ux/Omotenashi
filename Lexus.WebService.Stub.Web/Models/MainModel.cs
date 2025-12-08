using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Lexus.WebService.Stub.Business.DTO;

namespace Lexus.WebService.Stub.Web.Models
{
    public class MainModel
    {
        public SiteInfoList CommonParam { get; set; }
        public IC9L20101Data IC9L20101 { get; set; }
        public IC9L20130Data IC9L20130 { get; set; }
        public IC9L20134Data IC9L20134 { get; set; }
        public IC9L20136Data IC9L20136 { get; set; }
        public IC9L20137Data IC9L20137 { get; set; }
        public IC9L20141Data IC9L20141 { get; set; }
        public IC9L09701Data IC9L09701 { get; set; }
        public IC9L09702Data IC9L09702 { get; set; }
    }
}