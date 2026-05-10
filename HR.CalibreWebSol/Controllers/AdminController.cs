using Antlr.Runtime.Misc;
using HR.CalibreWebSol.Models;
using HR.DataBase;
using HR.DBService;
using HR.DBService.Repositories;
using HR.SharedService;
using HRModel;
using HRModel.Admin;
using HRModel.ProfileInfo;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using System.Web.Routing;
using System.Web.Security;


namespace HR.CalibreWebSol.Controllers
{
    [SessionTimeout]
    public class AdminController : ApplicationController<UserDetail_Entity, Role>
    {
        // GET: Admin
        IFormatProvider culture = new CultureInfo("en-GB", true);
        AdminRepository AdminRepository = new AdminRepository();
        HRDataEntities db = new HRDataEntities();
        public bool PageNotAccess()
        {
            var values = RouteDataContext.RouteValuesFromUri(Request.Url);

            var controllerName = values["controller"];
            var actionName = values["action"];

            bool Access = false;
            string MenuUrl = controllerName + "/" + actionName;
            var MenuList = ((List<MenuList>)Session["MenuList"]).Where(x => x.Url == MenuUrl).FirstOrDefault();
            if (MenuList == null)
                Access = false;
            else
                Access = true;
            return Access;
        }
        public class RouteDataContext : HttpContextBase
        {
            public override HttpRequestBase Request { get; }
            private RouteDataContext(Uri uri)
            {
                var url = uri.GetLeftPart(UriPartial.Path);
                var qs = uri.GetComponents(UriComponents.Query, UriFormat.UriEscaped);

                Request = new HttpRequestWrapper(new HttpRequest(null, url, qs));
            }
            public static RouteValueDictionary RouteValuesFromUri(Uri uri)
            {
                return RouteTable.Routes.GetRouteData(new RouteDataContext(uri)).Values;
            }
        }
        #region Add/ edit view state master
        public ActionResult StateMaster(StateModel obj, int? i)
        {
            //if (!PageNotAccess())
            //{
            //    return RedirectToAction("PageNotFound", "Common");
            //}
            HR.DBService.Repositories.AdminRepository AdminR = new DBService.Repositories.AdminRepository();
            obj = AdminR.GetStateList(obj.StateName);
            ModelState.Clear();

            return View(obj);
        }
        [HttpPost]
        public ActionResult StateMaster(StateModel obj)
        {
            TempData["Msg"] = "";
            HR.DBService.Repositories.AdminRepository AdminR = new DBService.Repositories.AdminRepository();
            if (obj.DptId == 0)
            {
                int Id = AdminR.InsertState(obj, Convert.ToInt32(UserEntity.UserID), OfficeEntity.IpAddress);
                TempData["Msg"] = CommonMessage.Save;
            }
            else
            {
                int Id = AdminR.UpdateState(obj, Convert.ToInt32(UserEntity.UserID), OfficeEntity.IpAddress);

                if (Id == 1)
                {

                    TempData["Msg"] = CommonMessage.Update;
                }
                else
                    TempData["Msg"] = CommonMessage.AlredyExist;
            }
            return Redirect(Request.UrlReferrer.AbsoluteUri);
        }
        public JsonResult StatusChangeStateMaster(int Id)
        {
            HR.DBService.Repositories.AdminRepository AdminR = new DBService.Repositories.AdminRepository();
            int I = AdminR.UpdateStateStatus(Id, OfficeEntity.IpAddress, Convert.ToInt32(UserEntity.UserID));
            var re = "ok";
            return Json(re, JsonRequestBehavior.AllowGet);
        }
        #endregion
        #region Company Detail Add/ Edit
        public ActionResult CompanyMaster(CompanyModel obj, string Seahrch)
        {
            if (obj.Search == "Search")
            {
                if (obj.CompanyStatus > 0 && !string.IsNullOrEmpty(obj.CompanyNameSearch))
                {
                    obj.GetCompanyDetails = AdminRepository.GetCompanyList(obj.CompanyStatus, obj.CompanyNameSearch);
                }
                else if (obj.CompanyStatus == 0 && !string.IsNullOrEmpty(obj.CompanyNameSearch))
                {
                    obj.GetCompanyDetails = AdminRepository.GetCompanyList(obj.CompanyStatus, obj.CompanyNameSearch);
                }
                else
                {
                    obj.GetCompanyDetails = AdminRepository.GetCompanyList(obj.CompanyStatus, obj.CompanyNameSearch);
                }
            }
            else
            {
                obj.GetCompanyDetails = AdminRepository.GetCompanyList(1, obj.CompanyNameSearch);
            }
            using (var db = new HRDataEntities())
            {
                int?[] arrId = { 1, 2, 3 };
                obj.ComType = 4;
                ViewBag.ComType = new SelectList(db.tbl_LoginUesrType.Where(x => x.IsActive == 1 && !arrId.Contains(x.LTId)), "LTId", "UserType", obj.ComType).ToList();
                ViewBag.StateId = new SelectList(db.tbl_StateMaster.Where(x => x.IsActive == 1), "Id", "StateName", obj.StateId).ToList();
            }
            obj.Title = 1;
            ViewBag.Title = new SelectList(SharedDropDown.GetTitle1().ToList(), "Value", "Text", obj.Title).ToList();
            HRDataEntities dbm = new HRDataEntities();
            ViewBag.SateOfSupplyId = new SelectList(dbm.tbl_SateOfSupply, "SateOfSupplyId", "SateOfSupply").ToList();
            ViewBag.StateId = new SelectList(dbm.tbl_SateOfSupply, "StateName", "StateName").Distinct().ToList();
            return View(obj);
        }
        [HttpPost]
        public ActionResult CompanyMaster(CompanyModel obj)
        {
            obj.isAdmin = UserEntity.isAdmin;
            if (obj.UId == 0)
            {
                string rs = AdminRepository.InsertComapnyDetail(obj, Convert.ToInt32(UserEntity.UserID), OfficeEntity.IpAddress);
                TempData["msg"] = rs;
            }
            else
            {
                string rs = AdminRepository.UpdateComapnyDetail(obj, Convert.ToInt32(UserEntity.UserID), OfficeEntity.IpAddress);
                TempData["msg"] = rs;
            }
            return Redirect(Request.UrlReferrer.AbsoluteUri);

        }
        [HttpPost]
        public ActionResult CompanyMastera(CompanyModel obj)
        {
            string msg = "";
            obj.isAdmin = UserEntity.isAdmin;
            if (obj.AUId == 0 && obj.ACId > 0)
            {
                string rs = AdminRepository.InsertComapnyAddDetail(obj, Convert.ToInt32(UserEntity.UserID), OfficeEntity.IpAddress);
                msg = rs;
            }
            else
            {
                string rs = AdminRepository.UpdateComapnyAddDetail(obj, Convert.ToInt32(UserEntity.UserID), OfficeEntity.IpAddress);
                msg = rs;
            }
            return Json(new { msg = msg }, JsonRequestBehavior.AllowGet);
        }
        public JsonResult GetCompanyAddress(int Id)
        {
            List<CompanyAddressDetail> PageNameList = new List<CompanyAddressDetail>();
            PageNameList = AdminRepository.GetCompanyAddressList(Id);
            return Json(PageNameList, JsonRequestBehavior.AllowGet);
        }
        public JsonResult GetCompanyAddress1(int Id)
        {
            List<CompanyAddressDetail> PageNameList = new List<CompanyAddressDetail>();
            PageNameList = AdminRepository.GetCompanyAddressList1(Id);
            return Json(PageNameList, JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ActionResult CompanyMasterBank(CompanyModel obj)
        {
            string msg = "";
            obj.isAdmin = UserEntity.isAdmin;
            if (obj.AUId == 0 && obj.ACId > 0)
            {
                string rs = AdminRepository.InsertComapnyBankDetail(obj, Convert.ToInt32(UserEntity.UserID), OfficeEntity.IpAddress);
                msg = rs;
            }
            else
            {
                string rs = AdminRepository.UpdateComapnyBankDetail(obj, Convert.ToInt32(UserEntity.UserID), OfficeEntity.IpAddress);
                msg = rs;
            }
            return Json(new { msg = msg }, JsonRequestBehavior.AllowGet);
        }
        public JsonResult GetCompanyBank(int Id)
        {
            List<CompanyBankDetail> PageNameList = new List<CompanyBankDetail>();
            PageNameList = AdminRepository.GetCompanyBankList(Id);
            return Json(PageNameList, JsonRequestBehavior.AllowGet);
        }
        public JsonResult GetCompanyBank1(int Id)
        {
            List<CompanyBankDetail> PageNameList = new List<CompanyBankDetail>();
            PageNameList = AdminRepository.GetCompanyBankList1(Id);
            return Json(PageNameList, JsonRequestBehavior.AllowGet);
        }
        public JsonResult StatusChangeCompanynew(int Id)
        {
            string Status = "no";
            HR.DBService.Repositories.UserInfoRepository UInfo = new DBService.Repositories.UserInfoRepository();
            string Ids = AdminRepository.StatusChangeCompany(Id, Convert.ToInt32(UserEntity.UserID), OfficeEntity.IpAddress);
            if (Ids == "Ok")
            {
                Status = "ok";
            }
            else
            {
                Status = Ids;
            }
            return Json(Status, JsonRequestBehavior.AllowGet);
        }
        public JsonResult GetStateIdBindDropDown(string Stname)
        {
            var stlist = AdminRepository.GetStateIdBind(Stname);
            return Json(stlist, JsonRequestBehavior.AllowGet);
        }
        #endregion
        #region Other User Profile
        public ActionResult VProfile()
        {
            ProfileModel obj = new ProfileModel();
            HR.DBService.Repositories.UserInfoRepository LoginR = new DBService.Repositories.UserInfoRepository();
            obj = LoginR.GetUserCompleteData(Convert.ToInt32(UserEntity.UserID));
            ViewBag.Title = new SelectList(SharedDropDown.GetTitle1().ToList(), "Value", "Text", obj.Title).ToList();

            return View(obj);
        }
        [HttpPost]
        public ActionResult VProfile(ProfileModel obj, HttpPostedFileBase ProfilePhoto)
        {
            HR.DBService.Repositories.UserInfoRepository LoginR = new DBService.Repositories.UserInfoRepository();
            int EmpId = Convert.ToInt32(UserEntity.UserID);
            if (ProfilePhoto != null)
            {
                if (ProfilePhoto.ContentLength > 0)
                {
                    string[] allowedfileextensions = new string[] { ".jpg", ".png", ".jpeg", ".JPG", ".PNG", ".JPEG", ".bmp", ".BMP" };
                    if (!allowedfileextensions.Contains(ProfilePhoto.FileName.Substring(ProfilePhoto.FileName.LastIndexOf('.'))))
                    {
                        TempData["Msg"] = "Selected File Type Not Supported.";
                        return RedirectToAction("VProfile", "PersonalInfo");
                    }
                    else
                    {
                        string fileName = UploadFile.UploadAnyDocument(ProfilePhoto, PhysicalFilePath.PathName, PhysicalFilePath.Folder_ProfileImage, "Profile_");
                        if (fileName != null)
                        {
                            obj.ProfilePic = fileName;
                        }
                        else
                        {
                            TempData["Msg"] = "Error In File Upload.";
                            return RedirectToAction("VProfile", "PersonalInfo");
                        }
                    }
                }
                else
                {
                    TempData["Msg"] = "Error In File Upload.";
                    return RedirectToAction("VProfile", "PersonalInfo");
                }
            }
            if (obj.ProfilePic != null)
            {
                LoginR.UpdateProfilePics(EmpId);
            }
            int id = LoginR.UpdateUserProfile(obj, EmpId, OfficeEntity.IpAddress);
            if (id == 0)
            {
                TempData["Msg"] = "Profile Updated Successfully.";

            }
            else if (id == 1)
            {
                TempData["Msg"] = "Login Id already exist.";
            }
            else
            {
                TempData["Msg"] = "Error when update data.";
            }
            return RedirectToAction("VProfile", "PersonalInfo");

        }
        #endregion
        #region UpdateEmpResignation
        public ActionResult EmpResignation(UpdateEmpResignationModel obj)
        {
            using (var db = new HRDataEntities())
            {
                int?[] arrId = { 1, 2 };
                ViewBag.EmpId = new SelectList(db.tbl_UserDetail.Where(x => x.IsActive == 1 && x.InJob == 0 && arrId.Contains(x.UserType)).OrderBy(x => x.EmpName).ToList(), "EmpId", "EmpName", obj.EmpId);
                ViewBag.EmpIdAdd = new SelectList(db.tbl_UserDetail.Where(x => x.InJob == 1 && arrId.Contains(x.UserType) && x.IsActive == 1).OrderBy(x => x.EmpName), "EmpId", "EmpName", obj.EmpId).ToList();
            }
            ViewBag.Status = new SelectList(SharedDropDown.GetResignatioStatus(), "Value", "Text").ToList();
            obj.ResignationList = AdminRepository.GetEmpResignationList(Convert.ToInt32(obj.EmpId), obj.EmpCode);
            Session["Back"] = Request.Url.AbsoluteUri;

            return View(obj);
        }
        [HttpPost]
        public ActionResult EmpResignation(UpdateEmpResignationModel obj, string ab)
        {
            string rs = AdminRepository.EmpResignationUpdate(obj, Convert.ToInt32(UserEntity.UserID), OfficeEntity.IpAddress);
            TempData["Msg"] = rs;
            return Redirect(Request.UrlReferrer.AbsoluteUri);
        }
        #endregion
        #region Location Mapping Report
        public ActionResult locationMappingReport(LocationMappingModel obj, string search)
        {
            HRDataEntities db = new HRDataEntities();
            int EmployeeId = Convert.ToInt32(UserEntity.UserID);
            var v11 = db.tbl_UserDetail.Where(x => x.ReportingManager == obj.DDEmpName && obj.DDEmpName != 1).Count();
            if (v11 != 0)
            {
                var EmployeeDetail = db.tbl_UserDetail.ToList();
                ViewBag.DDEmpName = new SelectList(EmployeeDetail.Where(x => x.EmpId == EmployeeId || x.ReportingManager == EmployeeId).OrderBy(x => x.EmpName), "EmpId", "EmpName", obj.DDEmpName).ToList();

            }
            else
            {
                ViewBag.DDEmpName = new SelectList(db.tbl_UserDetail.Where(x => x.IsActive == 1 && x.InJob == 1).OrderBy(x => x.EmpName), "EmpId", "EmpName", obj.DDEmpName).ToList();
            }

            ViewBag.DDYear = new SelectList(SharedDropDown.GetYear().Where(x => Convert.ToInt32(x.Value) <= DateTime.Now.Year), "Value", "Text").ToList();

            if (obj.DDEmpName == 0)
            {
                obj.DDEmpName = EmployeeId;
            }
            if (obj.DDYear == 0)
            {
                obj.DDYear = DateTime.Now.Year;

            }
            if (obj.DDMonth == 0)
            {
                if (DateTime.Now.Month == 1)
                {
                    obj.DDMonth = 12;
                    obj.DDYear = DateTime.Now.Year - 1;
                }
                else
                {
                    obj.DDMonth = DateTime.Now.Month;
                }
            }
            if (obj.DDYear == DateTime.Now.Year)
            {
                if (DateTime.Now.Month == 1)
                {
                    ViewBag.DDMonth = new SelectList(SharedDropDown.GetMonth(), "Value", "Text", obj.DDMonth).ToList();
                }
                else
                {
                    ViewBag.DDMonth = new SelectList(SharedDropDown.GetMonth().Where(x => Convert.ToInt16(x.Value) <= DateTime.Now.Month), "Value", "Text", obj.DDMonth).ToList();
                }
            }
            else
            {
                ViewBag.DDMonth = new SelectList(SharedDropDown.GetMonth(), "Value", "Text", obj.DDMonth).ToList();
            }
            var parameter = new object[] { obj.DDEmpName, obj.DDYear, obj.DDMonth };
            var result = db.Database.SqlQuery<GetLocationReport_Result>("Sp_GetLocationReport {0},{1},{2}", parameter).ToList();
            obj.LocationMappingDetailList = (from s in result.ToList()
                                             select new LocationMappingDetail
                                             {
                                                 EmpId = s.EmpId,
                                                 EmpName = s.EmpName,
                                                 Location = s.LocationName,
                                                 FromDate = s.ActualDate
                                             }).ToList();

            ModelState.Clear();
            return View(obj);

        }
        #endregion
        #region Maintain APK File
        public ActionResult MaintainAPK(MApkModel obj, string search)
        {
            using (var db = new HRDataEntities())
            {
                ViewBag.ApkId = new SelectList(db.tbl_AppNameMaster.OrderBy(x => x.AppName), "NameId", "AppName").ToList();
                var parameter = new object[] { obj.ApkId, obj.ApkFile, obj.ApkVersion, UserEntity.UserID, OfficeEntity.IpAddress, 2 };
                var result = db.Database.SqlQuery<ApkModelList>("SP_InsertMaintainAPK {0},{1},{2},{3},{4},{5}", parameter).ToList();
                obj.Apklist = (from s in result
                               select new ApkModelList
                               {
                                   Id = s.Id,
                                   AppId = s.AppId,
                                   AppName = s.AppName,
                                   ApkFile = (s.ApkFile == null ? "" : s.ApkFile == "" ? "" : PhysicalFilePath.ActualPathName + PhysicalFilePath.Folder_APK + "/" + s.ApkFile),
                                   ApkVersion = s.ApkVersion,
                                   CreateDate = s.CreateDate,
                                   CreateBy = s.CreateBy
                               }).ToList();

                if (obj.Apklist.Count == 0 && search != null)
                {
                    TempData["Msg"] = "No record found.";
                }
            }
            ModelState.Clear();
            return View(obj);
        }
        [HttpPost]
        public ActionResult MaintainAPK(MApkModel obj, HttpPostedFileBase fileUpload)
        {
            try
            {
                if (fileUpload != null)
                {
                    if (fileUpload.ContentLength > 0)
                    {
                        string[] allowedfileextensions = new string[] { ".apk", ".aab" };
                        if (!allowedfileextensions.Contains(fileUpload.FileName.Substring(fileUpload.FileName.LastIndexOf('.'))))
                        {
                            TempData["Msg"] = "Only accept .apk or .aab file";
                            return Redirect(Request.UrlReferrer.AbsoluteUri);
                        }
                        else
                        {
                            try
                            {
                                obj.ApkFile = UploadFile.UploadAnyDocument(fileUpload, PhysicalFilePath.PathName, PhysicalFilePath.Folder_APK, obj.ApkId.ToString() + "_");
                            }
                            catch
                            {
                                TempData["Msg"] = "Error In File Upload, Please try again letter";
                                return Redirect(Request.UrlReferrer.AbsoluteUri);
                            }
                        }
                    }
                }

                using (var db = new HRDataEntities())
                {
                    var parameter = new object[] { obj.ApkId, obj.ApkFile, obj.ApkVersion, UserEntity.UserID, OfficeEntity.IpAddress, 1 };
                    var result = db.Database.SqlQuery<ApkModelList>("SP_InsertMaintainAPK {0},{1},{2},{3},{4},{5}", parameter).FirstOrDefault();
                    if (result.MessageType == 1)
                    {
                        TempData["Msg"] = result.Message;
                        return Redirect(Request.UrlReferrer.AbsoluteUri);
                    }
                    if (result.MessageType == 2)
                    {
                        TempData["Msg"] = result.Message;
                        return Redirect(Request.UrlReferrer.AbsoluteUri);
                    }
                }
            }
            catch
            {
                TempData["Msg"] = CommonMessage.Catchmsg;
                return Redirect(Request.UrlReferrer.AbsoluteUri);
            }
            return Redirect(Request.UrlReferrer.AbsoluteUri);
        }
        #endregion
        #region AppAuthenticationData
        [HttpGet]
        public ActionResult AppAuthenticationData(string ServiceName, string ab, int? AppId)
        {
            AppAuthenticationDataModel obj = new AppAuthenticationDataModel();
            using (var db = new HRDataEntities())
            {
                ViewBag.AppId = new SelectList(db.tbl_AppNameMaster.OrderBy(x => x.AppName), "NameId", "AppName", AppId).ToList();
                ViewBag.AppId_N = new SelectList(db.tbl_AppNameMaster.OrderBy(x => x.AppName), "NameId", "AppName").ToList();
                var parameter = new object[] { AppId, ServiceName };
                var D1 = db.Database.SqlQuery<API_AuthenticationData>("sp_API_AuthenticationData {0},{1}", parameter).ToList();
                //var D1 = db.sp_API_AuthenticationData().ToList();
                obj.AppAuthenticationDataList = (from s in D1
                                                 select new AppAuthenticationDataModel
                                                 {
                                                     Id = s.Id,
                                                     AppPassword = s.AppPassword,
                                                     AppLoginId = s.AppLoginId,
                                                     ServiceName = s.WSName,
                                                     AppId = s.AppId,
                                                     AppName = s.AppName,
                                                 }).ToList();
            }

            return View(obj);
        }
        [HttpPost]
        public ActionResult AppAuthenticationData(string ServiceName, int AppId_N)
        {

            string AppLoginId = RandomCreation.AppLoginId(5);
            string AppPassword = RandomCreation.AppPassword();
            string WSName = ServiceName;
            using (var db = new HRDataEntities())
            {
                var D1 = db.tbl_API_AuthenticationData.Where(x => x.WSName == ServiceName && x.AppId == AppId_N).FirstOrDefault();
                if (D1 == null)
                {
                    AppPassword = RandomCreation.Encrypt(AppPassword);
                    var parameter = new object[] { AppLoginId, AppPassword, WSName, UserEntity.UserID, OfficeEntity.IpAddress, AppId_N };
                    var d = db.Database.SqlQuery<InsertAPI_AuthenticationData_Result>("SP_InsertAPI_AuthenticationData {0},{1},{2},{3},{4},{5}", parameter).ToList();
                    //var d = db.SP_InsertAPI_AuthenticationData(AppLoginId, AppPassword, WSName, UserEntity.UserID, OfficeEntity.IpAddress, AppId_N);
                    TempData["Msg"] = "Service Addedd Sucessfully";
                }
                else
                {
                    TempData["Msg"] = "Service Name arleady Exist";
                }
            }

            return Redirect(Request.UrlReferrer.AbsoluteUri);
        }
        public JsonResult GetAppPassword(int Id)
        {
            tbl_API_AuthenticationData D1 = new tbl_API_AuthenticationData();
            using (var db = new HRDataEntities())
            {
                D1 = db.tbl_API_AuthenticationData.Where(x => x.Id == Id).FirstOrDefault();
            }

            var D2 = RandomCreation.Decrypt(D1.AppPassword);
            return Json(D2, JsonRequestBehavior.AllowGet);
        }
        #endregion
        #region Document Type
        public ActionResult DocumentType(DocumentTypeModel obj, int? i)
        {
            if (!PageNotAccess())
            {
                return RedirectToAction("PageNotFound", "Common");
            }
            HR.DBService.Repositories.AdminRepository AdminR = new DBService.Repositories.AdminRepository();
            obj = AdminR.GetDocumentTypeList(obj.DocumentName);
            ModelState.Clear();

            return View(obj);
        }
        [HttpPost]
        public ActionResult DocumentType(DocumentTypeModel obj)
        {
            TempData["Msg"] = "";
            HR.DBService.Repositories.AdminRepository AdminR = new DBService.Repositories.AdminRepository();
            if (obj.DptId == 0)
            {
                int Id = AdminR.InsertDocumentType(obj, Convert.ToInt32(UserEntity.UserID), OfficeEntity.IpAddress);
                TempData["Msg"] = CommonMessage.Save;
            }
            else
            {
                int Id = AdminR.UpdateDocumentType(obj, Convert.ToInt32(UserEntity.UserID), OfficeEntity.IpAddress);

                if (Id == 1)
                {

                    TempData["Msg"] = CommonMessage.Update;
                }
                else
                    TempData["MsgInfo"] = CommonMessage.AlredyExist;
            }
            return RedirectToAction("DocumentType", "Admin");
        }

        #endregion
        #region Sub Document Type
        public ActionResult SubDocumentType(SubDocumentTypeModel obj, int? i)
        {
            if (!PageNotAccess())
            {
                return RedirectToAction("PageNotFound", "Common");
            }
            HR.DBService.Repositories.AdminRepository AdminR = new DBService.Repositories.AdminRepository();
            obj = AdminR.GetSubDocumentTypeList(obj.SubDocumentSearch);
            using (var db = new HRDataEntities())
            {
                ViewBag.DocumentId = new SelectList(db.tbl_DocumentType.OrderBy(x => x.DocumentType).ToList(), "Id", "DocumentType").ToList();
            }

            ModelState.Clear();

            return View(obj);
        }
        [HttpPost]
        public ActionResult SubDocumentType(SubDocumentTypeModel obj)
        {
            TempData["Msg"] = "";
            HR.DBService.Repositories.AdminRepository AdminR = new DBService.Repositories.AdminRepository();
            if (obj.SubDocumentId == 0)
            {
                int Id = AdminR.InsertSubDocumentType(obj, Convert.ToInt32(UserEntity.UserID), OfficeEntity.IpAddress);
                TempData["Msg"] = CommonMessage.Save;
            }
            else
            {
                int Id = AdminR.UpdateSubDocumentType(obj, Convert.ToInt32(UserEntity.UserID), OfficeEntity.IpAddress);

                if (Id == 1)
                {

                    TempData["Msg"] = CommonMessage.Update;
                }
                else
                    TempData["MsgInfo"] = CommonMessage.AlredyExist;
            }
            return RedirectToAction("SubDocumentType", "Admin");
        }


        #endregion
        #region Sub Sub Document Type
        public ActionResult SubSubDocumentType(SubSubDocumentTypeModel obj, int? i)
        {
            //if (!PageNotAccess())
            //{
            //    return RedirectToAction("PageNotFound", "Common");
            //}
            HR.DBService.Repositories.AdminRepository AdminR = new DBService.Repositories.AdminRepository();
            obj = AdminR.GetSubSubDocumentTypeList(obj.SubSubDocumentSearch);
            using (var db = new HRDataEntities())
            {
                ViewBag.DocumentId = new SelectList(db.tbl_DocumentType.OrderBy(x => x.DocumentType).ToList(), "Id", "DocumentType").ToList();
            }

            ModelState.Clear();

            return View(obj);
        }
        [HttpPost]
        public ActionResult SubSubDocumentType(SubSubDocumentTypeModel obj)
        {
            TempData["Msg"] = "";
            HR.DBService.Repositories.AdminRepository AdminR = new DBService.Repositories.AdminRepository();
            if (obj.SubSubDocumentId == 0)
            {
                int Id = AdminR.InsertSubSubDocumentType(obj, Convert.ToInt32(UserEntity.UserID), OfficeEntity.IpAddress);
                TempData["Msg"] = CommonMessage.Save;
            }
            else
            {
                int Id = AdminR.UpdateSubSubDocumentType(obj, Convert.ToInt32(UserEntity.UserID), OfficeEntity.IpAddress);

                if (Id == 1)
                {

                    TempData["Msg"] = CommonMessage.Update;
                }
                else
                    TempData["MsgInfo"] = CommonMessage.AlredyExist;
            }
            return RedirectToAction("SubSubDocumentType", "Admin");
        }
        public JsonResult GetSubDocument(int DocumentId)
        {
            List<SelectListItem> SubModuleList = new List<SelectListItem>();
            using (var ctx = new HRDataEntities())
            {
                SubModuleList = new SelectList(ctx.tbl_SubDocumentType.Where(x => x.DocumentId == DocumentId).OrderBy(x => x.SubDocumentType), "Id", "SubDocumentType").ToList();
            }

            return Json(SubModuleList, JsonRequestBehavior.AllowGet);
        }
        public JsonResult GetSubSubDocument(int SubDocumentId)
        {
            List<SelectListItem> SubModuleList = new List<SelectListItem>();
            using (var ctx = new HRDataEntities())
            {
                SubModuleList = new SelectList(ctx.tbl_SubSubDocumentType.Where(x => x.SubDocumentId == SubDocumentId).OrderBy(x => x.SubSubDocumentType), "Id", "SubSubDocumentType").ToList();
            }

            return Json(SubModuleList, JsonRequestBehavior.AllowGet);
        }
        #endregion
        #region Department
        public ActionResult DepartmentMaster(DepartmentModel obj, int? i)
        {
            if (!PageNotAccess())
            {
                return RedirectToAction("PageNotFound", "Common");
            }
            HR.DBService.Repositories.AdminRepository AdminR = new DBService.Repositories.AdminRepository();
            obj = AdminR.GetDepartmentList(obj.DepartmentName);
            ModelState.Clear();

            return View(obj);
        }
        [HttpPost]
        public ActionResult DepartmentMaster(DepartmentModel obj)
        {
            TempData["Msg"] = "";
            HR.DBService.Repositories.AdminRepository AdminR = new DBService.Repositories.AdminRepository();
            if (obj.DptId == 0)
            {
                int Id = AdminR.InsertDepartMent(obj, Convert.ToInt32(UserEntity.UserID), OfficeEntity.IpAddress);
                TempData["Msg"] = CommonMessage.Save;
            }
            else
            {
                int Id = AdminR.UpdateDepartMent(obj, Convert.ToInt32(UserEntity.UserID), OfficeEntity.IpAddress);

                if (Id == 1)
                {

                    TempData["Msg"] = CommonMessage.Update;
                }
                else
                    TempData["MsgInfo"] = CommonMessage.AlredyExist;
            }
            return RedirectToAction("DepartmentMaster", "Admin");
        }
        public JsonResult StatusChangeDepartmet(int Id)
        {
            HR.DBService.Repositories.AdminRepository AdminR = new DBService.Repositories.AdminRepository();
            int I = AdminR.UpdateDepartMentStatus(Id, OfficeEntity.IpAddress, Convert.ToInt32(UserEntity.UserID));
            var re = "ok";
            return Json(re, JsonRequestBehavior.AllowGet);
        }
        #endregion
        #region Designation
        public ActionResult DesignationMaster(DesignationModel obj, int? i)
        {
            if (!PageNotAccess())
            {
                return RedirectToAction("PageNotFound", "Common");
            }
            HR.DBService.Repositories.AdminRepository AdminR = new DBService.Repositories.AdminRepository();
            obj = AdminR.GetDesignationList(obj.DesignationSearch);
            using (var db = new HRDataEntities())
            {
                ViewBag.DepartmentId = new SelectList(db.tbl_DepartmentMaster.Where(x => x.Isactive == 1), "DepartmentId", "DepartmentName").ToList();
            }

            ModelState.Clear();

            return View(obj);
        }
        [HttpPost]
        public ActionResult DesignationMaster(DesignationModel obj)
        {
            TempData["Msg"] = "";
            HR.DBService.Repositories.AdminRepository AdminR = new DBService.Repositories.AdminRepository();
            if (obj.DesignationId == 0)
            {
                int Id = AdminR.InsertDesignation(obj, Convert.ToInt32(UserEntity.UserID), OfficeEntity.IpAddress);
                TempData["Msg"] = CommonMessage.Save;
            }
            else
            {
                int Id = AdminR.UpdateDesignation(obj, Convert.ToInt32(UserEntity.UserID), OfficeEntity.IpAddress);

                if (Id == 1)
                {

                    TempData["Msg"] = CommonMessage.Update;
                }
                else
                    TempData["MsgInfo"] = CommonMessage.AlredyExist;
            }
            return RedirectToAction("DesignationMaster", "Admin");
        }
        public JsonResult StatusChangeDesignation(int Id)
        {
            HR.DBService.Repositories.AdminRepository AdminR = new DBService.Repositories.AdminRepository();
            int I = AdminR.UpdateDesignationStatus(Id, OfficeEntity.IpAddress, Convert.ToInt32(UserEntity.UserID));
            var re = "ok";
            return Json(re, JsonRequestBehavior.AllowGet);
        }

        #endregion
        #region EductionType
        public ActionResult EducationType()
        {
            if (!PageNotAccess())
            {
                return RedirectToAction("PageNotFound", "Common");
            }
            EducationTypeModel obj = new EducationTypeModel();
            HR.DBService.Repositories.AdminRepository AdminR = new DBService.Repositories.AdminRepository();
            obj = AdminR.GetEducationTypeList(obj.EducationTypeSearch);
            ModelState.Clear();
            return View(obj);
        }
        [HttpPost]
        public ActionResult EducationType(EducationTypeModel obj)
        {
            TempData["Msg"] = "";
            HR.DBService.Repositories.AdminRepository AdminR = new DBService.Repositories.AdminRepository();
            if (obj.ETId == 0)
            {
                int Id = AdminR.InsertEducationType(obj, Convert.ToInt32(UserEntity.UserID), OfficeEntity.IpAddress);
                TempData["Msg"] = CommonMessage.Save;
            }
            else
            {
                int Id = AdminR.UpdateEducationType(obj.EducationType, Convert.ToInt32(UserEntity.UserID), OfficeEntity.IpAddress, obj.ETId);

                if (Id == 1)
                {

                    TempData["Msg"] = CommonMessage.Update;
                }
                else
                    TempData["MsgInfo"] = CommonMessage.AlredyExist;
            }
            return RedirectToAction("EducationType", "Admin");
        }
        public JsonResult EducationTypeStatusChange(int Id)
        {
            HR.DBService.Repositories.AdminRepository AdminR = new DBService.Repositories.AdminRepository();
            int I = AdminR.UpdateEducationTypeStatus(Id, OfficeEntity.IpAddress, Convert.ToInt32(UserEntity.UserID));
            var re = "ok";
            return Json(re, JsonRequestBehavior.AllowGet);
        }
        #endregion
        #region QualificationMaster
        public ActionResult QualificationMaster(QualificationModel obj, int? i)
        {
            if (!PageNotAccess())
            {
                return RedirectToAction("PageNotFound", "Common");
            }
            HR.DBService.Repositories.AdminRepository AdminR = new DBService.Repositories.AdminRepository();
            obj = AdminR.GetQualificationMasterList(obj.QualificationSearch);
            using (var db = new HRDataEntities())
            {
                ViewBag.EducationType = new SelectList(db.tbl_EducationTypeMaster.Where(x => x.Status == 1), "ETId", "EducationType").ToList();
            }

            ModelState.Clear();

            return View(obj);
        }
        [HttpPost]
        public ActionResult QualificationMaster(QualificationModel obj)
        {
            TempData["Msg"] = "";
            HR.DBService.Repositories.AdminRepository AdminR = new DBService.Repositories.AdminRepository();
            if (obj.QId == 0)
            {
                int Id = AdminR.InsertQualificationMaster(obj, Convert.ToInt32(UserEntity.UserID), OfficeEntity.IpAddress);
                TempData["Msg"] = CommonMessage.Save;
            }
            else
            {
                int Id = AdminR.UpdateQualificationMaster(obj, Convert.ToInt32(UserEntity.UserID), OfficeEntity.IpAddress);

                if (Id == 1)
                {

                    TempData["Msg"] = CommonMessage.Update;
                }
                else
                    TempData["MsgInfo"] = CommonMessage.AlredyExist;
            }
            return RedirectToAction("QualificationMaster", "Admin");
        }
        public JsonResult StatusChangeQualificationMaster(int Id)
        {
            HR.DBService.Repositories.AdminRepository AdminR = new DBService.Repositories.AdminRepository();
            int I = AdminR.UpdateQualificationMasterStatus(Id, OfficeEntity.IpAddress, Convert.ToInt32(UserEntity.UserID));
            var re = "ok";
            return Json(re, JsonRequestBehavior.AllowGet);
        }

        #endregion
        #region Employee Type
        public ActionResult EmployeeType()
        {
            if (!PageNotAccess())
            {
                return RedirectToAction("PageNotFound", "Common");
            }
            EmployeeTypeModel obj = new EmployeeTypeModel();
            HR.DBService.Repositories.AdminRepository AdminR = new DBService.Repositories.AdminRepository();
            obj = AdminR.GetEmployeeTypeList(obj.UserTypeSearch);
            ModelState.Clear();
            return View(obj);
        }
        [HttpPost]
        public ActionResult EmployeeType(EmployeeTypeModel obj)
        {
            TempData["Msg"] = "";
            HR.DBService.Repositories.AdminRepository AdminR = new DBService.Repositories.AdminRepository();
            if (obj.LTId == 0)
            {
                int Id = AdminR.InsertEmployeeType(obj, Convert.ToInt32(UserEntity.UserID), OfficeEntity.IpAddress);
                TempData["Msg"] = CommonMessage.Save;
            }
            else
            {
                int Id = AdminR.UpdateEmployeeType(obj, Convert.ToInt32(UserEntity.UserID), OfficeEntity.IpAddress);

                if (Id == 1)
                {

                    TempData["Msg"] = CommonMessage.Update;
                }
                else
                    TempData["MsgInfo"] = CommonMessage.AlredyExist;
            }
            return RedirectToAction("EmployeeType", "Admin");
        }
        public JsonResult EmployeeTypeStatusChange(int Id)
        {
            HR.DBService.Repositories.AdminRepository AdminR = new DBService.Repositories.AdminRepository();
            int I = AdminR.UpdateEmployeeTypeStatus(Id, OfficeEntity.IpAddress, Convert.ToInt32(UserEntity.UserID));
            var re = "ok";
            return Json(re, JsonRequestBehavior.AllowGet);
        }
        #endregion
        #region Update User Type
        public ActionResult UpdateUserType()
        {
            if (!PageNotAccess())
            {
                return RedirectToAction("PageNotFound", "Common");
            }
            EmployeeTypeModel obj = new EmployeeTypeModel();
            HR.DBService.Repositories.AdminRepository AdminR = new DBService.Repositories.AdminRepository();
            obj = AdminR.GetEmployeeUserTypeList(obj.DrpUsertype);
            using (var db = new HRDataEntities())
            {
                ViewBag.DrpUsertype = new SelectList(db.tbl_LoginUesrType.Where(x => x.IsActive == 1), "LTId", "UserType").ToList();
            }
            ModelState.Clear();
            return View(obj);
        }

        [HttpPost]
        public ActionResult UpdateUserType(EmployeeTypeModel obj)
        {
            TempData["Msg"] = "";
            HR.DBService.Repositories.AdminRepository AdminR = new DBService.Repositories.AdminRepository();
            if (obj.DrpUsertype > 0)
            {
                int Id = AdminR.UpdateEmployeeUserType(obj, Convert.ToInt32(UserEntity.UserID), OfficeEntity.IpAddress);
                TempData["Msg"] = CommonMessage.Update;
            }
            return RedirectToAction("UpdateUserType", "Admin");
        }

        #endregion
        #region MenuAcessMaster
        public ActionResult MenuAcessMaster(MenuAccessModel objMenuAcess)
        {
            if (!PageNotAccess())
            {
                return RedirectToAction("PageNotFound", "Common");
            }
            ViewBag.RoleId = AdminRepository.GetRoles();
            objMenuAcess = AdminRepository.GetListForMenuAccess(objMenuAcess.RoleId);
            objMenuAcess.RoleModelList = AdminRepository.GetRolesList();
            return View(objMenuAcess);
        }
        [HttpPost]
        public ActionResult MenuAcessMaster(MenuAccessModel objMenu, string ab)
        {
            string Result = "";
            for (int i = 0; i < objMenu.RoleModelList.Count; i++)
            {
                int RoleId = objMenu.RoleModelList[i].RoleId;
                if (RoleId != 0)
                {
                    Result = AdminRepository.UpdateMenuAccess(RoleId, objMenu.MenuId_N, UserEntity.UserID, OfficeEntity.IpAddress);
                }
            }
            TempData["Msg"] = Result;
            return Redirect(Request.UrlReferrer.AbsoluteUri);
        }
        public ActionResult BindRoleForMenuAccess(int MenuId)
        {
            MenuAccessModel objMenuAcess = new MenuAccessModel();
            objMenuAcess.RoleModelList = AdminRepository.GetRolesForMenuAccess(MenuId);
            return PartialView("_BindRoleForMenuAccess", objMenuAcess);
        }
        public ActionResult RemoveMenuAccess(int MenuId_N, int RoleId)
        {
            string result = AdminRepository.RemoveMenuAccess(RoleId, MenuId_N);
            TempData["Msg"] = result;
            return Redirect(Request.UrlReferrer.AbsoluteUri);
        }
        #endregion
        #region MenuMaster
        public ActionResult MenuMaster(MenuMasterModel objMenu)
        {
            if (!PageNotAccess())
            {
                return RedirectToAction("PageNotFound", "Common");
            }
            objMenu = AdminRepository.GetMenuList(objMenu.MenuNameS);
            ViewBag.SubMenuId = AdminRepository.ParentMenu();
            return View(objMenu);
        }
        [HttpPost]
        public ActionResult MenuMaster(MenuMasterModel objMenu, string ab)
        {
            int UserId = Convert.ToInt32(UserEntity.UserID);
            string Result = "";
            if (objMenu.Id == 0)
            {
                Result = AdminRepository.CreateNewMenu(objMenu.URL, objMenu.DisplayName, objMenu.SubMenuId, 1, objMenu.SortOrder, UserId, OfficeEntity.IpAddress, objMenu.MenuType);
            }
            else
            {
                Result = AdminRepository.UpdateMenu(objMenu.Id, objMenu.URL, objMenu.DisplayName, objMenu.SubMenuId, 1, objMenu.SortOrder,
                    UserId, OfficeEntity.IpAddress, objMenu.MenuType);
            }
            TempData["Msg"] = Result;
            return Redirect(Request.UrlReferrer.AbsoluteUri);
        }
        public JsonResult GetMenuDetail(int Id)
        {
            MenuDetail obj = new MenuDetail();
            obj = AdminRepository.GetMenuDetail(Id);
            return Json(obj, JsonRequestBehavior.AllowGet);
        }
        public JsonResult ChangeMenuStatus(int Id)
        {
            string Result = AdminRepository.ChangeMenuStatus(Id);
            return Json(Result, JsonRequestBehavior.AllowGet);
        }
        #endregion
        #region Role Master
        public ActionResult RoleMaster(string DisplayNameS)
        {
            RoleMasterModel objmenu = new RoleMasterModel();
            if (DisplayNameS != "")
                objmenu.DisplayNameS = DisplayNameS;


            AdminRepository Aifno = new AdminRepository();
            objmenu.RoleMasterModelList = Aifno.GetRoleMaster(objmenu);
            objmenu.CreateBy = Convert.ToInt32(Session["UserID"]);
            return View(objmenu);
        }
        [HttpPost]
        public ActionResult RoleMaster(RoleMasterModel objmenu)
        {
            objmenu.CreateBy = Convert.ToInt32(Session["UserID"]);
            string result = "";
            try
            {
                AdminRepository Ainfo = new AdminRepository();

                if (objmenu.RoleID == 0)
                {
                    result = Ainfo.CreateRoleMaster(objmenu, Convert.ToInt32(UserEntity.UserID), OfficeEntity.IpAddress);
                    TempData["Msg"] = result;
                    return RedirectToAction("RoleMaster");
                }
                else if (Ainfo.GetCheckActiveRoleMaster(objmenu.RoleID) == true && objmenu.IsActive == "I")
                {
                    result = Ainfo.UpdateRoleMaster(objmenu, Convert.ToInt32(UserEntity.UserID), OfficeEntity.IpAddress);
                    TempData["Msg"] = result;
                    return RedirectToAction("RoleMaster");

                }
                else
                {
                    TempData["Msg"] = "Role status cannot be chanage because role already assign to employee";
                    return RedirectToAction("RoleMaster");
                }
            }
            catch (Exception ex)
            {
                string error = ex.Message;
                TempData["Msg"] = CommonMessage.Catchmsg;
                return View(objmenu);
            }

        }

        public JsonResult EditRoleMasterDetail(int id)
        {
            List<tbl_RoleMaster> result = new List<tbl_RoleMaster>();
            using (var ctx = new HRDataEntities())
            {
                result = ctx.tbl_RoleMaster.Where(x => x.RoleID == id).ToList();
            }
            if (result != null)
            {
                var result1 = (from s in result
                               select new
                               {
                                   RoleID = s.RoleID,
                                   RoleName = s.RoleName,
                                   RoleDescription = s.RoleDescription,
                                   IsActive = s.IsActive
                               }).FirstOrDefault();
                return Json(result1, JsonRequestBehavior.AllowGet);
            }
            else
            {
                return Json(result.FirstOrDefault(), JsonRequestBehavior.AllowGet);
            }
        }

        #endregion
        #region RoleMap Master
        public ActionResult RoleMapMaster(string SearchString, RoleMapModel obj)
        {

            using (var ctx = new HRDataEntities())
            {
                ViewBag.RoleId = new SelectList(ctx.tbl_RoleMaster.Where(x => x.IsActive == "A").ToList(), "RoleId", "RoleName").OrderBy(x => x.Text);
                ViewBag.UserId = new SelectList(ctx.tbl_UserDetail.ToList(), "EmpId", "Empname");
            }
            obj.RollType = Convert.ToInt32(Session["RollId"]);
            AdminRepository Ainfo = new AdminRepository();
            obj.RoleMaplist = Ainfo.GetRoleMapUserList(obj);

            if (obj.RoleMaplist.Count == 0)
            {
                TempData["msg2"] = "Record Not Found";
            }

            return View(obj);

        }
        [HttpPost]
        public ActionResult RoleMapMaster(RoleMapModel obj)
        {

            try
            {
                AdminRepository Ainfo = new AdminRepository();
                string result = Ainfo.CreateUpdateUserRoleMapping(obj, OfficeEntity.IpAddress, Convert.ToInt32(UserEntity.UserID));
                TempData["Msg"] = result;
                return RedirectToAction("RoleMapMaster");
            }
            catch (Exception ex)
            {
                string error = ex.Message;
                TempData["Msg"] = CommonMessage.Catchmsg;
                return RedirectToAction("RoleMapMaster");
            }
        }
        public JsonResult GetRoleId(int Id)
        {
            HRDataEntities ctx1 = new HRDataEntities();
            var rls = ctx1.tbl_RoleMapping.Where(x => x.UserId == Id).Select(z => z.RoleId).ToList();

            var result = ctx1.tbl_RoleMaster.Where(x => !rls.Contains(x.RoleID)).ToList();

            return Json(new SelectList(result.ToArray(), "RoleId", "RoleName"), JsonRequestBehavior.AllowGet);
        }

        public JsonResult EditRoleMaPMasterDetail(int id)
        {
            HRDataEntities ctx11 = new HRDataEntities();
            var result = ctx11.tbl_RoleMapping.Where(x => x.MapId == id).ToList();
            if (result != null)
            {
                var result1 = (from s in result
                               select new
                               {
                                   MapId = s.MapId,
                                   RoleId = s.RoleId,
                                   UserId = s.UserId
                               }).FirstOrDefault();
                return Json(result1, JsonRequestBehavior.AllowGet);
            }
            else
            {
                return Json(result.FirstOrDefault(), JsonRequestBehavior.AllowGet);
            }
        }
        public ActionResult DeleteRoleMapping(int? Id)
        {
            try
            {
                using (var db = new HRDataEntities())
                {
                    var editdata = db.tbl_RoleMapping.Find(Id);
                    db.tbl_RoleMapping.Remove(editdata);
                    db.SaveChanges();
                    TempData["Msg"] = CommonMessage.Deleted;

                }
                return RedirectToAction("RoleMapMaster");
            }
            catch (Exception ex)
            {
                string error = ex.Message;
            }
            return RedirectToAction("RoleMapMaster");

        }
        #endregion
        #region DepartmentGovt
        public ActionResult DepartmentGovt(DepartmentGovtModel obj)
        {

            obj = AdminRepository.GetListDepartmentGovt(obj.DeptName);

            return View(obj);
        }
        [HttpPost]
        public ActionResult DepartmentGovt(DepartmentGovtModel obj, string ab)
        {
            string result = AdminRepository.InsertDepartmentGovt(obj.DeptNameAdd, UserEntity.UserID, OfficeEntity.IpAddress);
            TempData["Msg"] = result;
            return Redirect(Request.UrlReferrer.AbsoluteUri);
        }
        public ActionResult UpdateDepartmentGovt(DepartmentGovtModel obj)
        {
            string result = AdminRepository.UpdateDepartmentGovt(obj.TypeId, obj.DeptNameAdd, UserEntity.UserID, OfficeEntity.IpAddress);
            TempData["Msg"] = result;
            return Redirect(Request.UrlReferrer.AbsoluteUri);
        }
        #endregion


        #region UpdateAttendance


        public ActionResult GetUsersByActiveStatus(int? active)
        {


            using (var db = new HRDataEntities())
            {
                int?[] arrId = { 1, 2 };
                IQueryable<tbl_UserDetail> usersQuery = db.tbl_UserDetail.Where(x => arrId.Contains(x.UserType));
                if (active == 1)
                {
                    usersQuery = usersQuery.Where(x => x.IsActive == 1 && x.InJob == 1);
                }
                else if (active == 0)
                {
                    usersQuery = usersQuery.Where(x => x.IsActive == 1 && x.InJob == 0);
                }
                else
                {
                    usersQuery = usersQuery.Where(x => x.IsActive == 1);
                }
                var users = usersQuery.OrderBy(x => x.EmpName)
                                      .Select(x => new { x.EmpId, x.EmpName })
                                      .ToList();
                return Json(users, JsonRequestBehavior.AllowGet);
            }
        }






        public ActionResult UpdateEmployeeAttendance(UpdateEmployeeAttendance obj, string Search)
        {
            if (obj.Status == null)
                obj.Status = 2;
            ViewBag.Active = new SelectList(SharedDropDown.GetActiveInactive(), "Value", "Text", obj.Active).ToList();
            ViewBag.Status = new SelectList(SharedDropDown.GetAStatus(), "Value", "Text", obj.Status).ToList();
            ViewBag.UpdateStatus = new SelectList(SharedDropDown.GetStatusDD(), "Value", "Text").ToList();

            if (obj.DDYear == 0)
            {
                obj.DDYear = DateTime.Now.Year;

            }
            if (obj.DDMonth == 0)
            {
                //if (DateTime.Now.Month == 1)
                //{
                //    obj.DDMonth = 12;
                //    obj.DDYear = DateTime.Now.Year - 1;
                //}
                //else
                //{
                //    obj.DDMonth = DateTime.Now.Month - 1;
                //}
                obj.DDMonth = DateTime.Now.Month;
            }
            if (obj.DDYear == DateTime.Now.Year)
            {
                if (DateTime.Now.Month == 1)
                {
                    ViewBag.DDMonth = new SelectList(SharedDropDown.GetMonth(), "Value", "Text", obj.DDMonth).ToList();
                }
                else
                {
                    ViewBag.DDMonth = new SelectList(SharedDropDown.GetMonth().Where(x => Convert.ToInt16(x.Value) <= DateTime.Now.Month), "Value", "Text", obj.DDMonth).ToList();
                }
            }
            else
            {
                ViewBag.DDMonth = new SelectList(SharedDropDown.GetMonth(), "Value", "Text").ToList();
            }

            ViewBag.DDYear = new SelectList(SharedDropDown.GetYear().Where(x => Convert.ToInt32(x.Value) <= DateTime.Now.Year), "Value", "Text", obj.DDYear).ToList();

            using (var db = new HRDataEntities())

            {

            }


            //{
            //    int?[] arrId = { 1, 2 };
            //    // Yahan filter lagayen Active ke hisaab se
            //    int activeValue = obj.Active ?? -1; // agar null ho to -1
            //    IQueryable<tbl_UserDetail> usersQuery = db.tbl_UserDetail.Where(x => arrId.Contains(x.UserType));
            //    if (activeValue == 1)
            //    {
            //        // Active selected, InJob = 1 wale users
            //        usersQuery = usersQuery.Where(x => x.IsActive == 1 && x.InJob == 1);
            //    }
            //    else if (activeValue == 0)
            //    {
            //        // InActive selected, InJob = 0 wale users
            //        usersQuery = usersQuery.Where(x => x.IsActive == 1 && x.InJob == 0);
            //    }
            //    else
            //    {
            //        // --All-- selected, sirf IsActive = 1 wale users
            //        usersQuery = usersQuery.Where(x => x.IsActive == 1);
            //    }
            //}
            if (obj.Active == 1 || obj.Active == null)
            {
                int?[] arrId = { 1, 2 };
                //ViewBag.UEmpId = new SelectList(db.tbl_UserDetail.Where(x => x.IsActive == 1 && x.InJob == 1 && arrId.Contains(x.UserType)).OrderBy(x => x.EmpName).ToList(), "EmpId", "EmpName", obj.EmpId);
                ViewBag.UEmpId = new SelectList(db.tbl_UserDetail.Where(x => x.IsActive == 1 && arrId.Contains(x.UserType) && x.InJob == 1).OrderBy(x => x.EmpName).ToList(), "EmpId", "EmpName", obj.EmpId);
            }
            else
            {
                int?[] arrId = { 1, 2 };
                //ViewBag.UEmpId = new SelectList(db.tbl_UserDetail.Where(x => x.IsActive == 1 && x.InJob == 1 && arrId.Contains(x.UserType)).OrderBy(x => x.EmpName).ToList(), "EmpId", "EmpName", obj.EmpId);
                ViewBag.UEmpId = new SelectList(db.tbl_UserDetail.Where(x => x.IsActive == 1 && arrId.Contains(x.UserType) && x.InJob == 0).OrderBy(x => x.EmpName).ToList(), "EmpId", "EmpName", obj.EmpId);

            }
            if (!string.IsNullOrEmpty(obj.Search))
            {
                obj = AdminRepository.GetListUpdateAttendance_new(obj.UEmpId, obj.Status, UserEntity.UserID, obj.DDMonth, obj.DDYear);
            }

            obj.IsAdmin = Convert.ToInt32(UserEntity.UserID);
            return View(obj);
        }
        [HttpPost]
        public ActionResult UpdateEmployeeAttendance(UpdateEmployeeAttendance obj)
        {
            for (int i = 0; i < obj.AttendanceReportList.Count; i++)
            {
                bool IsSelected = obj.AttendanceReportList[i].IsSelected;
                if (IsSelected == true)
                {
                    int EmpId = obj.AttendanceReportList[i].EmpId;
                    string WorkDate = obj.AttendanceReportList[i].WorkDate;
                    string result = AdminRepository.PostUpdateAttendance(EmpId, WorkDate, obj.UpdateStatus, UserEntity.UserID);
                    TempData["Msg"] = result;
                }
            }
            return Redirect(Request.UrlReferrer.AbsoluteUri);

        }
        #endregion


        #region User Bank Detail Approve By Admin
        public ActionResult BankApproval(BankModel obj)
        {
            ModelState.Clear();
            using (var db = new HRDataEntities())
            {
                ViewBag.EmpId = new SelectList(db.tbl_UserDetail.Where(x => x.IsActive == 1 && x.InJob == 1).OrderBy(x => x.EmpName), "EmpId", "EmpName", obj.EmpId).ToList();
                ViewBag.ApprovedId = new SelectList(SharedDropDown.GetApprovalType(), "Value", "Text", obj.ApprovedId).ToList();
            }
            HR.DBService.Repositories.UserInfoRepository UInfo = new DBService.Repositories.UserInfoRepository();

            if (obj.Search != null)
            {
                obj.bankLists = UInfo.GetUserBankApprovalList(obj.EmpId, obj.ApprovedId);
            }
            //else
            //{
            //    obj.bankLists = UInfo.GetUserBankApprovalList(0, 0);
            //}

            ModelState.Clear();
            return View(obj);
        }
        [HttpPost]
        public ActionResult BankApproval(BankModel obj, string SaveAll)
        {
            HR.DBService.Repositories.UserInfoRepository UInfo = new DBService.Repositories.UserInfoRepository();
            if (SaveAll == "saveall")
            {
                foreach (var item in obj.bankLists.ToList())
                {
                    if (item.ApprovedId == true)
                    {
                        string os = UInfo.ApprovedBankData(item.UpdateId, Convert.ToInt32(UserEntity.UserID), item.EmpId, OfficeEntity.IpAddress);
                        TempData["msg"] = CommonMessage.Approved;
                    }
                }
            }
            return RedirectToAction("BankApproval", "Admin");
        }

        #endregion
        #region User Address Detail Approve By Admin
        public ActionResult AddressApproval(UserAddressModel obj)
        {
            ModelState.Clear();
            using (var db = new HRDataEntities())
            {
                ViewBag.EmpId = new SelectList(db.tbl_UserDetail.Where(x => x.IsActive == 1 && x.InJob == 1).OrderBy(x => x.EmpName), "EmpId", "EmpName", obj.EmpId).ToList();
                ViewBag.ApprovedId = new SelectList(SharedDropDown.GetApprovalType(), "Value", "Text", obj.ApprovedId).ToList();
            }
            HR.DBService.Repositories.UserInfoRepository UInfo = new DBService.Repositories.UserInfoRepository();

            if (obj.Search != null)
            {
                obj.AddressLists = UInfo.GetUserAddressApprovalList(obj.EmpId, obj.ApprovedId);
            }
            //else
            //{
            //    obj.bankLists = UInfo.GetUserBankApprovalList(0, 0);
            //}

            ModelState.Clear();
            return View(obj);
        }
        [HttpPost]
        public ActionResult AddressApproval(UserAddressModel obj, string SaveAll)
        {
            HR.DBService.Repositories.UserInfoRepository UInfo = new DBService.Repositories.UserInfoRepository();
            if (SaveAll == "saveall")
            {
                foreach (var item in obj.AddressLists.ToList())
                {
                    if (item.ApprovedId == true)
                    {
                        string os = UInfo.ApprovedAddressDetailData(item.UpdateId, Convert.ToInt32(UserEntity.UserID), item.EmpId, OfficeEntity.IpAddress);
                        TempData["msg"] = CommonMessage.Approved;
                    }
                }
            }
            return RedirectToAction("AddressApproval", "Admin");
        }

        #endregion
        #region User Other Detail Approve By Admin
        public ActionResult OtherDetailApproval(UserOtherDetailModel obj)
        {
            ModelState.Clear();
            using (var db = new HRDataEntities())
            {
                ViewBag.EmpId = new SelectList(db.tbl_UserDetail.Where(x => x.IsActive == 1 && x.InJob == 1).OrderBy(x => x.EmpName), "EmpId", "EmpName", obj.EmpId).ToList();
                ViewBag.ApprovedId = new SelectList(SharedDropDown.GetApprovalType(), "Value", "Text", obj.ApprovedId).ToList();
            }
            HR.DBService.Repositories.UserInfoRepository UInfo = new DBService.Repositories.UserInfoRepository();

            if (obj.Search != null)
            {
                obj.UserOtherDetailLists = UInfo.GetUserOtherApprovalList(obj.EmpId, obj.ApprovedId);
            }
            //else
            //{
            //    obj.bankLists = UInfo.GetUserBankApprovalList(0, 0);
            //}

            ModelState.Clear();
            return View(obj);
        }
        [HttpPost]
        public ActionResult OtherDetailApproval(UserOtherDetailModel obj, string SaveAll)
        {
            HR.DBService.Repositories.UserInfoRepository UInfo = new DBService.Repositories.UserInfoRepository();
            if (SaveAll == "saveall")
            {
                foreach (var item in obj.UserOtherDetailLists.ToList())
                {
                    if (item.ApprovedId == true)
                    {
                        string os = UInfo.ApprovedOtherDetailData(item.UpdateId, Convert.ToInt32(UserEntity.UserID), item.EmpId, OfficeEntity.IpAddress);
                        TempData["msg"] = CommonMessage.Approved;
                    }
                }
            }
            return RedirectToAction("OtherDetailApproval", "Admin");
        }
        #endregion
        #region User Detail Approve By Admin
        public ActionResult UserDetailApproval(AddUserModel obj)
        {
            ModelState.Clear();
            using (var db = new HRDataEntities())
            {
                ViewBag.EmpId = new SelectList(db.tbl_UserDetail.Where(x => x.IsActive == 1 && x.InJob == 1).OrderBy(x => x.EmpName), "EmpId", "EmpName", obj.EmpId).ToList();
                ViewBag.ApprovedId = new SelectList(SharedDropDown.GetApprovalType(), "Value", "Text", obj.ApprovedId).ToList();
                ViewBag.RoleId = new SelectList(db.tbl_RoleMaster.Where(x => x.IsActive == "A"), "RoleId", "RoleName").OrderBy(x => x.Text).ToList();
            }
            HR.DBService.Repositories.UserInfoRepository UInfo = new DBService.Repositories.UserInfoRepository();

            if (obj.Search != null)
            {
                obj.UserLists = UInfo.GetUserApprovalList(obj.EmpId, obj.ApprovedId);
            }
            //else
            //{
            //    obj.bankLists = UInfo.GetUserBankApprovalList(0, 0);
            //}

            ModelState.Clear();
            return View(obj);
        }
        [HttpPost]
        public ActionResult UserDetailApproval(AddUserModel obj, string SaveAll)
        {
            HR.DBService.Repositories.UserInfoRepository UInfo = new DBService.Repositories.UserInfoRepository();
            if (obj.EmpIdUpdate != 0)
            {
                string os = UInfo.ApprovedUserDetailData(Convert.ToInt32(UserEntity.UserID), obj.EmpIdUpdate, OfficeEntity.IpAddress, obj.RoleId);
                TempData["msg"] = CommonMessage.Approved;
            }
            return RedirectToAction("UserDetailApproval", "Admin");
        }

        #endregion
        #region Emp Code Update Approve By Admin
        public ActionResult EmpCodeApproval(AddUserModel obj)
        {
            ModelState.Clear();
            using (var db = new HRDataEntities())
            {
                ViewBag.EmpId = new SelectList(db.tbl_UserDetail.Where(x => x.IsActive == 1 && x.InJob == 1).OrderBy(x => x.EmpName).ToList(), "EmpId", "EmpName", obj.EmpId).ToList();
                ViewBag.ApprovedId = new SelectList(SharedDropDown.GetApprovalType(), "Value", "Text", obj.ApprovedId).ToList();
                ViewBag.RoleId = new SelectList(db.tbl_RoleMaster.Where(x => x.IsActive == "A").ToList(), "RoleId", "RoleName").OrderBy(x => x.Text);
            }
            HR.DBService.Repositories.UserInfoRepository UInfo = new DBService.Repositories.UserInfoRepository();

            if (obj.Search != null)
            {
                obj.UserLists = UInfo.GetEMpCodeApprovalList(obj.EmpId, obj.ApprovedId);
            }
            //else
            //{
            //    obj.bankLists = UInfo.GetUserBankApprovalList(0, 0);
            //}

            ModelState.Clear();
            return View(obj);
        }
        [HttpPost]
        public ActionResult EmpCodeApproval(AddUserModel obj, string SaveAll)
        {
            HR.DBService.Repositories.UserInfoRepository UInfo = new DBService.Repositories.UserInfoRepository();
            if (obj.EmpIdUpdate != 0)
            {
                string os = UInfo.ApprovedEmpcodeData(Convert.ToInt32(UserEntity.UserID), obj.EmpIdUpdate, OfficeEntity.IpAddress, obj.DOJ, obj.RoleId);
                TempData["msg"] = CommonMessage.Approved;
            }
            return Redirect(Request.UrlReferrer.AbsoluteUri);
        }

        #endregion

        #region HolidayMaster
        public ActionResult HolidayMaster(HolidayMasterModel obj)
        {

            obj.Year = obj.Year == 0 ? System.DateTime.Now.Year : obj.Year;
            ViewBag.Month = new SelectList(SharedDropDown.GetMonth(), "Value", "Text", obj.Month).ToList();
            ViewBag.Year = new SelectList(SharedDropDown.GetYear(), "Value", "Text", obj.Year).ToList();
            ViewBag.Pertainto = AdminRepository.GetHolidayTypeDD(null);

            ViewBag.HolidayType = new List<SelectListItem>
{
    new SelectListItem { Text = "Select", Value = "" },
    new SelectListItem { Text = "Gazetted", Value = "GH" },
    new SelectListItem { Text = "Restricted", Value = "RH" }
};

            obj = AdminRepository.GetHoliday(obj.Month, obj.Year, obj.Pertainto, obj.HolidayType);
            return View(obj);
        }

        [HttpPost]
        public ActionResult HolidayMaster(HolidayMasterModel obj, string ab)
        {
            for (int i = 0; i < obj.TypeData.Count; i++)
            {
                if (obj.TypeData[i].IsCheked == true)
                {
                    int TypeId = obj.TypeData[i].TypeId;
                    string result = AdminRepository.CreateHoliday(obj.HolidayDate, TypeId, obj.HoliDayName, UserEntity.UserID, OfficeEntity.IpAddress, obj.HolidayType);
                    TempData["Msg"] = result;
                }
            }
            return Redirect(Request.UrlReferrer.AbsoluteUri);
        }


        public ActionResult UpdateHoliday(HolidayMasterModel obj)
        {

            string result = AdminRepository.UpdateHoliday(obj, UserEntity.UserID, OfficeEntity.IpAddress);

            TempData["Msg"] = result;
            return Redirect(Request.UrlReferrer.AbsoluteUri);
        }

        #endregion

        #region UpdateTaskByAdmin
        public ActionResult UpdateTask(UpdateTaskModel objTask)
        {
            objTask = AdminRepository.GetListUpdateTask(objTask.WorkDate, objTask.EmpId);
            ViewBag.EmpId = AdminRepository.GetActiveEmployee(objTask.EmpId);
            return View(objTask);
        }
        [HttpPost]
        public ActionResult UpdateTask(UpdateTaskModel objTask, string ab)
        {
            string result = AdminRepository.PostListUpdateTask(objTask.TaskId, objTask.Remark, objTask.ExpectedTime);
            TempData["Msg"] = result;
            return Redirect(Request.UrlReferrer.AbsoluteUri);
        }
        #endregion

        #region WorkLocationMapping
        public ActionResult WorkLocationMapping(WorkLocationMappingModel obj, string btnsearch)
        {
            ViewBag.EmpId = new SelectList(AdminRepository.GetActiveEmployee(obj.EmpId), "Value", "Text", obj.EmpId);
            // ViewBag.EmpId = AdminRepository.GetActiveEmployee(null).ToList();
            ViewBag.LocationId = AdminRepository.GetWorkLocationDD(null).ToList();
            if (btnsearch == "Search")
            {
                obj = AdminRepository.GetWorkLocationMappingList(obj.EmpId);
            }
            return View(obj);
        }
        [HttpPost]
        public ActionResult WorklocationMapping(WorkLocationMappingModel obj)
        {
            string result = AdminRepository.InsertWorkLocationMapping(obj.FromDate, obj.EmpId, obj.LocationId, UserEntity.UserID, OfficeEntity.IpAddress);
            TempData["Msg"] = result;
            return Redirect(Request.UrlReferrer.AbsoluteUri);
        }
        public ActionResult ChanageWorklocationMapping(WorkLocationMappingModel obj)
        {
            string result = AdminRepository.ChanageWorklocation(obj.EmpId, obj.LocationId, obj.FromDate, UserEntity.UserID);
            TempData["Msg"] = result;
            return Redirect(Request.UrlReferrer.AbsoluteUri);
        }
        #endregion

        #region WorkLocationMaster
        public ActionResult WorkLocationMaster(WorkLocationModel obj)
        {
            obj = AdminRepository.GetWorkLocation(obj.LocationNameS);
            return View(obj);
        }
        [HttpPost]
        public ActionResult WorkLocationMaster(WorkLocationModel obj, string ab)
        {
            string result = AdminRepository.CreateWorkLocation(obj.LocationName, UserEntity.UserID, OfficeEntity.IpAddress);
            TempData["Msg"] = result;
            return Redirect(Request.UrlReferrer.AbsoluteUri);
        }
        public ActionResult UpdateWorkLocation(WorkLocationModel obj)
        {
            string result = AdminRepository.UpdateWorkLocation(obj.LocationId, obj.LocationName, UserEntity.UserID, OfficeEntity.IpAddress);
            TempData["Msg"] = result;
            return Redirect(Request.UrlReferrer.AbsoluteUri);
        }
        public JsonResult StatusWorkLocation(int Id)
        {
            var result = AdminRepository.UpdateLocationStatus(Id);
            return Json(result, JsonRequestBehavior.AllowGet);
        }
        public JsonResult EditLocation(int LocationId)
        {
            var result = AdminRepository.GetLocationById(LocationId);
            return Json(result, JsonRequestBehavior.AllowGet);
        }
        #endregion
        #region Email Credential - Master
        [HttpGet]
        public ActionResult AddEmailCredential(string SearchFromAddress, string SearchBCCAddress, string SearchSmtpServer)
        {
            //if (!PageNotAccess())
            //{
            //    return RedirectToAction("PageNotFound", "Common");
            //}
            EmailCredentialModel _obj = new EmailCredentialModel();
            int Type = 5;
            int ID = _obj.ID;
            string FromAddress = SearchFromAddress;
            string BCCAddress = SearchBCCAddress;
            string SmtpServer = SearchSmtpServer;
            int Port = _obj.Port;
            string Username = _obj.Username;
            string Password = _obj.Password;
            int MailType = _obj.MailType;
            int IsActive = _obj.IsActive;
            int? CreateBy = UserEntity.UserID;
            string IPAddress = Request.ServerVariables["REMOTE_ADDR"].ToString();

            HRDataEntities db = new HRDataEntities();
            var parameters = new object[] { Type, ID, FromAddress, BCCAddress, SmtpServer, Port, Username, Password, MailType, IsActive, CreateBy, IPAddress };
            var result1 = db.Database.SqlQuery<EmailCredentialEDetails>("exec SP_User_EmailCredentialUpdation {0},{1},{2},{3},{4},{5},{6},{7},{8},{9},{10},{11}", parameters).ToList();
            _obj.EmailCredentialList = (from s in result1
                                        select new EmailCredentialEDetails
                                        {
                                            ID = s.ID,
                                            FromAddress = s.FromAddress,
                                            BCCAddress = s.BCCAddress,
                                            SmtpServer = s.SmtpServer,
                                            Port = s.Port,
                                            Username = s.Username,
                                            Password = s.Password,
                                            MailType = s.MailType,
                                            MailTypeTxt = s.MailTypeTxt,
                                            IsActive = s.IsActive
                                        }).ToList();
            return View(_obj);
        }
        [HttpPost]
        public ActionResult AddEmailCredential(EmailCredentialModel _obj)
        {
            if (_obj.ID == 0)
            {
                int Type = 1;
                int ID = _obj.ID;
                string FromAddress = _obj.FromAddress;
                string BCCAddress = _obj.BCCAddress;
                string SmtpServer = _obj.SmtpServer;
                int Port = _obj.Port;
                string Username = _obj.Username;
                string Password = _obj.Password;
                int MailType = _obj.MailType;
                int IsActive = _obj.IsActive;
                int? CreateBy = UserEntity.UserID;
                string IPAddress = Request.ServerVariables["REMOTE_ADDR"].ToString();

                HRDataEntities db = new HRDataEntities();
                var parameters = new object[] { Type, ID, FromAddress, BCCAddress, SmtpServer, Port, Username, Password, MailType, IsActive, CreateBy, IPAddress };
                var result1 = db.Database.SqlQuery<EmailCredentialEDetails>("exec SP_User_EmailCredentialUpdation {0},{1},{2},{3},{4},{5},{6},{7},{8},{9},{10},{11}", parameters).FirstOrDefault();

                TempData["Msg"] = "Saved Successfully.";

            }
            else
            {
                int Type = 2;
                int ID = _obj.ID;
                string FromAddress = _obj.FromAddress;
                string BCCAddress = _obj.BCCAddress;
                string SmtpServer = _obj.SmtpServer;
                int Port = _obj.Port;
                string Username = _obj.Username;
                string Password = _obj.Password;
                int MailType = _obj.MailType;
                int IsActive = _obj.IsActive;
                int? CreateBy = UserEntity.UserID;
                string IPAddress = Request.ServerVariables["REMOTE_ADDR"].ToString();

                HRDataEntities db = new HRDataEntities();
                var parameters = new object[] { Type, ID, FromAddress, BCCAddress, SmtpServer, Port, Username, Password, MailType, IsActive, CreateBy, IPAddress };
                var result1 = db.Database.SqlQuery<EmailCredentialEDetails>("exec SP_User_EmailCredentialUpdation {0},{1},{2},{3},{4},{5},{6},{7},{8},{9},{10},{11}", parameters).FirstOrDefault();

                TempData["Msg"] = CommonMessage.Update;
            }
            ModelState.Clear();
            return Redirect(Request.UrlReferrer.AbsoluteUri);
        }
        public JsonResult GetEmailCredentialForAddEdit(int id)
        {
            EmailCredentialModel _obj = new EmailCredentialModel();
            if (id != 0)
            {
                int Type = 4;
                int ID = id;
                string FromAddress = _obj.FromAddress;
                string BCCAddress = _obj.BCCAddress;
                string SmtpServer = _obj.SmtpServer;
                int Port = _obj.Port;
                string Username = _obj.Username;
                string Password = _obj.Password;
                int MailType = _obj.MailType;
                int IsActive = _obj.IsActive;
                int? CreateBy = UserEntity.UserID;
                string IPAddress = Request.ServerVariables["REMOTE_ADDR"].ToString();

                HRDataEntities db = new HRDataEntities();
                var parameters = new object[] { Type, ID, FromAddress, BCCAddress, SmtpServer, Port, Username, Password, MailType, IsActive, CreateBy, IPAddress };
                var result1 = db.Database.SqlQuery<EmailCredentialEDetails>("exec SP_User_EmailCredentialUpdation {0},{1},{2},{3},{4},{5},{6},{7},{8},{9},{10},{11}", parameters).FirstOrDefault();

                _obj.ID = result1.ID;
                _obj.FromAddress = result1.FromAddress;
                _obj.BCCAddress = result1.BCCAddress;
                _obj.SmtpServer = result1.SmtpServer;
                _obj.Port = result1.Port;
                _obj.Username = result1.Username;
                _obj.Password = result1.Password;
                _obj.MailType = result1.MailType;
                _obj.IsActive = result1.IsActive;
            }
            else
            {
                _obj.ID = 0;
                _obj.FromAddress = "";
                _obj.BCCAddress = "";
                _obj.SmtpServer = "";
                _obj.Port = 0;
                _obj.Username = "";
                _obj.Password = "";
                _obj.MailType = 0;
                _obj.IsActive = 0;
            }
            return Json(_obj, JsonRequestBehavior.AllowGet);
        }
        public ActionResult EmailCredentialChangeStatus(int P_ID, int IsActive, int MailType)
        {
            int Type = 3;
            int ID = P_ID;
            string FromAddress = "";
            string BCCAddress = "";
            string SmtpServer = "";
            int Port = 0;
            string Username = "";
            string Password = "";

            int? CreateBy = UserEntity.UserID;
            string IPAddress = Request.ServerVariables["REMOTE_ADDR"].ToString();

            HRDataEntities db = new HRDataEntities();
            var parameters = new object[] { Type, ID, FromAddress, BCCAddress, SmtpServer, Port, Username, Password, MailType, IsActive, CreateBy, IPAddress };
            var result1 = db.Database.SqlQuery<EmailCredentialEDetails>("exec SP_User_EmailCredentialUpdation {0},{1},{2},{3},{4},{5},{6},{7},{8},{9},{10},{11}", parameters).FirstOrDefault();

            TempData["Msg"] = "Status Changed Successfully";

            return Redirect(Request.UrlReferrer.AbsoluteUri);
        }
        #endregion
        #region PhysicalPath - Master
        [HttpGet]
        public ActionResult AddPhysicalPath(string SearchPhysicalName)
        {
            //if (!PageNotAccess())
            //{
            //    return RedirectToAction("PageNotFound", "Common");
            //}
            PhysicalPathEModel _obj = new PhysicalPathEModel();
            int Type = 5;
            int ID = _obj.ID;
            string PhysicalName = SearchPhysicalName;
            string PhysicalData = _obj.PhysicalData;
            int? CreateBy = UserEntity.UserID;
            string IPAddress = Request.ServerVariables["REMOTE_ADDR"].ToString();

            HRDataEntities db = new HRDataEntities();
            var parameters = new object[] { Type, ID, PhysicalName, PhysicalData, CreateBy, IPAddress };
            var result1 = db.Database.SqlQuery<PhysicalPathEModelDetails>("exec SP_User_PhysicalPathUpdation {0},{1},{2},{3},{4},{5}", parameters).ToList();
            _obj.PhysicalPathList = (from s in result1
                                     select new PhysicalPathEModelDetails
                                     {
                                         ID = s.ID,
                                         PhysicalName = s.PhysicalName,
                                         PhysicalData = (s.PhysicalData == "" ? "" : QueryStringModule.DecryptPass(s.PhysicalData))
                                     }).ToList();
            //_obj.PhysicalPath = "";
            return View(_obj);

        }
        [HttpPost]
        public ActionResult AddPhysicalPath(PhysicalPathEModel _obj)
        {
            if (_obj.ID == 0)
            {
                int Type = 1;
                int ID = _obj.ID;
                string PhysicalName = _obj.PhysicalName;
                string PhysicalData = QueryStringModule.EncryptPass(_obj.PhysicalData);
                int? CreateBy = UserEntity.UserID;
                string IPAddress = Request.ServerVariables["REMOTE_ADDR"].ToString();

                HRDataEntities db = new HRDataEntities();
                var parameters = new object[] { Type, ID, PhysicalName, PhysicalData, CreateBy, IPAddress };
                var result1 = db.Database.SqlQuery<PhysicalPathEModelDetails>("exec SP_User_PhysicalPathUpdation {0},{1},{2},{3},{4},{5}", parameters).FirstOrDefault();

                TempData["Msg"] = "Saved Successfully.";

            }
            else
            {
                int Type = 2;
                int ID = _obj.ID;
                string PhysicalName = _obj.PhysicalName;
                string PhysicalData = QueryStringModule.EncryptPass(_obj.PhysicalData);
                int? CreateBy = UserEntity.UserID;
                string IPAddress = Request.ServerVariables["REMOTE_ADDR"].ToString();

                HRDataEntities db = new HRDataEntities();
                var parameters = new object[] { Type, ID, PhysicalName, PhysicalData, CreateBy, IPAddress };
                var result1 = db.Database.SqlQuery<PhysicalPathEModelDetails>("exec SP_User_PhysicalPathUpdation {0},{1},{2},{3},{4},{5}", parameters).FirstOrDefault();

                TempData["Msg"] = CommonMessage.Update;
            }
            ModelState.Clear();
            return Redirect(Request.UrlReferrer.AbsoluteUri);
        }
        public JsonResult GetPhysicalPathForAddEdit(int id)
        {
            PhysicalPathEModel _obj = new PhysicalPathEModel();
            if (id != 0)
            {
                int Type = 4;
                int ID = id;
                string PhysicalName = _obj.PhysicalName;
                string PhysicalData = _obj.PhysicalData;
                int? CreateBy = UserEntity.UserID;
                string IPAddress = Request.ServerVariables["REMOTE_ADDR"].ToString();

                HRDataEntities db = new HRDataEntities();
                var parameters = new object[] { Type, ID, PhysicalName, PhysicalData, CreateBy, IPAddress };
                var result1 = db.Database.SqlQuery<PhysicalPathEModelDetails>("exec SP_User_PhysicalPathUpdation {0},{1},{2},{3},{4},{5}", parameters).FirstOrDefault();

                _obj.ID = result1.ID;
                _obj.PhysicalName = result1.PhysicalName;
                _obj.PhysicalData = (result1.PhysicalData == "" ? "" : QueryStringModule.DecryptPass(result1.PhysicalData));
            }
            else
            {
                _obj.ID = 0;
                _obj.PhysicalName = "";
                _obj.PhysicalData = "";
            }
            return Json(_obj, JsonRequestBehavior.AllowGet);
        }
        #endregion
        #region SMS Credential - Master
        [HttpGet]
        public ActionResult AddSMSCredential(string SearchSMSUrl)
        {
            HRDataEntities db = new HRDataEntities();
            if (Session["UserId"] != null)

            {
                SMSCredentialModel _obj = new SMSCredentialModel();
                int Type = 5;
                int ID = _obj.ID;
                string SMSUrl = SearchSMSUrl;
                string UserName = _obj.UserName;
                string Password = _obj.Password;
                string SenderId = _obj.SenderId;
                string SMSType = _obj.SMSType;
                int IsActive = _obj.IsActive;
                int? CreateBy = UserEntity.UserID;
                string IPAddress = Request.ServerVariables["REMOTE_ADDR"].ToString();

                var parameters = new object[] { Type, ID, SMSUrl, UserName, Password, SenderId, SMSType, IsActive, CreateBy, IPAddress };
                var result1 = db.Database.SqlQuery<SMSCredentialEDetails>("exec SP_User_SMSCredentialUpdation {0},{1},{2},{3},{4},{5},{6},{7},{8},{9}", parameters).ToList();
                _obj.SMSCredentialList = (from s in result1
                                          select new SMSCredentialEDetails
                                          {
                                              ID = s.ID,
                                              SMSUrl = s.SMSUrl,
                                              UserName = s.UserName,
                                              Password = s.Password,
                                              SenderId = s.SenderId,
                                              SMSType = s.SMSType,
                                              IsActive = s.IsActive
                                          }).OrderByDescending(m => m.ID).ToList();
                return View(_obj);
            }
            else
            {
                return RedirectToAction("PageNotFound", "Error");
            }
        }
        [HttpPost]
        public ActionResult AddSMSCredential(SMSCredentialModel _obj)
        {
            HRDataEntities db = new HRDataEntities();
            if (_obj.ID == 0)
            {
                int Type = 1;
                int ID = _obj.ID;
                string SMSUrl = _obj.SMSUrl;
                string UserName = _obj.UserName;
                string Password = _obj.Password;
                string SenderId = _obj.SenderId;
                string SMSType = _obj.SMSType;
                int IsActive = _obj.IsActive;
                int? CreateBy = UserEntity.UserID;
                string IPAddress = Request.ServerVariables["REMOTE_ADDR"].ToString();

                var parameters = new object[] { Type, ID, SMSUrl, UserName, Password, SenderId, SMSType, IsActive, CreateBy, IPAddress };
                var result1 = db.Database.SqlQuery<SMSCredentialEDetails>("exec SP_User_SMSCredentialUpdation {0},{1},{2},{3},{4},{5},{6},{7},{8},{9}", parameters).FirstOrDefault();

                TempData["Msg"] = "Saved Successfully.";

            }
            else
            {
                int Type = 2;
                int ID = _obj.ID;
                string SMSUrl = _obj.SMSUrl;
                string UserName = _obj.UserName;
                string Password = _obj.Password;
                string SenderId = _obj.SenderId;
                string SMSType = _obj.SMSType;
                int IsActive = _obj.IsActive;
                int? CreateBy = UserEntity.UserID;
                string IPAddress = Request.ServerVariables["REMOTE_ADDR"].ToString();

                var parameters = new object[] { Type, ID, SMSUrl, UserName, Password, SenderId, SMSType, IsActive, CreateBy, IPAddress };
                var result1 = db.Database.SqlQuery<SMSCredentialEDetails>("exec SP_User_SMSCredentialUpdation {0},{1},{2},{3},{4},{5},{6},{7},{8},{9}", parameters).FirstOrDefault();

                TempData["Msg"] = CommonMessage.Update;
            }
            ModelState.Clear();
            return Redirect(Request.UrlReferrer.AbsoluteUri);
        }
        public JsonResult GetSMSCredentialForAddEdit(int id)
        {
            HRDataEntities db = new HRDataEntities();
            SMSCredentialModel _obj = new SMSCredentialModel();
            if (id != 0)
            {
                int Type = 4;
                int ID = id;
                string SMSUrl = _obj.SMSUrl;
                string UserName = _obj.UserName;
                string Password = _obj.Password;
                string SenderId = _obj.SenderId;
                string SMSType = _obj.SMSType;
                int IsActive = _obj.IsActive;
                int? CreateBy = UserEntity.UserID;
                string IPAddress = Request.ServerVariables["REMOTE_ADDR"].ToString();

                var parameters = new object[] { Type, ID, SMSUrl, UserName, Password, SenderId, SMSType, IsActive, CreateBy, IPAddress };
                var result1 = db.Database.SqlQuery<SMSCredentialEDetails>("exec SP_User_SMSCredentialUpdation {0},{1},{2},{3},{4},{5},{6},{7},{8},{9}", parameters).FirstOrDefault();

                _obj.ID = result1.ID;
                _obj.SMSUrl = result1.SMSUrl;
                _obj.UserName = result1.UserName;
                _obj.Password = result1.Password;
                _obj.SenderId = result1.SenderId;
                _obj.SMSType = result1.SMSType;
                _obj.IsActive = result1.IsActive;
            }
            else
            {
                _obj.ID = 0;
                _obj.SMSUrl = "";
                _obj.UserName = "";
                _obj.Password = "";
                _obj.SenderId = "";
                _obj.SMSType = "";
                _obj.IsActive = 0;
            }
            return Json(_obj, JsonRequestBehavior.AllowGet);
        }
        public ActionResult SMSCredentialChangeStatus(int P_ID, int IsActive, string SMSType)
        {
            HRDataEntities db = new HRDataEntities();
            int Type = 3;
            int ID = P_ID;
            string SMSUrl = "";
            string UserName = "";
            string Password = "";
            string SenderId = "";
            //int IsActive = IsActive;
            int? CreateBy = UserEntity.UserID;
            string IPAddress = Request.ServerVariables["REMOTE_ADDR"].ToString();

            var parameters = new object[] { Type, ID, SMSUrl, UserName, Password, SenderId, SMSType, IsActive, CreateBy, IPAddress };
            var result1 = db.Database.SqlQuery<SMSCredentialEDetails>("exec SP_User_SMSCredentialUpdation {0},{1},{2},{3},{4},{5},{6},{7},{8},{9}", parameters).FirstOrDefault();

            TempData["Msg"] = "Status Changed Successfully";

            return Redirect(Request.UrlReferrer.AbsoluteUri);
        }
        #endregion
        #region Change Location

        public ActionResult ChangeLocation(ChangeLocationModal obj)
        {
            obj.SearchDate = DateTime.Now.ToString("dd/MM/yyyy");
            return View(obj);
        }
        #endregion
        #region Send SMS
        //public ActionResult SendSms(SendSmsModel obj)
        //{
        //    if (obj.DateFrom == null)
        //    {
        //        obj.DateFrom = DateTime.Now.ToString("dd/MM/yyyy");
        //    }
        //    if (obj.To == null)
        //    {
        //        obj.To = DateTime.Now.ToString("dd/MM/yyyy");
        //    }

        //    HRDataEntities db = new HRDataEntities();
        //    obj.UserDetlList = (from u in db.tbl_UserDetail.Where(x => x.InJob == 1 && x.RestrictCommunication == 0)
        //                        select new SMSListE
        //                        {
        //                            EmpId = u.EmpId,
        //                            EmpName = u.EmpName,
        //                            EmpCode = u.EmpCode,
        //                            MobileNo = u.MobileNo
        //                        }).ToList();

        //    return View(obj);
        //}
        //[HttpPost]
        //public ActionResult SendSmsPost(SendSmsModel obj)
        //{
        //    HRDataEntities db = new HRDataEntities();

        //    foreach (var item in obj.UserDetlList)
        //    {
        //        if (item.IsSelected == true)
        //        {
        //            var EmpID = item.EmpId;
        //            var mobileNumber = item.MobileNo;
        //            try
        //            {
        //                SMSClass.Admin_SendSMS(mobileNumber,obj.Content);

        //                try
        //                {
        //                    tbl_SmsDetails tbl = new tbl_SmsDetails();
        //                    tbl.EmpId = EmpID;
        //                    tbl.MobileNo = Convert.ToInt64(mobileNumber).ToString();
        //                    tbl.SmsDate = DateTime.Now;
        //                    tbl.Content = obj.Content;
        //                    tbl.IpAddress = OfficeEntity.IpAddress;
        //                    tbl.UpdateBy = UserEntity.UserID;
        //                    tbl.Type = "C";
        //                    db.tbl_SmsDetails.Add(tbl);
        //                    db.SaveChanges();
        //                    TempData["Msg"] = "Send Successfully";
        //                }
        //                catch (System.Data.Entity.Validation.DbEntityValidationException dbEx)
        //                {
        //                    Exception raise = dbEx;
        //                    foreach (var validationErrors in dbEx.EntityValidationErrors)
        //                    {
        //                        foreach (var validationError in validationErrors.ValidationErrors)
        //                        {
        //                            string message = string.Format("{0}:{1}",
        //                                validationErrors.Entry.Entity.ToString(),
        //                                validationError.ErrorMessage);
        //                            raise = new InvalidOperationException(message, raise);
        //                        }
        //                    }
        //                }
        //            }
        //            catch
        //            {
        //                TempData["Msg"] = "Server Error, Please try again letter.";
        //            }

        //        }
        //    }

        //    return RedirectToAction("SendSms", "Admin", new { DateFrom = obj.DateFrom, To = obj.To });
        //}
        //public JsonResult getAllSendSmsEmploye(string datefrom, string dateto)
        //{
        //    HRDataEntities db = new HRDataEntities();
        //    SendSmsModel obj = new SendSmsModel();

        //    var lst = db.Sp_GetAllSendSms(Convert.ToDateTime(datefrom, culture), Convert.ToDateTime(dateto, culture)).ToList();
        //    return Json(lst, JsonRequestBehavior.AllowGet);

        //}
        #endregion
        #region Wages Register- Master
        public ActionResult WagesRegister(WagesRegisterModel obj)
        {
            HRDataEntities db = new HRDataEntities();
            if (obj.SearchMonthSrNo == 0)
                obj.SearchMonthSrNo = SharedDropDown.GetMonthSrNoFromMonthNo(DateTime.Now.Month);
            if (obj.SearchFinYear == 0)
            {
                if (DateTime.Now.Month == 1 || DateTime.Now.Month == 2 || DateTime.Now.Month == 3)
                    obj.SearchFinYear = DateTime.Now.Year - 1;
                else
                    obj.SearchFinYear = DateTime.Now.Year;
            }
            if (obj.Date_Txt == null)
                obj.Date_Txt = DateTime.Now.ToString("dd/MM-yyyy");

            ViewBag.SearchMonthSrNo = new SelectList(SharedDropDown.GetMonth2(), "Value", "Text", obj.SearchMonthSrNo).ToList();
            ViewBag.SearchFinYear = new SelectList(SharedDropDown.GetfinYear3(), "Value", "Text", obj.SearchFinYear).ToList();
            ViewBag.searchEmployee = AdminRepository.bindDropdwonEmployeeName(obj.SearchFinYear, obj.SearchMonthSrNo);
            ViewBag.SendMail = new SelectList(db.Tbl_Sendmail_For_WagesRegister.Where(x => x.Wage_FinYear == obj.SearchFinYear && x.Wage_MonthSrNo == obj.SearchMonthSrNo)).FirstOrDefault();

            if (obj.BtnSearch == "Search" || obj.BtnSearch == "SearchPick" || obj.BtnSearch == "RemovePick")
            {
                if (obj.BtnSearch == "Search")
                {
                    Session["WR_InputData"] = null;
                }
                DateTime SelectedMonth = Convert.ToDateTime(SharedDropDown.GetYearFromMonthSrlNo(obj.SearchMonthSrNo, obj.SearchFinYear).ToString() + "-" + SharedDropDown.GetMonthNoFromMonthSrlNo(obj.SearchMonthSrNo) + "-01", culture);

                SelectedMonth = SelectedMonth.AddMonths(-1);

                int Pr_MonthSrNo = SharedDropDown.GetMonthSrNoFromMonthNo(SelectedMonth.Month);

                int Pr_FinYear = SharedDropDown.GetPreYearFromMonthNo(SelectedMonth.Month, SelectedMonth.Year);

                List<JoinAndRelievinglist> EmpJoinRelievingList = new List<JoinAndRelievinglist>();
                if (Session["WR_InputData"] == null)
                {
                    EmpJoinRelievingList = AdminRepository.GetJoiningdateRelievingdateEmp(obj.SearchMonthSrNo, obj.SearchFinYear, obj.SearchEmployee);
                }
                else
                {
                    EmpJoinRelievingList = (List<JoinAndRelievinglist>)Session["WR_InputData"];
                }
                if (obj.BtnSearch == "RemovePick")
                {
                    EmpJoinRelievingList = EmpJoinRelievingList.Where(x => x.EmpId != obj.PickEmpId).ToList();
                }
                else
                {
                    if (obj.PickEmpId != 0)
                    {
                        var Exists = EmpJoinRelievingList.Where(x => x.EmpId == obj.PickEmpId).FirstOrDefault();
                        if (Exists == null)
                        {
                            JoinAndRelievinglist objj = new JoinAndRelievinglist();
                            objj = AdminRepository.GetJoiningdateRelievingdateEmp(obj.SearchMonthSrNo, obj.SearchFinYear, -1).Where(x => x.EmpId == obj.PickEmpId).FirstOrDefault();
                            objj.NewRow = -100;
                            EmpJoinRelievingList.Add(objj);
                        }
                    }
                }
                obj.EmpJoinRelievingList = EmpJoinRelievingList;
                Session["WR_InputData"] = EmpJoinRelievingList;
                var All_EmpIdList = obj.EmpJoinRelievingList.Select(x => x.EmpId).ToList();
                ViewBag.PickEmpId = (from s in AdminRepository.GetJoiningdateRelievingdateEmp(obj.SearchMonthSrNo, obj.SearchFinYear, -1).Where(x => !All_EmpIdList.Contains(x.EmpId)).OrderBy(x => x.EmpCode)
                                     select new SelectListItem
                                     {
                                         Value = s.EmpId.ToString(),
                                         Text = s.EmpName + " - " + s.EmpCode,
                                     }).ToList();
                obj.PickEmpId = 0;
                obj.EmpJoinRelievingList = EmpJoinRelievingList.OrderBy(x => x.EmpCode).ToList();
                if (EmpJoinRelievingList.Select(x => x.WageDate).FirstOrDefault() != "")
                    obj.Date_Txt = EmpJoinRelievingList.Select(x => x.WageDate).FirstOrDefault();
                var EmpIdList = obj.EmpJoinRelievingList.Where(x => x.NetPayment != null).Select(x => x.EmpId).ToList();
                obj.Prev_EmpJoinRelievingList = AdminRepository.GetJoiningdateRelievingdateEmp(Pr_MonthSrNo, Pr_FinYear, obj.SearchEmployee).Where(x => x.NetPayment != null && !EmpIdList.Contains(x.EmpId)).ToList();
                obj.FinYear = obj.SearchFinYear;
                obj.MonthSrNo = obj.SearchMonthSrNo;
                obj.SearchEmployee = obj.SearchEmployee;
            }
            return View(obj);
        }
        [HttpPost]

        public ActionResult AddWagesRegister(WagesRegisterModel _obj, string btnsend)
        {
            HRDataEntities db = new HRDataEntities();

            if (btnsend != "sendmail")
            {
                foreach (var item in _obj.EmpJoinRelievingList.Where(x => x.ModeofPayment == null))
                {
                    var Exist = db.tbl_WagesRegister.Where(x => x.WRId == item.WRId && x.FinYear == _obj.FinYear && x.MonthSrNo == _obj.MonthSrNo).FirstOrDefault();
                    DateTime? Date_Txt_1 = null;
                    if (_obj.Date_Txt != null && _obj.Date_Txt != "dd/mm/yyyy")
                        Date_Txt_1 = Convert.ToDateTime(_obj.Date_Txt, culture);
                    try
                    {
                        if (Exist != null)
                        {
                            tbl_WagesRegister_History hist = new tbl_WagesRegister_History
                            {
                                WRId = Exist.WRId,
                                FinYear = Exist.FinYear,
                                MonthSrNo = Exist.MonthSrNo,
                                EmpId = Exist.EmpId,
                                Basic = Exist.Basic,
                                HRA = Exist.HRA,
                                DA = Exist.DA,
                                Conveyance = Exist.Conveyance,
                                Medical = Exist.Medical,
                                FoodAllowance = Exist.FoodAllowance,
                                AdditionalAllowance = Exist.AdditionalAllowance,
                                MonthlyIncentive = Exist.MonthlyIncentive,
                                NightShiftAllowance = Exist.NightShiftAllowance,
                                Bonus = Exist.Bonus,
                                Total = Exist.Total,
                                EmpPF = Exist.EmpPF,
                                EmpESIC = Exist.EmpESIC,
                                Advance = Exist.Advance,
                                TDS = Exist.TDS,
                                Other = Exist.Other,
                                DeductionsTotal = Exist.DeductionsTotal,
                                NetPayment = Exist.NetPayment,
                                PaidPayment = Exist.PaidPayment,
                                CreateBy = UserEntity.UserID,
                                CreateDate = DateTime.Now,
                                IpAddress = OfficeEntity.IpAddress,
                                WageDate = Exist.WageDate,
                                MonthDays = Exist.MonthDays,
                                RequiredDays = Exist.RequiredDays,
                                PresentDays = Exist.PresentDays,
                                PayableDays = Exist.PayableDays
                            };

                            db.tbl_WagesRegister_History.Add(hist);
                            db.SaveChanges();
                        }


                        if (Exist == null)
                        {
                            tbl_WagesRegister tbl = new tbl_WagesRegister();
                            tbl.FinYear = _obj.FinYear;
                            tbl.MonthSrNo = _obj.MonthSrNo;
                            tbl.EmpId = item.EmpId;
                            tbl.Basic = item.Basic;
                            tbl.HRA = item.HRA;
                            tbl.DA = item.DA;
                            tbl.Conveyance = item.Conveyance;
                            tbl.Medical = item.Medical;
                            tbl.FoodAllowance = item.FoodAllowance;
                            tbl.AdditionalAllowance = item.AdditionalAllowance;
                            tbl.MonthlyIncentive = item.MonthlyIncentive;
                            tbl.NightShiftAllowance = item.NightShiftAllowance;
                            tbl.Bonus = item.Bonus;
                            tbl.Total = item.Total;
                            tbl.IpAddress = OfficeEntity.IpAddress;
                            tbl.CreateBy = UserEntity.UserID;
                            tbl.CreateDate = DateTime.Now;
                            tbl.EmpPF = item.EmpPF;
                            tbl.EmpESIC = item.EmpESIC;
                            tbl.Advance = item.Advance;
                            tbl.TDS = item.TDS;
                            tbl.Other = item.Other;
                            tbl.DeductionsTotal = item.DeductionsTotal;
                            tbl.NetPayment = item.NetPayment;
                            tbl.RequiredDays = Convert.ToDecimal(item.RequiredDays);
                            tbl.PresentDays = Convert.ToDecimal(item.PersentDay);
                            tbl.PayableDays = Convert.ToDecimal(item.PayableDays);
                            if (item.MonthDays != null)
                            {
                                tbl.MonthDays = Convert.ToDecimal(item.MonthDays.Replace(" Days", ""));
                            }
                            db.tbl_WagesRegister.Add(tbl);

                            db.SaveChanges();
                            TempData["Msg"] = "Save Successfully";
                        }
                        else
                        {
                            int I_EmpId = Convert.ToInt32(item.EmpId);
                            var WR_Data_1 = db.tbl_WagesRegister.Where(x => x.FinYear == _obj.FinYear && x.MonthSrNo == _obj.MonthSrNo && x.EmpId == I_EmpId).FirstOrDefault();
                            decimal? NetPayment = WR_Data_1.NetPayment;

                            Exist.Basic = item.Basic;
                            Exist.HRA = item.HRA;
                            Exist.DA = item.DA;
                            Exist.Conveyance = item.Conveyance;
                            Exist.Medical = item.Medical;
                            Exist.FoodAllowance = item.FoodAllowance;
                            Exist.AdditionalAllowance = item.AdditionalAllowance;
                            Exist.MonthlyIncentive = item.MonthlyIncentive;
                            Exist.NightShiftAllowance = item.NightShiftAllowance;
                            Exist.Bonus = item.Bonus;
                            Exist.Total = item.Total;
                            Exist.IpAddress = OfficeEntity.IpAddress;
                            Exist.CreateBy = UserEntity.UserID;
                            Exist.CreateDate = DateTime.Now;
                            Exist.EmpPF = item.EmpPF;
                            Exist.EmpESIC = item.EmpESIC;
                            Exist.Advance = item.Advance;
                            Exist.TDS = item.TDS;
                            Exist.Other = item.Other;
                            Exist.DeductionsTotal = item.DeductionsTotal;
                            Exist.NetPayment = item.NetPayment;
                            Exist.RequiredDays = Convert.ToDecimal(item.RequiredDays);
                            Exist.PresentDays = Convert.ToDecimal(item.PersentDay);
                            Exist.PayableDays = Convert.ToDecimal(item.PayableDays);
                            if (item.MonthDays != null)
                            {
                                Exist.MonthDays = Convert.ToDecimal(item.MonthDays.Replace(" Days", ""));
                            }

                            db.SaveChanges();
                            TempData["Msg"] = "Update Successfully";

                            try
                            {
                                if (WR_Data_1.FileName != null && Convert.ToDecimal(item.NetPayment) != Convert.ToDecimal(NetPayment))
                                {
                                    Sp_SearchbyJoiningDateAndRelievingDate_Result objData = new Sp_SearchbyJoiningDateAndRelievingDate_Result();
                                    objData = db.Sp_SearchbyJoiningDateAndRelievingDate(_obj.MonthSrNo, _obj.FinYear, I_EmpId).FirstOrDefault();
                                    objData.PayableDays = objData.MonthDays;
                                    string HTMLData = "";
                                    var htmlText = "";
                                    string FileName = ""; var filegenerated = "";
                                    PDFController objpdf = new PDFController();
                                    HTMLData = RenderRazorViewToString("_SalarySlip", objData);
                                    htmlText = "<html><head><title></title><meta http-equiv='Content-Type' content='text/html; charset=utf-8' /><style>.table th, .table td {padding: unset!important; font-size: 12px;}.table {width: unset!important;}</style><link href='" + Request.Url.Scheme + "://" + Request.Url.Authority + "/assets/scss/bootstrap/bootstrap.css' rel='stylesheet' /></head><body>" + HTMLData + "</body></html>";
                                    FileName = "Salary_" + _obj.FinYear + "_" + _obj.MonthSrNo + "_" + I_EmpId + "_" + DateTime.Now.ToString("yyyyMMddHHmmssffff") + ".pdf";
                                    filegenerated = objpdf.SavePdfWithFileNameUsingController(htmlText, PhysicalFilePath.Folder_SalarySlip, FileName);

                                    var WR_Data = db.tbl_WagesRegister.Where(x => x.EmpId == I_EmpId && x.FinYear == _obj.FinYear && x.MonthSrNo == _obj.MonthSrNo).FirstOrDefault();
                                    WR_Data.FileName = filegenerated;
                                    db.SaveChanges();

                                    if (Convert.ToDecimal(item.NetPayment) != Convert.ToDecimal(NetPayment))
                                    {
                                        //SendSalaryMailandNotification(Convert.ToInt32(I_EmpId), Convert.ToInt32(_obj.FinYear), Convert.ToInt32(_obj.MonthSrNo), Convert.ToInt32(item.NetPayment), PhysicalFilePath.PathName + PhysicalFilePath.Folder_SalarySlip + @"\" + filegenerated);
                                    }
                                }
                            }
                            catch
                            {
                            }
                        }

                        try
                        {
                            var WR_DataList = db.tbl_WagesRegister.Where(x => x.FinYear == _obj.FinYear && x.MonthSrNo == _obj.MonthSrNo).ToList();
                            for (int item1 = 0; item1 <= WR_DataList.Count - 1; item1++)
                            {
                                int G_EmpId = Convert.ToInt32(WR_DataList[item1].EmpId);
                                string FileName_New = WR_DataList[item1].FileName;
                                if (FileName_New == null)
                                {
                                    if (Convert.ToDecimal(WR_DataList[item1].NetPayment) != 0)
                                    {
                                        Sp_SearchbyJoiningDateAndRelievingDate_Result objData = new Sp_SearchbyJoiningDateAndRelievingDate_Result();
                                        objData = db.Sp_SearchbyJoiningDateAndRelievingDate(_obj.MonthSrNo, _obj.FinYear, G_EmpId).FirstOrDefault();
                                        objData.PayableDays = objData.MonthDays;
                                        string HTMLData = "";
                                        var htmlText = "";
                                        string FileName = ""; var filegenerated = "";
                                        PDFController objpdf = new PDFController();
                                        HTMLData = RenderRazorViewToString("_SalarySlip", objData);
                                        htmlText = "<html><head><title></title><meta http-equiv='Content-Type' content='text/html; charset=utf-8' /><style>.table th, .table td {padding: unset!important; font-size: 12px;}.table {width: unset!important;}</style><link href='" + Request.Url.Scheme + "://" + Request.Url.Authority + "/assets/scss/bootstrap/bootstrap.css' rel='stylesheet' /></head><body>" + HTMLData + "</body></html>";
                                        FileName = "Salary_" + _obj.FinYear + "_" + _obj.MonthSrNo + "_" + G_EmpId + "_" + DateTime.Now.ToString("yyyyMMddHHmmssffff") + ".pdf";
                                        filegenerated = objpdf.SavePdfWithFileNameUsingController(htmlText, PhysicalFilePath.Folder_SalarySlip, FileName);

                                        var WR_Data = db.tbl_WagesRegister.Where(x => x.EmpId == G_EmpId && x.FinYear == _obj.FinYear && x.MonthSrNo == _obj.MonthSrNo).FirstOrDefault();
                                        WR_Data.FileName = filegenerated;
                                        db.SaveChanges();

                                        //SendSalaryMailandNotification(Convert.ToInt32(item.EmpId), Convert.ToInt32(_obj.FinYear), Convert.ToInt32(_obj.MonthSrNo), Convert.ToInt32(item.NetPayment), PhysicalFilePath.PathName + PhysicalFilePath.Folder_SalarySlip + @"\" + filegenerated);
                                    }
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            string ExMsg = ex.Message;
                        }
                    }
                    catch (System.Data.Entity.Validation.DbEntityValidationException dbEx)
                    {
                        Exception raise = dbEx;
                        foreach (var validationErrors in dbEx.EntityValidationErrors)
                        {
                            foreach (var validationError in validationErrors.ValidationErrors)
                            {
                                string message = string.Format("{0}:{1}",
                                    validationErrors.Entry.Entity.ToString(),
                                    validationError.ErrorMessage);
                                raise = new InvalidOperationException(message, raise);
                                TempData["Msg"] = message;
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        TempData["Msg"] = ex.Message;
                    }

                    var Exist_Data = db.tbl_WagesRegister.Where(x => x.FinYear == _obj.FinYear && x.MonthSrNo == _obj.MonthSrNo).ToList();
                    foreach (var item_a in Exist_Data)
                    {
                        item_a.WageDate = Date_Txt_1;
                    }
                    db.SaveChanges();
                }

            }
            else
            {
                //Task.Factory.StartNew(() =>
                //{
                SendEmailWR(_obj.MonthSrNo, _obj.FinYear);
                //});

                //Tbl_Sendmail_For_WagesRegister send = new Tbl_Sendmail_For_WagesRegister();
                //send.Wage_FinYear = _obj.FinYear;
                //send.Wage_MonthSrNo = _obj.MonthSrNo;
                //send.Wage_EmpId = _obj.EmpJoinRelievingList[0].EmpId;
                //send.CreateBy = UserEntity.UserID;
                //send.CreateDate = DateTime.Now;
                //send.IpAddress = OfficeEntity.IpAddress;
                //db.Tbl_Sendmail_For_WagesRegister.Add(send);
                //db.SaveChanges();

                TempData["Msg"] = "Mail send Successfully";
            }

            return RedirectToAction("WagesRegister", "Admin", new { SearchFinYear = _obj.FinYear, SearchMonthSrNo = _obj.MonthSrNo, SearchEmployee = _obj.SearchEmployee, BtnSearch = "Search" });
        }

        private void SendEmailWR(int? MonthSrNo, int FinYear)
        {
            HRDataEntities db = new HRDataEntities();
            try
            {
                var WR_DataList = db.tbl_WagesRegister.Where(x => x.FinYear == FinYear && x.MonthSrNo == MonthSrNo).ToList();
                foreach (var item_1 in WR_DataList)
                {
                    int G_EmpId = Convert.ToInt32(item_1.EmpId);
                    string FileName_New = item_1.FileName;
                    if (FileName_New == null)
                    {
                        if (Convert.ToDecimal(item_1.NetPayment) != 0)
                        {
                            SendEmail(MonthSrNo, FinYear, G_EmpId, item_1.NetPayment);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                string ExMsg = ex.Message;
            }
        }
        public ActionResult WagesRegisterSendEmail(int? MonthSrNo, int FinYear, int G_EmpId, int SearchEmployee, decimal? NetPayment)
        {
            SendEmail(MonthSrNo, FinYear, G_EmpId, NetPayment);

            TempData["Msg"] = "Mail send Successfully";

            return RedirectToAction("WagesRegister", "Admin", new { SearchFinYear = FinYear, SearchMonthSrNo = MonthSrNo, SearchEmployee = SearchEmployee, BtnSearch = "Search" });
        }
        private void SendEmail(int? MonthSrNo, int FinYear, int G_EmpId, decimal? NetPayment)
        {
            HRDataEntities db = new HRDataEntities();
            //Sp_SearchbyJoiningDateAndRelievingDate_Result objData = new Sp_SearchbyJoiningDateAndRelievingDate_Result();
            //objData = db.Sp_SearchbyJoiningDateAndRelievingDate(MonthSrNo, FinYear, G_EmpId).FirstOrDefault();
            //string HTMLData = "";
            //var htmlText = "";
            //string FileName = ""; var filegenerated = "";
            //PDFController objpdf = new PDFController();
            //HTMLData = RenderRazorViewToString("_SalarySlip", objData);
            //htmlText = "<html><head><title></title><meta http-equiv='Content-Type' content='text/html; charset=utf-8' /><style>.table th, .table td {padding: unset!important; font-size: 12px;}.table {width: unset!important;}</style><link href='" + Request.Url.Scheme + "://" + Request.Url.Authority + "/assets/scss/bootstrap/bootstrap.css' rel='stylesheet' /></head><body>" + HTMLData + "</body></html>";
            //FileName = "Salary_" + FinYear + "_" + MonthSrNo + "_" + G_EmpId + "_" + DateTime.Now.ToString("yyyyMMddHHmmssffff") + ".pdf";
            //filegenerated = objpdf.SavePdfWithFileNameUsingController(htmlText, PhysicalFilePath.Folder_SalarySlip, FileName);

            //var WR_Data = db.tbl_WagesRegister.Where(x => x.EmpId == G_EmpId && x.FinYear == FinYear && x.MonthSrNo == MonthSrNo).FirstOrDefault();
            //WR_Data.FileName = filegenerated;
            //db.SaveChanges();


            var WR_Data = db.tbl_WagesRegister.Where(x => x.FinYear == FinYear && x.MonthSrNo == MonthSrNo && x.EmpId == G_EmpId).FirstOrDefault();

            SendSalaryMailandNotification(Convert.ToInt32(G_EmpId), Convert.ToInt32(FinYear), Convert.ToInt32(MonthSrNo), Convert.ToInt32(NetPayment), PhysicalFilePath.PathName + PhysicalFilePath.Folder_SalarySlip + @"\" + WR_Data.FileName);

            Tbl_Sendmail_For_WagesRegister send = new Tbl_Sendmail_For_WagesRegister();
            send.Wage_FinYear = FinYear;
            send.Wage_MonthSrNo = MonthSrNo;
            send.Wage_EmpId = G_EmpId;
            send.CreateBy = UserEntity.UserID;
            send.CreateDate = DateTime.Now;
            send.IpAddress = OfficeEntity.IpAddress;
            db.Tbl_Sendmail_For_WagesRegister.Add(send);
            db.SaveChanges();
        }
        private void SendSalaryMailandNotification(int EmpId, int FinYear, int MonthSrlNo, decimal SalaryAmount, string FileName)
        {
            using (var db = new HRDataEntities())
            {
                var EmpDetail = db.tbl_UserDetail.Where(x => x.EmpId == EmpId).FirstOrDefault();
                if (EmpDetail.TokenId != null)
                {
                    string MonthName = (MonthSrlNo == 1 ? "Apr" : MonthSrlNo == 2 ? "May" : MonthSrlNo == 3 ? "Jun" : MonthSrlNo == 4 ? "Jul" : MonthSrlNo == 5 ? "Aug" : MonthSrlNo == 6 ? "Sep" : MonthSrlNo == 7 ? "Oct" : MonthSrlNo == 8 ? "Nov" :
                        MonthSrlNo == 9 ? "Dec" : MonthSrlNo == 10 ? "Jan" : MonthSrlNo == 11 ? "Feb" : MonthSrlNo == 12 ? "Mar" : "");
                    string YearName = FinYear.ToString();
                    if (MonthSrlNo == 10 || MonthSrlNo == 11 || MonthSrlNo == 12)
                        YearName = (FinYear + 1).ToString();
                    string Message = "Salary Slip is generated for the month of " + MonthName + " " + YearName + ", Please check your EmailId.";
                    PushAndroidNotication objp = new PushAndroidNotication();
                    objp.GetPushNotficationHR(EmpDetail.TokenId, Message, "Salary Slip", "SalarySlip");
                }
                if (EmpDetail.PersonalEmailId != null || EmpDetail.OfficialEmailId != null)
                {
                    string MonthName = (MonthSrlNo == 1 ? "Apr" : MonthSrlNo == 2 ? "May" : MonthSrlNo == 3 ? "Jun" : MonthSrlNo == 4 ? "Jul" : MonthSrlNo == 5 ? "Aug" : MonthSrlNo == 6 ? "Sep" : MonthSrlNo == 7 ? "Oct" : MonthSrlNo == 8 ? "Nov" :
                        MonthSrlNo == 9 ? "Dec" : MonthSrlNo == 10 ? "Jan" : MonthSrlNo == 11 ? "Feb" : MonthSrlNo == 12 ? "Mar" : "");
                    string YearName = FinYear.ToString();
                    if (MonthSrlNo == 10 || MonthSrlNo == 11 || MonthSrlNo == 12)
                        YearName = (FinYear + 1).ToString();

                    List<string> strTO = new List<string>();
                    List<string> strCC = new List<string>();
                    List<string> FilePathList = new List<string>();

                    if (!string.IsNullOrEmpty(EmpDetail.PersonalEmailId))
                        strTO.Add(EmpDetail.PersonalEmailId);
                    if (!string.IsNullOrEmpty(EmpDetail.OfficialEmailId))
                        strTO.Add(EmpDetail.OfficialEmailId);

                    if (!string.IsNullOrEmpty(FileName))
                        FilePathList.Add(FileName);

                    MailString.SendSalaryMail(EmpDetail.EmpName, MonthName, YearName, strTO, strCC, FilePathList);

                }
            }
        }
        public string RenderRazorViewToString(string viewName, object model)
        {
            ViewData.Model = model;
            using (var sw = new StringWriter())
            {
                var viewResult = ViewEngines.Engines.FindPartialView(ControllerContext, viewName);
                var viewContext = new ViewContext(ControllerContext, viewResult.View, ViewData, TempData, sw);
                viewResult.View.Render(viewContext, sw);
                viewResult.ViewEngine.ReleaseView(ControllerContext, viewResult.View);
                return sw.GetStringBuilder().ToString();
            }
        }
        public JsonResult GetWagesRegisterEmployee(int FinYear, int MonthSrNo)
        {
            var emplist = AdminRepository.bindDropdwonEmployeeName(FinYear, MonthSrNo);
            return Json(emplist, JsonRequestBehavior.AllowGet);
        }
        #endregion
        #region Pending Payment
        public ActionResult PendingPayment(WagesRegisterModel obj)
        {
            obj.DateofPayment = DateTime.Now.ToString("dd/MM/yyyy");

            if (obj.SearchMonthSrNo == 0)
            {
                obj.SearchMonthSrNo = SharedDropDown.GetMonthSrNoFromMonthNo(DateTime.Now.Month);
            }
            if (obj.SearchFinYear == 0)
            {
                if (DateTime.Now.Month == 1 || DateTime.Now.Month == 2 || DateTime.Now.Month == 3)
                    obj.SearchFinYear = DateTime.Now.Year - 1;
                else
                    obj.SearchFinYear = DateTime.Now.Year;
            }
            ViewBag.SearchMonthSrNo = new SelectList(SharedDropDown.GetMonth2(), "Value", "Text", obj.SearchMonthSrNo).ToList();
            ViewBag.SearchFinYear = new SelectList(SharedDropDown.GetfinYear3(), "Value", "Text", obj.SearchFinYear).ToList();
            ViewBag.searchEmployee = AdminRepository.bindDropdwonEmployeeName(obj.SearchFinYear, obj.SearchMonthSrNo);

            using (var dbnew = new HRDataEntities())
            {
                ViewBag.EmpBankId = dbnew.tbl_UserBankDetail.ToList();
                obj.FromBankId = dbnew.tbl_CompanyBankDetail.Where(x => x.CompanyId == 1 && x.IsDefault == 1).Select(x => x.Id).FirstOrDefault();
                ViewBag.FromBankId = dbnew.tbl_CompanyBankDetail.Where(x => x.CompanyId == 1).ToList();
            }
            if (obj.ModeOfPayment == null)
                obj.ModeOfPayment = 2;
            ViewBag.ModeOfPayment = new SelectList(SharedDropDown.ModeOfPayment(), "Value", "Text", obj.ModeOfPayment).ToList();
            if (obj.BtnSearch == "Search")
            {
                obj.Prev_UpdatePendingPaymentList = AdminRepository.GetJoiningdateRelievingdateEmp(obj.SearchMonthSrNo, obj.SearchFinYear, obj.SearchEmployee).Where(x => x.NetPayment != null && (x.PaidPayment == null ? 0 : x.PaidPayment) != 0).ToList();
                obj.EmpJoinRelievingList = AdminRepository.GetJoiningdateRelievingdateEmp(obj.SearchMonthSrNo, obj.SearchFinYear, obj.SearchEmployee).Where(x => x.NetPayment != null && (x.NetPayment == null ? 0 : x.NetPayment) != (x.PaidPayment == null ? 0 : x.PaidPayment)).ToList();
                obj.FinYear = obj.SearchFinYear;
                obj.MonthSrNo = obj.SearchMonthSrNo;
                obj.SearchEmployee = obj.SearchEmployee;

            }
            return View(obj);
        }
        [HttpPost]
        public JsonResult AddPendingPayment(int WRId, int modepayment, string refno, string datepayment, decimal paidpayment, int? EmpBankId, int? FromBankId)
        {
            HRDataEntities db = new HRDataEntities();
            WagesRegisterModel obj = new WagesRegisterModel();
            try
            {
                tbl_WRPaymentDetail tbl = new tbl_WRPaymentDetail();
                tbl.WRId = WRId;
                tbl.ModeofPayment = modepayment;
                tbl.RefNo = refno;
                tbl.DateofPayment = Convert.ToDateTime(datepayment, culture);
                tbl.PaidPayment = paidpayment;
                if (modepayment == 2)
                {
                    tbl.EmpBankId = EmpBankId;
                    tbl.FromBankId = FromBankId;
                }
                tbl.IpAddress = OfficeEntity.IpAddress;
                tbl.CreateBy = UserEntity.UserID;
                tbl.CreateDate = DateTime.Now;
                db.tbl_WRPaymentDetail.Add(tbl);
                db.SaveChanges();
                TempData["Msg"] = "Save Successfully";
            }
            catch (Exception exp)
            {
                string ex_message = exp.Message;
            }
            var Exist = db.tbl_WagesRegister.Where(x => x.WRId == WRId).FirstOrDefault();
            decimal ppayment = Convert.ToDecimal((Exist.PaidPayment == null ? 0 : Exist.PaidPayment) + paidpayment);
            if (Exist != null)
            {
                Exist.PaidPayment = ppayment;
                db.SaveChanges();
                TempData["Msg"] = "Update Successfully";
            }
            return Json(new { MsgType = "Success", Url = Request.UrlReferrer.AbsoluteUri }, JsonRequestBehavior.AllowGet);
        }
        public JsonResult GetPaymentCountDetail(int WrId)
        {
            HRDataEntities db = new HRDataEntities();
            var PaidPlist = db.Sp_PaidPaymentCount(WrId).ToList();
            return Json(PaidPlist, JsonRequestBehavior.AllowGet);
        }
        public JsonResult GetEmpBankData(int BankId)
        {
            using (var dbnew = new HRDataEntities())
            {
                var bankdata = dbnew.tbl_UserBankDetail.Where(x => x.Id == BankId).FirstOrDefault();
                return Json(bankdata, JsonRequestBehavior.AllowGet);
            }
        }
        #endregion
        #region Pending for Payment
        public ActionResult PendingForPayment()
        {
            WagesRegisterModel obj = new WagesRegisterModel();
            HRDataEntities db = new HRDataEntities();
            ModelState.Clear();
            if (obj.Date_Txt == null)
                obj.Date_Txt = DateTime.Now.ToString("dd/MM-yyyy");
            ViewBag.ModeId = new SelectList(SharedDropDown.GetModeDropdown().ToList(), "Value", "Text", obj.ModeId).ToList();
            if (obj.ModeId == 0)
            {
                obj.ModeId = 2;
            }
            obj.FromBankId = db.tbl_CompanyBankDetail.Where(x => x.CompanyId == 1 && x.IsDefault == 1).Select(x => x.Id).FirstOrDefault();
            ViewBag.FromBankId = new SelectList(db.tbl_CompanyBankDetail.Where(x => x.CompanyId == 1).ToList(), "Id", "BankName", obj.FromBankId);

            obj.PendingForPayment = AdminRepository.BindPendingpayment().ToList();
            return View(obj);
        }
        public ActionResult PendingForPaymentPost(WagesRegisterModel obj, string XYZ)
        {
            obj.CreateDate = DateTime.Now;

            DateTime? Date_Txt_1 = null;
            if (obj.Date_Txt != null && obj.Date_Txt != "dd/mm/yyyy")
                Date_Txt_1 = Convert.ToDateTime(obj.Date_Txt, culture);
            if (obj.ModeId == 1)
            {
                obj.RefrenceNo = "";
            }
            if (obj.Type == null)
            {
                obj.Type = "E";
            }
            if (obj.ModeId == 0)
            {
                obj.ModeId = 2;
            }

            using (var db = new HRDataEntities())
            {
                tbl_Payment tblins = new tbl_Payment();
                tblins.Emp_Vendor_Id = obj.EmpId;
                tblins.Type = obj.Type;
                tblins.Payment_Date = Date_Txt_1;
                tblins.ModeofPayment = obj.ModeId;
                tblins.RefNo = obj.RefrenceNo;
                tblins.Amount = Convert.ToDecimal(obj.Amount_Txt);
                if (obj.ModeId == 2 || obj.ModeId == 3)
                {
                    tblins.BankId = obj.EmpBankId;
                    tblins.FromBankId = obj.FromBankId;
                    tblins.Other_Bank = obj.OtherBank;
                }
                tblins.AccountOF = obj.OnAccountOff;
                tblins.CreateDate = DateTime.Now;
                tblins.CreateBy = UserEntity.UserID;
                tblins.IpAddress = OfficeEntity.IpAddress;
                db.tbl_Payment.Add(tblins);
                db.SaveChanges();
                TempData["Msg"] = "Save Successfully";
            }

            return Redirect(Request.UrlReferrer.AbsoluteUri);
        }
        #endregion
        #region WagesRegister Monthly Report 
        public ActionResult WagesRegisterMonthlyReport(WagesRegisterModel obj)
        {
            if (obj.SearchMonthSrNo == 0)
                obj.SearchMonthSrNo = SharedDropDown.GetMonthSrNoFromMonthNo(DateTime.Now.Month);
            if (obj.SearchFinYear == 0)
            {
                if (DateTime.Now.Month == 1 || DateTime.Now.Month == 2 || DateTime.Now.Month == 3)
                    obj.SearchFinYear = DateTime.Now.Year - 1;
                else
                    obj.SearchFinYear = DateTime.Now.Year;
            }
            ViewBag.SearchMonthSrNo = new SelectList(SharedDropDown.GetMonth2(), "Value", "Text", obj.SearchMonthSrNo).ToList();
            ViewBag.SearchFinYear = new SelectList(SharedDropDown.GetfinYear3(), "Value", "Text", obj.SearchFinYear).ToList();
            if (obj.ModeOfPayment == null)
                obj.ModeOfPayment = 2;
            ViewBag.ModeOfPayment = new SelectList(SharedDropDown.ModeOfPayment(), "Value", "Text", obj.ModeOfPayment).ToList();
            ViewBag.ReportType = new SelectList(SharedDropDown.RepType(), "Value", "Text", obj.ReportType).ToList();
            if (obj.BtnSearch == "Search")
            {
                obj.Prev_UpdatePendingPaymentList = AdminRepository.GetJoiningdateRelievingdateEmp(obj.SearchMonthSrNo, obj.SearchFinYear, 0).Where(x => x.NetPayment != null).ToList();
                obj.FinYear = obj.SearchFinYear;
                obj.MonthSrNo = obj.SearchMonthSrNo;
            }
            return View(obj);
        }
        #endregion
        #region  WagesRegister Yearly Report
        [HttpGet]
        public ActionResult WagesRegisterYearlyReport(WagesRegisterModel obj)
        {
            if (obj.SearchFinYear == 0)
            {
                obj.SearchFinYear = DateTime.Now.Year - 1;
            }
            ViewBag.SearchMonthSrNo = new SelectList(SharedDropDown.GetMonth2(), "Value", "Text", obj.SearchMonthSrNo).ToList();
            ViewBag.SearchFinYear = new SelectList(SharedDropDown.GetfinYear3(), "Value", "Text", obj.SearchFinYear).ToList();
            ViewBag.ModeOfPayment = new SelectList(SharedDropDown.ModeOfPayment(), "Value", "Text", obj.ModeOfPayment).ToList();
            ViewBag.ReportType = new SelectList(SharedDropDown.RepType(), "Value", "Text", obj.ReportType).ToList();
            if (obj.BtnSearch == "Search")
            {
                obj.WagesRegisterYearlyReportList = AdminRepository.GetWagesRigsiterMonthlyReport(obj.SearchFinYear).Where(x => x.NetPayment != null).ToList();
                obj.FinYear = obj.SearchFinYear;
            }
            return View(obj);
        }
        public JsonResult GetPaymentCountDetailYearly(int EmId, int Fiyear)
        {
            HRDataEntities db = new HRDataEntities();
            var PaidPlistYear = db.Sp_PaidPaymentCountForYearly(EmId, Fiyear).ToList();
            return Json(PaidPlistYear, JsonRequestBehavior.AllowGet);
        }
        #endregion
        #region ORDER BooK
        public ActionResult OrderBooK(OrderBookModel obj)
        {
            CommonRepository CommonRepository = new CommonRepository();
            ViewBag.BillType = new SelectList(SharedDropDown.BillTypeDropDown().ToList(), "Value", "Text").ToList();
            ViewBag.TaxType = new SelectList(SharedDropDown.TaxOrderDropDown().ToList(), "Value", "Text").ToList();
            ViewBag.Document_TypeID = new SelectList(CommonRepository.GetDocumentTypeId().ToList(), "DocumentTypeId", "DocumentType", obj.Document_TypeID);
            ViewBag.QuantityTypeId = new SelectList(CommonRepository.GetQuantityType().ToList(), "QuantityTypeId", "QuantityType", obj.QuantityTypeId);
            if (obj.Status == null)
                obj.Status = "Open";
            ViewBag.Status = new SelectList(SharedDropDown.StatusDropDown().ToList(), "Value", "Text").ToList();

            if (obj.StatusS1 == null)
                obj.StatusS1 = "0";
            ViewBag.StatusS1 = new SelectList(SharedDropDown.StatusDropDown1().ToList(), "Value", "Text").ToList();

            ViewBag.SearchFinYear = new SelectList(SharedDropDown.GetOrderYear().ToList(), "Value", "Text", obj.SearchFinYear);

            ViewBag.SearchMonth = new SelectList(SharedDropDown.GetFinancialMonthWithZero().ToList(), "Value", "Text", obj.SearchMonth);

            using (var db = new HRDataEntities())
            {
                var parameters = new object[] { obj.StatusS1, obj.SearchFinYear, obj.SearchMonth, obj.SearchClientDetail };

                obj.OrderBookModelDetails = db.Database.SqlQuery<OrderBookModelList>("SP_GetSelectOrderbook {0},{1},{2},{3}", parameters).ToList();
            }
            Session["OBMultipleEntry"] = null;
            return View(obj);
        }
        [HttpPost]
        public ActionResult OrderBooKUpdate(OrderBookModel obj, HttpPostedFileBase DocumentFile)
        {
            int UpdateBy = Convert.ToInt32(UserEntity.UserID);
            string IPAddress = OfficeEntity.IpAddress;
            obj.CreateBy = Convert.ToInt32(Session["UserID"]);
            obj.CreateDate = DateTime.Now;

            DateTime? OrderDate_1 = null;
            if (obj.OrderDate != null && obj.OrderDate != "dd/mm/yyyy")
                OrderDate_1 = Convert.ToDateTime(obj.OrderDate, culture);
            DateTime? StartDate_1 = null;
            if (obj.StartDate != null && obj.StartDate != "dd/mm/yyyy")
                StartDate_1 = Convert.ToDateTime(obj.StartDate, culture);

            DateTime? CompletionDate_1 = null;
            if (obj.CompletionDate != null && obj.CompletionDate != "dd/mm/yyyy")
                CompletionDate_1 = Convert.ToDateTime(obj.CompletionDate, culture);

            DateTime? ExpCompletionDate_1 = null;
            if (obj.ExpCompletionDate != null && obj.ExpCompletionDate != "dd/mm/yyyy")
                ExpCompletionDate_1 = Convert.ToDateTime(obj.ExpCompletionDate, culture);

            DateTime? ActualCompletionDate_1 = null;
            if (obj.ActualCompletionDate != null && obj.ActualCompletionDate != "dd/mm/yyyy")
                ActualCompletionDate_1 = Convert.ToDateTime(obj.ActualCompletionDate, culture);


            if (ActualCompletionDate_1 != null)
            {
                obj.Status = "Close";
            }

            string Success = "Success";
            using (var db = new HRDataEntities())
            {
                if (obj.ID == 0)
                {
                    var parameters = new object[] { obj.ClientId, OrderDate_1, obj.OrderNo, obj.Amount, obj.TaxType, obj.Tax, obj.Tax_Amount, obj.Total_Amount, obj.DescriptionOfWork, StartDate_1, CompletionDate_1,
                        ExpCompletionDate_1, ActualCompletionDate_1, obj.BillType, obj.CreateBy, obj.CreateDate, UserEntity.UserID, OfficeEntity.IpAddress, obj.Quantity, obj.QuantityTypeId, obj.Comment, obj.Status };

                    var OrderBookId = db.Database.SqlQuery<int>("Sp_InsertOrderBooks {0},{1},{2},{3},{4},{5},{6},{7},{8},{9},{10},{11},{12},{13},{14},{15},{16},{17},{18},{19},{20},{21}", parameters).FirstOrDefault();

                    TempData["Msg"] = "Save Successfully";

                    if (DocumentFile != null)
                    {
                        if (DocumentFile.ContentLength > 0)
                        {
                            try
                            {
                                string fileName = UploadFile.UploadAnyDocument(DocumentFile, PhysicalFilePath.PathName, PhysicalFilePath.Folder_Orderbook, "OB_");

                                var parameters_1 = new object[] { OrderBookId, fileName, obj.CreateBy, obj.CreateDate, OfficeEntity.IpAddress, obj.File_Description, obj.Document_TypeID };
                                var data_1 = db.Database.SqlQuery<int>("Sp_OrderbookDocument {0},{1},{2},{3},{4},{5},{6}", parameters_1).FirstOrDefault();
                            }
                            catch (Exception ex)
                            {
                                Success = ex.Message;
                            }
                        }
                    }


                    try
                    {
                        var parameters_2 = new object[] { OrderBookId };
                        var data_2 = db.Database.SqlQuery<int>("Sp_DeleteOrderBooksForMultiple {0}", parameters_2).FirstOrDefault();

                        List<OBMultipleEntry> objlist = new List<OBMultipleEntry>();
                        if (Session["OBMultipleEntry"] != null)
                        {
                            objlist = (List<OBMultipleEntry>)Session["OBMultipleEntry"];
                        }
                        foreach (var item in objlist)
                        {
                            var parameters_1 = new object[] { OrderBookId, item.Multi_Amount, item.Multi_Tax, item.Multi_Tax_Amount, item.Multi_Total_Amount, item.Description, item.Quantity, item.QuantityTypeId, obj.CreateBy, obj.CreateDate, OfficeEntity.IpAddress, item.Multi_Rate };
                            var data_1 = db.Database.SqlQuery<int>("Sp_InsertOrderBooksForMultiple {0},{1},{2},{3},{4},{5},{6},{7},{8},{9},{10},{11}", parameters_1).FirstOrDefault();
                        }
                    }
                    catch
                    {

                    }

                }
                else
                {
                    if (ActualCompletionDate_1 == null)
                    {
                        obj.Status = "In Progress";
                    }

                    TempData["Msg"] = "Update Successfully";

                    var parameters = new object[] {obj.ID, obj.ClientId, OrderDate_1, obj.OrderNo, obj.Amount, obj.TaxType, obj.Tax, obj.Tax_Amount, obj.Total_Amount, obj.DescriptionOfWork, StartDate_1, CompletionDate_1, ExpCompletionDate_1, ActualCompletionDate_1, obj.BillType,
                                            obj.CreateBy, obj.CreateDate, UserEntity.UserID, OfficeEntity.IpAddress, obj.Quantity, obj.QuantityTypeId, obj.Comment, obj.Status  };
                    var data = db.Database.SqlQuery<int>("Sp_UpdateOrderbook {0},{1},{2},{3},{4},{5},{6},{7},{8},{9},{10},{11},{12},{13},{14},{15},{16},{17},{18},{19},{20},{21},{22}", parameters).FirstOrDefault();
                }
            }

            return Json(new { MsgType = Success, Url = Request.UrlReferrer.AbsoluteUri });

        }
        [HttpPost]
        public ActionResult OrderBooKUploadFile(OrderBookModel obj, HttpPostedFileBase DocumentFile)
        {
            int UpdateBy = Convert.ToInt32(UserEntity.UserID);
            string IPAddress = OfficeEntity.IpAddress;
            obj.CreateBy = Convert.ToInt32(Session["UserID"]);
            obj.CreateDate = DateTime.Now;

            string SuccessMsg = "File Upload Successfully";

            using (var db = new HRDataEntities())
            {
                string fileName = UploadFile.UploadAnyDocument(DocumentFile, PhysicalFilePath.PathName, PhysicalFilePath.Folder_Orderbook, "OB_");

                if (DocumentFile != null)
                {
                    if (DocumentFile.ContentLength > 0)
                    {
                        var parameters = new object[] { obj.OrderBookId, fileName, obj.CreateBy, obj.CreateDate, OfficeEntity.IpAddress, obj.File_Description, obj.Document_TypeID };
                        var data = db.Database.SqlQuery<int>("Sp_OrderbookDocument {0},{1},{2},{3},{4},{5},{6}", parameters).FirstOrDefault();
                    }
                }
            }


            TempData["Msg"] = SuccessMsg;
            return Redirect(Request.UrlReferrer.AbsoluteUri);

        }
        public ActionResult GetOrderBookUploadFile(int ID)
        {
            HRDataEntities dbnew = new HRDataEntities();
            var parameters = new object[] { ID };
            var filedata = (from s in dbnew.Database.SqlQuery<OrderBookDocumentList>("Sp_GetOrderbookDocument {0}", parameters).ToList()
                            select new
                            {
                                DocumentId = s.OrderBookId_DocumentId,
                                FilePath = PhysicalFilePath.ActualPathName + PhysicalFilePath.Folder_Orderbook + @"\" + s.Document,
                                File_Description = s.File_Description,
                                Document_TypeID = s.Document_TypeID,
                                DocumentType = s.DocumentType


                            }).ToList();
            return Json(filedata, JsonRequestBehavior.AllowGet);
        }
        public ActionResult DeleteOrderBookUploadFile(int ID)
        {
            HRDataEntities dbnew = new HRDataEntities();
            var parameters = new object[] { ID };
            var OrderBookId = dbnew.Database.SqlQuery<int>("Sp_DeleteOrderbookDocument {0}", parameters).FirstOrDefault();
            var parameters_1 = new object[] { OrderBookId };
            var filedata = (from s in dbnew.Database.SqlQuery<OrderBookDocumentList>("Sp_GetOrderbookDocument {0}", parameters_1).ToList()
                            select new
                            {
                                DocumentId = s.OrderBookId_DocumentId,
                                FilePath = PhysicalFilePath.ActualPathName + PhysicalFilePath.Folder_Orderbook + @"\" + s.Document,
                                File_Description = s.File_Description

                            }).ToList();
            return Json(filedata, JsonRequestBehavior.AllowGet);
        }
        public ActionResult OrderBooKAddListMulti(string Description, string Quantity, int QuantityTypeId, string Multi_Amount, string Multi_Tax, string Multi_Tax_Amount, string Multi_Total_Amount, string Multi_Rate)
        {
            List<OBMultipleEntry> objlist = new List<OBMultipleEntry>();
            int RowId = 0;
            if (Session["OBMultipleEntry"] != null)
            {
                objlist = (List<OBMultipleEntry>)Session["OBMultipleEntry"];
                if (objlist.Count != 0)
                {
                    RowId = objlist.Max(x => x.RowId);
                }
            }
            OBMultipleEntry obj = new OBMultipleEntry();
            obj.RowId = RowId + 1;
            obj.Description = Description;
            obj.Multi_Amount = Multi_Amount;
            obj.Multi_Tax = Multi_Tax;
            obj.Multi_Tax_Amount = Multi_Tax_Amount;
            obj.Multi_Total_Amount = Multi_Total_Amount;
            obj.Multi_Rate = Multi_Rate;
            obj.Quantity = Quantity;
            obj.QuantityTypeId = QuantityTypeId;
            obj.QuantityType = db.tbl_QuantityType.Where(x => x.QuantityTypeId == QuantityTypeId).Select(x => x.QuantityType).FirstOrDefault();
            objlist.Add(obj);
            Session["OBMultipleEntry"] = objlist;
            return Json(objlist, JsonRequestBehavior.AllowGet);
        }
        public ActionResult OrderBooKAddListMulti_Delete(int RowId)
        {
            List<OBMultipleEntry> objlist = new List<OBMultipleEntry>();
            objlist = (List<OBMultipleEntry>)Session["OBMultipleEntry"];
            objlist = objlist.Where(x => x.RowId != RowId).ToList();
            Session["OBMultipleEntry"] = objlist;

            return Json(objlist, JsonRequestBehavior.AllowGet);
        }
        public ActionResult GetOrderBooKAddListMulti(int ID)
        {
            List<OBMultipleEntry> objlist = new List<OBMultipleEntry>();
            var parameters_1 = new object[] { ID };
            var data_1 = db.Database.SqlQuery<OBMultipleEntry>("Sp_GetOrderBooksForMultiple {0}", parameters_1).ToList();
            int RowId = 0;
            foreach (var item in data_1)
            {
                RowId = RowId + 1;
                OBMultipleEntry obj = new OBMultipleEntry();
                obj.RowId = RowId;
                obj.Description = item.Description;
                obj.Multi_Amount = item.Multi_Amount;
                obj.Multi_Tax = item.Multi_Tax;
                obj.Multi_Tax_Amount = item.Multi_Tax_Amount;
                obj.Multi_Total_Amount = item.Multi_Total_Amount;
                obj.Multi_Rate = item.Multi_Rate;
                obj.Quantity = item.Quantity;
                obj.QuantityTypeId = item.QuantityTypeId;
                obj.QuantityType = db.tbl_QuantityType.Where(x => x.QuantityTypeId == item.QuantityTypeId).Select(x => x.QuantityType).FirstOrDefault();
                objlist.Add(obj);
            }
            Session["OBMultipleEntry"] = objlist;
            return Json(objlist, JsonRequestBehavior.AllowGet);
        }
        public ActionResult RemoveOrderBooKAddListMulti(int ID)
        {
            List<OBMultipleEntry> objlist = new List<OBMultipleEntry>();
            Session["OBMultipleEntry"] = null;
            return Json(objlist, JsonRequestBehavior.AllowGet);
        }
        public JsonResult AutoCompleteClient(string term)
        {
            CommonRepository CommonRepository = new CommonRepository();
            var DataList1 = CommonRepository.GetExpenseDetails(term).ToList();
            var DataList = (from u in DataList1
                            select new
                            {
                                id = u.ClientId,
                                value = u.ClientDetail
                            }).Distinct();
            return Json(DataList.OrderBy(x => x.value).ToList(), JsonRequestBehavior.AllowGet);
        }

        #endregion
        #region Out Time Rule
        public ActionResult OutTimeRule(OutTimeRuleModal OBJT, string Search)
        {
            using (var db = new HRDataEntities())
            {
                if (OBJT.EmpStatus == 0)
                {
                    OBJT.EmpStatus = 1;
                }
                ViewBag.EmpId = new SelectList(db.tbl_UserDetail.OrderBy(x => x.EmpName).ToList(), "EmpId", "EmpName", OBJT.EmpId);

                ViewBag.EmpStatus = new SelectList(SharedDropDown.GetUserStatusNew(), "Value", "Text", OBJT.EmpStatus).ToList();

                if (OBJT.EmpId == null)
                {
                    OBJT.EmpId = 0;
                }

                var parameters = new object[] { OBJT.EmpId, OBJT.EmpStatus };
                OBJT.OutTimeRuleModalDetails = db.Database.SqlQuery<OutTimeRuleModalList>("SP_GetSelectEmpListTime {0},{1}", parameters).ToList();

                var EmpList = OBJT.OutTimeRuleModalDetails.Select(x => x.EmpId).Distinct();

                ViewBag.EmpId_2 = new SelectList(db.tbl_UserDetail.Where(x => x.IsActive == 1 && x.InJob == 1 && !EmpList.Contains(x.EmpId)).OrderBy(x => x.EmpName).ToList(), "EmpId", "EmpName", OBJT.EmpId_2);
            }

            return View(OBJT);
        }
        [HttpPost]
        public ActionResult OutTimeRule(OutTimeRuleModal OBJT)
        {
            int UpdateBy = Convert.ToInt32(UserEntity.UserID);
            string IPAddress = OfficeEntity.IpAddress;
            OBJT.CreateBy = Convert.ToInt32(Session["UserID"]);
            OBJT.CreateDate = DateTime.Now;

            string Success = "Success";
            using (var db = new HRDataEntities())
            {
                ViewBag.EmpId = new SelectList(db.tbl_UserDetail.Where(x => x.IsActive == 1 && x.InJob == 1).OrderBy(x => x.EmpName).ToList(), "EmpId", "EmpName", OBJT.EmpId);

                if (OBJT.ID == null)
                {
                    TempData["Msg"] = "Save Successfully";

                    var parameters = new object[] { OBJT.EmpId_2, OBJT.TaskCreation , OBJT.YetToStart == null ? 0 : OBJT.YetToStart, OBJT.PendingForTesting == null ? 0 : OBJT.PendingForTesting,
                                                    OBJT.InProgress == null ? 0 : OBJT.InProgress, OBJT.Per_Required == null ? 0 : OBJT.Per_Required, OBJT.PendingForLive == null ? 0 : OBJT.PendingForLive,
                                                    OBJT.Missing_Attendance == null ? 0 : OBJT.Missing_Attendance, OBJT.Monthly_Report == null ? 0 : OBJT.Monthly_Report,
                                                    OBJT.Live_Acceptance == null ? 0 : OBJT.Live_Acceptance, OBJT.Fail_Live_Acceptance == null ? 0 : OBJT.Fail_Live_Acceptance,
                                                    OBJT.Pending_Repository == null ? 0 : OBJT.Pending_Repository,
                                                    OBJT.Fail_Repository == null ? 0 : OBJT.Fail_Repository, OBJT.Task_Fail == null ? 0 : OBJT.Task_Fail,
                                                    OBJT.CreateBy, OfficeEntity.IpAddress };
                    var data = db.Database.SqlQuery<Nullable<int>>("SP_InsertOutTimeRules {0},{1},{2},{3},{4},{5},{6},{7},{8},{9},{10},{11},{12},{13},{14},{15}", parameters).FirstOrDefault();
                    //if (data == 2)
                    //{
                    //    SuccessMsg = "Already Exists";
                    //    Success = "Error";
                    //}
                }
                else
                {
                    TempData["Msg"] = "Update Successfully";

                    var parameters1 = new object[] { OBJT.ID, OBJT.EmpId, OBJT.TaskCreation, OBJT.YetToStart == null ? 0 : OBJT.YetToStart, OBJT.PendingForTesting == null ? 0 : OBJT.PendingForTesting,
                                                     OBJT.InProgress == null ? 0 : OBJT.InProgress,OBJT.Per_Required == null ? 0 : OBJT.Per_Required,OBJT.PendingForLive == null ? 0 : OBJT.PendingForLive,
                                                     OBJT.Missing_Attendance == null ? 0 : OBJT.Missing_Attendance, OBJT.Monthly_Report == null ? 0 : OBJT.Monthly_Report,
                                                    OBJT.Live_Acceptance == null ? 0 : OBJT.Live_Acceptance, OBJT.Fail_Live_Acceptance == null ? 0 : OBJT.Fail_Live_Acceptance,
                                                    OBJT.Pending_Repository == null ? 0 : OBJT.Pending_Repository,
                                                    OBJT.Fail_Repository == null ? 0 : OBJT.Fail_Repository, OBJT.Task_Fail == null ? 0 : OBJT.Task_Fail,
                                                     UserEntity.UserID, OfficeEntity.IpAddress };
                    var data = db.Database.SqlQuery<Nullable<int>>("Sp_UpdateOutTimeRuleList {0},{1},{2},{3},{4},{5},{6},{7},{8},{9},{10},{11},{12},{13},{14},{15}", parameters1).FirstOrDefault();
                    //if (data == 2)
                    //{
                    //    SuccessMsg = "Already Exists";
                    //    Success = "Error";
                    //}
                }
            }


            //TempData["Msg"] = SuccessMsg;

            return Json(new { MsgType = Success, Url = Request.UrlReferrer.AbsoluteUri });
        }
        #endregion
        #region State Of Supply
        public ActionResult StateOfSupply(StateOfSupplyModel obj, int? a)
        {
            if (obj.BtnSearch == "Search")
            {
                obj.StateOfSupplylist = AdminRepository.GetStateOfSupplylist(obj.StateName, obj.StateNo).ToList();
            }
            else
            {
                obj.StateOfSupplylist = AdminRepository.GetStateOfSupplylist(obj.StateName, obj.StateNo).ToList();
            }
            return View(obj);
        }
        [HttpPost]
        public ActionResult StateOfSupply(StateOfSupplyModel obj)
        {
            TempData["Msg"] = "";
            HR.DBService.Repositories.AdminRepository AdminR = new DBService.Repositories.AdminRepository();
            if (obj.SateOfSupplyId == 0)
            {
                int Id = AdminR.InsertStateOfSupply(obj, Convert.ToInt32(UserEntity.UserID), OfficeEntity.IpAddress);
                if (Id == 1)
                {
                    TempData["Msg"] = CommonMessage.Save;
                }
                else
                {
                    TempData["Msg"] = CommonMessage.AlredyExist;
                }
            }
            else
            {
                int Id = AdminR.UpdateStateOfSupply(obj, Convert.ToInt32(UserEntity.UserID), OfficeEntity.IpAddress);
                if (Id == 1)
                {
                    TempData["Msg"] = CommonMessage.Update;
                }
                else
                {
                    TempData["Msg"] = CommonMessage.AlredyExist;
                }
            }
            return Redirect(Request.UrlReferrer.AbsoluteUri);
        }
        #endregion
        #region Project Document
        public ActionResult ProjectDocument(ProjectDocumentModal obj)
        {
            using (var db = new HRDataEntities())
            {
                ViewBag.SearchProjectId = new SelectList(db.tbl_ModuleMaster.OrderBy(x => x.ModuleName), "ModuleId", "ModuleName").ToList();
                ViewBag.ProjectId = new SelectList(db.tbl_ModuleMaster.OrderBy(x => x.ModuleName), "ModuleId", "ModuleName").ToList();
                //ViewBag.ProjectId = CommonRepository.GetModuleDD();

                if (obj.btnsearch == "Search")
                {
                    var parameters = new object[] { obj.SearchProjectId };
                    obj.ProjectDocumentModalDetails = db.Database.SqlQuery<ProjectDocumentModallList>("SP_GetSelectProjectDocument {0}", parameters).ToList();
                }
            }
            return View(obj);
        }
        [HttpPost]
        public ActionResult ProjectDocument(ProjectDocumentModal obj, HttpPostedFileBase DocumentFile)
        {
            int UpdateBy = Convert.ToInt32(UserEntity.UserID);
            string IPAddress = OfficeEntity.IpAddress;
            obj.CreateBy = Convert.ToInt32(Session["UserID"]);
            obj.CreateDate = DateTime.Now;

            DateTime? FillDate_Date = null;
            if (obj.FillDate != null && obj.FillDate != "dd/mm/yyyy")
                FillDate_Date = Convert.ToDateTime(obj.FillDate, culture);

            string Success = "Success"; string Message = "";
            using (var db = new HRDataEntities())
            {
                if (obj.ID == 0)
                {
                    var parameters = new object[] { obj.ProjectId, obj.ApkVersion, FillDate_Date, obj.Commant, obj.CreateBy, obj.CreateDate, OfficeEntity.IpAddress };
                    var PDId = db.Database.SqlQuery<int>("Sp_ProjectDocumentation_1 {0},{1},{2},{3},{4},{5},{6}", parameters).FirstOrDefault();
                    if (PDId == -1)
                    {
                        Success = "Error";
                        Message = "Version no. already exists";
                    }
                    else if (PDId == -2)
                    {
                        Success = "Error";
                        Message = "Date not allowed";
                    }
                    else
                    {
                        if (DocumentFile != null)
                        {
                            if (DocumentFile.ContentLength > 0)
                            {
                                try
                                {
                                    string fileName = UploadFile.UploadAnyDocument(DocumentFile, PhysicalFilePath.PathName, PhysicalFilePath.Folder_ProjectDocument, "PD_");
                                    var parameters_1 = new object[] { PDId, fileName, obj.CreateBy, obj.CreateDate, OfficeEntity.IpAddress };
                                    var data_1 = db.Database.SqlQuery<int?>("Sp_ProjectDocumentation_Document_File {0},{1},{2},{3},{4}", parameters_1).FirstOrDefault();
                                    TempData["Msg"] = "Save Successfully";
                                }
                                catch (Exception ex)
                                {
                                    Success = "Error";
                                    Success = ex.Message;
                                }
                            }
                        }
                    }
                }
                else
                {
                    var parameters = new object[] { obj.ID, obj.ProjectId, obj.ApkVersion, FillDate_Date, obj.Commant, obj.CreateBy, obj.CreateDate, OfficeEntity.IpAddress };
                    var data = db.Database.SqlQuery<int>("Sp_UpdateProjectDocumentation {0},{1},{2},{3},{4},{5},{6},{7}", parameters).FirstOrDefault();

                    if (data == -1)
                    {
                        Success = "Error";
                        Message = "Version No. Already exists";
                    }
                    else if (data == -2)
                    {
                        Success = "Error";
                        Message = "Date not allowed";
                    }
                    else
                    {
                        TempData["Msg"] = "Update Successfully";
                    }
                }
            }

            return Json(new { MsgType = Success, Message = Message, Url = Request.UrlReferrer.AbsoluteUri });

        }
        [HttpPost]
        public ActionResult ProjectDocumentUploadFile(ProjectDocumentModal obj, HttpPostedFileBase DocumentFile)
        {
            int UpdateBy = Convert.ToInt32(UserEntity.UserID);
            string IPAddress = OfficeEntity.IpAddress;
            obj.CreateBy = Convert.ToInt32(Session["UserID"]);
            obj.CreateDate = DateTime.Now;

            string SuccessMsg = "File Upload Successfully";

            using (var db = new HRDataEntities())
            {
                string fileName = UploadFile.UploadAnyDocument(DocumentFile, PhysicalFilePath.PathName, PhysicalFilePath.Folder_ProjectDocument, "PD_");

                if (DocumentFile != null)
                {
                    if (DocumentFile.ContentLength > 0)
                    {
                        var parameters_1 = new object[] { obj.PDId, fileName, obj.CreateBy, obj.CreateDate, OfficeEntity.IpAddress };
                        var data_1 = db.Database.SqlQuery<int>("Sp_ProjectDocumentation_Document_File {0},{1},{2},{3},{4}", parameters_1).FirstOrDefault();
                    }
                }
            }

            TempData["Msg"] = SuccessMsg;
            return Redirect(Request.UrlReferrer.AbsoluteUri);
        }
        public ActionResult GetProjectDocumentUploadFile(int ID)
        {
            HRDataEntities dbnew = new HRDataEntities();
            var parameters = new object[] { ID };
            var filedata = (from s in dbnew.Database.SqlQuery<ProjectDocumentList>("Sp_GetProjectDocumentationFile {0}", parameters).ToList()
                            select new
                            {
                                DocumentId = s.Project_DocumentID,
                                FilePath = PhysicalFilePath.ActualPathName + PhysicalFilePath.Folder_ProjectDocument + @"\" + s.Document
                            }).ToList();
            return Json(filedata, JsonRequestBehavior.AllowGet);
        }
        public ActionResult GetProjectDocumentHistory(int ID)
        {
            HRDataEntities dbnew = new HRDataEntities();
            var parameters = new object[] { ID };
            var filedata = (from s in dbnew.Database.SqlQuery<ProjectDocumentListHistory>("Sp_GetProjectDocumentHistory {0}", parameters).ToList()
                            select new
                            {
                                ID = s.ID,
                                Project_IDH = s.Project_IDH,
                                ProjectName_H = s.ProjectName_H,
                                VersionNo_H = s.VersionNo_H,
                                VersionDate_H = s.VersionDate_H,
                                Comment_H = s.Comment_H,
                                DocumentExists_H = s.DocumentExists_H
                            }).ToList();
            return Json(filedata, JsonRequestBehavior.AllowGet);
        }
        public ActionResult DeleteProjectDocumentUploadFile(int ID)
        {
            HRDataEntities dbnew = new HRDataEntities();
            var parameters = new object[] { ID };
            var PDId = dbnew.Database.SqlQuery<int>("Sp_DeleteProjectDocument {0}", parameters).FirstOrDefault();
            var parameters_1 = new object[] { PDId };
            var filedata = (from s in dbnew.Database.SqlQuery<ProjectDocumentList>("Sp_GetProjectDocumentationFile {0}", parameters_1).ToList()
                            select new
                            {
                                DocumentId = s.Project_DocumentID,
                                FilePath = PhysicalFilePath.ActualPathName + PhysicalFilePath.Folder_ProjectDocument + @"\" + s.Document
                            }).ToList();
            return Json(filedata, JsonRequestBehavior.AllowGet);
        }
        public ActionResult GetProjectDocumentVersionNo(int ProjectId)
        {
            HRDataEntities dbnew = new HRDataEntities();
            //var PDId = dbnew.tbl_ProjectDocumentation.Where(x => x.ProjectId == ProjectId).FirstOrDefault();

            var parameters = new object[] { ProjectId };
            var VersionNo_PDId = dbnew.Database.SqlQuery<string>("Sp_GetLastVersionNo {0}", parameters).FirstOrDefault();

            string VersionNo = "0.0.0";
            if (VersionNo_PDId == null)
                VersionNo = "1.0.0";
            else
            {
                Version version = new Version(VersionNo_PDId);
                int Build = version.Build + 1;
                int Minor = version.Minor;
                int Major = version.Major;

                if (Build > 9)
                {
                    Build = 0;
                    Minor += 1;
                    if (Minor > 9)
                    {
                        Minor = 0;
                        Major += 1;
                    }
                }


                VersionNo = new Version(Major, Minor, Build).ToString();
            }

            return Json(VersionNo.ToString(), JsonRequestBehavior.AllowGet);
        }
        #endregion
        #region QuantityType Master      
        public ActionResult QuantityType(QuantityTypeModel obj)
        {
            if (obj.BtnSearch == "Search")
            {
                obj.QuantityTypelist = AdminRepository.GetQuantityTypelist(obj.QuantityType).ToList();
            }
            else
            {
                obj.QuantityTypelist = AdminRepository.GetQuantityTypelist(obj.QuantityType).ToList();
            }
            return View(obj);
        }
        [HttpPost]
        public ActionResult AddUpdateQuantityType(QuantityTypeModel obj)
        {
            TempData["Msg"] = "";
            if (obj.QuantityTypeId == 0)
            {
                int Id = AdminRepository.InsertGetQuantityType(obj, Convert.ToInt32(UserEntity.UserID), OfficeEntity.IpAddress);
                if (Id == 1)
                {
                    TempData["Msg"] = CommonMessage.Save;
                }
                else
                {
                    TempData["Msg"] = CommonMessage.AlredyExist;
                }
            }
            else
            {
                int Id = AdminRepository.UpdateQuantityType(obj, Convert.ToInt32(UserEntity.UserID), OfficeEntity.IpAddress);
                TempData["Msg"] = CommonMessage.Update;
                if (Id == 1)
                {
                    TempData["Msg"] = CommonMessage.Update;
                }
                else
                {
                    TempData["Msg"] = CommonMessage.AlredyExist;
                }
            }
            return Redirect(Request.UrlReferrer.AbsoluteUri);
        }
        #endregion
        #region Change Intime Outtime
        public ActionResult ChangeIntimeOuttime(ChangeIntimeOuttimeModal obj, string cmd)
        {
            ViewBag.InTime_HH = new SelectList(SharedDropDown.GetHours(), "Value", "Text");
            ViewBag.InTime_MM = new SelectList(SharedDropDown.GetMinutes(), "Value", "Text");
            ViewBag.InTime_TT = new SelectList(SharedDropDown.GetAMPM(), "Value", "Text");

            ViewBag.OutTime_HH = new SelectList(SharedDropDown.GetHours(), "Value", "Text");
            ViewBag.OutTime_MM = new SelectList(SharedDropDown.GetMinutes(), "Value", "Text");
            ViewBag.OutTime_TT = new SelectList(SharedDropDown.GetAMPM(), "Value", "Text");

            if (obj.SearchDate == null)
                obj.SearchDate = DateTime.Now.ToString("dd/MM-yyyy");

            if (cmd == "Search")
            {
                using (var db = new HRDataEntities())
                {
                    var parameter = new object[] { Convert.ToDateTime(obj.SearchDate, culture) };
                    obj.ChangeIntimeOuttimeModalDetails = db.Database.SqlQuery<ChangeIntimeOuttimeModalList>("SP_ChangeIntimeOuttimeList {0}", parameter).ToList();

                    obj.SearchRecord = "No Record";
                }
            }

            return View(obj);

        }
        [HttpPost]
        public ActionResult ChangeIntimeOuttime(ChangeIntimeOuttimeModal obj)
        {
            int UpdateBy = Convert.ToInt32(UserEntity.UserID);
            string IPAddress = OfficeEntity.IpAddress;
            obj.CreateBy = Convert.ToInt32(Session["UserID"]);

            string Success = "Success", NotAllow = ""; ;
            using (var db = new HRDataEntities())
            {
                if (obj.ID != null)
                {
                    DateTime? OutTime_HH_1 = null, Old_OutTime_1 = null;
                    if (obj.OutTime_HH != null)
                    {
                        OutTime_HH_1 = Convert.ToDateTime(obj.WorkDate + " " + obj.OutTime_HH + ":" + obj.OutTime_MM + ":00 " + obj.OutTime_TT, culture);
                        Old_OutTime_1 = Convert.ToDateTime(obj.WorkDate + " " + obj.Old_OutTime, culture);


                        if (Convert.ToDateTime(obj.WorkDate + " " + obj.InTime_HH + ":" + obj.InTime_MM + ":00 " + obj.InTime_TT, culture) > OutTime_HH_1)
                        {
                            NotAllow = "NotAllow";
                        }

                    }
                    if (NotAllow != "NotAllow")
                    {
                        var parameters = new object[] { obj.ID,Convert.ToDateTime(obj.WorkDate + " " + obj.InTime_HH + ":" + obj.InTime_MM + ":00 " + obj.InTime_TT, culture),
                                                           Convert.ToDateTime(obj.WorkDate + " " +  obj.Old_InTime, culture),
                                                           OutTime_HH_1,
                                                           Old_OutTime_1,
                        obj.CreateBy, OfficeEntity.IpAddress };
                        db.Database.SqlQuery<int>("Sp_ChangeIntimeOutTimeUpdate {0},{1},{2},{3},{4},{5},{6}", parameters).FirstOrDefault();

                        TempData["Msg"] = "Update Successfully";
                    }
                    else
                    {
                        return Json(new { MsgType = "Error" });
                    }
                }

            }

            return Json(new { MsgType = Success, Url = Request.UrlReferrer.AbsoluteUri });

        }
        #endregion
        #region Payment
        public ActionResult Payment(PaymentModal obj)
        {
            int EmployeeId = Convert.ToInt32(UserEntity.UserID);
            ModelState.Clear();
            ViewBag.ModeId = new SelectList(SharedDropDown.GetModeDropdown().ToList(), "Value", "Text", obj.ModeId).ToList();
            if (obj.ModeId == 0)
            {
                obj.ModeId = 2;
            }

            ViewBag.ModeIdSearch = new SelectList(SharedDropDown.GetModeDropdown1().ToList(), "Value", "Text").ToList();

            if (obj.FromDate == null)
                obj.FromDate = DateTime.Now.ToString("dd/MM-yyyy");
            if (obj.ToDate == null)
                obj.ToDate = DateTime.Now.ToString("dd/MM-yyyy");
            if (obj.Date_Txt == null)
                obj.Date_Txt = DateTime.Now.ToString("dd/MM-yyyy");

            using (var db = new HRDataEntities())
            {
                obj.FromBankId = db.tbl_CompanyBankDetail.Where(x => x.CompanyId == 1 && x.IsDefault == 1).Select(x => x.Id).FirstOrDefault();
                ViewBag.FromBankId = new SelectList(db.tbl_CompanyBankDetail.Where(x => x.CompanyId == 1).ToList(), "Id", "BankName", obj.FromBankId);
            }

            DateTime? FromDate = null;
            DateTime? ToDate = null;
            if (obj.FromDate != null)
                FromDate = Convert.ToDateTime(obj.FromDate, culture);

            if (obj.ToDate != null)
                ToDate = Convert.ToDateTime(obj.ToDate, culture);

            using (var db = new HRDataEntities())
            {
                var parameters = new object[] { obj.ClientId_Search, FromDate, ToDate, obj.ModeIdSearch };
                obj.PaymentModalDetails = db.Database.SqlQuery<PaymentModalList>("Sp_GetSelectPayment {0},{1},{2},{3}", parameters).ToList();
            }
            if (TempData["Date_Txt_1"] != null)
                obj.Date_Txt = Convert.ToString(TempData["Date_Txt_1"]);

            return View(obj);
        }
        public ActionResult Payment_Update(PaymentModal obj)
        {
            int PaymentId = obj.PaymentId;
            int EmployeeId = Convert.ToInt32(UserEntity.UserID);
            ModelState.Clear();
            ViewBag.ModeId = new SelectList(SharedDropDown.GetModeDropdown().ToList(), "Value", "Text").ToList();

            ViewBag.ModeIdSearch = new SelectList(SharedDropDown.GetModeDropdown1().ToList(), "Value", "Text").ToList();

            if (obj.FromDate == null)
                obj.FromDate = DateTime.Now.ToString("dd/MM-yyyy");
            if (obj.ToDate == null)
                obj.ToDate = DateTime.Now.ToString("dd/MM-yyyy");
            if (obj.Date_Txt == null)
                obj.Date_Txt = DateTime.Now.ToString("dd/MM-yyyy");

            using (var db = new HRDataEntities())
            {
                obj.FromBankId = db.tbl_CompanyBankDetail.Where(x => x.CompanyId == 1 && x.IsDefault == 1).Select(x => x.Id).FirstOrDefault();
                ViewBag.FromBankId = new SelectList(db.tbl_CompanyBankDetail.Where(x => x.CompanyId == 1).ToList(), "Id", "BankName", obj.FromBankId);
            }

            DateTime? FromDate = null;
            DateTime? ToDate = null;
            if (obj.FromDate != null)
                FromDate = Convert.ToDateTime(obj.FromDate, culture);

            if (obj.ToDate != null)
                ToDate = Convert.ToDateTime(obj.ToDate, culture);



            return View(obj);
        }
        [HttpPost]
        public ActionResult Payment(PaymentModal obj, string abcd)
        {
            obj.CreateDate = DateTime.Now;

            DateTime? Date_Txt_1 = null;
            if (obj.Date_Txt != null && obj.Date_Txt != "dd/mm/yyyy")
                Date_Txt_1 = Convert.ToDateTime(obj.Date_Txt, culture);
            if (obj.ModeId == 1)
            {
                obj.RefrenceNo = "";
            }

            using (var db = new HRDataEntities())
            {
                tbl_Payment tblins = new tbl_Payment();
                tblins.Emp_Vendor_Id = obj.ClientId;
                tblins.Type = obj.Type;
                tblins.Payment_Date = Date_Txt_1;
                tblins.ModeofPayment = obj.ModeId;
                tblins.RefNo = obj.RefrenceNo;
                tblins.Amount = Convert.ToDecimal(obj.Amount_Txt);
                if (obj.ModeId == 2 || obj.ModeId == 3)
                {
                    tblins.BankId = obj.EmpBankId;
                    tblins.FromBankId = obj.FromBankId;
                    tblins.Other_Bank = obj.OtherBank;
                }
                tblins.AccountOF = obj.OnAccountOff;
                tblins.CreateDate = DateTime.Now;
                tblins.CreateBy = UserEntity.UserID;
                tblins.IpAddress = OfficeEntity.IpAddress;
                db.tbl_Payment.Add(tblins);
                db.SaveChanges();
            }

            //using (var db = new HRDataEntities())
            //{
            //    var OnAccountOff = db.tbl_Payment_Outstanding.Where(x => x.PaymentOutstanding_ID == obj.OnAccountOff).FirstOrDefault();
            //    if (OnAccountOff != null)
            //    {
            //        tbl_Detailsof_PaymentDetails tbl_Pay = new tbl_Detailsof_PaymentDetails();
            //        tbl_Pay.PaymentOutstanding_ID = OnAccountOff.PaymentOutstanding_ID;
            //        tbl_Pay.PaymentId = db.tbl_Payment.Max(x => x.PaymentId);
            //        tbl_Pay.TypeOfPayment = obj.Type;
            //        tbl_Pay.Emp_Vendor_Id = obj.ClientId;
            //        tbl_Pay.Date = Date_Txt_1;
            //        tbl_Pay.Description = " Salary for the month " + Convert.ToDateTime(OnAccountOff.Date).ToString("MMM yyyy") + ".";
            //        if (Convert.ToDecimal(obj.Amount_Txt) > (Convert.ToDecimal(OnAccountOff.Amount) - Convert.ToDecimal(OnAccountOff.Paid_Amount)))
            //        {
            //            tbl_Pay.Amount = Convert.ToDecimal(OnAccountOff.Amount) - Convert.ToDecimal(OnAccountOff.Paid_Amount);
            //        }
            //        else
            //        {
            //            tbl_Pay.Amount = Convert.ToDecimal(obj.Amount_Txt);
            //        }
            //        tbl_Pay.CreateDate = DateTime.Now;
            //        tbl_Pay.CreateBy = UserEntity.UserID;
            //        tbl_Pay.IPAddress = OfficeEntity.IpAddress;
            //        tbl_Pay.WRId = OnAccountOff.WRId;
            //        db.tbl_Detailsof_PaymentDetails.Add(tbl_Pay);
            //        db.SaveChanges();
            //        obj.CreateBy = Convert.ToInt32(UserEntity.UserID);
            //        var parameters = new object[] { obj.ClientId, Date_Txt_1, OnAccountOff.PaymentOutstanding_ID, Convert.ToDecimal(obj.Amount_Txt), obj.CreateDate, obj.CreateBy, OfficeEntity.IpAddress, obj.Type == "E" ? "Salary" : "Purchase", OnAccountOff.WRId };
            //        db.Database.SqlQuery<int>("SP_Payment_Outstanding {0},{1},{2},{3},{4},{5},{6},{7},{8}", parameters).FirstOrDefault();
            //    }
            //}

            //TempData["Date_Txt_1"] = obj.Date_Txt;

            TempData["Msg"] = "Save Successfully";

            return Redirect(Request.UrlReferrer.AbsoluteUri);
        }
        [HttpPost]
        public ActionResult PaymentNew(PaymentModal obj, string abcd)
        {
            obj.CreateDate = DateTime.Now;

            DateTime? Date_Txt_1 = null;
            if (obj.Date_Txt != null && obj.Date_Txt != "dd/mm/yyyy")
                Date_Txt_1 = Convert.ToDateTime(obj.Date_Txt, culture);
            if (obj.ModeId == 1)
            {
                obj.RefrenceNo = "";
            }

            using (var db = new HRDataEntities())
            {
                tbl_Payment tblins = new tbl_Payment();
                tblins.Emp_Vendor_Id = obj.ClientId;
                tblins.Type = obj.Type;
                tblins.Payment_Date = Date_Txt_1;
                tblins.ModeofPayment = obj.ModeId;
                tblins.RefNo = obj.RefrenceNo;
                tblins.Amount = Convert.ToDecimal(obj.Amount_Txt);
                if (obj.ModeId == 2 || obj.ModeId == 3)
                {
                    tblins.BankId = obj.EmpBankId;
                    tblins.FromBankId = obj.FromBankId;
                    tblins.Other_Bank = obj.OtherBank;
                }
                tblins.CreateDate = DateTime.Now;
                tblins.CreateBy = UserEntity.UserID;
                tblins.IpAddress = OfficeEntity.IpAddress;
                db.tbl_Payment.Add(tblins);
                db.SaveChanges();
            }

            using (var db = new HRDataEntities())
            {
                foreach (var item in obj.AmountList)
                {
                    //var OnAccountOff = db.tbl_Payment_Outstanding.Where(x => x.PaymentOutstanding_ID == obj.OnAccountOff).FirstOrDefault();
                    var OnAccountOff = db.tbl_Payment_Outstanding.Where(x => x.WRId == item.WRId).FirstOrDefault();
                    if (OnAccountOff != null && item.Amount != null)
                    {
                        tbl_Detailsof_PaymentDetails tbl_Pay = new tbl_Detailsof_PaymentDetails();
                        tbl_Pay.PaymentOutstanding_ID = item.WRId;
                        tbl_Pay.PaymentId = db.tbl_Payment.Max(x => x.PaymentId);
                        tbl_Pay.TypeOfPayment = obj.Type;

                        tbl_Pay.Emp_Vendor_Id = obj.ClientId;
                        tbl_Pay.Date = Date_Txt_1;
                        tbl_Pay.Description = "Salary for the month " + Convert.ToDateTime(OnAccountOff.Date).ToString("MMM yyyy") + ".";

                        if (Convert.ToDecimal(item.Amount) > (Convert.ToDecimal(OnAccountOff.Amount) - Convert.ToDecimal(OnAccountOff.Paid_Amount)))
                        {
                            tbl_Pay.Amount = Convert.ToDecimal(OnAccountOff.Amount) - Convert.ToDecimal(OnAccountOff.Paid_Amount);
                        }
                        else
                        {
                            tbl_Pay.Amount = Convert.ToDecimal(item.Amount);
                        }
                        //tbl_Pay.Amount = Convert.ToDecimal(OnAccountOff.Amount);

                        tbl_Pay.CreateDate = DateTime.Now;
                        tbl_Pay.CreateBy = UserEntity.UserID;
                        tbl_Pay.IPAddress = OfficeEntity.IpAddress;
                        tbl_Pay.WRId = OnAccountOff.WRId;
                        db.tbl_Detailsof_PaymentDetails.Add(tbl_Pay);
                        db.SaveChanges();

                        if (OnAccountOff != null && OnAccountOff.PaymentOutstanding_ID != 0)
                        {
                            var parameters = new object[] { obj.ClientId, Date_Txt_1, OnAccountOff.PaymentOutstanding_ID, Convert.ToDecimal(item.Amount), obj.CreateDate, obj.CreateBy, OfficeEntity.IpAddress, obj.Type == "E" ? "Salary" : "Purchase", OnAccountOff.WRId };
                            db.Database.SqlQuery<int>("SP_Payment_Outstanding {0},{1},{2},{3},{4},{5},{6},{7},{8}", parameters).FirstOrDefault();
                        }
                    }
                }
            }

            TempData["Date_Txt_1"] = obj.Date_Txt;

            TempData["Msg"] = "Save Successfully";

            return Redirect(Request.UrlReferrer.AbsoluteUri);
        }
        public JsonResult GetEmpPaymentOutstandingList(int EmpId, string Type, string Date_Txt)
        {
            using (var dbnew = new HRDataEntities())
            {
                //var PaymentOutstandingList = dbnew.Sp_GetSelectPayment_Outstanding().ToList();

                var parameters = new object[] { EmpId, Type, Convert.ToDateTime(Date_Txt, culture) };
                var PaymentOutstandingList = dbnew.Database.SqlQuery<Sp_GetSelectPayment_Outstanding_E>("Sp_GetSelectPayment_Outstanding {0},{1},{2}", parameters).ToList();

                return Json(PaymentOutstandingList, JsonRequestBehavior.AllowGet);
            }
        }
        public JsonResult GetEmpBankList(int EmpId)
        {
            using (var dbnew = new HRDataEntities())
            {
                var banklist = dbnew.tbl_UserBankDetail.Where(x => x.EmpId == EmpId).ToList();
                return Json(banklist, JsonRequestBehavior.AllowGet);
            }
        }
        public JsonResult GetClientBankList(int ClientId)
        {
            using (var dbnew = new HRDataEntities())
            {
                var banklist = dbnew.tbl_CompanyBankDetail.Where(x => x.CompanyId == ClientId).ToList();
                return Json(banklist, JsonRequestBehavior.AllowGet);
            }
        }
        public JsonResult AutoCompleteClientPayee(string term)
        {
            AdminRepository AdminRepository = new AdminRepository();
            var DataList1 = AdminRepository.GetPaymentPayeeDetails(term).ToList();
            var DataList = (from u in DataList1
                            select new
                            {
                                id = u.ClientId,
                                value = u.ClientDetail,
                                value1 = u.Type
                            }).Distinct();
            return Json(DataList.OrderBy(x => x.value).ToList(), JsonRequestBehavior.AllowGet);
        }
        public JsonResult AutoCompleteClientPayee_Search(string term)
        {
            AdminRepository AdminRepository = new AdminRepository();
            var DataList1 = AdminRepository.GetPaymentPayeeDetails_search(term).ToList();
            var DataList = (from u in DataList1
                            select new
                            {
                                id = u.ClientId,
                                value = u.ClientDetail
                            }).Distinct();
            return Json(DataList.OrderBy(x => x.value).ToList(), JsonRequestBehavior.AllowGet);
        }
        #endregion
        #region Receipt Master
        public ActionResult ReceiptMaster(ReceiptModal obj)
        {
            int EmployeeId = Convert.ToInt32(UserEntity.UserID);
            ModelState.Clear();
            ViewBag.ModeId = new SelectList(SharedDropDown.GetModeDropdown().ToList(), "Value", "Text").ToList();

            if (obj.FromDate == null)
                obj.FromDate = DateTime.Now.ToString("dd/MM-yyyy");
            if (obj.ToDate == null)
                obj.ToDate = DateTime.Now.ToString("dd/MM-yyyy");
            if (obj.Date_Txt == null)
                obj.Date_Txt = DateTime.Now.ToString("dd/MM-yyyy");

            using (var db = new HRDataEntities())
            {
                obj.ToBankId = db.tbl_CompanyBankDetail.Where(x => x.CompanyId == 1 && x.IsDefault == 1).Select(x => x.Id).FirstOrDefault();
                ViewBag.ToBankId = new SelectList(db.tbl_CompanyBankDetail.Where(x => x.CompanyId == 1).ToList(), "Id", "BankName", obj.ToBankId);
                //ViewBag.EmpId = new SelectList(db.tbl_UserDetail.Where(x => x.IsActive == 1 && x.InJob == 1).OrderBy(x => x.EmpName).ToList(), "EmpId", "EmpName", obj.EmpId);
                //ViewBag.EmpId1 = new SelectList(db.tbl_UserDetail.Where(x => x.IsActive == 1 && x.InJob == 1).OrderBy(x => x.EmpName).ToList(), "EmpId", "EmpName", obj.EmpId1);
            }

            DateTime? FromDate = null;
            DateTime? ToDate = null;
            if (obj.FromDate != null)
                FromDate = Convert.ToDateTime(obj.FromDate, culture);

            if (obj.ToDate != null)
                ToDate = Convert.ToDateTime(obj.ToDate, culture);

            using (var db = new HRDataEntities())
            {
                var parameters = new object[] { obj.ClientId_Search, FromDate, ToDate };
                obj.ReceiptModalDetails = db.Database.SqlQuery<ReceiptModalList>("Sp_GetSelectReceipt {0},{1},{2}", parameters).ToList();
            }


            return View(obj);
        }
        [HttpPost]
        public ActionResult ReceiptMaster(ReceiptModal obj, string abcd)
        {
            obj.CreateDate = DateTime.Now;

            DateTime? Date_Txt_1 = null;
            if (obj.Date_Txt != null && obj.Date_Txt != "dd/mm/yyyy")
                Date_Txt_1 = Convert.ToDateTime(obj.Date_Txt, culture);
            if (obj.ModeId == 1)
            {
                obj.RefrenceNo = "";
            }

            using (var db = new HRDataEntities())
            {
                tbl_ReceiptMaster tblins = new tbl_ReceiptMaster();
                tblins.Emp_Vendor_Id = obj.ClientId;
                tblins.Type = obj.Type;
                tblins.Receipt_Date = Date_Txt_1;
                tblins.ModeofReceipt = obj.ModeId;
                tblins.RefNo = obj.RefrenceNo;
                tblins.Amount = Convert.ToDecimal(obj.Amount_Txt);
                if (obj.ModeId == 2)
                {
                    tblins.FromBankId = obj.FromBankId;
                    tblins.BankId = obj.ToBankId;
                }
                tblins.CreateDate = DateTime.Now;
                tblins.CreateBy = UserEntity.UserID;
                tblins.IpAddress = OfficeEntity.IpAddress;
                db.tbl_ReceiptMaster.Add(tblins);
                db.SaveChanges();
            }

            if (obj.OnAccountOff != null)
            {
                using (var db = new HRDataEntities())
                {
                    var parameters = new object[] { obj.ClientId, Date_Txt_1, obj.OnAccountOff, obj.Amount_Txt, obj.CreateDate, obj.CreateBy, OfficeEntity.IpAddress, obj.Type == "E" ? "Recipt" : "Sale" };
                    db.Database.SqlQuery<int>("SP_Receipt_Outstanding {0},{1},{2},{3},{4},{5},{6},{7}", parameters).FirstOrDefault();
                }
            }
            TempData["Msg"] = "Save Successfully";

            return Redirect(Request.UrlReferrer.AbsoluteUri);
        }
        public JsonResult GetEmpReceiptMasterOutstandingList(int EmpId, string Type)
        {
            using (var dbnew = new HRDataEntities())
            {
                var PaymentOutstandingList = dbnew.Sp_GetSelectReceipt_Outstanding(EmpId, Type).ToList();
                return Json(PaymentOutstandingList, JsonRequestBehavior.AllowGet);
            }
        }
        #endregion
        #region Extra Payment
        public ActionResult ExtraPayment(ExtraPaymentModal obj)
        {
            int EmployeeId = Convert.ToInt32(UserEntity.UserID);
            ModelState.Clear();
            ViewBag.ModeId = new SelectList(SharedDropDown.GetModeDropdown().ToList(), "Value", "Text").ToList();

            if (obj.FromDate == null)
                obj.FromDate = DateTime.Now.ToString("dd/MM-yyyy");
            if (obj.ToDate == null)
                obj.ToDate = DateTime.Now.ToString("dd/MM-yyyy");
            if (obj.Date_Txt == null)
                obj.Date_Txt = DateTime.Now.ToString("dd/MM-yyyy");

            using (var db = new HRDataEntities())
            {
                obj.FromBankId = db.tbl_CompanyBankDetail.Where(x => x.CompanyId == 1 && x.IsDefault == 1).Select(x => x.Id).FirstOrDefault();
                ViewBag.FromBankId = new SelectList(db.tbl_CompanyBankDetail.Where(x => x.CompanyId == 1).ToList(), "Id", "BankName", obj.FromBankId);
                ViewBag.EmpId = new SelectList(db.tbl_UserDetail.Where(x => x.IsActive == 1 && x.InJob == 1).OrderBy(x => x.EmpName).ToList(), "EmpId", "EmpName", obj.EmpId);
            }

            DateTime? FromDate = null;
            DateTime? ToDate = null;
            if (obj.FromDate != null)
                FromDate = Convert.ToDateTime(obj.FromDate, culture);

            if (obj.ToDate != null)
                ToDate = Convert.ToDateTime(obj.ToDate, culture);

            using (var db = new HRDataEntities())
            {
                var parameters = new object[] { obj.EmpId, FromDate, ToDate };
                obj.ExtraPaymentModalDetails = db.Database.SqlQuery<ExtraPaymentModalList>("Sp_GetSelectExtraPayment {0},{1},{2}", parameters).ToList();
            }


            return View(obj);
        }
        [HttpPost]
        public ActionResult ExtraPayment(ExtraPaymentModal obj, string abcd)
        {
            obj.CreateDate = DateTime.Now;

            DateTime? Date_Txt_1 = null;
            if (obj.Date_Txt != null && obj.Date_Txt != "dd/mm/yyyy")
                Date_Txt_1 = Convert.ToDateTime(obj.Date_Txt, culture);
            if (obj.ModeId == 1)
            {
                obj.RefrenceNo = "";
            }

            using (var db = new HRDataEntities())
            {
                tbl_ExtraPayment tblins = new tbl_ExtraPayment();
                tblins.EmpId = obj.EmpId;
                tblins.Payment_Date = Date_Txt_1;
                tblins.ModeofPayment = obj.ModeId;
                tblins.RefNo = obj.RefrenceNo;
                tblins.Amount = Convert.ToDecimal(obj.Amount_Txt);
                if (obj.ModeId == 2)
                {
                    tblins.BankId = obj.EmpBankId;
                    tblins.FromBankId = obj.FromBankId;
                }
                tblins.CreateDate = DateTime.Now;
                tblins.CreateBy = UserEntity.UserID;
                tblins.IpAddress = OfficeEntity.IpAddress;
                db.tbl_ExtraPayment.Add(tblins);
                db.SaveChanges();
            }
            TempData["Msg"] = "Save Successfully";


            return Redirect(Request.UrlReferrer.AbsoluteUri);
        }

        #endregion
        #region Offset - Master
        public ActionResult Offset(OffsetModel obj)
        {
            if (obj.SearchFinYear == 0)
            {
                if (DateTime.Now.Month == 1 || DateTime.Now.Month == 2 || DateTime.Now.Month == 3)
                    obj.SearchFinYear = DateTime.Now.Year - 1;
                else
                    obj.SearchFinYear = DateTime.Now.Year;
            }
            ViewBag.SearchFinYear = new SelectList(SharedDropDown.GetfinYear3(), "Value", "Text", obj.SearchFinYear).ToList();
            ViewBag.searchEmployee = AdminRepository.bindDropdwonEmployeeNameNew(obj.SearchFinYear);
            if (obj.BtnSearch == "Search")
            {
                obj.ExtratListNew = AdminRepository.GetExtraLsit(obj.SearchEmployee, obj.SearchFinYear).ToList();
                obj.SalarytListNew = AdminRepository.GetSalaryLsit(obj.SearchEmployee, obj.SearchFinYear).ToList();

            }
            return View(obj);
        }
        public JsonResult GetWagesRegisterEmployeeNew(int FinYear)
        {
            var emplist = AdminRepository.bindDropdwonEmployeeNameNew(FinYear);
            return Json(emplist, JsonRequestBehavior.AllowGet);
        }
        public ActionResult AddOffset(OffsetModel obj)
        {
            HRDataEntities db = new HRDataEntities();
            foreach (var item in obj.ExtratListNew)
            {
                foreach (var item1 in obj.SalarytListNew)
                {
                    if (item.Id == obj.IdRedioExtra && item1.WRId == obj.WRIdRedio)
                    {
                        try
                        {
                            tbl_Offset tbl = new tbl_Offset();
                            tbl.EtraId = item.Id;
                            tbl.ExtraPayment = obj.ExtraPayment;
                            tbl.WRId = item1.WRId;
                            tbl.WROffset = obj.WROffset;
                            tbl.CreateBy = UserEntity.UserID;
                            tbl.CreateDate = DateTime.Now;
                            tbl.IpAddress = OfficeEntity.IpAddress;
                            db.tbl_Offset.Add(tbl);
                            db.SaveChanges();
                            tbl_WRPaymentDetail tbl1 = new tbl_WRPaymentDetail();
                            tbl1.WRId = item1.WRId;
                            tbl1.ModeofPayment = item.ModePayment;
                            tbl1.RefNo = item.RefNo;
                            tbl1.DateofPayment = Convert.ToDateTime(item.Payment_Date, culture);
                            tbl1.PaidPayment = obj.WROffset;
                            tbl1.IpAddress = OfficeEntity.IpAddress;
                            tbl1.CreateBy = UserEntity.UserID;
                            tbl1.CreateDate = DateTime.Now;
                            tbl1.Flag = "O";
                            db.tbl_WRPaymentDetail.Add(tbl1);
                            db.SaveChanges();
                            TempData["Msg"] = "Save Successfully";
                        }
                        catch (Exception exp)
                        {
                            string ex_message = exp.Message;
                        }

                    }

                }
            }
            return RedirectToAction("Offset", "Admin");
        }
        #endregion
        #region Ledger 
        public ActionResult Ledger(AmountLagerWithfinancialyearModel obj)
        {
            if (obj.SearchFinYear == 0)
            {
                if (DateTime.Now.Month == 1 || DateTime.Now.Month == 2 || DateTime.Now.Month == 3)
                    obj.SearchFinYear = DateTime.Now.Year - 1;
                else
                    obj.SearchFinYear = DateTime.Now.Year;
            }
            ViewBag.SearchFinYear = new SelectList(SharedDropDown.GetfinYear3(), "Value", "Text", obj.SearchFinYear).ToList();
            obj.IsAdmin = Convert.ToInt32(UserEntity.isAdmin);
            if (obj.IsAdmin == 1)
            {
                ViewBag.searchEmployee = AdminRepository.bindDropdwonEmployeeNameNew(obj.SearchFinYear);
            }
            else
            {
                ViewBag.searchEmployee = AdminRepository.bindDropdwonEmployeeNameNew(obj.SearchFinYear).Where(x => x.Value == UserEntity.UserID.ToString());
                obj.SearchEmployee = Convert.ToInt32(UserEntity.UserID);
            }
            if (obj.BtnSearch == "Search")
            {
                obj.AmountLagerWithfinancialyearList = AdminRepository.GetAmountlFinancialYear(obj.SearchEmployee, obj.SearchFinYear).ToList();
            }
            return View(obj);
        }
        #endregion
        #region Add/ edit view OtherInfo
        public ActionResult OtherInfoMaster(OtherInfoModel obj)
        {
            if (!PageNotAccess())
            {
                return RedirectToAction("PageNotFound", "Common");
            }
            using (var db = new HRDataEntities())
            {
                ViewBag.SearchCategoryId = new SelectList(db.OtherInfo_CategoryMaster.OrderBy(x => x.CategoryName), "CategoryId", "CategoryName", obj.SearchCategoryId).ToList();
                ViewBag.SearchTypeId = new SelectList(db.OtherInfo_TypeMaster.OrderBy(x => x.TypeName), "TypeId", "TypeName", obj.SearchTypeId).ToList();

                if (Convert.ToInt32(obj.SearchTypeId) != 0)
                {
                    ViewBag.SearchSubTypeId = new SelectList(db.OtherInfo_SubTypeMaster.Where(x => x.TypeId == obj.SearchTypeId).OrderBy(x => x.SubTypeName), "SubTypeId", "SubTypeName", obj.SearchSubTypeId).ToList();
                }

                ViewBag.CategoryId = new SelectList(db.OtherInfo_CategoryMaster.OrderBy(x => x.CategoryName), "CategoryId", "CategoryName").ToList();
                ViewBag.TypeId = new SelectList(db.OtherInfo_TypeMaster.OrderBy(x => x.TypeName), "TypeId", "TypeName").ToList();

                if (obj.BtnSearch == "Search")
                {
                    var MatchUniquePin = db.tbl_UserDetail.Where(x => x.EmpId == UserEntity.UserID).Select(x => x.UniquePin).FirstOrDefault();
                    if (MatchUniquePin == RandomCreation.Encrypt(obj.SearchUniquePin))
                    {
                        var parameter = new object[] { obj.SearchCategoryId, obj.SearchTypeId, obj.SearchSubTypeId, obj.SearchDescription, UserEntity.UserID };
                        obj.OtherInfoMasterList = db.Database.SqlQuery<OtherInfoMasterE>("SP_GetOtherInfoMaster {0},{1},{2},{3},{4}", parameter).ToList();
                    }
                }
            }
            return View(obj);
        }
        [HttpPost]
        public ActionResult PostOtherInfoMaster(OtherInfoModel obj)
        {
            using (var db = new HRDataEntities())
            {
                string Msg = ""; string MsgType = "";

                DateTime? ImpDate = null;
                if (obj.ImpDate != null && obj.ImpDate != "dd/mm/yyyy")
                    ImpDate = Convert.ToDateTime(obj.ImpDate, culture);

                if (obj.OtherInfoId == 0)
                {
                    var Check = db.OtherInfoMasters.Where(x => x.CategoryId == obj.CategoryId && x.TypeId == obj.TypeId && x.SubTypeId == obj.SubTypeId).FirstOrDefault();
                    if (Check == null)
                    {
                        OtherInfoMaster tblins = new OtherInfoMaster();
                        tblins.CategoryId = obj.CategoryId;
                        tblins.TypeId = obj.TypeId;
                        tblins.SubTypeId = obj.SubTypeId;
                        tblins.Description = obj.Description;
                        tblins.ImpDate = ImpDate;
                        tblins.ImpRemarks = obj.ImpRemarks;
                        tblins.CreateBy = UserEntity.UserID;
                        tblins.CreateDate = DateTime.Now;
                        tblins.IpAddress = OfficeEntity.IpAddress;
                        db.OtherInfoMasters.Add(tblins);
                        db.SaveChanges();
                        MsgType = "Success";
                        Msg = CommonMessage.Save;
                    }
                    else
                    {
                        MsgType = "Error";
                        Msg = CommonMessage.AlredyExist;
                    }
                }
                else
                {
                    var Check = db.OtherInfoMasters.Where(x => x.CategoryId == obj.CategoryId && x.TypeId == obj.TypeId && x.SubTypeId == obj.SubTypeId && x.OtherInfoId != obj.OtherInfoId).FirstOrDefault();
                    if (Check == null)
                    {
                        var Data = db.OtherInfoMasters.Where(x => x.OtherInfoId == obj.OtherInfoId).FirstOrDefault();
                        OtherInfoMasterHistory tblhis = new OtherInfoMasterHistory();
                        tblhis.OtherInfoId = Data.OtherInfoId;
                        tblhis.CategoryId = Data.CategoryId;
                        tblhis.TypeId = Data.TypeId;
                        tblhis.SubTypeId = Data.SubTypeId;
                        tblhis.Description = Data.Description;
                        tblhis.ImpDate = Data.ImpDate;
                        tblhis.ImpRemarks = Data.ImpRemarks;
                        tblhis.CreateBy = Data.CreateBy;
                        tblhis.CreateDate = Data.CreateDate;
                        tblhis.IpAddress = Data.IpAddress;
                        db.OtherInfoMasterHistories.Add(tblhis);


                        Data.CategoryId = obj.CategoryId;
                        Data.TypeId = obj.TypeId;
                        Data.SubTypeId = obj.SubTypeId;
                        Data.Description = obj.Description;
                        Data.ImpDate = ImpDate;
                        Data.ImpRemarks = obj.ImpRemarks;
                        Data.CreateBy = UserEntity.UserID;
                        Data.CreateDate = DateTime.Now;
                        Data.IpAddress = OfficeEntity.IpAddress;


                        db.SaveChanges();

                        MsgType = "Success";
                        Msg = CommonMessage.Update;
                    }
                    else
                    {
                        MsgType = "Error";
                        Msg = CommonMessage.AlredyExist;
                    }
                }
                return Json(new { MsgType = MsgType, Msg = Msg, Url = Request.UrlReferrer.AbsoluteUri });
            }
        }
        [HttpPost]
        public ActionResult PostOtherInfoCategoryMaster(OtherInfoModel obj)
        {
            using (var db = new HRDataEntities())
            {
                string Msg = ""; string MsgType = "";
                if (obj.CategoryId == 0)
                {
                    var Check = db.OtherInfo_CategoryMaster.Where(x => x.CategoryName == obj.CategoryName).FirstOrDefault();
                    if (Check == null)
                    {
                        OtherInfo_CategoryMaster tblins = new OtherInfo_CategoryMaster();
                        tblins.CategoryName = obj.CategoryName;
                        tblins.CreateBy = UserEntity.UserID;
                        tblins.CreateDate = DateTime.Now;
                        tblins.IpAddress = OfficeEntity.IpAddress;
                        db.OtherInfo_CategoryMaster.Add(tblins);
                        db.SaveChanges();
                        MsgType = "Success";
                        Msg = CommonMessage.Save;
                    }
                    else
                    {
                        MsgType = "Error";
                        Msg = CommonMessage.AlredyExist;
                    }
                }
                else
                {
                    var Check = db.OtherInfo_CategoryMaster.Where(x => x.CategoryName == obj.CategoryName && x.CategoryId != obj.CategoryId).FirstOrDefault();
                    if (Check == null)
                    {
                        var Data = db.OtherInfo_CategoryMaster.Where(x => x.CategoryId == obj.CategoryId).FirstOrDefault();
                        OtherInfo_CategoryMasterHistory tblhis = new OtherInfo_CategoryMasterHistory();
                        tblhis.CategoryId = Data.CategoryId;
                        tblhis.CategoryName = Data.CategoryName;
                        tblhis.CreateBy = Data.CreateBy;
                        tblhis.CreateDate = Data.CreateDate;
                        tblhis.IpAddress = Data.IpAddress;
                        db.OtherInfo_CategoryMasterHistory.Add(tblhis);

                        Data.CategoryName = obj.CategoryName;
                        Data.CreateBy = UserEntity.UserID;
                        Data.CreateDate = DateTime.Now;
                        Data.IpAddress = OfficeEntity.IpAddress;

                        db.SaveChanges();

                        MsgType = "Success";
                        Msg = CommonMessage.Update;
                    }
                    else
                    {
                        MsgType = "Error";
                        Msg = CommonMessage.AlredyExist;
                    }
                }
                return Json(new { MsgType = MsgType, Msg = Msg, Url = Request.UrlReferrer.AbsoluteUri });
            }
        }
        [HttpPost]
        public ActionResult PostOtherInfoTypeMaster(OtherInfoModel obj)
        {
            using (var db = new HRDataEntities())
            {
                string Msg = ""; string MsgType = "";
                if (obj.TypeId == 0)
                {
                    var Check = db.OtherInfo_TypeMaster.Where(x => x.TypeName == obj.TypeName).FirstOrDefault();
                    if (Check == null)
                    {
                        OtherInfo_TypeMaster tblins = new OtherInfo_TypeMaster();
                        tblins.TypeName = obj.TypeName;
                        tblins.CreateBy = UserEntity.UserID;
                        tblins.CreateDate = DateTime.Now;
                        tblins.IpAddress = OfficeEntity.IpAddress;
                        db.OtherInfo_TypeMaster.Add(tblins);
                        db.SaveChanges();
                        MsgType = "Success";
                        Msg = CommonMessage.Save;
                    }
                    else
                    {
                        MsgType = "Error";
                        Msg = CommonMessage.AlredyExist;
                    }
                }
                else
                {
                    var Check = db.OtherInfo_TypeMaster.Where(x => x.TypeName == obj.TypeName && x.TypeId != obj.TypeId).FirstOrDefault();
                    if (Check == null)
                    {
                        var Data = db.OtherInfo_TypeMaster.Where(x => x.TypeId == obj.TypeId).FirstOrDefault();
                        OtherInfo_TypeMasterHistory tblhis = new OtherInfo_TypeMasterHistory();
                        tblhis.TypeId = Data.TypeId;
                        tblhis.TypeName = Data.TypeName;
                        tblhis.CreateBy = Data.CreateBy;
                        tblhis.CreateDate = Data.CreateDate;
                        tblhis.IpAddress = Data.IpAddress;
                        db.OtherInfo_TypeMasterHistory.Add(tblhis);

                        Data.TypeName = obj.TypeName;
                        Data.CreateBy = UserEntity.UserID;
                        Data.CreateDate = DateTime.Now;
                        Data.IpAddress = OfficeEntity.IpAddress;

                        db.SaveChanges();

                        MsgType = "Success";
                        Msg = CommonMessage.Update;
                    }
                    else
                    {
                        MsgType = "Error";
                        Msg = CommonMessage.AlredyExist;
                    }
                }
                return Json(new { MsgType = MsgType, Msg = Msg, Url = Request.UrlReferrer.AbsoluteUri });
            }
        }
        [HttpPost]
        public ActionResult PostOtherInfoSubTypeMaster(OtherInfoModel obj)
        {
            using (var db = new HRDataEntities())
            {
                string Msg = ""; string MsgType = "";
                if (obj.SubTypeId == 0)
                {
                    var Check = db.OtherInfo_SubTypeMaster.Where(x => x.TypeId == obj.TypeId && x.SubTypeName == obj.SubTypeName).FirstOrDefault();
                    if (Check == null)
                    {
                        OtherInfo_SubTypeMaster tblins = new OtherInfo_SubTypeMaster();
                        tblins.TypeId = obj.TypeId;
                        tblins.SubTypeName = obj.SubTypeName;
                        tblins.CreateBy = UserEntity.UserID;
                        tblins.CreateDate = DateTime.Now;
                        tblins.IpAddress = OfficeEntity.IpAddress;
                        db.OtherInfo_SubTypeMaster.Add(tblins);
                        db.SaveChanges();
                        MsgType = "Success";
                        Msg = CommonMessage.Save;
                    }
                    else
                    {
                        MsgType = "Error";
                        Msg = CommonMessage.AlredyExist;
                    }
                }
                else
                {
                    var Check = db.OtherInfo_SubTypeMaster.Where(x => x.TypeId == obj.TypeId && x.SubTypeName == obj.SubTypeName && x.SubTypeId != obj.SubTypeId).FirstOrDefault();
                    if (Check == null)
                    {
                        var Data = db.OtherInfo_SubTypeMaster.Where(x => x.SubTypeId == obj.SubTypeId).FirstOrDefault();
                        OtherInfo_SubTypeMasterHistory tblhis = new OtherInfo_SubTypeMasterHistory();
                        tblhis.SubTypeId = Data.SubTypeId;
                        tblhis.TypeId = Data.TypeId;
                        tblhis.SubTypeName = Data.SubTypeName;
                        tblhis.CreateBy = Data.CreateBy;
                        tblhis.CreateDate = Data.CreateDate;
                        tblhis.IpAddress = Data.IpAddress;
                        db.OtherInfo_SubTypeMasterHistory.Add(tblhis);

                        Data.TypeId = obj.TypeId;
                        Data.SubTypeName = obj.SubTypeName;
                        Data.CreateBy = UserEntity.UserID;
                        Data.CreateDate = DateTime.Now;
                        Data.IpAddress = OfficeEntity.IpAddress;

                        db.SaveChanges();

                        MsgType = "Success";
                        Msg = CommonMessage.Update;
                    }
                    else
                    {
                        MsgType = "Error";
                        Msg = CommonMessage.AlredyExist;
                    }
                }
                return Json(new { MsgType = MsgType, Msg = Msg, Url = Request.UrlReferrer.AbsoluteUri });
            }
        }
        public JsonResult GetOtherInfo_CategoryMaster(string CategoryName)
        {
            using (var db = new HRDataEntities())
            {
                var parameter = new object[] { CategoryName };
                var result = db.Database.SqlQuery<OtherInfo_CategoryMasterE>("SP_GetOtherInfo_CategoryMaster {0}", parameter).ToList();
                return Json(result, JsonRequestBehavior.AllowGet);
            }
        }
        public JsonResult GetOtherInfo_TypeMaster(string TypeName)
        {
            using (var db = new HRDataEntities())
            {
                var parameter = new object[] { TypeName };
                var result = db.Database.SqlQuery<OtherInfo_TypeMasterE>("SP_GetOtherInfo_TypeMaster {0}", parameter).ToList();
                return Json(result, JsonRequestBehavior.AllowGet);
            }
        }
        public JsonResult GetOtherInfo_SubTypeMaster(int TypeId, string SubTypeName)
        {
            using (var db = new HRDataEntities())
            {
                var parameter = new object[] { TypeId, SubTypeName };
                var result = db.Database.SqlQuery<OtherInfo_SubTypeMasterE>("SP_GetOtherInfo_SubTypeMaster {0},{1}", parameter).ToList();
                return Json(result, JsonRequestBehavior.AllowGet);
            }
        }
        public JsonResult GetCheckUniquePin(string SearchUniquePin)
        {
            using (var db = new HRDataEntities())
            {
                string result = "false";
                var MatchUniquePin = db.tbl_UserDetail.Where(x => x.EmpId == UserEntity.UserID).Select(x => x.UniquePin).FirstOrDefault();
                if (MatchUniquePin == RandomCreation.Encrypt(SearchUniquePin))
                {
                    result = "true";
                }
                return Json(result, JsonRequestBehavior.AllowGet);
            }
        }

        //[SessionTimeout]
        //public ActionResult UpdateUniquePIN()
        //{
        //    HRDataEntities db = new HRDataEntities();
        //    var empdatalist = db.tbl_UserDetail.ToList();
        //    foreach(var item in empdatalist)
        //    {
        //        item.UniquePin = RandomCreation.Encrypt(item.UniquePin);
        //    }
        //    db.SaveChanges();
        //    return Redirect("/Home/Landing");
        //}
        #endregion
        #region Add/ edit category
        public ActionResult CategoryMaster(CategoryMasterModel obj, int? i)
        {
            HRDataEntities db = new HRDataEntities();
            var parameter = new object[] { 0, obj.CategoryName };
            var vr = db.OtherInfo_CategoryMaster.ToList();
            if (vr != null)
            {
                //  List<Categorylists> EmpList = new List<Categorylists>();
                //  EmpList = (from s in db.OtherInfo_CategoryMaster.Where(x => x.CategoryId == 1).OrderBy(x => x.CategoryName)
                obj.CategoryMasterlists = (from s in vr
                                           select new CategoryMasterData
                                           {
                                               CategoryId = s.CategoryId,
                                               CategoryName = s.CategoryName
                                           }).ToList();

            }

            return View(obj);
        }

        [HttpPost]
        public ActionResult CategoryMaster1(CategoryMasterModel obj)
        {
            HRDataEntities db = new HRDataEntities();

            if (obj.CategoryId == 0)
            {
                OtherInfo_CategoryMaster Insert = new OtherInfo_CategoryMaster();
                Insert.CategoryName = obj.CategoryName;
                Insert.CreateBy = Convert.ToInt32(UserEntity.UserID);
                Insert.CreateDate = DateTime.Now;
                Insert.IpAddress = OfficeEntity.IpAddress;
                db.OtherInfo_CategoryMaster.Add(Insert);
                db.SaveChanges();
                TempData["Msg"] = CommonMessage.Save;
            }
            else
            {
                var Check = db.OtherInfo_CategoryMaster.Where(x => x.CategoryName == obj.CategoryName && x.CategoryId != obj.CategoryId).FirstOrDefault();
                if (Check == null)
                {
                    var Update = db.OtherInfo_CategoryMaster.Where(x => x.CategoryId == obj.CategoryId).FirstOrDefault();

                    OtherInfo_CategoryMasterHistory h = new OtherInfo_CategoryMasterHistory();

                    h.CategoryName = Update.CategoryName;
                    h.CategoryId = Update.CategoryId;
                    h.CreateBy = Update.CreateBy;
                    h.CreateDate = Update.CreateDate;
                    h.IpAddress = Update.IpAddress;


                    h.IpAddress = Update.IpAddress;
                    db.OtherInfo_CategoryMasterHistory.Add(h);

                    Update.CategoryName = obj.CategoryName;
                    Update.CategoryId = obj.CategoryId;

                    Update.IpAddress = OfficeEntity.IpAddress;
                    db.SaveChanges();
                    TempData["Msg"] = CommonMessage.Update;
                }
                else
                    TempData["MsgInfo"] = CommonMessage.AlredyExist;

            }
            return RedirectToAction("CategoryMaster", "Admin");
        }

        #endregion
        #region Add/Edit TypeMaster
        public ActionResult TypeMaster(TypeMasterModel obj, int? i)
        {


            HRDataEntities db = new HRDataEntities();
            var parameter = new object[] { 0, obj.TypeName };
            var vr = db.OtherInfo_TypeMaster.ToList();
            if (vr != null)
            {
                //  List<Categorylists> EmpList = new List<Categorylists>();
                //  EmpList = (from s in db.OtherInfo_CategoryMaster.Where(x => x.CategoryId == 1).OrderBy(x => x.CategoryName)
                obj.TypeMasterlists = (from s in vr
                                       select new TypeMasterData
                                       {
                                           TypeId = s.TypeId,
                                           TypeName = s.TypeName
                                       }).ToList();

            }

            return View(obj);
        }

        [HttpPost]
        public ActionResult TypeMaster1(TypeMasterModel obj)
        {
            HRDataEntities db = new HRDataEntities();

            if (obj.TypeId == 0)
            {
                OtherInfo_TypeMaster Insert = new OtherInfo_TypeMaster();
                Insert.TypeName = obj.TypeName;
                Insert.CreateBy = Convert.ToInt32(UserEntity.UserID);
                Insert.CreateDate = DateTime.Now;
                Insert.IpAddress = OfficeEntity.IpAddress;
                db.OtherInfo_TypeMaster.Add(Insert);
                db.SaveChanges();
                TempData["Msg"] = CommonMessage.Save;
            }
            else
            {
                var Check = db.OtherInfo_TypeMaster.Where(x => x.TypeName == obj.TypeName && x.TypeId != obj.TypeId).FirstOrDefault();
                if (Check == null)
                {
                    var Update = db.OtherInfo_TypeMaster.Where(x => x.TypeId == obj.TypeId).FirstOrDefault();

                    OtherInfo_TypeMasterHistory h = new OtherInfo_TypeMasterHistory();

                    h.TypeName = Update.TypeName;
                    h.TypeId = Update.TypeId;
                    h.CreateBy = Update.CreateBy;
                    h.CreateDate = Update.CreateDate;



                    h.IpAddress = Update.IpAddress;
                    db.OtherInfo_TypeMasterHistory.Add(h);

                    Update.TypeName = obj.TypeName;


                    Update.IpAddress = OfficeEntity.IpAddress;
                    db.SaveChanges();
                    TempData["Msg"] = CommonMessage.Update;
                }
                else
                    TempData["MsgInfo"] = CommonMessage.AlredyExist;

            }
            return RedirectToAction("TypeMaster", "Admin");
        }

        #endregion
        #region Add/Edit SubTypeMaster

        public ActionResult SubTypeMaster(SubTypeMasterModel obj, int? i)
        {
            HRDataEntities db = new HRDataEntities();
            ViewBag.TypeId = new SelectList(db.OtherInfo_TypeMaster.Where(x => x.TypeId != 0), "TypeId", "TypeName").ToList();
            var parameter = new object[] { 0, obj.SubTypeName };
            var rs = db.OtherInfo_SubTypeMaster.ToList();
            if (rs != null)
            {
                obj.SubTypeMasterlist = (from s in rs
                                         select new SubTypeMasterData
                                         {
                                             SubTypeId = s.SubTypeId,
                                             SubTypeName = s.SubTypeName,
                                             TypeId = Convert.ToInt32(s.TypeId),
                                             CreateBy = Convert.ToInt32(s.CreateBy),
                                             CreateDate = Convert.ToDateTime(s.CreateDate, culture),
                                             TypeName = db.OtherInfo_TypeMaster.Where(z => z.TypeId == s.TypeId).FirstOrDefault().TypeName,

                                         }).ToList();

            }
            return View(obj);
        }
        [HttpPost]
        public ActionResult SubTypeMaster1(SubTypeMasterModel obj)
        {
            HRDataEntities db = new HRDataEntities();

            if (obj.SubTypeId == 0)

            {
                OtherInfo_SubTypeMaster Insert = new OtherInfo_SubTypeMaster();
                Insert.SubTypeName = obj.SubTypeName;
                Insert.TypeId = obj.TypeId;
                Insert.CreateBy = Convert.ToInt32(UserEntity.UserID);
                Insert.CreateDate = DateTime.Now;
                Insert.IpAddress = OfficeEntity.IpAddress;
                db.OtherInfo_SubTypeMaster.Add(Insert);
                db.SaveChanges();
                TempData["Msg"] = CommonMessage.Save;
            }
            else
            {
                var Check = db.OtherInfo_SubTypeMaster.Where(x => x.SubTypeName == obj.SubTypeName && x.SubTypeId != obj.SubTypeId).FirstOrDefault();
                if (Check == null)
                {
                    var Update = db.OtherInfo_SubTypeMaster.Where(x => x.TypeId == obj.TypeId).FirstOrDefault();

                    OtherInfo_SubTypeMasterHistory h = new OtherInfo_SubTypeMasterHistory();
                    h.SubTypeId = Update.SubTypeId;
                    h.TypeId = Update.TypeId;
                    h.SubTypeName = Update.SubTypeName;
                    h.CreateBy = Update.CreateBy;
                    h.CreateDate = Update.CreateDate;
                    h.IpAddress = Update.IpAddress;

                    //h.DepartmentId = Update.DepartmentId;
                    //h.CreateBy = Update.CreateBy;
                    //h.CreateDate = Update.CreateDate;
                    //h.Isactive = Update.Isactive;
                    //h.UpdateBy = Update.UpdateBy;
                    //h.UpdateOn = Update.UpdateOn;
                    //h.IpAddress = Update.IpAddress;
                    db.OtherInfo_SubTypeMasterHistory.Add(h);


                    Update.TypeId = obj.TypeId;
                    Update.SubTypeName = obj.SubTypeName;

                    Update.CreateBy = Update.CreateBy;
                    Update.CreateDate = DateTime.Now;
                    Update.IpAddress = OfficeEntity.IpAddress;
                    db.SaveChanges();
                    TempData["Msg"] = CommonMessage.Update;
                }
                else
                {

                }
            }
            return RedirectToAction("SubTypeMaster", "Admin");
        }
        #endregion
        #region Add/Edit PeriodMaster
        public ActionResult PeriodMaster(PeriodMasterModel obj, int? i)
        {
            HRDataEntities db = new HRDataEntities();

            var vr = db.Tbl_PeriodMaster.Where(x => (obj.MonthYear == null || obj.MonthYear == "" || x.MonthYear.Contains(obj.MonthYear))).OrderByDescending(x => x.PeriodFrom).ToList();
            if (vr != null)
            {

                obj.PeriodMasterlists = (from s in vr
                                         select new PeriodMasterData
                                         {
                                             ID = s.ID,

                                             MonthYear = s.MonthYear,
                                             PeriodFrom = Convert.ToDateTime(s.PeriodFrom, culture).ToString("dd-MM-yyyy"),
                                             PeriodTo = Convert.ToDateTime(s.PeriodTo, culture).ToString("dd-MM-yyyy"),
                                             Isedit = (Convert.ToDateTime(s.CreateDate).Date == Convert.ToDateTime(DateTime.Now).Date ? 1 : 0),
                                         }).ToList();

            }

            return View(obj);
        }
        [HttpPost]
        public ActionResult PeriodMaster1(PeriodMasterModel obj)
        {
            HRDataEntities db = new HRDataEntities();

            if (obj.ID == 0)
            {
                Tbl_PeriodMaster Insert = new Tbl_PeriodMaster();
                Insert.MonthYear = obj.MonthYear;
                Insert.PeriodFrom = Convert.ToDateTime(obj.PeriodFrom, culture);
                Insert.PeriodTo = Convert.ToDateTime(obj.PeriodTo, culture);
                Insert.CreateBy = Convert.ToInt32(UserEntity.UserID);
                Insert.CreateDate = DateTime.Now;
                Insert.IPAddress = OfficeEntity.IpAddress;
                db.Tbl_PeriodMaster.Add(Insert);
                db.SaveChanges();
                TempData["Msg"] = CommonMessage.Save;
            }
            else
            {
                var Check = db.Tbl_PeriodMaster.Where(x => x.MonthYear == obj.MonthYear && x.ID != obj.ID).FirstOrDefault();
                if (Check == null)
                {
                    var Update = db.Tbl_PeriodMaster.Where(x => x.MonthYear == obj.MonthYear).FirstOrDefault();
                    Tbl_PeriodMasterHistory h = new Tbl_PeriodMasterHistory();
                    h.ID = Update.ID;
                    h.MonthYear = Update.MonthYear;
                    h.CreateBy = Update.CreateBy;
                    h.CreateDate = Update.CreateDate;
                    h.PeriodFrom = Update.PeriodFrom;
                    h.PeriodTo = Update.PeriodTo;
                    h.IPAddress = Update.IPAddress;
                    db.Tbl_PeriodMasterHistory.Add(h);

                    Update.MonthYear = obj.MonthYear;
                    Update.CreateBy = Update.CreateBy;
                    Update.CreateDate = DateTime.Now;
                    Update.PeriodFrom = Convert.ToDateTime(obj.PeriodFrom, culture);
                    Update.PeriodTo = Convert.ToDateTime(obj.PeriodTo, culture);

                    Update.IPAddress = OfficeEntity.IpAddress;
                    db.SaveChanges();
                    TempData["Msg"] = CommonMessage.Update;

                }
                else
                    TempData["MsgInfo"] = CommonMessage.AlredyExist;

            }
            return RedirectToAction("PeriodMaster", "Admin");
        }

        #endregion
        #region Add/Edit AccountHeadMaster
        public ActionResult AccountHeadMaster(AccountHeadMasterModel obj, int? i)
        {
            HRDataEntities db = new HRDataEntities();
            ViewBag.AccountHeadTypeId = new SelectList(db.tbl_AccountHeadTypeMaster.Where(x => x.AccountHeadTypeId != 0), "AccountHeadTypeId", "AccountHeadType").ToList();
            var parameter = new object[] { 0, obj.AccountHead };
            var rs = db.tbl_AccountHeadMaster.ToList();
            if (rs != null)
            {
                obj.AccountHeadMasterList = (from s in rs
                                             select new AccountHeadMasterData
                                             {
                                                 AccountHeadId = s.AccountHeadId,
                                                 AccountHead = s.AccountHead,
                                                 AccountHeadTypeId = Convert.ToInt32(s.AccountheadtypId),
                                                 CreateBy = Convert.ToInt32(s.CreateBy),
                                                 CreateDate = Convert.ToDateTime(s.CreateDate, culture),
                                                 AccountHeadType = db.tbl_AccountHeadTypeMaster.Where(z => z.AccountHeadTypeId == s.AccountheadtypId).Select(x => x.AccountHeadType).FirstOrDefault(),

                                             }).ToList();

            }
            return View(obj);
        }
        [HttpPost]
        public ActionResult AccountHeadMaster1(AccountHeadMasterModel obj)
        {
            HRDataEntities db = new HRDataEntities();

            if (obj.AccountHeadId == 0)

            {
                tbl_AccountHeadMaster Insert = new tbl_AccountHeadMaster();
                Insert.AccountHead = obj.AccountHead;
                Insert.AccountheadtypId = obj.AccountHeadTypeId;
                Insert.CreateBy = Convert.ToInt32(UserEntity.UserID);
                Insert.CreateDate = DateTime.Now;
                Insert.IpAddress = OfficeEntity.IpAddress;
                db.tbl_AccountHeadMaster.Add(Insert);
                db.SaveChanges();
                TempData["Msg"] = CommonMessage.Save;
            }
            else
            {
                var Check = db.tbl_AccountHeadMaster.Where(x => x.AccountHead == obj.AccountHead && x.AccountHeadId != obj.AccountHeadId).FirstOrDefault();
                if (Check == null)
                {
                    var Update = db.tbl_AccountHeadMaster.Where(x => x.AccountHeadId == obj.AccountHeadId).FirstOrDefault();

                    //OtherInfo_SubTypeMasterHistory h = new OtherInfo_SubTypeMasterHistory();
                    //h.SubTypeId = Update.SubTypeId;
                    //h.TypeId = Update.TypeId;
                    //h.SubTypeName = Update.SubTypeName;
                    //h.CreateBy = Update.CreateBy;
                    //h.CreateDate = Update.CreateDate;
                    //h.IpAddress = Update.IpAddress;

                    ////h.DepartmentId = Update.DepartmentId;
                    ////h.CreateBy = Update.CreateBy;
                    ////h.CreateDate = Update.CreateDate;
                    ////h.Isactive = Update.Isactive;
                    ////h.UpdateBy = Update.UpdateBy;
                    ////h.UpdateOn = Update.UpdateOn;
                    ////h.IpAddress = Update.IpAddress;
                    //db.OtherInfo_SubTypeMasterHistory.Add(h);


                    Update.AccountheadtypId = obj.AccountHeadTypeId;
                    Update.AccountHead = obj.AccountHead;



                    Update.CreateBy = Update.CreateBy;
                    Update.CreateDate = DateTime.Now;
                    Update.IpAddress = OfficeEntity.IpAddress;
                    Update.UpdateBy = Update.UpdateBy;
                    Update.UpdateDate = DateTime.Now;
                    db.SaveChanges();
                    TempData["Msg"] = CommonMessage.Update;
                }
                else
                {

                }

            }
            return RedirectToAction("AccountHeadMaster", "Admin");
        }

        public ActionResult AccountHeadMaster2(int AccountHeadId)
        {

            HRDataEntities db = new HRDataEntities();
            var list = db.tbl_AccountHeadMaster.Where(x => x.AccountHeadId == AccountHeadId).FirstOrDefault();

            db.tbl_AccountHeadMaster.Remove(list);
            db.SaveChanges();


            return RedirectToAction("AccountHeadMaster", "Admin");


        }


        #endregion
        #region Add/Edit AccountHeadTypeMaster
        public ActionResult AccountHeadTypeMaster(AccountHeadTypeMasterModel obj, int? i)
        {
            HRDataEntities db = new HRDataEntities();
            var parameter = new object[] { 0, obj.AccountHeadType };
            var vr = db.tbl_AccountHeadTypeMaster.ToList();
            if (vr != null)
            {
                obj.AccountHeadTypeList = (from s in vr
                                           select new AccountHeadTypeData
                                           {
                                               AccountHeadTypeId = s.AccountHeadTypeId,
                                               AccountHeadType = s.AccountHeadType,

                                           }).ToList();

            }

            return View(obj);
        }

        [HttpPost]
        public ActionResult AccountHeadTypeMaster1(AccountHeadTypeMasterModel obj)
        {
            HRDataEntities db = new HRDataEntities();

            if (obj.AccountHeadTypeId == 0)
            {
                tbl_AccountHeadTypeMaster Insert = new tbl_AccountHeadTypeMaster();
                Insert.AccountHeadType = obj.AccountHeadType;
                Insert.CreateBy = Convert.ToInt32(UserEntity.UserID);
                Insert.CreateDate = DateTime.Now;
                Insert.UpdateBy = Convert.ToInt32(UserEntity.UserID);
                Insert.UpdateDate = DateTime.Now;
                Insert.IpAddress = OfficeEntity.IpAddress;
                db.tbl_AccountHeadTypeMaster.Add(Insert);
                db.SaveChanges();
                TempData["Msg"] = CommonMessage.Save;
            }
            else
            {
                var Check = db.tbl_AccountHeadTypeMaster.Where(x => x.AccountHeadType == obj.AccountHeadType && x.AccountHeadTypeId != obj.AccountHeadTypeId).FirstOrDefault();
                if (Check == null)
                {
                    var Update = db.tbl_AccountHeadTypeMaster.Where(x => x.AccountHeadTypeId == obj.AccountHeadTypeId).FirstOrDefault();

                    //OtherInfo_TypeMasterHistory h = new OtherInfo_TypeMasterHistory();

                    //  h.TypeName = Update.TypeName;
                    //   h.TypeId = Update.TypeId;
                    //h.CreateBy = Update.CreateBy;
                    //h.CreateDate = Update.CreateDate;



                    //h.IpAddress = Update.IpAddress;
                    //db.OtherInfo_TypeMasterHistory.Add(h);

                    Update.AccountHeadType = obj.AccountHeadType;


                    Update.IpAddress = OfficeEntity.IpAddress;
                    db.SaveChanges();
                    TempData["Msg"] = CommonMessage.Update;
                }
                else
                    TempData["MsgInfo"] = CommonMessage.AlredyExist;

            }
            return RedirectToAction("AccountHeadTypeMaster", "Admin");
        }
        public ActionResult AccountHeadTypeMaster2(int AccountHeadTypeId)
        {
            HRDataEntities db = new HRDataEntities();
            var list = db.tbl_AccountHeadTypeMaster.Where(x => x.AccountHeadTypeId == AccountHeadTypeId).FirstOrDefault();
            db.tbl_AccountHeadTypeMaster.Remove(list);
            db.SaveChanges();
            return RedirectToAction("AccountHeadTypeMaster", "Admin");
        }
        #endregion
        #region BirthDay Img
        public ActionResult BirthDayImg(SendSmsModel obj)
        {
            HRDataEntities db = new HRDataEntities();
            obj.BitthdayIMG = (from s in db.tbl_BirthDay_Images.OrderByDescending(x => x.CreateDate).ToList()
                               select new BitthdayIMGListE
                               {
                                   B_Id = s.ID,
                                   FileName = PhysicalFilePath.ActualPathName + PhysicalFilePath.Folder_OtherDoc + @"\" + s.FileName,
                                   CreateDate = s.CreateDate
                               }).ToList();


            return View(obj);
        }
        [HttpPost]
        public ActionResult BirthDayImg(SendSmsModel obj, HttpPostedFileBase EduFile)
        {
            if (EduFile != null)
            {
                if (EduFile.ContentLength > 0)
                {
                    string[] allowedfileextensions = new string[] { ".jpg", ".png", ".jpeg", ".JPG", ".PNG", ".JPEG", ".bmp", ".BMP" };
                    if (!allowedfileextensions.Contains(EduFile.FileName.Substring(EduFile.FileName.LastIndexOf('.'))))
                    {
                        TempData["Msg"] = "Selected File Type Not Supported";
                        return Redirect(Request.UrlReferrer.AbsoluteUri);
                    }
                    else
                    {
                        string fileName = UploadFile.UploadAnyDocument(EduFile, PhysicalFilePath.PathName, PhysicalFilePath.Folder_OtherDoc, "Birthday_");
                        if (fileName != null)
                        {
                            HRDataEntities db = new HRDataEntities();
                            obj.Document = fileName;
                            tbl_BirthDay_Images ins = new tbl_BirthDay_Images();
                            ins.FileName = obj.Document;
                            ins.CreateBy = UserEntity.UserID;
                            ins.CreateDate = DateTime.Now;
                            ins.IpAddress = OfficeEntity.IpAddress;
                            db.tbl_BirthDay_Images.Add(ins);
                            db.SaveChanges();
                            TempData["Msg"] = "Upload Successfully";
                        }
                        else
                        {
                            TempData["Msg"] = "Error In File Upload";
                            return Redirect(Request.UrlReferrer.AbsoluteUri);
                        }
                    }
                }
            }


            return Redirect(Request.UrlReferrer.AbsoluteUri);
        }
        public ActionResult DeleteBirthDayImg(SendSmsModel obj)
        {
            HRDataEntities db = new HRDataEntities();
            var sss = db.tbl_BirthDay_Images.Where(x => x.ID == obj.B_Id).FirstOrDefault();
            db.tbl_BirthDay_Images.Remove(sss);
            db.SaveChanges();
            TempData["Msg"] = "Remove Successfully";
            return Redirect(Request.UrlReferrer.AbsoluteUri);
        }
        #endregion
        #region Salary Master
        public ActionResult SalaryMaster(SalaryMasterModel obj)
        {
            HRDataEntities db = new HRDataEntities();

            ViewBag.MonthSrNo = new SelectList(SharedDropDown.GetMonth2(), "Value", "Text", obj.MonthSrNo).ToList();
            ViewBag.FinYear = new SelectList(SharedDropDown.GetfinYear3(), "Value", "Text", obj.FinYear).ToList();
            ViewBag.EmpStatus = new SelectList(SharedDropDown.GetStatusEmployee(), "Value", "Text", obj.EmpStatus).ToList();

            ViewBag.EmpId = new SelectList((from s in db.tbl_UserDetail.OrderBy(x => x.EmpName).ToList()
                                            select new
                                            {
                                                EmpId = s.EmpId,
                                                EmpName = s.EmpName + " - " + s.EmpCode,
                                            })
                                            , "EmpId", "EmpName", obj.EmpId);

            if (obj.BtnSearch != null)
            {
                var SalaryMasterDetails = db.Sp_SearchbySalaryMasterEmpID(obj.EmpStatus, obj.EmpId).ToList();

                obj.SalaryMasterEmpDetails = (from s in SalaryMasterDetails
                                              select new SalaryMasterEmpList
                                              {
                                                  SMId = s.SMId,
                                                  EmpId = s.EmpId,
                                                  EmpName = s.EmpName,
                                                  FinYear = s.FinYear,
                                                  MonthSrNo = s.MonthSrNo,
                                                  EmpCode = s.EmpCode,
                                                  Basic = s.Basic,
                                                  HRA = s.HRA,
                                                  DA = s.DA,
                                                  Conveyance = s.Conveyance,
                                                  Medical = s.Medical,
                                                  FoodAllowance = s.FoodAllowance,
                                                  AdditionalAllowance = s.AdditionalAllowance,
                                                  MonthlyIncentive = s.MonthlyIncentive,
                                                  NightShiftAllowance = s.NightShiftAllowance,
                                                  Annual_Bonus = s.Annual_Bonus,
                                                  Total = s.Total,
                                              }).ToList();

            }
            return View(obj);
        }
        [HttpPost]
        public ActionResult SalaryMasterPost(SalaryMasterModel _obj)
        {
            HRDataEntities db = new HRDataEntities();
            {
                foreach (var item in _obj.SalaryMasterEmpDetails)
                {
                    var Update = db.tbl_SalaryMasterForWages.Where(x => x.EmpId == item.EmpId).FirstOrDefault();

                    if (Update == null)
                    {
                        if (item.Total > 0)
                        {
                            tbl_SalaryMasterForWages tbl = new tbl_SalaryMasterForWages();

                            tbl.EmpId = item.EmpId;
                            tbl.FinYear = item.FinYear;
                            tbl.MonthSrNo = item.MonthSrNo;
                            tbl.Basic = item.Basic;
                            tbl.HRA = item.HRA;
                            tbl.DA = item.DA;
                            tbl.Conveyance = item.Conveyance;
                            tbl.Medical = item.Medical;
                            tbl.FoodAllowance = item.FoodAllowance;
                            tbl.AdditionalAllowance = item.AdditionalAllowance;
                            tbl.MonthlyIncentive = item.MonthlyIncentive;
                            tbl.NightShiftAllowance = item.NightShiftAllowance;
                            tbl.Annual_Bonus = item.Annual_Bonus;
                            tbl.Total = item.Total;
                            tbl.IpAddress = OfficeEntity.IpAddress;
                            tbl.CreateBy = UserEntity.UserID;
                            tbl.CreateDate = DateTime.Now;

                            db.tbl_SalaryMasterForWages.Add(tbl);
                            db.SaveChanges();
                        }
                    }
                    else
                    {
                        tbl_SalaryMasterForWages_History tbl_His = new tbl_SalaryMasterForWages_History();

                        tbl_His.SMId = Update.SMId;
                        tbl_His.FinYear = Update.FinYear;
                        tbl_His.MonthSrNo = Update.MonthSrNo;
                        tbl_His.EmpId = Update.EmpId;
                        tbl_His.Basic = Update.Basic;
                        tbl_His.HRA = Update.HRA;
                        tbl_His.DA = Update.DA;
                        tbl_His.Conveyance = Update.Conveyance;
                        tbl_His.Medical = Update.Medical;
                        tbl_His.FoodAllowance = Update.FoodAllowance;
                        tbl_His.AdditionalAllowance = Update.AdditionalAllowance;
                        tbl_His.MonthlyIncentive = Update.MonthlyIncentive;
                        tbl_His.NightShiftAllowance = Update.NightShiftAllowance;
                        tbl_His.Annual_Bonus = Update.Annual_Bonus;
                        tbl_His.Total = Update.Total;
                        tbl_His.IpAddress = OfficeEntity.IpAddress;
                        tbl_His.CreateBy = UserEntity.UserID;
                        tbl_His.CreateDate = DateTime.Now;

                        db.tbl_SalaryMasterForWages_History.Add(tbl_His);

                        Update.FinYear = item.FinYear;
                        Update.MonthSrNo = item.MonthSrNo;
                        Update.Basic = item.Basic;
                        Update.HRA = item.HRA;
                        Update.DA = item.DA;
                        Update.Conveyance = item.Conveyance;
                        Update.Medical = item.Medical;
                        Update.FoodAllowance = item.FoodAllowance;
                        Update.AdditionalAllowance = item.AdditionalAllowance;
                        Update.MonthlyIncentive = item.MonthlyIncentive;
                        Update.NightShiftAllowance = item.NightShiftAllowance;
                        Update.Annual_Bonus = item.Annual_Bonus;
                        Update.Total = item.Total;
                        Update.IpAddress = OfficeEntity.IpAddress;
                        Update.CreateBy = UserEntity.UserID;
                        Update.CreateDate = DateTime.Now;

                        db.SaveChanges();
                    }
                }
            }

            TempData["Msg"] = "Save Successfully";

            // return RedirectToAction("SalaryMaster", "Admin", new { BtnSearch = "Search" });
            return Redirect(Request.UrlReferrer.AbsoluteUri);
        }
        public ActionResult SalaryMasterPostSingleEmpId(int? EmpId, int? FinYear, int? MonthSrNo, decimal? Basic, decimal? HRA, decimal? DA, decimal? Conveyance, decimal? Medical, decimal? FoodAllowance, decimal? AdditionalAllowance, decimal? MonthlyIncentive, decimal? NightShiftAllowance, decimal? Annual_Bonus, decimal? Total)
        {
            HRDataEntities db = new HRDataEntities();
            {
                //foreach (var item in _obj.SalaryMasterEmpDetails)
                //{
                var Update = db.tbl_SalaryMasterForWages.Where(x => x.EmpId == EmpId).FirstOrDefault();

                tbl_SalaryMasterForWages_History tbl_His = new tbl_SalaryMasterForWages_History();

                tbl_His.SMId = Update.SMId;
                tbl_His.FinYear = Update.FinYear;
                tbl_His.MonthSrNo = Update.MonthSrNo;
                tbl_His.EmpId = Update.EmpId;
                tbl_His.Basic = Update.Basic;
                tbl_His.HRA = Update.HRA;
                tbl_His.DA = Update.DA;
                tbl_His.Conveyance = Update.Conveyance;
                tbl_His.Medical = Update.Medical;
                tbl_His.FoodAllowance = Update.FoodAllowance;
                tbl_His.AdditionalAllowance = Update.AdditionalAllowance;
                tbl_His.MonthlyIncentive = Update.MonthlyIncentive;
                tbl_His.NightShiftAllowance = Update.NightShiftAllowance;
                tbl_His.Annual_Bonus = Update.Annual_Bonus;
                tbl_His.Total = Update.Total;
                tbl_His.IpAddress = OfficeEntity.IpAddress;
                tbl_His.CreateBy = UserEntity.UserID;
                tbl_His.CreateDate = DateTime.Now;

                db.tbl_SalaryMasterForWages_History.Add(tbl_His);

                Update.FinYear = FinYear;
                Update.MonthSrNo = MonthSrNo;
                Update.Basic = Basic;
                Update.HRA = HRA;
                Update.DA = DA;
                Update.Conveyance = Conveyance;
                Update.Medical = Medical;
                Update.FoodAllowance = FoodAllowance;
                Update.AdditionalAllowance = AdditionalAllowance;
                Update.MonthlyIncentive = MonthlyIncentive;
                Update.NightShiftAllowance = NightShiftAllowance;
                Update.Annual_Bonus = Annual_Bonus;
                Update.Total = Total;
                Update.IpAddress = OfficeEntity.IpAddress;
                Update.CreateBy = UserEntity.UserID;
                Update.CreateDate = DateTime.Now;

                db.SaveChanges();
                //}
            }

            TempData["Msg"] = "Update Successfully";

            //return RedirectToAction("WagesRegister", "Admin", new { SearchFinYear = FinYear, SearchMonthSrNo = MonthSrNo, SearchEmployee = SearchEmployee, BtnSearch = "Search" });

            return Redirect(Request.UrlReferrer.AbsoluteUri);
        }
        public JsonResult CheckMonthFinYear(int FinYear_Old, int MonthSrno_Old, int FinYear, int MonthSrno, decimal? Total)
        {
            int Month_Old = MonthSrno_Old == 1 ? 4 : MonthSrno_Old == 2 ? 5 : MonthSrno_Old == 3 ? 6 : MonthSrno_Old == 4 ? 7 :
                MonthSrno_Old == 5 ? 8 : MonthSrno_Old == 6 ? 9 : MonthSrno_Old == 7 ? 10 : MonthSrno_Old == 8 ? 11 :
                MonthSrno_Old == 9 ? 12 : MonthSrno_Old == 10 ? 1 : MonthSrno_Old == 11 ? 2 : MonthSrno_Old == 12 ? 3 : 0;
            if (Month_Old == 1 || Month_Old == 2 || Month_Old == 3)
                FinYear_Old = FinYear_Old + 1;

            int Month = MonthSrno == 1 ? 4 : MonthSrno == 2 ? 5 : MonthSrno == 3 ? 6 : MonthSrno == 4 ? 7 :
                MonthSrno == 5 ? 8 : MonthSrno == 6 ? 9 : MonthSrno == 7 ? 10 : MonthSrno == 8 ? 11 :
                MonthSrno == 9 ? 12 : MonthSrno == 10 ? 1 : MonthSrno == 11 ? 2 : MonthSrno == 12 ? 3 : 0;
            if (Month == 1 || Month == 2 || Month == 3)
                FinYear = FinYear + 1;

            DateTime OldDate = Convert.ToDateTime(FinYear_Old + "-" + Month_Old + "-01");
            DateTime NewDate = Convert.ToDateTime(FinYear + "-" + Month + "-01");

            if (OldDate > NewDate && Convert.ToDecimal(Total) != 0)
                return Json("Error", JsonRequestBehavior.AllowGet);
            else
                return Json("Success", JsonRequestBehavior.AllowGet);
        }
        #endregion
        #region Welcome Message For APK
        public ActionResult MaintainAPKMessage(ApkMessageModel obj, string search)
        {
            CommonRepository CommonRepository = new CommonRepository();
            HRDataEntities db = new HRDataEntities();
            ViewBag.AppIdName = new SelectList(db.tbl_AppNameMaster.OrderBy(x => x.AppName), "NameId", "AppName").ToList();
            ViewBag.IsRestriction = new SelectList(SharedDropDown.GetListIsRestriction().ToList(), "Value", "Text").ToList();
            ViewBag.IsVersionNo = new SelectList(SharedDropDown.GetListIsVersionNo().ToList(), "Value", "Text").ToList();
            //ViewBag.ApkVersion = new SelectList(db.tbl_MaintainAPK.Where(x => x.AppId == obj.AppId).ToList(), "Id", "ApkVersion", obj.ApkVersion);

            ViewBag.ApkVersion = CommonRepository.GetVersionNoAPK(0);


            var parameter = new object[] { 0, obj.AppMessage };
            var rs = db.tbl_MaintainAPKMessage.Where(x => (obj.AppMessage == null || obj.AppMessage == "" || x.AppMessage.Contains(obj.AppMessage))).OrderBy(x => x.CreateDate).ToList();
            if (rs != null)

                obj.ApkMessageList = (from s in db.tbl_MaintainAPKMessage.Where(x => x.CreateBy == 1 && x.AppMessage == x.AppMessage && (obj.AppIdName == 0 || x.AppId == obj.AppIdName)).OrderBy(z => z.CreateDate).ToList()
                                      select new ApkMessageListData
                                      {
                                          Id = s.ID,
                                          AppId = s.AppId,
                                          AppMessage = s.AppMessage,
                                          ValidityDate = (s.ValidityDate == null ? "" : Convert.ToDateTime(s.ValidityDate, culture).ToString("dd-MM-yyyy")),
                                          IsRestriction = Convert.ToInt32(s.IsRestriction),
                                          VersionNo = s.VersionNo,
                                          AppName = db.tbl_AppNameMaster.Where(z => z.NameId == s.AppId).FirstOrDefault().AppName,
                                          CreateBy = db.tbl_UserDetail.Where(j => j.EmpId == s.CreateBy).FirstOrDefault().EmpName,
                                          CreateDate = Convert.ToDateTime(s.CreateDate, culture).ToString("dd-MM-yyyy HH:mm:ss"),
                                          DisableStatus = Convert.ToInt32(s.StatusDisable),

                                      }).OrderByDescending(x => x.Id).ToList();


            ModelState.Clear();
            return View(obj);
        }
        [HttpPost]
        public ActionResult MaintainAPKMessage(ApkMessageModel obj)
        {
            DateTime? FillDate_Date = null;
            if (obj.FillDate != null && obj.FillDate != "dd/mm/yyyy")
                FillDate_Date = Convert.ToDateTime(obj.FillDate, culture);

            HRDataEntities db = new HRDataEntities();

            if (obj.AppIdName != 0)
            {
                tbl_MaintainAPKMessage Insert = new tbl_MaintainAPKMessage();
                Insert.AppId = obj.AppIdName;
                Insert.AppMessage = obj.AppMessage;
                Insert.ValidityDate = FillDate_Date;
                Insert.IsRestriction = obj.IsRestriction;
                if (obj.IsVersionNo == 0)
                {
                    Insert.IsVersionNo = obj.IsVersionNo;
                    Insert.VersionNo = "";
                }
                else
                {
                    Insert.IsVersionNo = obj.IsVersionNo;
                    Insert.VersionNo = obj.ApkVersion;
                }

                Insert.CreateBy = Convert.ToInt32(UserEntity.UserID);
                Insert.CreateDate = DateTime.Now;
                Insert.IpAddress = OfficeEntity.IpAddress;
                db.tbl_MaintainAPKMessage.Add(Insert);
                db.SaveChanges();
                TempData["Msg"] = CommonMessage.Save;
            }

            return RedirectToAction("MaintainAPKMessage", "Admin");
        }
        public JsonResult GetVersoinNo(int AppIdName_New)
        {
            CommonRepository CommonRepository = new CommonRepository();

            List<SelectListItem> SubVersionNoList = new List<SelectListItem>();
            SubVersionNoList = CommonRepository.GetVersionNoAPK(AppIdName_New);
            return Json(SubVersionNoList, JsonRequestBehavior.AllowGet);
        }
        public ActionResult DisableForStatus(int Id, int DisableStatus)
        {
            int typeofStatus = 0;
            HRDataEntities db = new HRDataEntities();

            if (DisableStatus == 0)
            {
                typeofStatus = 1;
            }
            else
            {
                typeofStatus = 0;
            }
            var updaterestrict = db.tbl_MaintainAPKMessage.Where(x => x.ID == Id).FirstOrDefault();
            updaterestrict.StatusDisable = typeofStatus;
            db.SaveChanges();
            TempData["Msg"] = "Disable Successfully.";
            return Redirect(Request.UrlReferrer.AbsoluteUri);
        }
        #endregion
        #region Relive Pendance
        public ActionResult RelivePendance(RelivePendance OBJT)
        {
            using (var db = new HRDataEntities())
            {
                ViewBag.EmpId = new SelectList(db.tbl_UserDetail.Where(x => x.IsActive == 1 && x.InJob == 1).OrderBy(x => x.EmpName).ToList(), "EmpId", "EmpName", OBJT.EmpId);

                var parameters = new object[] { OBJT.EmpId };
                OBJT.RelivePendanceModalDetails = db.Database.SqlQuery<RelivePendanceModalList>("SP_GetSelectEmpListforRelivePendance {0}", parameters).ToList();

                var EmpList = OBJT.RelivePendanceModalDetails.Select(x => x.EmpId).Distinct();

                ViewBag.EmpId_2 = new SelectList(db.tbl_UserDetail.Where(x => x.IsActive == 1 && x.InJob == 1 && !EmpList.Contains(x.EmpId)).OrderBy(x => x.EmpName).ToList(), "EmpId", "EmpName", OBJT.EmpId_2);
            }

            return View(OBJT);
        }
        [HttpPost]
        public ActionResult RelivePendance(RelivePendance OBJT, string testing)
        {
            int UpdateBy = Convert.ToInt32(UserEntity.UserID);
            string IPAddress = OfficeEntity.IpAddress;
            OBJT.CreateBy = Convert.ToInt32(Session["UserID"]);
            OBJT.CreateDate = DateTime.Now;

            string Success = "Success";
            using (var db = new HRDataEntities())
            {
                ViewBag.EmpId = new SelectList(db.tbl_UserDetail.Where(x => x.IsActive == 1 && x.InJob == 1).OrderBy(x => x.EmpName).ToList(), "EmpId", "EmpName", OBJT.EmpId);

                if (OBJT.ID == null)
                {
                    TempData["Msg"] = "Save Successfully";

                    var parameters = new object[] { OBJT.EmpId_2, OBJT.Missing_Attendance == null ? 0 : OBJT.Missing_Attendance, OBJT.Monthly_Report == null ? 0 : OBJT.Monthly_Report,
                                                    OBJT.Live_Acceptance == null ? 0 : OBJT.Live_Acceptance, OBJT.Fail_Live_Acceptance == null ? 0 : OBJT.Fail_Live_Acceptance,
                                                    OBJT.Pending_Repository == null ? 0 : OBJT.Pending_Repository,
                                                    OBJT.Fail_Repository == null ? 0 : OBJT.Fail_Repository, OBJT.Task_Fail == null ? 0 : OBJT.Task_Fail,
                                                    OBJT.CreateBy, OfficeEntity.IpAddress };
                    var data = db.Database.SqlQuery<Nullable<int>>("SP_InsertRelivePendance {0},{1},{2},{3},{4},{5},{6},{7},{8},{9}", parameters).FirstOrDefault();
                    //if (data == 2)
                    //{
                    //    SuccessMsg = "Already Exists";
                    //    Success = "Error";
                    //}
                }
                else
                {
                    TempData["Msg"] = "Update Successfully";

                    var parameters1 = new object[] { OBJT.ID, OBJT.EmpId, OBJT.Missing_Attendance == null ? 0 : OBJT.Missing_Attendance, OBJT.Monthly_Report == null ? 0 : OBJT.Monthly_Report,
                                                     OBJT.Live_Acceptance == null ? 0 : OBJT.Live_Acceptance, OBJT.Fail_Live_Acceptance == null ? 0 : OBJT.Fail_Live_Acceptance,
                                                     OBJT.Pending_Repository == null ? 0 : OBJT.Pending_Repository,
                                                     OBJT.Fail_Repository == null ? 0 : OBJT.Fail_Repository, OBJT.Task_Fail == null ? 0 : OBJT.Task_Fail,
                                                     UserEntity.UserID, OfficeEntity.IpAddress };
                    var data = db.Database.SqlQuery<Nullable<int>>("Sp_UpdateRelivePendance {0},{1},{2},{3},{4},{5},{6},{7},{8},{9}", parameters1).FirstOrDefault();
                    //if (data == 2)
                    //{
                    //    SuccessMsg = "Already Exists";
                    //    Success = "Error";
                    //}
                }
            }


            //TempData["Msg"] = SuccessMsg;

            return Json(new { MsgType = Success, Url = Request.UrlReferrer.AbsoluteUri });
        }
        #endregion
        #region SMS-TEXT TEMPLATE
        [HttpGet]
        public ActionResult SMSTemplate(SMSTemplateModule _Obj, string Abcd)
        {
            if (_Obj.SMSTemplate_Search != "0" && _Obj.SMSTemplate_Search != null)
            {
                _Obj.SMSTemplateDetailList = (from s in db.Tbl_User_SMSTemplate
                                              where s.SMSTemplate.Contains(_Obj.SMSTemplate_Search)
                                              select new SMSTemplateDetail
                                              {
                                                  ID = s.ID,
                                                  SMSTemplate = s.SMSTemplate,
                                                  Entity_Id = s.Entity_Id,
                                                  Template_Type = (s.Template_Type == 1 ? "Promotional" : s.Template_Type == 2 ? "Transactional" : s.Template_Type == 3 ? "Service Implicit" : s.Template_Type == 4 ? "Service Explicit" : ""),
                                                  Template_Id = s.Template_Id,
                                                  Module_Id = (s.Module_Id == 1 ? "Account" : s.Module_Id == 2 ? "Complaint" : s.Module_Id == 3 ? "General" : s.Module_Id == 4 ? "Inventory" : s.Module_Id == 5 ? "Litigation" : s.Module_Id == 6 ? "Other Complaint" : s.Module_Id == 7 ? "Secretariat" : s.Module_Id == 8 ? "Venue" : s.Module_Id == 9 ? "VIP" : s.Module_Id == 10 ? "Works" : ""),
                                                  Resistered_TSP = s.Resistered_TSP,
                                                  ClientName = s.ClientName,
                                                  IsActive = s.IsActive
                                              }).OrderBy(x => (x.Template_Id != null ? 1 : 2)).ThenBy(x => x.Template_Id).ToList();
            }
            else
            {
                _Obj.SMSTemplateDetailList = (from s in db.Tbl_User_SMSTemplate.ToList()
                                              select new SMSTemplateDetail
                                              {
                                                  ID = s.ID,
                                                  SMSTemplate = s.SMSTemplate,
                                                  Entity_Id = s.Entity_Id,
                                                  Template_Type = (s.Template_Type == 1 ? "Promotional" : s.Template_Type == 2 ? "Transactional" : s.Template_Type == 3 ? "Service Implicit" : s.Template_Type == 4 ? "Service Explicit" : ""),
                                                  Template_Id = s.Template_Id,
                                                  Module_Id = (s.Module_Id == 1 ? "Account" : s.Module_Id == 2 ? "Complaint" : s.Module_Id == 3 ? "General" : s.Module_Id == 4 ? "Inventory" : s.Module_Id == 5 ? "Litigation" : s.Module_Id == 6 ? "Other Complaint" : s.Module_Id == 7 ? "Secretariat" : s.Module_Id == 8 ? "Venue" : s.Module_Id == 9 ? "VIP" : s.Module_Id == 10 ? "Works" : ""),
                                                  Resistered_TSP = s.Resistered_TSP,
                                                  ClientName = s.ClientName,
                                                  IsActive = s.IsActive
                                              }).OrderBy(x => (x.Template_Id != null ? 1 : 2)).ThenBy(x => x.Template_Id).ToList();

            }

            return View(_Obj);
        }
        [HttpPost]
        [ValidateInput(false)]
        public ActionResult SMSTemplatepost(SMSTemplateModule objOldNew)
        {
            try
            {
                if (objOldNew.IsActive == null)
                {
                    objOldNew.IsActive = 1;
                }
                if (objOldNew.ID == 0)
                {
                    Tbl_User_SMSTemplate objuser = new Tbl_User_SMSTemplate()
                    {
                        ID = objOldNew.ID,
                        SMSTemplate = objOldNew.SMSTemplate,
                        Module_Id = objOldNew.ModuleID,
                        Entity_Id = objOldNew.EntityId,
                        Template_Type = objOldNew.TemplateType,
                        Resistered_TSP = objOldNew.ResisteredId,
                        ClientName = objOldNew.ClientName,
                        Template_Id = objOldNew.TemplateId,
                        IsActive = objOldNew.IsActive,
                        CreateBy = UserEntity.UserID,
                        CreateDate = System.DateTime.Now,
                        IpAddress = HttpContext.Request.UserHostAddress
                    };
                    db.Tbl_User_SMSTemplate.Add(objuser);
                    db.SaveChanges();

                    TempData["Msg"] = "Save Successfully";
                }
                else
                {
                    var flytext = (from x in db.Tbl_User_SMSTemplate where x.ID == objOldNew.ID select x).First();

                    Tbl_User_SMSTemplateHistory objsms = new Tbl_User_SMSTemplateHistory()
                    {
                        ID = flytext.ID,
                        SMSTemplate = flytext.SMSTemplate,
                        Module_Id = flytext.Module_Id,
                        Entity_Id = flytext.Entity_Id,
                        Template_Type = flytext.Template_Type,
                        Resistered_TSP = flytext.Resistered_TSP,
                        ClientName = flytext.ClientName,
                        Template_Id = flytext.Template_Id,
                        IsActive = flytext.IsActive,
                        CreateBy = UserEntity.UserID,
                        CreateDate = System.DateTime.Now,
                        IpAddress = HttpContext.Request.UserHostAddress
                    };
                    db.Tbl_User_SMSTemplateHistory.Add(objsms);
                    db.SaveChanges();

                    flytext.SMSTemplate = objOldNew.SMSTemplate_Edit;
                    flytext.Module_Id = objOldNew.ModuleID_Edit;
                    flytext.Entity_Id = objOldNew.EntityId_Edit;
                    flytext.Template_Type = objOldNew.TemplateType_Edit;
                    flytext.Resistered_TSP = objOldNew.ResisteredId_Edit;
                    flytext.ClientName = objOldNew.ClientName_Edit;
                    flytext.Template_Id = (objOldNew.TemplateId_Edit == "" ? null : objOldNew.TemplateId_Edit);
                    flytext.IsActive = objOldNew.IsActive;
                    flytext.CreateBy = UserEntity.UserID;
                    flytext.CreateDate = System.DateTime.Now;
                    flytext.IpAddress = HttpContext.Request.UserHostAddress;
                    db.SaveChanges();

                    TempData["Msg"] = "Update Successfully";
                }

                ModelState.Clear();
                ViewBag.Message = "Successfully Done";
                return RedirectToAction("SMSTemplate", "Admin");
            }
            catch
            {
                return View(objOldNew);
            }
        }
        public JsonResult EditSMSTemplate(int id)
        {
            var result = db.Tbl_User_SMSTemplate.Where(x => x.ID == id).FirstOrDefault();

            return Json(result, JsonRequestBehavior.AllowGet);
        }
        public JsonResult SMSTemplateStatus(int Id)
        {
            var result = AdminRepository.UpdateSMSTemplateStatus(Id);
            return Json(result, JsonRequestBehavior.AllowGet);
        }
        #endregion

        public ActionResult WagesRegisterHistory(int empid, int finYear, int Month)
        {
            HRDataEntities db = new HRDataEntities();

            // Get all history records
            var historyData = db.tbl_WagesRegister_History
                .Where(x => x.EmpId == empid && x.FinYear == finYear && x.MonthSrNo == Month)
                .OrderByDescending(x => x.CreateDate)
                .ToList();

            // Get current data
            var currentData = db.tbl_WagesRegister
                .Where(x => x.EmpId == empid && x.FinYear == finYear && x.MonthSrNo == Month)
                .FirstOrDefault();
            var username = db.tbl_UserDetail.Where(x => x.EmpId == empid).FirstOrDefault();
            if (username != null)
            {
                ViewBag.username = username.EmpName;
            }
            // Use ViewBag instead of strongly typed model
            ViewBag.EmpId = empid;
            ViewBag.FinYear = finYear;
            ViewBag.MonthSrNo = Month;
            ViewBag.CurrentData = currentData;
            ViewBag.HistoryList = historyData;

            // Pass an empty model or create a simple ViewModel
            var model = new WagesRegisterModel();
            return View(model);
        }




        #region Mobile App Version Master

        [HttpGet]
        public ActionResult MobileAppVersionMaster(string PlayStore)
        {
            AdminRepository repo = new AdminRepository();

            var obj = repo.GetMobileAppVersionList(PlayStore);

            return View(obj);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult MobileAppVersionMaster(MobileAppVersionTrackModel obj)
        {
            try
            {
                AdminRepository repo = new AdminRepository();

                string result = repo.SaveMobileAppVersion(
                    obj,
                    Convert.ToString(Session["UserId"]),
                    Request.UserHostAddress
                );

                if (result == "EXISTS")
                    TempData["Msg"] = "Version already exists";
                else
                    TempData["Msg"] = "Saved Successfully";
            }
            catch (Exception ex)
            {
                TempData["Msg"] = ex.Message;
            }

            return RedirectToAction("MobileAppVersionMaster");
        }
        public JsonResult EditMobileAppVersion(int id)
        {
            AdminRepository repo = new AdminRepository();

            var obj = repo.GetMobileAppVersionById(id);

            return Json(obj, JsonRequestBehavior.AllowGet);
        }


        #endregion
    }
}