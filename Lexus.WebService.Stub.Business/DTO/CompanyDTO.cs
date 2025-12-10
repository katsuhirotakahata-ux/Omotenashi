using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lexus.WebService.Stub.Business.DTO
{
    public class CompanyDTO
    {
        /// <summary>
        /// 会社コード
        /// </summary>
        public string CdKaisya { get; set; }

        /// <summary>
        /// 店舗コード
        /// </summary>
        public string CdTenpo { get; set; }

        /// <summary>
        /// 店舗名称
        /// </summary>
        public string MjTenpo { get; set; }

        /// <summary>
        /// 販売店コード
        /// </summary>
        public string CdHanbaiten { get; set; }
    }
}
