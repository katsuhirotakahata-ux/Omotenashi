using Lexus.WebService.Stub.Business.DTO;
using Lexus.WebService.Stub.Business.Util;
using Lexus.WebService.Stub.DataAccess.DataAccess;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.Common;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace Lexus.WebService.Stub.Business.Service
{
    public class CommonService : BaseService
    {
        #region コンストラクタ

        public CommonService(string methodName, string tenpoCode)
            : base(methodName, tenpoCode)
        {
        }

        public CommonService(string methodName, string serverHost, string dbUserId, string dbPassWord)
            : base(methodName, serverHost, dbUserId, dbPassWord)
        {
        }
        #endregion

        #region 公開関数

        public List<CompanyDTO> GetCompanyList() 
        {
            List<CompanyDTO> list = new List<CompanyDTO>();

            // 高岳
            list.Add(new CompanyDTO() { 
                CdKaisya = "02",
                CdTenpo ="108",
                MjTenpo = "高岳",
                CdHanbaiten = "24765"
            });

            // 星ヶ丘
            list.Add(new CompanyDTO()
            {
                CdKaisya = "01",
                CdTenpo = "77",
                MjTenpo = "星ヶ丘",
                CdHanbaiten = "24756"
            });

            // 柏
            list.Add(new CompanyDTO()
            {
                CdKaisya = "01",
                CdTenpo = "50",
                MjTenpo = "柏",
                CdHanbaiten = "23151"
            });

            return list;
        }

        #region GateCameraList取得
        public List<GeteKameraDTO> GetGateCameraList(string kaisyaCode, string tenpoCode)
        {
            List<GeteKameraDTO> list = new List<GeteKameraDTO>();

            CommonDataAccess dac = new CommonDataAccess(tenpoCode);

            DataTable dt = dac.GetGateCameraList(kaisyaCode, tenpoCode);

            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    list.Add(new GeteKameraDTO()
                    {
                        CdGcamera = dt.Rows[i]["CD_GCAMERA"].ToString(),
                        MjGcameranm = dt.Rows[i]["MJ_GCAMERANM"].ToString()
                    });
                }
            }

            return list;
        }

        public List<GeteKameraDTO> GetGateCameraList(string kaisyaCode, string tenpoCode, string dbUserId, string dbPassWord, string instanceName)
        {
            List<GeteKameraDTO> list = new List<GeteKameraDTO>();

            CommonDataAccess dac = new CommonDataAccess(dbUserId, dbPassWord, instanceName);

            DataTable dt = dac.GetGateCameraList(kaisyaCode, tenpoCode);

            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    list.Add(new GeteKameraDTO()
                    {
                        CdGcamera = dt.Rows[i]["CD_GCAMERA"].ToString(),
                        MjGcameranm = dt.Rows[i]["MJ_GCAMERANM"].ToString()
                    });
                }
            }

            return list;
        }
        #endregion

        #region 来店目的情報取得
        public List<RaitenMokutekiDTO> GetRaitenMokutekiList(string kaisyaCode, string tenpoCode)
        {
            List<RaitenMokutekiDTO> list = new List<RaitenMokutekiDTO>();

            CommonDataAccess dac = new CommonDataAccess(tenpoCode);

            DataTable dt = dac.GetRaitenMokutekiList(kaisyaCode, tenpoCode);

            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    list.Add(new RaitenMokutekiDTO()
                    {
                        CdMokuteki = dt.Rows[i]["CD_MOKUTEKI"].ToString(),
                        MjMokuteki = dt.Rows[i]["MJ_MOKUTEKI"].ToString()
                    });
                }
            }

            return list;
        }

        public List<RaitenMokutekiDTO> GetRaitenMokutekiList(string kaisyaCode, string tenpoCode, string dbUserId, string dbPassWord, string instanceName)
        {
            List<RaitenMokutekiDTO> list = new List<RaitenMokutekiDTO>();

            CommonDataAccess dac = new CommonDataAccess(dbUserId, dbPassWord, instanceName);

            DataTable dt = dac.GetRaitenMokutekiList(kaisyaCode, tenpoCode);

            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    list.Add(new RaitenMokutekiDTO()
                    {
                        CdMokuteki = dt.Rows[i]["CD_MOKUTEKI"].ToString(),
                        MjMokuteki = dt.Rows[i]["MJ_MOKUTEKI"].ToString()
                    });
                }
            }

            return list;
        }
        #endregion

        #region 来店通知リスト取得
        public List<string> GetRaitenTutiList(string kaisyaCode, string tenpoCode)
        {
            List<string> list = new List<string>();

            CommonDataAccess dac = new CommonDataAccess(tenpoCode);

            DataTable dt = dac.GetRaitenTutiList(kaisyaCode, tenpoCode);

            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    list.Add(dt.Rows[i]["CD_RTT"].ToString());
                }
            }
            return list;
        }

        public List<string> GetRaitenTutiList(string kaisyaCode, string tenpoCode, string dbUserId, string dbPassWord, string instanceName)
        {
            List<string> list = new List<string>();

            CommonDataAccess dac = new CommonDataAccess(dbUserId, dbPassWord, instanceName);

            DataTable dt = dac.GetRaitenTutiList(kaisyaCode, tenpoCode);

            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    list.Add(dt.Rows[i]["CD_RTT"].ToString());
                }
            }
            return list;
        }
        #endregion

        public SiteInfoList GetCoomonParam()
        {
            var setting = LoadConfig();
            if (setting == null)
            {
                var list = new SiteInfoList {SiteInfo = new List<SiteInfo>()};
                var info = new SiteInfo()
                {
                    SiteName = "",
                    CdKaisya = "",
                    CdTenpo = "",
                    CdHanbaiten = "",
                    DbPassWord = "",
                    DbUserId = "",
                    ServerHost = "",
                    DbInstance = ""
                };

                list.SiteInfo.Add(info);
                return list;
            }

            return setting;
        }

        /// <summary>
        /// 設定ファイルのロード処理
        /// </summary>
        /// <returns>SiteInfoListオブジェクト</returns>
        public SiteInfoList LoadConfig()
        {
            var path = ConfigurationManager.AppSettings["Lexus.WebService.Stub.Setting.Path"];

            if (string.IsNullOrEmpty(path))
            {
                return null;
            }

            string settingPath = Path.Combine(path, "SiteInfoList.xml");

            if (!File.Exists(settingPath))
            {
                return null;
            }

            // XML読み込み
            FileStream fs = new FileStream(settingPath, FileMode.Open);
            XmlSerializer serializer = new XmlSerializer(typeof(SiteInfoList));
            SiteInfoList siteInfoList = (SiteInfoList)serializer.Deserialize(fs);
            fs.Close();

            return siteInfoList;
        }
        #endregion
    }
}
