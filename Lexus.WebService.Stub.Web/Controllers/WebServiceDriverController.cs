using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using System.IO;
using System.Xml;
using System.Xml.Linq;
using System.Xml.Serialization;
using System.Reflection;
using System.Diagnostics;
using Lexus.WebService.Stub.Web.Models;
using Lexus.WebService.Stub.Business.Service;
using Lexus.WebService.Stub.Business.DTO;
using Lexus.WebService.Stub.Business.XML;
using Lexus.WebService.Stub.Business.Util;

namespace Lexus.WebService.Stub.Web.Controllers
{
    /// <summary>
    /// Lexusおもてなし管理システム用のWebService
    /// </summary>
    /// <returns></returns>
    public class WebServiceDriverController : Controller
    {
        #region 公開関数

        #region 表示系
        public ActionResult Index()
        {
            var cs = new CommonService("", "", "", "");
            var model = new MainModel
            {
                CommonParam = cs.GetCoomonParam()
            };

            return View(model);
        }

        public ActionResult GetIC9L20101ParamList(string kaisyaCode, string tenpoCode, string serverHost, string dbUserId, string dbPassWord, string instanceName)
        {
            var watch = Stopwatch.StartNew();
            LogUtil.Info(string.Format("{0} Begin.", MethodBase.GetCurrentMethod().Name));

            var model = new MainModel();
            IC9L20101Data data = new IC9L20101Data();
            try
            {
                CommonService commonSvc = new CommonService("", serverHost, dbUserId, dbPassWord);
                data.companyList = commonSvc.GetCompanyList();
                data.gateKameraList = commonSvc.GetGateCameraList(kaisyaCode, tenpoCode, dbUserId, dbPassWord, instanceName);
                data.NoRikush = "名古屋";
                data.NoSyasyu = "666";
                data.NoGyotai = "も";
                data.NoSeiri = "1129";
                data.VclPicNm = "a.jpg";

                model.IC9L20101 = data;
            }
            catch (Exception ex)
            {
                LogUtil.Error(ex.Message);
                LogUtil.Error(ex.StackTrace);
            }

            LogUtil.Info(string.Format("{0} End. elapsed:{1}", MethodBase.GetCurrentMethod().Name, watch.Elapsed.ToString("s'.'ffff")));
            return PartialView("_IC9L20101", model);
        }

        public ActionResult GetGateCameraList(string kaisyaCode, string tenpoCode, string dbUserId, string dbPassWord, string instanceName)
        {
            var watch = Stopwatch.StartNew();
            LogUtil.Info(string.Format("{0} Begin.", MethodBase.GetCurrentMethod().Name));

            IC9L20101Data data = new IC9L20101Data();
            try
            {
                CommonService commonSvc = new CommonService("", "", dbUserId, dbPassWord);
                data.gateKameraList = commonSvc.GetGateCameraList(kaisyaCode, tenpoCode, dbUserId, dbPassWord, instanceName);
            }
            catch (Exception ex)
            {
                LogUtil.Error(ex.Message);
                LogUtil.Error(ex.StackTrace);
            }

            LogUtil.Info(string.Format("{0} End. elapsed:{1}", MethodBase.GetCurrentMethod().Name, watch.Elapsed.ToString("s'.'ffff")));
            return PartialView("_IC9L20101GKList", data);
        }

        public ActionResult GetIC9L20134ParamList(string kaisyaCode, string tenpoCode, string serverHost, string dbUserId, string dbPassWord, string instanceName)
        {
            var watch = Stopwatch.StartNew();
            LogUtil.Info(string.Format("{0} Begin.", MethodBase.GetCurrentMethod().Name));

            var model = new MainModel();
            IC9L20134Data data = new IC9L20134Data();
            try
            {
                CommonService commonSvc = new CommonService("", serverHost, dbUserId, dbPassWord);
                data.companyList = commonSvc.GetCompanyList();
                data.raitenTutiList = commonSvc.GetRaitenTutiList(kaisyaCode, tenpoCode, dbUserId, dbPassWord, instanceName);
                data.CdWelcomeStaff = "L88888";
                data.MjWelcomeStaff = "受付 裕子";
                model.IC9L20134 = data;
            }
            catch (Exception ex)
            {
                LogUtil.Error(ex.Message);
                LogUtil.Error(ex.StackTrace);
            }

            LogUtil.Info(string.Format("{0} End. elapsed:{1}", MethodBase.GetCurrentMethod().Name, watch.Elapsed.ToString("s'.'ffff")));
            return PartialView("_IC9L20134", model);
        }

        public ActionResult GetRaitenTutiList(string kaisyaCode, string tenpoCode, string ifId, string dbUserId, string dbPassWord, string instanceName)
        {
            var watch = Stopwatch.StartNew();
            LogUtil.Info(string.Format("{0} Begin.", MethodBase.GetCurrentMethod().Name));

            CommonService commonSvc = new CommonService("", "", dbUserId, dbPassWord);
            List<string> raitenTutiList = commonSvc.GetRaitenTutiList(kaisyaCode, tenpoCode, dbUserId, dbPassWord, instanceName);

            ActionResult ret = null;
            try
            {
                if (ifId == "IC9L20134")
                {
                    IC9L20134Data data = new IC9L20134Data();
                    data.raitenTutiList = raitenTutiList;
                    ret = PartialView("_IC9L20134RTTList", data);
                }
                else
                {
                    IC9L20141Data data = new IC9L20141Data();
                    data.raitenTutiList = raitenTutiList;
                    ret = PartialView("_IC9L20141RTTList", data);
                }
            }
            catch (Exception ex)
            {
                LogUtil.Error(ex.Message);
                LogUtil.Error(ex.StackTrace);
            }

            LogUtil.Info(string.Format("{0} End. elapsed:{1}", MethodBase.GetCurrentMethod().Name, watch.Elapsed.ToString("s'.'ffff")));
            return ret;
        }

        public ActionResult GetIC9L20141ParamList(string kaisyaCode, string tenpoCode, string serverHost, string dbUserId, string dbPassWord, string instanceName)
        {
            var watch = Stopwatch.StartNew();
            LogUtil.Info(string.Format("{0} Begin.", MethodBase.GetCurrentMethod().Name));
            var model = new MainModel();
            IC9L20141Data data = new IC9L20141Data();
            try
            {
                CommonService commonSvc = new CommonService("", serverHost, dbUserId, dbPassWord);
                data.companyList = commonSvc.GetCompanyList();
                data.raitenTutiList = commonSvc.GetRaitenTutiList(kaisyaCode, tenpoCode, dbUserId, dbPassWord, instanceName);
                data.raitenList = commonSvc.GetRaitenMokutekiList(kaisyaCode, tenpoCode, dbUserId, dbPassWord, instanceName);
                data.DdModori = DateTime.Now.ToString("yyyyMMdd");
                data.TmModori = DateTime.Now.ToString("hhmm");
                data.CdSntagyme = "1,2,3,4,5,6";
                model.IC9L20141 = data;
            }
            catch (Exception ex)
            {
                LogUtil.Error(ex.Message);
                LogUtil.Error(ex.StackTrace);
            }

            LogUtil.Info(string.Format("{0} End. elapsed:{1}", MethodBase.GetCurrentMethod().Name, watch.Elapsed.ToString("s'.'ffff")));
            return PartialView("_IC9L20141", model);
        }

        public ActionResult GetIC9L20130ParamList(string kaisyaCode, string tenpoCode, string serverHost, string dbUserId, string dbPassWord)
        {
            var model = new MainModel();
            IC9L20130Data data = new IC9L20130Data();
            CommonService commonSvc = new CommonService("", serverHost, dbUserId, dbPassWord);
            data.companyList = commonSvc.GetCompanyList();
            data.IdKaoTouroku = "0";
            data.MjKaoImageBaseName = "70738_0_0000000281";
            data.MjKaoImageExt = "png";
            data.CameraCode = "01";
            data.GroupId = "1";
            model.IC9L20130 = data;
            return PartialView("_IC9L20130", model);
        }

        public ActionResult GetIC9L20136ParamList(string kaisyaCode, string tenpoCode, string serverHost, string dbUserId, string dbPassWord)
        {
            var watch = Stopwatch.StartNew();
            LogUtil.Info(string.Format("{0} Begin.", MethodBase.GetCurrentMethod().Name));
            var model = new MainModel();
            IC9L20136Data data = new IC9L20136Data();
            try
            {
                CommonService commonSvc = new CommonService("", serverHost, dbUserId, dbPassWord);
                data.companyList = commonSvc.GetCompanyList();
                model.IC9L20136 = data;
            }
            catch (Exception ex)
            {
                LogUtil.Error(ex.Message);
                LogUtil.Error(ex.StackTrace);
            }

            LogUtil.Info(string.Format("{0} End. elapsed:{1}", MethodBase.GetCurrentMethod().Name, watch.Elapsed.ToString("s'.'ffff")));
            return PartialView("_IC9L20136", model);
        }

        public ActionResult GetIC9L20137ParamList(string kaisyaCode, string tenpoCode, string serverHost, string dbUserId, string dbPassWord)
        {
            var watch = Stopwatch.StartNew();
            LogUtil.Info(string.Format("{0} Begin.", MethodBase.GetCurrentMethod().Name));
            var model = new MainModel();
            IC9L20137Data data = new IC9L20137Data();
            try
            {
                CommonService commonSvc = new CommonService("", serverHost, dbUserId, dbPassWord);
                data.companyList = commonSvc.GetCompanyList();
                data.IdKaoTouroku = "11111";
                data.IdCustomer = "22222";
                data.IdNonNotification = "33333";
                data.IdKaoTuuti = "44444";
                data.ResultCode = "0";
                model.IC9L20137 = data;
            }
            catch (Exception ex)
            {
                LogUtil.Error(ex.Message);
                LogUtil.Error(ex.StackTrace);
            }

            LogUtil.Info(string.Format("{0} End. elapsed:{1}", MethodBase.GetCurrentMethod().Name, watch.Elapsed.ToString("s'.'ffff")));
            return PartialView("_IC9L20137", model);
        }

        public ActionResult GetIC9L09701ParamList(string kaisyaCode, string tenpoCode, string serverHost, string dbUserId, string dbPassWord, string instanceName)
        {
            var watch = Stopwatch.StartNew();
            LogUtil.Info(string.Format("{0} Begin.", MethodBase.GetCurrentMethod().Name));
            var model = new MainModel();
            IC9L09701Data data = new IC9L09701Data();
            try
            {
                CommonService commonSvc = new CommonService("", serverHost, dbUserId, dbPassWord);
                data.CdCstmr = "";
                data.CdOkyaku = "";
                data.CdRtt = "";
                data.MjOnseiMemo = "";
                data.CdStaff = "";
                data.DtToroku = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss");
                model.IC9L09701 = data;
            }
            catch (Exception ex)
            {
                LogUtil.Error(ex.Message);
                LogUtil.Error(ex.StackTrace);
            }

            LogUtil.Info(string.Format("{0} End. elapsed:{1}", MethodBase.GetCurrentMethod().Name, watch.Elapsed.ToString("s'.'ffff")));
            return PartialView("_IC9L09701", model);
        }

        public ActionResult GetIC9L09702ParamList(string kaisyaCode, string tenpoCode, string serverHost, string dbUserId, string dbPassWord, string instanceName)
        {
            var watch = Stopwatch.StartNew();
            LogUtil.Info(string.Format("{0} Begin.", MethodBase.GetCurrentMethod().Name));
            var model = new MainModel();
            IC9L09702Data data = new IC9L09702Data();
            try
            {
                CommonService commonSvc = new CommonService("", serverHost, dbUserId, dbPassWord);
                data.CdCstmr = "";
                data.CdOkyaku = "";
                data.CdRtt = "";
                data.DtSyutoku = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss");
                model.IC9L09702 = data;
            }
            catch (Exception ex)
            {
                LogUtil.Error(ex.Message);
                LogUtil.Error(ex.StackTrace);
            }

            LogUtil.Info(string.Format("{0} End. elapsed:{1}", MethodBase.GetCurrentMethod().Name, watch.Elapsed.ToString("s'.'ffff")));
            return PartialView("_IC9L09702", model);
        }
        #endregion

        #region 送信系

        public ActionResult SendIC9L20101(string xml, string serverHost, string dbUserId, string dbPassWord)
        {
            var watch = Stopwatch.StartNew();
            LogUtil.Info(string.Format("{0} Begin.", MethodBase.GetCurrentMethod().Name));

            string resultCode = "0";
            string message = string.Empty;

            try
            {
                IC9L20101RequestXml xmlData = null;
                string paraXml = WebUtility.UrlDecode(xml);
                try
                {
                    XmlSerializer inXml = new XmlSerializer(typeof(IC9L20101RequestXml));
                    xmlData = (IC9L20101RequestXml)inXml.Deserialize(new StringReader(paraXml));
                }
                catch (Exception)
                {
                    throw new XmlException();
                }

                IC9L20101Service svc = new IC9L20101Service("IC9L20101", serverHost, dbUserId, dbPassWord);
                string ret = svc.Send(xmlData);

                resultCode = "0";
                message = ret;
            }
            catch (XmlException)
            {
                resultCode = "9999";
                message = "リクエストのXMLが不正です";
            }
            catch (Exception ex)
            {
                resultCode = "9999";
                message = ex.Message;
            }

            LogUtil.Info(string.Format("{0} End. elapsed:{1}", MethodBase.GetCurrentMethod().Name, watch.Elapsed.ToString("s'.'ffff")));
            return Json(new { ResultCode = resultCode, Message = message });
        }

        public ActionResult SendIC9L20134(string xml, string serverHost, string dbUserId, string dbPassWord)
        {
            var watch = Stopwatch.StartNew();
            LogUtil.Info(string.Format("{0} Begin.", MethodBase.GetCurrentMethod().Name));

            string resultCode = "0";
            string message = string.Empty;

            try
            {
                IC9L20134RequestXml xmlData = null;
                string paraXml = WebUtility.UrlDecode(xml);
                try
                {
                    XmlSerializer inXml = new XmlSerializer(typeof(IC9L20134RequestXml));
                    xmlData = (IC9L20134RequestXml)inXml.Deserialize(new StringReader(paraXml));
                }
                catch (Exception)
                {
                    throw new XmlException();
                }

                IC9L20134Service svc = new IC9L20134Service("IC9L20134", serverHost, dbUserId, dbPassWord);
                string ret = svc.Send(xmlData);

                resultCode = "0";
                message = ret;
            }
            catch (XmlException)
            {
                resultCode = "9999";
                message = "リクエストのXMLが不正です";
            }
            catch (Exception ex)
            {
                resultCode = "9999";
                message = ex.Message;
            }

            LogUtil.Info(string.Format("{0} End. elapsed:{1}", MethodBase.GetCurrentMethod().Name, watch.Elapsed.ToString("s'.'ffff")));
            return Json(new { ResultCode = resultCode, Message = message });
        }

        public ActionResult SendIC9L20141(string xml, string serverHost, string dbUserId, string dbPassWord)
        {
            var watch = Stopwatch.StartNew();
            LogUtil.Info(string.Format("{0} Begin.", MethodBase.GetCurrentMethod().Name));

            string resultCode = "0";
            string message = string.Empty;

            try
            {
                IC9L20141RequestXml xmlData = null;
                string paraXml = WebUtility.UrlDecode(xml);
                try
                {
                    XmlSerializer inXml = new XmlSerializer(typeof(IC9L20141RequestXml));
                    xmlData = (IC9L20141RequestXml)inXml.Deserialize(new StringReader(paraXml));
                }
                catch (Exception)
                {
                    throw new XmlException();
                }

                IC9L20141Service svc = new IC9L20141Service("IC9L20141", serverHost, dbUserId, dbPassWord);
                string ret = svc.Send(xmlData);

                resultCode = "0";
                message = ret;
            }
            catch (XmlException)
            {
                resultCode = "9999";
                message = "リクエストのXMLが不正です";
            }
            catch (Exception ex)
            {
                resultCode = "9999";
                message = ex.Message;
            }

            LogUtil.Info(string.Format("{0} End. elapsed:{1}", MethodBase.GetCurrentMethod().Name, watch.Elapsed.ToString("s'.'ffff")));
            return Json(new { ResultCode = resultCode, Message = message });
        }

        public ActionResult SendIC9L20130(string xml, string serverHost, string dbUserId, string dbPassWord)
        {
            var watch = Stopwatch.StartNew();
            LogUtil.Info(string.Format("{0} Begin.", MethodBase.GetCurrentMethod().Name));

            string resultCode = "0";
            string message = string.Empty;

            try
            {
                IC9L20130RequestXml xmlData = null;
                string paraXml = WebUtility.UrlDecode(xml);
                try
                {
                    XmlSerializer inXml = new XmlSerializer(typeof(IC9L20130RequestXml));
                    xmlData = (IC9L20130RequestXml)inXml.Deserialize(new StringReader(paraXml));
                }
                catch (Exception)
                {
                    throw new XmlException();
                }

                IC9L20130Service svc = new IC9L20130Service("IC9L20130", serverHost, dbUserId, dbPassWord);
                string ret = svc.Send(xmlData);

                resultCode = "0";
                message = ret;
            }
            catch (XmlException)
            {
                resultCode = "9999";
                message = "リクエストのXMLが不正です";
            }
            catch (Exception ex)
            {
                resultCode = "9999";
                message = ex.Message;
            }

            LogUtil.Info(string.Format("{0} End. elapsed:{1}", MethodBase.GetCurrentMethod().Name, watch.Elapsed.ToString("s'.'ffff")));
            return Json(new { ResultCode = resultCode, Message = message });
        }

        public ActionResult SendIC9L20136(string xml, string serverHost, string dbUserId, string dbPassWord)
        {
            var watch = Stopwatch.StartNew();
            LogUtil.Info(string.Format("{0} Begin.", MethodBase.GetCurrentMethod().Name));

            string resultCode = "0";
            string message = string.Empty;

            try
            {
                IC9L20136RequestXml xmlData = null;
                string paraXml = WebUtility.UrlDecode(xml);
                try
                {
                    XmlSerializer inXml = new XmlSerializer(typeof(IC9L20136RequestXml));
                    xmlData = (IC9L20136RequestXml)inXml.Deserialize(new StringReader(paraXml));
                }
                catch (Exception)
                {
                    throw new XmlException();
                }

                IC9L20136Service svc = new IC9L20136Service("IC9L20136", serverHost, dbUserId, dbPassWord);
                string ret = svc.Send(xmlData);

                resultCode = "0";
                message = ret;
            }
            catch (XmlException)
            {
                resultCode = "9999";
                message = "リクエストのXMLが不正です";
            }
            catch (Exception ex)
            {
                resultCode = "9999";
                message = ex.Message;
            }

            LogUtil.Info(string.Format("{0} End. elapsed:{1}", MethodBase.GetCurrentMethod().Name, watch.Elapsed.ToString("s'.'ffff")));
            return Json(new { ResultCode = resultCode, Message = message });
        }

        public ActionResult SendIC9L20137(string xml, string serverHost, string dbUserId, string dbPassWord)
        {
            var watch = Stopwatch.StartNew();
            LogUtil.Info(string.Format("{0} Begin.", MethodBase.GetCurrentMethod().Name));

            string resultCode = "0";
            string message = string.Empty;

            try
            {
                IC9L20137RequestXml xmlData = null;
                string paraXml = WebUtility.UrlDecode(xml);
                try
                {
                    XmlSerializer inXml = new XmlSerializer(typeof(IC9L20137RequestXml));
                    xmlData = (IC9L20137RequestXml)inXml.Deserialize(new StringReader(paraXml));
                }
                catch (Exception)
                {
                    throw new XmlException();
                }

                IC9L20137Service svc = new IC9L20137Service("IC9L20137", serverHost, dbUserId, dbPassWord);
                string ret = svc.Send(xmlData);

                resultCode = "0";
                message = ret;
            }
            catch (XmlException)
            {
                resultCode = "9999";
                message = "リクエストのXMLが不正です";
            }
            catch (Exception ex)
            {
                resultCode = "9999";
                message = ex.Message;
            }

            LogUtil.Info(string.Format("{0} End. elapsed:{1}", MethodBase.GetCurrentMethod().Name, watch.Elapsed.ToString("s'.'ffff")));
            return Json(new { ResultCode = resultCode, Message = message });
        }

        public ActionResult SendIC9L09701(string xml, string serverHost, string dbUserId, string dbPassWord)
        {
            var watch = Stopwatch.StartNew();
            LogUtil.Info(string.Format("{0} Begin.", MethodBase.GetCurrentMethod().Name));

            string resultCode = "0";
            string message = string.Empty;

            try
            {
                IC9L09701RequestXml xmlData = null;
                string paraXml = WebUtility.UrlDecode(xml);
                try
                {
                    XmlSerializer inXml = new XmlSerializer(typeof(IC9L09701RequestXml));
                    xmlData = (IC9L09701RequestXml)inXml.Deserialize(new StringReader(paraXml));
                }
                catch (Exception)
                {
                    throw new XmlException();
                }

                IC9L09701Service svc = new IC9L09701Service("IC9L09701", serverHost, dbUserId, dbPassWord);
                string ret = svc.Send(xmlData);

                resultCode = "0";
                message = ret;
            }
            catch (XmlException)
            {
                resultCode = "9999";
                message = "リクエストのXMLが不正です";
            }
            catch (Exception ex)
            {
                resultCode = "9999";
                message = ex.Message;
            }

            LogUtil.Info(string.Format("{0} End. elapsed:{1}", MethodBase.GetCurrentMethod().Name, watch.Elapsed.ToString("s'.'ffff")));
            return Json(new { ResultCode = resultCode, Message = message });
        }

        public ActionResult SendIC9L09702(string xml, string serverHost, string dbUserId, string dbPassWord)
        {
            var watch = Stopwatch.StartNew();
            LogUtil.Info(string.Format("{0} Begin.", MethodBase.GetCurrentMethod().Name));

            string resultCode = "0";
            string message = string.Empty;

            try
            {
                IC9L09702RequestXml xmlData = null;
                string paraXml = WebUtility.UrlDecode(xml);
                try
                {
                    XmlSerializer inXml = new XmlSerializer(typeof(IC9L09702RequestXml));
                    xmlData = (IC9L09702RequestXml)inXml.Deserialize(new StringReader(paraXml));
                }
                catch (Exception)
                {
                    throw new XmlException();
                }

                IC9L09702Service svc = new IC9L09702Service("IC9L09702", serverHost, dbUserId, dbPassWord);
                string ret = svc.Send(xmlData);

                resultCode = "0";
                message = ret;
            }
            catch (XmlException)
            {
                resultCode = "9999";
                message = "リクエストのXMLが不正です";
            }
            catch (Exception ex)
            {
                resultCode = "9999";
                message = ex.Message;
            }

            LogUtil.Info(string.Format("{0} End. elapsed:{1}", MethodBase.GetCurrentMethod().Name, watch.Elapsed.ToString("s'.'ffff")));
            return Json(new { ResultCode = resultCode, Message = message });
        }
        
        #endregion

        #region XML生成系

        public ActionResult CreateRequestXmlIC9L20101(string CdKaisya, string CdTenpo, string CdHanbaiten, string CdKamera, string NoRikush, string NoSyasyu, string NoGyotai, string NoSeiri, string KbSyasyu, string KbInOut, string VclPicNm)
        {
            var watch = Stopwatch.StartNew();
            LogUtil.Info(string.Format("{0} Begin.", MethodBase.GetCurrentMethod().Name));

            string resultCode = "0";
            string message = string.Empty;

            try
            {
                IC9L20101Service svc = new IC9L20101Service("IC9L20101", CdTenpo);
                string ret = svc.CreateRequestXML(CdKaisya, CdTenpo, CdHanbaiten, CdKamera, NoRikush, NoSyasyu, NoGyotai, NoSeiri, KbSyasyu, KbInOut, VclPicNm);

                resultCode = "0";
                message = ret;
            }
            catch (Exception ex)
            {
                resultCode = "9999";
                message = ex.Message;
            }

            LogUtil.Info(string.Format("{0} End. elapsed:{1}", MethodBase.GetCurrentMethod().Name, watch.Elapsed.ToString("s'.'ffff")));
            return Json(new { ResultCode = resultCode, Message = message });
        }

        public ActionResult CreateRequestXmlIC9L20134(string CdKaisya, string CdTenpo, string CdNotifyVisit, string CdWelcomeStaff, string MjWelcomeStaff, string FgCancel)
        {
            var watch = Stopwatch.StartNew();
            LogUtil.Info(string.Format("{0} Begin.", MethodBase.GetCurrentMethod().Name));

            string resultCode = "0";
            string message = string.Empty;

            try
            {
                IC9L20134Service svc = new IC9L20134Service("IC9L20134", CdTenpo);
                string ret = svc.CreateRequestXML(CdKaisya, CdTenpo, CdNotifyVisit, CdWelcomeStaff, MjWelcomeStaff, FgCancel);

                resultCode = "0";
                message = ret;
            }
            catch (Exception ex)
            {
                resultCode = "9999";
                message = ex.Message;
            }

            LogUtil.Info(string.Format("{0} End. elapsed:{1}", MethodBase.GetCurrentMethod().Name, watch.Elapsed.ToString("s'.'ffff")));
            return Json(new { ResultCode = resultCode, Message = message });
        }

        public ActionResult CreateRequestXmlIC9L20141(string CdKaisya, string CdTenpo, string CdNotifyVisit, string CdRaitenMokuteki, string MjRaitenMokuteki
            , string KbGaisyutu, string DdModori, string TmModori, string CdSntagyme)
        {
            var watch = Stopwatch.StartNew();
            LogUtil.Info(string.Format("{0} Begin.", MethodBase.GetCurrentMethod().Name));

            string resultCode = "0";
            string message = string.Empty;

            try
            {
                IC9L20141Service svc = new IC9L20141Service("IC9L20141", CdTenpo);
                string ret = svc.CreateRequestXML(CdKaisya, CdTenpo, CdNotifyVisit, CdRaitenMokuteki, MjRaitenMokuteki, KbGaisyutu, DdModori, TmModori, CdSntagyme);

                resultCode = "0";
                message = ret;
            }
            catch (Exception ex)
            {
                resultCode = "9999";
                message = ex.Message;
            }

            LogUtil.Info(string.Format("{0} End. elapsed:{1}", MethodBase.GetCurrentMethod().Name, watch.Elapsed.ToString("s'.'ffff")));
            return Json(new { ResultCode = resultCode, Message = message });
        }

        public ActionResult CreateRequestXmlIC9L20130(string CdKaisya, string CdTenpo, string CdHanbaiten, string IdKaoTouroku, string MjKaoImageBaseName, string MjKaoImageExt, string CameraCode, string GroupId, string VerifyScore)
        {
            var watch = Stopwatch.StartNew();
            LogUtil.Info(string.Format("{0} Begin.", MethodBase.GetCurrentMethod().Name));

            string resultCode = "0";
            string message = string.Empty;

            try
            {
                IC9L20130Service svc = new IC9L20130Service("IC9L20130", CdTenpo);
                string ret = svc.CreateRequestXML(CdKaisya, CdTenpo, CdHanbaiten, IdKaoTouroku, MjKaoImageBaseName, MjKaoImageExt, CameraCode, GroupId, VerifyScore);

                resultCode = "0";
                message = ret;
            }
            catch (Exception ex)
            {
                resultCode = "9999";
                message = ex.Message;
            }

            LogUtil.Info(string.Format("{0} End. elapsed:{1}", MethodBase.GetCurrentMethod().Name, watch.Elapsed.ToString("s'.'ffff")));
            return Json(new { ResultCode = resultCode, Message = message });
        }

        public ActionResult CreateRequestXmlIC9L20136(string CdKaisya, string CdTenpo)
        {
            var watch = Stopwatch.StartNew();
            LogUtil.Info(string.Format("{0} Begin.", MethodBase.GetCurrentMethod().Name));

            string resultCode = "0";
            string message = string.Empty;

            try
            {
                IC9L20136Service svc = new IC9L20136Service("IC9L20136", CdTenpo);
                string ret = svc.CreateRequestXML(CdKaisya, CdTenpo);

                resultCode = "0";
                message = ret;
            }
            catch (Exception ex)
            {
                resultCode = "9999";
                message = ex.Message;
            }

            LogUtil.Info(string.Format("{0} End. elapsed:{1}", MethodBase.GetCurrentMethod().Name, watch.Elapsed.ToString("s'.'ffff")));
            return Json(new { ResultCode = resultCode, Message = message });
        }

        public ActionResult CreateRequestXmlIC9L20137(string CdKaisya, string CdTenpo, string IdKaoTouroku, string IdCustomer, string IdNonNotification, string IdKaoTuuti, string ResultCode)
        {
            var watch = Stopwatch.StartNew();
            LogUtil.Info(string.Format("{0} Begin.", MethodBase.GetCurrentMethod().Name));

            string resultCode = "0";
            string message = string.Empty;

            try
            {
                IC9L20137Service svc = new IC9L20137Service("IC9L20137", CdTenpo);
                string ret = svc.CreateRequestXML(CdKaisya, CdTenpo, IdKaoTouroku, IdCustomer, IdNonNotification, IdKaoTuuti, ResultCode);

                resultCode = "0";
                message = ret;
            }
            catch (Exception ex)
            {
                resultCode = "9999";
                message = ex.Message;
            }

            LogUtil.Info(string.Format("{0} End. elapsed:{1}", MethodBase.GetCurrentMethod().Name, watch.Elapsed.ToString("s'.'ffff")));
            return Json(new { ResultCode = resultCode, Message = message });
        }

        public ActionResult CreateRequestXmlIC9L09701(string CdKaisya, string CdTenpo, string CdCstmr, string CdOkyaku, string CdRtt, string MjOnseiMemo, string CdStaff, string DtToroku)
        {
            var watch = Stopwatch.StartNew();
            LogUtil.Info(string.Format("{0} Begin.", MethodBase.GetCurrentMethod().Name));

            string resultCode = "0";
            string message = string.Empty;

            try
            {
                IC9L09701Service svc = new IC9L09701Service("IC9L09701", CdTenpo);
                string ret = svc.CreateRequestXML(CdKaisya, CdCstmr, CdOkyaku, CdRtt, MjOnseiMemo, CdStaff, DtToroku);

                resultCode = "0";
                message = ret;
            }
            catch (Exception ex)
            {
                resultCode = "9999";
                message = ex.Message;
            }

            LogUtil.Info(string.Format("{0} End. elapsed:{1}", MethodBase.GetCurrentMethod().Name, watch.Elapsed.ToString("s'.'ffff")));
            return Json(new { ResultCode = resultCode, Message = message });
        }

        public ActionResult CreateRequestXmlIC9L09702(string CdKaisya, string CdTenpo, string CdCstmr, string CdOkyaku, string CdRtt, string DtSyutoku)
        {
            var watch = Stopwatch.StartNew();
            LogUtil.Info(string.Format("{0} Begin.", MethodBase.GetCurrentMethod().Name));

            string resultCode = "0";
            string message = string.Empty;

            try
            {
                IC9L09702Service svc = new IC9L09702Service("IC9L09702", CdTenpo);
                string ret = svc.CreateRequestXML(CdKaisya, CdCstmr, CdOkyaku, CdRtt, DtSyutoku);

                resultCode = "0";
                message = ret;
            }
            catch (Exception ex)
            {
                resultCode = "9999";
                message = ex.Message;
            }

            LogUtil.Info(string.Format("{0} End. elapsed:{1}", MethodBase.GetCurrentMethod().Name, watch.Elapsed.ToString("s'.'ffff")));
            return Json(new { ResultCode = resultCode, Message = message });
        }
        #endregion

        #endregion
    }
}
