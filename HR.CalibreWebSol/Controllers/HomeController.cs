using HR.CalibreWebSol.Models;
using HR.DataBase;
using HR.DBService;
using HR.DBService.Repositories;
using HR.SharedService;
using HRModel;
using HRModel.Admin;
using HRModel.Home;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.Entity.Core.EntityClient;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using System.Web.Security;
using System.Web.SessionState;

namespace HR.CalibreWebSol.Controllers
{
    public class HomeController : ApplicationController<UserDetail_Entity, Role>
    {
        IFormatProvider culture = new CultureInfo("en-GB", true);
        public ActionResult Index()
        {
            if (Session["UserID"] != null)
            {
                string ByMailUrl = "";
                string query = QueryStringModule.ExtractQuery(Request.Url.AbsoluteUri);
                ByMailUrl = HttpUtility.ParseQueryString(query).Get("ByMailUrl");
                if (ByMailUrl == "Yes")
                {
                    return Redirect(query);
                }
            }

            LoginModel Obj = new LoginModel();
            Obj.UnLockCount = "";
            HR.DBService.Repositories.LoginRepository LoginR = new DBService.Repositories.LoginRepository();
            int LockCount = LoginR.GetLoginLockCount(Obj.Loginid);
            string Result = string.Empty;
            if (LockCount == 3)
            {
                Obj.UnLockCount = "1";
                TempData["Msg"] = CommonMessage.LockAccount;
            }
            return View(Obj);
        }
        #region Message from SQL Job
        public ActionResult SendBirthdaySMS()
        {
            return Json("Not Allowed", JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ActionResult SendBirthdaySMS(string TokenId)
        {
            if (TokenId == PhysicalFilePath.Sql_Query_TokenId)
            {
                #region Birthday SMS
                try
                {
                    HRDataEntities db = new HRDataEntities();
                    //var Exist = db.Database.SqlQuery<tbl_SmsDetails>("select * from tbl_SmsDetails where convert(date,SmsDate)=convert(date,GETDATE()) and Type='B'").FirstOrDefault();
                    //if (Exist == null)
                    //{
                    var UserDetlList = db.Sp_UserDetailListSms().ToList();
                    foreach (var item in UserDetlList)
                    {                        
                        var EmpID = item.EmpId;
                        var mobileNumber = item.MobileNo;
                        var Content = SMSClass.Home_SendSMS(mobileNumber, item.EmpName);

                        try
                        {
                            if (Content != "")
                            {
                                tbl_SmsDetails tbl = new tbl_SmsDetails();
                                tbl.EmpId = EmpID;
                                tbl.MobileNo = Convert.ToInt64(mobileNumber).ToString();
                                tbl.SmsDate = DateTime.Now;
                                tbl.Content = Content;
                                tbl.IpAddress = OfficeEntity.IpAddress;
                                tbl.UpdateBy = UserEntity.UserID;
                                tbl.Type = "B";
                                db.tbl_SmsDetails.Add(tbl);
                                db.SaveChanges();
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
                                }
                            }
                        }
                    }
                    //}
                }
                catch
                {

                }
                #endregion
                return Json("Send Successfully", JsonRequestBehavior.AllowGet);
            }
            else
            {
                return Json("Token Id not match", JsonRequestBehavior.AllowGet);
            }
        }
        [HttpPost]
        public ActionResult SendBirthdayMAIL(string TokenId)
        {
            if (TokenId == PhysicalFilePath.Sql_Query_TokenId)
            {
                #region Birthday mail For Employe and admin
                try
                {
                    var random = new Random();
                    HRDataEntities db = new HRDataEntities();
                    List<string> strFileName = new List<string>();
                    using (var ctx = new HRDataEntities())
                    {
                        var FileNameList = ctx.Database.SqlQuery<MailListForEmp>("Sp_UserDetailListBirthDayImages").ToList();
                        foreach (var MailList in FileNameList)
                        {
                            if (!string.IsNullOrEmpty(MailList.FileName))
                                strFileName.Add(MailList.FileName);
                        }
                    }


                    var UserDetaillList = db.Sp_UserDetailListSms().ToList();
                    foreach (var item in UserDetaillList)
                    {
                        List<string> strTO = new List<string>();
                        List<string> strCC = new List<string>();

                        using (var ctx = new HRDataEntities())
                        {
                            var parameters = new object[] { item.EmpId, item.AttendanceType };
                            var UserMailList = ctx.Database.SqlQuery<MailListForEmp>("Sp_UserDetailListMail {0},{1}", parameters).ToList();

                            foreach (var MailList in UserMailList)
                            {
                                if (!string.IsNullOrEmpty(MailList.OfficialEmailId))
                                    strCC.Add(MailList.OfficialEmailId);
                            }
                        }

                        if (!string.IsNullOrEmpty(item.PersonalEmailId))
                            strTO.Add(item.PersonalEmailId);
                        if (!string.IsNullOrEmpty(item.OfficialEmailId))
                            strTO.Add(item.OfficialEmailId);


                        int index = random.Next(strFileName.Count);
                        if (strTO.Count > 0)
                        {
                            MailString.SendBirthdayByMail(item.EmpName, strTO, strCC, strFileName[index]);
                        }
                    }
                }
                catch
                {


                }
                #endregion
                return Json("Send Successfully", JsonRequestBehavior.AllowGet);
            }
            else
            {
                return Json("Token Id not match", JsonRequestBehavior.AllowGet);
            }
        }
        #endregion
        #region Login
        [HttpPost]
        public ActionResult Index(LoginModel Obj)
        {

            Obj.UnLockCount = "";
            HR.DBService.Repositories.LoginRepository LoginR = new DBService.Repositories.LoginRepository();
            int LockCount = LoginR.GetLoginLockCount(Obj.Loginid);
            string Result = string.Empty;
            if (LockCount == 3)
            {
                Obj.UnLockCount = "1";
                TempData["Msg"] = CommonMessage.LockAccount;
                return View(Obj);
            }
            Session["PlainTextPassword"] = Obj.Password;
            var PassE = RandomCreation.Encrypt(Obj.Password);
           // var PassV = RandomCreation.Decrypt(Obj.Password);
            UserAuthenticationE data = LoginR.CheckLoginuser(Obj.Loginid, PassE);
            if (data != null && data.EmpId > 0)
            {
                #region If Login Success
                Session["UserID"] = data.EmpId;
                Session["LoginID"] = data.LoginId;
                Session["EmpCode"] = data.EmpCode;



                Session["MainUserID"] = data.EmpId;
                if (data.EmpId == 1)
                {
                    Session["ChangeUserLink"] = "Yes";
                    using (var db = new HRDataEntities())
                    {
                        Session["ChangeUserEmpId"] = new SelectList(db.tbl_UserDetail.Where(x => x.EmpId != data.EmpId).Select(x => new { EmpId = x.EmpId, EmpName = (x.EmpCode == null ? "" : x.EmpCode == "" ? "" : x.EmpCode + " - ") + x.EmpName + (x.InJob == 1 ? " (Active)" : " (Close)"), EmpCode = x.EmpCode, InJob = (x.InJob == 1 ? 0 : 1) }).OrderBy(x => x.InJob).ThenBy(x => x.EmpCode), "EmpId", "EmpName").ToList();
                    }
                }
                else
                {
                    Session["ChangeUserLink"] = "No";
                }

                UserDetail_Entity Userdetails = LoginR.GetLoginUserDetail(data.EmpId, data.EmpCode, data.LoginId);

                int dualRole = LoginR.CheckRoleExists(data.EmpId);
                if (dualRole == 0)
                {
                    TempData["Msg"] = CommonMessage.NoRoleFound;
                    return Redirect(Request.UrlReferrer.AbsoluteUri);
                }
                else
                {
                    //int UserIDNew = data.EmpId;
                    //int? UpdateBy = Userdetails.UpdateBy;
                    //if (UpdateBy == null)
                    //{
                    //    Session["LoadUpdatePassword"] = 1;
                    //}
                    //else
                    //{
                    //    Session["LoadUpdatePassword"] = 0;
                    //}
                    //if (Userdetails.ProfileUpdated == null)
                    //{
                    //    Session["LoadEditProfile"] = 1;
                    //}
                    //else
                    //{
                    //    Session["LoadEditProfile"] = 0;
                    //}
                    Role RoleDetail = new Role();
                    RoleDetail.IpAddress = HttpContext.Request.UserHostAddress;
                    using (var db_user = new HRDataEntities())
                    {
                        TempData["ShowBirthDay"] = db_user.Database.SqlQuery<int>("Sp_GetForBirthdayIcon " + data.EmpId).FirstOrDefault();
                        TempData["ShowBelatedBirthday"] = db_user.Database.SqlQuery<int>("Sp_GetForBelatedBirthdayIcon " + data.EmpId).FirstOrDefault();

                        var result = db_user.tbl_LoginMaster.Where(x => x.EmpId == data.EmpId).FirstOrDefault();
                        result.LastLogin = DateTime.Now;
                        db_user.SaveChanges();
                    }




                    SetLogOnSessionModel(Userdetails, RoleDetail);
                    #region Get Menu List
                    var MenuList = LoginR.BindMenuList(data.EmpId);
                    UserInfoService userInfoService = new UserInfoService();


                    //string createUserInfoForSessioncookies = userInfoService.CreateUserInfo(Userdetails);
                    //FormsAuthentication.SetAuthCookie(createUserInfoForSessioncookies, false);
                    if (!string.IsNullOrEmpty(Userdetails.UserImage))
                    {
                        Session["UserImage"] = Userdetails.UserImage;
                    }
                    else
                    {
                        Session["UserImage"] = "NO";
                    }
                    if (Userdetails.UserType == 1 || Userdetails.UserType == 2 || Userdetails.UserType == 3)
                    {
                        Session["WelcomeName"] = SharedDropDown.MyTitleName.getMyTitleName(Convert.ToInt32(Userdetails.Title)) + " " + Userdetails.UserName;
                        Session["Designation"] = Userdetails.DesigantionName;
                        Session["UserType"] = "C";
                    }
                    else
                    {
                        Session["WelcomeName"] = SharedDropDown.MyTitleName.getVTitleName(Convert.ToInt32(Userdetails.Title)) + " " + Userdetails.UserName;
                        Session["UserType"] = "OD";
                    }

                    Session["MenuList"] = MenuList;

                    #endregion
                }
                #region Regenerate Session cookies
                //if (Request.Cookies["ASP.NET_SessionId"] != null)
                //{
                //    SessionIDManager manager = new SessionIDManager();
                //    var newId = manager.CreateSessionID(System.Web.HttpContext.Current);
                //    Request.Cookies["ASP.NET_SessionId"].Value = newId;
                //    Request.Cookies["ASP.NET_SessionId"].Secure = true;
                //}
                //if (Request.Cookies["__RequestVerificationToken"] != null)
                //{
                //    SessionIDManager manager = new SessionIDManager();
                //    var newId = manager.CreateSessionID(System.Web.HttpContext.Current);
                //    Request.Cookies["__RequestVerificationToken"].Value = newId;
                //    Request.Cookies["__RequestVerificationToken"].Secure = true;
                //}
                #endregion
                return RedirectToAction("Landing");
                #endregion
            }
            else
            {
                Result = LoginR.InvalidUserLogin(Obj.Loginid, PassE, HttpContext.Request.UserHostAddress);
                TempData["Msg"] = Result;
                return Redirect(Request.UrlReferrer.AbsoluteUri);
            }


        }
        [HttpPost]
        public ActionResult ChangeLogin(LoginModel Obj)
        {
            string Msg = "", MsgType = "";
            HRDataEntities db = new HRDataEntities();
            LoginRepository LoginR = new LoginRepository();

            var data = db.tbl_LoginMaster.Where(x => x.EmpId == Obj.EmpId).FirstOrDefault();

            Session["UserID"] = data.EmpId;
            Session["LoginID"] = data.LoginId;
            Session["EmpCode"] = data.EmpCode;

            UserDetail_Entity Userdetails = LoginR.GetLoginUserDetailByAdmin(data.EmpId);

            int dualRole = LoginR.CheckRoleExists(data.EmpId);
            if (dualRole == 0)
            {
                Msg = CommonMessage.NoRoleFound;
                MsgType = "Error";
                return Json(new { Msg = Msg, MsgType = MsgType }, JsonRequestBehavior.AllowGet);
            }
            else
            {
                Role RoleDetail = new Role();
                RoleDetail.IpAddress = HttpContext.Request.UserHostAddress;
                SetLogOnSessionModel(Userdetails, RoleDetail);

                #region Get Menu List
                var MenuList = LoginR.BindMenuList(data.EmpId);
                UserInfoService userInfoService = new UserInfoService();

                if (!string.IsNullOrEmpty(Userdetails.UserImage))
                {
                    Session["UserImage"] = Userdetails.UserImage;
                }
                else
                {
                    Session["UserImage"] = "NO";
                }
                if (Userdetails.UserType == 1 || Userdetails.UserType == 2 || Userdetails.UserType == 3)
                {
                    Session["WelcomeName"] = SharedDropDown.MyTitleName.getMyTitleName(Convert.ToInt32(Userdetails.Title)) + " " + Userdetails.UserName;
                    Session["Designation"] = Userdetails.DesigantionName;
                    Session["UserType"] = "C";
                }
                else
                {
                    Session["WelcomeName"] = SharedDropDown.MyTitleName.getVTitleName(Convert.ToInt32(Userdetails.Title)) + " " + Userdetails.UserName;
                    Session["UserType"] = "OD";
                }

                Session["MenuList"] = MenuList;

                #endregion

                MsgType = "Success";
                return Json(new { Url = "/Home/Landing", MsgType = MsgType }, JsonRequestBehavior.AllowGet);
            }
        }
        #endregion
        #region ForgotPassword

        public JsonResult ForgotPassword(string ForgotDetail)
        {
            HRDataEntities db = new HRDataEntities();
            var Result = "";
            string[] Credential = ForgotDetail.Split('|');
            string LoginId = Credential[0].Trim();
            string MobileNo = Credential[1].Trim();
            string EmailId = Credential[2].Trim();
            string RandomPass = RandomCreation.Password();
            string RandomPass_E = RandomCreation.Encrypt(RandomPass);
            bool OffMail = EmailId.Contains("calibre");
            var lg = db.tbl_LoginMaster.Where(x => x.LoginId == LoginId).FirstOrDefault();
            if (lg != null)
            {
                var check = db.tbl_UserDetail.Where(x => x.MobileNo.ToString() == MobileNo).Select(x => x.InJob).FirstOrDefault();
                if (OffMail == true)
                {
                    Result = "Official MailId not in Use please enter registered personal mail Id";
                }
                else
                {
                    var Data = db.SP_ForgetPassword(LoginId, MobileNo, EmailId, RandomPass_E).FirstOrDefault();
                    if (Data.EmpName != "Not Exist")
                    {
                        // string RandomPass_D = RandomCreation.Decrypt(RandomPass);
                        var Ip = HttpContext.Request.UserHostAddress;
                        MailString.ForgotPasswordMail(Data.EmpName, LoginId, RandomPass, Ip, EmailId);

                        try
                        {
                            var delete = db.tbl_LoginCount.Where(x => x.LoginId == LoginId).ToList();
                            db.tbl_LoginCount.RemoveRange(delete);
                            db.SaveChanges();
                        }
                        catch
                        {

                        }
                        Result = "Ok";
                    }
                    else
                    {
                        Result = "Error";
                    }
                }
            }
            else
            {
                Result = "Invalid Login Id.";
            }


            return Json(Result, JsonRequestBehavior.AllowGet);
        }
        #endregion
        #region UnlockAccount
        public JsonResult UnlockAccount(string UnlockDetail)
        {
            HRDataEntities db = new HRDataEntities();
            var Result = "";
            string[] Credential = UnlockDetail.Split('|');
            string LoginId = Credential[0].Trim();
            string UniquePin = Credential[1].Trim();
            var lg = db.tbl_LoginMaster.Where(x => x.LoginId == LoginId).FirstOrDefault();
            if (lg != null)
            {
                int EmpId = lg.EmpId;
                UniquePin = RandomCreation.Encrypt(UniquePin);
                var Data = db.tbl_UserDetail.Where(x => x.EmpId == EmpId && x.UniquePin == UniquePin).FirstOrDefault();
                if (Data == null)
                {
                    Result = "Invalid Unique Pin";
                }
                else
                {
                    var delete = db.tbl_LoginCount.Where(x => x.LoginId == LoginId).ToList();
                    db.tbl_LoginCount.RemoveRange(delete);
                    db.SaveChanges();
                    Result = "Ok";
                }

            }
            else
            {
                Result = "Invalid Login Id";
            }

            return Json(Result, JsonRequestBehavior.AllowGet);
        }
        #endregion
        #region ChangePin
        public JsonResult ChangePin(string ChangeDetail)
        {
            HRDataEntities db = new HRDataEntities();
            var Result = "";
            string[] Credential = ChangeDetail.Split('|');
            string LoginId = Credential[0].Trim();
            string Old_UniquePin = Credential[1].Trim();
            string New_UniquePin = Credential[2].Trim();
            var lg = db.tbl_LoginMaster.Where(x => x.LoginId == LoginId).FirstOrDefault();
            if (lg != null)
            {
                Old_UniquePin = RandomCreation.Encrypt(Old_UniquePin);
                var data = db.tbl_UserDetail.Where(x => x.EmpId == lg.EmpId && x.UniquePin == Old_UniquePin).FirstOrDefault();
                if (data != null)
                {
                    New_UniquePin = RandomCreation.Encrypt(New_UniquePin);
                    data.UniquePin = New_UniquePin;

                    //var delete = db.tbl_LoginCount.Where(x => x.LoginId == LoginId).ToList();
                    //db.tbl_LoginCount.RemoveRange(delete);

                    db.SaveChanges();
                    Result = "Ok";
                }
                else
                {
                    Result = "Invalid Unique Pin";
                }
            }
            else
            {
                Result = "Invalid Login Id";
            }

            return Json(Result, JsonRequestBehavior.AllowGet);
        }
        #endregion
        #region ForgotUniquePin

        public JsonResult ForgotUniquePin(string ForgotDetail)
        {
            HRDataEntities db = new HRDataEntities();
            var Result = "";
            string[] Credential = ForgotDetail.Split('|');
            string LoginId = Credential[0].Trim();
            string MobileNo = Credential[1].Trim();
            string EmailId = Credential[2].Trim();

            bool OffMail = EmailId.Contains("calibre");
            var lg = db.tbl_LoginMaster.Where(x => x.LoginId == LoginId).FirstOrDefault();
            if (lg != null)
            {
                var check = db.tbl_UserDetail.Where(x => x.MobileNo.ToString() == MobileNo).Select(x => x.InJob).FirstOrDefault();
                if (OffMail == true && check == 0)
                {
                    Result = "Official MailId not in Use please enter registered personal mail Id";
                }
                else
                {
                    var Data = db.tbl_UserDetail.Where(x => x.MobileNo.ToString() == MobileNo && x.PersonalEmailId == EmailId && x.EmpId == lg.EmpId).FirstOrDefault();
                    if (Data != null)
                    {
                        if (!string.IsNullOrEmpty(Data.UniquePin))
                        {
                            var Ip = HttpContext.Request.UserHostAddress;
                            string UniquePin = RandomCreation.Decrypt(Data.UniquePin);
                            MailString.ForgotUniquePinMail(Data.EmpName, LoginId, UniquePin, Ip, EmailId);
                            Result = "Ok";
                        }
                        else
                        {
                            Result = "Error";
                        }
                    }
                    else
                    {
                        Result = "Error";
                    }
                }
            }
            else
            {
                Result = "Invalid Login Id.";
            }


            return Json(Result, JsonRequestBehavior.AllowGet);
        }
        #endregion
        #region LogOut
        public ActionResult LogOut()
        {
            Session.Clear();
            Session.Abandon();
            Session.RemoveAll();
            #region Regenerate Session cookies
            //if (Request.Cookies["ASP.NET_SessionId"] != null)
            //{
            //    SessionIDManager manager = new SessionIDManager();
            //    var newId = manager.CreateSessionID(System.Web.HttpContext.Current);
            //    Request.Cookies["ASP.NET_SessionId"].Value = newId;
            //    Request.Cookies["ASP.NET_SessionId"].Secure = true;
            //}
            //if (Request.Cookies["__RequestVerificationToken"] != null)
            //{
            //    Response.Cookies.Remove("__RequestVerificationToken");
            //}
            #endregion
            return View();
        }
        public ActionResult LoginAgain()
        {
            Session.Clear();
            Session.Abandon();
            Session.RemoveAll();
            #region Regenerate Session cookies
            //if (Request.Cookies["ASP.NET_SessionId"] != null)
            //{
            //    SessionIDManager manager = new SessionIDManager();
            //    var newId = manager.CreateSessionID(System.Web.HttpContext.Current);
            //    Request.Cookies["ASP.NET_SessionId"].Value = newId;
            //    Request.Cookies["ASP.NET_SessionId"].Secure = true;
            //}
            //if (Request.Cookies["__RequestVerificationToken"] != null)
            //{
            //    Response.Cookies.Remove("__RequestVerificationToken");
            //}
            #endregion
            return RedirectToAction("Index", "Home");
        }
        #endregion
        #region SessionOut
        public ActionResult SessionOut()
        {
            AbandonSession();
            return View();
        }
        #endregion
        #region  Get Time Spent and Current Date Time
        [HttpGet]
        public JsonResult GetRunningDateTime()
        {
            CultureInfo c = (CultureInfo)CultureInfo.CurrentCulture.Clone();
            c.DateTimeFormat.AMDesignator = "AM";
            c.DateTimeFormat.PMDesignator = "PM";
            string CurrentDatetime = "Current Time: " + DateTime.Now.ToString("dd-MM-yyyy, hh:mm:ss tt", c);
            string TimeSpent = "";
            if (Session["UserID"] != null)
            {
                string Qry = "Sp_GetTotalPresentTime " + Session["UserID"];
                using (var db = new HRDataEntities())
                {
                    TimeSpent = db.Database.SqlQuery<ModelLanding>(Qry).Select(x => x.Status1).FirstOrDefault();
                }
            }
            int SessionTimeout = Session.Timeout;
            return Json(new { CurrentDatetime = CurrentDatetime, TimeSpent = TimeSpent }, JsonRequestBehavior.AllowGet);

        }
        [HttpPost]
        public JsonResult extend_session()
        {
            Session.Timeout = 20;
            return Json(new { Msg = "Success" }, JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public JsonResult expired_session()
        {
            Session.Clear();
            Session.Abandon();
            Session.RemoveAll();
            #region Regenerate Session cookies
            //if (Request.Cookies["ASP.NET_SessionId"] != null)
            //{
            //    SessionIDManager manager = new SessionIDManager();
            //    var newId = manager.CreateSessionID(System.Web.HttpContext.Current);
            //    Request.Cookies["ASP.NET_SessionId"].Value = newId;
            //    Request.Cookies["ASP.NET_SessionId"].Secure = true;
            //}
            //if (Request.Cookies["__RequestVerificationToken"] != null)
            //{
            //    Response.Cookies.Remove("__RequestVerificationToken");
            //}
            #endregion
            return Json(new { Msg = "Success" }, JsonRequestBehavior.AllowGet);
        }
        #endregion
        [SessionTimeout]
        public ActionResult Landing()
        {
            ModelLanding obj = new ModelLanding();
            HRDataEntities db = new HRDataEntities();

            if (Convert.ToInt32(Session["MainUserID"]) == UserEntity.UserID)
            {
                var DeCPass = Convert.ToString(Session["PlainTextPassword"]);
                var regex = @"^(?=.*[A-Z])(?=.*\d)(?=.*[$!@#$%^&*()_+=-])[A-Za-z\d$!@#$%^&*()_+=-]{8,14}";
                Match match = Regex.Match(DeCPass, regex, RegexOptions.IgnoreCase);
                if (!match.Success)
                {
                    Session["LoadMatchPassword"] = 1;
                    return RedirectToAction("ChangePassword", "PersonalInfo");
                }
                if (Convert.ToInt32(Session["SkipPendingOuttimeCount"]) != 1)
                {
                    #region Pending Outtime
                    int PendingOuttimeCount = 0;
                    PendingOuttimeCount = db.SP_GetPendingOutTimeList(null, UserEntity.UserID, null, null, null, null, null, null, null, null, null, null, null, "E").ToList().Count;
                    ViewBag.PendingOuttimeCount = PendingOuttimeCount;
                    Session["PendingOuttimeCount"] = PendingOuttimeCount;

                    if (PendingOuttimeCount > 0)
                    {
                        if (Convert.ToString(Session["ChangeUserLink"]) == "Yes")
                            Session["ChangeUserLink"] = "No";
                        return RedirectToAction("UpdatePendingOutTime", "Attendance");
                    }
                    #endregion
                }
                else
                {
                    Session["PendingOuttimeCount"] = 0;
                }
            }

            if (Request.UrlReferrer != null)
            {
                string ByMailUrl = "";
                string query = QueryStringModule.ExtractQuery(Request.UrlReferrer.AbsoluteUri);
                if (query.StartsWith(QueryStringModule.PARAMETER_NAME, StringComparison.OrdinalIgnoreCase))
                {
                    string rawQuery = query.Replace(QueryStringModule.PARAMETER_NAME, string.Empty);
                    string decryptedQuery = QueryStringModule.Decrypt(rawQuery);
                    ByMailUrl = HttpUtility.ParseQueryString(decryptedQuery).Get("ByMailUrl");
                    if (ByMailUrl == "Yes")
                    {
                        decryptedQuery = decryptedQuery.Replace("&ByMailUrl=Yes", "").Replace("ByMailUrl=Yes", "");
                        return Redirect(decryptedQuery);
                    }
                }
            }
            return View(obj);
        }
        [SessionTimeout]
        
        public ActionResult BindLandingPagePendency()
        {
            ModelLanding obj = new ModelLanding();
            HRDataEntities db = new HRDataEntities();
            AdminRepository AdminRepository = new AdminRepository();
            obj.AdminUserId = UserEntity.isAdmin;
            obj.SubAdminUserId = UserEntity.isSubAdmin;

            ViewBag.EmpId = AdminRepository.GetActiveEmployee(null).ToList();
            ViewBag.LocationId = AdminRepository.GetWorkLocationDD(null).ToList();

            obj.IsL1ReviewPermision = UserEntity.isTestingL1;
            obj.IsL2ReviewPermision = UserEntity.isTestingL2;
            obj.IsReportingManager = UserEntity.isReportingmgr;

            #region App Crash Report
            var parameter_1 = new object[] { UserEntity.UserID, null, null, null, null, null, "P", null, null };
            ViewBag.AppCrashPendingCount = db.Database.SqlQuery<AppIssuereport_Result>("Sp_AppIssuereport {0},{1},{2},{3},{4},{5},{6},{7},{8}", parameter_1).Select(x => x.Id).FirstOrDefault();
            #endregion
            #region UserCalender
            int? EmpId = Convert.ToInt32(Session["UserID"]);

            DateTime CurrentDate = DateTime.Now;
            var parameter_11 = new object[] { CurrentDate };
            var List_Data_1 = db.Database.SqlQuery<PeriodMasterE>("Sp_GetPeriodMaster {0}", parameter_11).FirstOrDefault();
            ViewBag.CalanderListMonth_Type = "Current";
            ViewBag.CalMonthName_CalMonthYear = List_Data_1.MonthYear;
            ViewBag.CalanderList = db.Sp_GetUserMonthCalender_New(List_Data_1.PeriodTo, EmpId).ToList();
            #endregion
            #region Attendance For The Month
            int? EmpId_AttendanceForTheMonth = 0;
            if (UserEntity.isAdmin == 1)
                EmpId_AttendanceForTheMonth = 0;
            else
                EmpId_AttendanceForTheMonth = EmpId;
            ViewBag.AttendanceForTheMonth = AdminRepository.GetAttendanceForTheMonth(DateTime.Now.ToString("dd-MM-yyyy"), EmpId_AttendanceForTheMonth).ToList();
            ViewBag.AttendanceForTheMonth_Type = "Previous";

            DateTime Date = DateTime.Now.Date; string AttendanceForTheMonth_AsOnDate = ""; string AttendanceForTheMonth_Month_Year = "";

            if (Date >= Convert.ToDateTime("01-10-2018", culture) && Date <= Convert.ToDateTime("31-10-2018", culture))
            {
                AttendanceForTheMonth_AsOnDate = "01-10-2018" + " to " + Date.ToString("dd-MM-yyyy");
                AttendanceForTheMonth_Month_Year = "Oct" + " - " + "2018";
            }
            else if (Date >= Convert.ToDateTime("01-11-2018", culture) && Date <= Convert.ToDateTime("25-11-2018", culture))
            {
                AttendanceForTheMonth_AsOnDate = "01-11-2018" + " to " + Date.ToString("dd-MM-yyyy");
                AttendanceForTheMonth_Month_Year = "Nov" + " - " + "2018";
            }
            else
            {
                var parameter = new object[] { Date };
                var List_Data = db.Database.SqlQuery<PeriodMasterE>("Sp_GetPeriodMaster {0}", parameter).FirstOrDefault();
                AttendanceForTheMonth_AsOnDate = Convert.ToDateTime(List_Data.PeriodFrom).ToString("dd-MM-yyyy") + " to " + Date.ToString("dd-MM-yyyy");
                AttendanceForTheMonth_Month_Year = List_Data.MonthYear;
            }

            ViewBag.AttendanceForTheMonth_AsOnDate = AttendanceForTheMonth_AsOnDate;
            ViewBag.AttendanceForTheMonth_Month_Year = AttendanceForTheMonth_Month_Year;
            #endregion
            #region Check Employee have not mark attendance 
            var parameterEMpS = new object[] { UserEntity.UserID };
            var resultEps = db.Database.SqlQuery<Hr_RestrictInTime_Result>("Sp_Hr_RestrictInTime {0}", parameterEMpS).FirstOrDefault();

            obj.EmpId_AttendanceU = resultEps.Id;

            #endregion
            #region get the today work list
            obj.TodayWList = 0;
            if (UserEntity.isAdmin == 0)
            {
                obj.TodayWList = db.GetWorkReportOfUser_CurrentDate(Convert.ToInt32(UserEntity.UserID)).OrderBy(x => x.Status).ToList().Count;
            }
            else
            {
                obj.TodayWList = db.GetWorkReportOfUser_CurrentDate(0).OrderBy(x => x.Status).ToList().Count;
            }
            #endregion
            #region Get the Monthly Pay out pending list
            if (Convert.ToInt32(UserEntity.isAdmin) > 0)
            {
                var parameterEMpS1 = new object[] { 0, 0 };
                obj.EmpId_MonthlyPayOut = db.Database.SqlQuery<MonthlyPayOutList>("SP_getThelistofPendingMonthPay {0},{1}", parameterEMpS1).ToList().Count;
            }
            else
            {
                obj.EmpId_MonthlyPayOut = 0;
            }

            #endregion

            #region LeaveCountForApprove
            var xyz1 = db.Sp_GetLeaveCountForApprove(UserEntity.UserID).FirstOrDefault();
            ViewBag.LeaveCount = xyz1.LeaveCount;
            var abc = db.Sp_GetListOfLeaveForApprove(UserEntity.UserID).ToList();
            obj.LeaveLists = (from s in abc
                              select new LeaveList
                              {
                                  LeaveId = s.LeaveId,
                                  LeaveFor = SharedDropDown.GetLeaveFor().Where(x => x.Value == s.LeaveFor.ToString()).Select(x => x.Text).FirstOrDefault(),
                                  LeaveType = SharedDropDown.GetLeaveType().Where(x => x.Value == s.LeaveType.ToString()).Select(x => x.Text).FirstOrDefault(),
                                  LeaveOnDate = s.LeaveOnDate,
                                  LeaveAppliedDate = Convert.ToDateTime(s.AppliedDate, culture).ToString("dd-MM-yyyy hh:mm tt"),
                                  LeaveAppliedBy = s.AppliedBy,
                                  Remark = s.Remarks,
                                  AppliedById = s.EmpId,
                              }).ToList();
            ViewBag.Action = new SelectList(SharedDropDown.GetLeaveApproveDD(), "Value", "Text").ToList();
            #endregion
            #region Birthday
            var result1 = db.SP_GetBirthDayandEvent().ToList();
            obj.BirthDayList = (from s in result1
                                select new BirthDay
                                {
                                    EmpName = s.EmpName,
                                    BirthDate = Convert.ToString(s.BirthDay)
                                }).ToList();
            #endregion
            #region DailyWorkCount
            obj.UserType = Convert.ToInt32(db.tbl_LoginMaster.Where(x => x.IsActive == 1 && x.EmpId == UserEntity.UserID).FirstOrDefault().UserType);
            var D1 = db.sp_GetDailyWorkCount(UserEntity.UserID).FirstOrDefault();
            obj.YetToStart = D1.YetToStart;
            obj.PendingForTesting = D1.PendingForTesting;
            obj.PendingforLive = D1.PendingforLive;
            obj.InrogressTask = D1.InProgress;
            obj.UnAssignedTask = D1.UnAssignedTask;
            obj.EmpIdOnDailyWork = D1.EmpId;
            obj.IsLavel1Review = D1.IsLavel1Review;
            obj.IsLavel2Review = D1.IsLavel2Review;
            obj.PendingforRepository = D1.PendingforRepository;
            obj.RepositoryFail = D1.RepositoryFail;

            int? IsSupport = db.tbl_RoleMapping.Where(x => x.RoleId == 11 && x.UserId == UserEntity.UserID).Select(x => x.RoleId).FirstOrDefault();
            if (IsSupport != null)
            {
                obj.IsSupport = 1;
                var D61 = db.Sp_GetCountTaskReportForAdminByStatus(UserEntity.UserID).ToList();
                obj.AdminPendencyTaskList = (from s in D61
                                             select new PendencyTaskData
                                             {
                                                 YetToStart = s.YetToStart,
                                                 InProgress = s.InProgress,
                                                 PendingForTesting = s.PendingForTesting,
                                                 PendingOfLive = s.PendingOfLive,
                                                 PendingForRepository = s.PendingForRepository,
                                                 PendingForAcceptance = s.PendingForRepositoryrAcceptance,
                                                 PendingForLiveAcceptance = s.PendingForLiveAcceptance
                                             }).ToList();
            }

            #endregion
            #region AdminPendencyTaskList
            if (UserEntity.isAdmin == 1)
            {
                var D61 = db.Sp_GetCountTaskReportForAdminByStatus(UserEntity.UserID).ToList();
                obj.AdminPendencyTaskList = (from s in D61
                                             select new PendencyTaskData
                                             {
                                                 YetToStart = s.YetToStart,
                                                 InProgress = s.InProgress,
                                                 PendingForTesting = s.PendingForTesting,
                                                 PendingOfLive = s.PendingOfLive,
                                                 PendingForRepository = s.PendingForRepository,
                                                 PendingForAcceptance = s.PendingForRepositoryrAcceptance,
                                                 PendingForLiveAcceptance = s.PendingForLiveAcceptance
                                             }).ToList();
            }
            #endregion
            #region getting pendency for admin for Approval pending of user details
            int PendingOuttimeCountA = 0;
            ViewBag.PendingOuttimeCountA = PendingOuttimeCountA;
            if (UserEntity.isAdmin == 1)
            {

                var ssss = db.SP_GetPendingOutTimeList(null, 0, null, null, null, null, null, null, null, null, null, null, null, "L").ToList();
                if (ssss != null && ssss.Count > 0 && ssss[0].EmpId > 0)
                {
                    PendingOuttimeCountA = ssss.Count;
                    ViewBag.PendingOuttimeCountA = PendingOuttimeCountA;
                }
                try
                {
                    if (db.tbl_DocumentDetail.Where(x => (x.ApprovedBy == 0 || x.IsDraft == 1)).ToList().Count > 0)
                        obj.DocumentApprovalcount = db.tbl_DocumentDetail.Where(x => (x.ApprovedBy == 0 || x.IsDraft == 1)).ToList().Count;
                    else
                        obj.DocumentApprovalcount = 0;
                }
                catch { }
                obj.GetPendingUserApprovalLists = (from s in db.Sp_GetPendingUserApprovalList().ToList()
                                                   select new GetPendingUserApprovalList
                                                   {
                                                       PendingUserDetail = Convert.ToInt32(s.PendingUserDetail),
                                                       PendingBankDetail = Convert.ToInt32(s.PendingBankDetail),
                                                       PendingOtherDetail = Convert.ToInt32(s.PendingOtherDetail),
                                                       PendingAddressDetail = Convert.ToInt32(s.PendingAddressDetail),
                                                       PendingEmpCode = Convert.ToInt32(s.PendingEmpCode),
                                                   }).ToList();
            }

            #endregion

            #region Ticket Count

            #endregion


            #region PageForUploading Count
            var parameterS_1 = new object[] { UserEntity.UserID };
            ViewBag.GetPendingPageForUploadingCountList = db.Database.SqlQuery<int>("Sp_GetListOfPageForUploading_ForPendencyCount {0}", parameterS_1).FirstOrDefault();
            if (UserEntity.isAdmin == 1)
            {
                ViewBag.GetPendingPageForUploadingCountList_Admin = db.Database.SqlQuery<int>("Sp_GetListOfPageForUploading_ForPendencyCountAdmin {0}", parameterS_1).FirstOrDefault();
            }
            #endregion
            #region Binding Pending For Payment
            if (UserEntity.isAdmin == 1)
            {
                ViewBag.pendingforPayment = db.Sp_HomePageCountPendingPayment_New().FirstOrDefault();
            }
            #endregion
            #region Monthly Report Pendency
            var parameter_111 = new object[] { UserEntity.UserID };
            ViewBag.MonthlyReportPendency = db.Database.SqlQuery<MonthlyReportPendencyE>("Sp_GetMonthlyReportPendency {0}", parameter_111).FirstOrDefault();
            #endregion
            #region Page Name Pendency

            if (UserEntity.isAdmin == 1 || UserEntity.isSubAdmin == 1)
            {
                ViewBag.PageNamePendency = db.Database.SqlQuery<int>("Sp_GetPageNameMasterPendency").FirstOrDefault();
            }
            #endregion


            //Abhishek yadav
            #region Team Dash Board NoDone Count
            var parameterNotDone = new object[] { UserEntity.UserID };
            var ddd = db.SP_DashboardTeamWorkNotDoneCount(UserEntity.UserID).FirstOrDefault();
            // var dd1 = db.SP_DashboardTeamWorkRejectedCount(UserEntity.UserID).FirstOrDefault();
            var dd2 = db.sp_GetPendingActionCount(UserEntity.UserID).FirstOrDefault();
            ViewBag.DashboardTeamWorkNotDoneCount = db.Database.SqlQuery<int>("SP_DashboardTeamWorkNotDoneCount {0}", parameterNotDone).FirstOrDefault();
            // ViewBag.DashboardTeamWorkRejectedCount = db.Database.SqlQuery<int>("SP_DashboardTeamWorkRejectedCount {0}", parameterNotDone).FirstOrDefault();
            ViewBag.GetPendingActionCount = db.Database.SqlQuery<int>("sp_GetPendingActionCount {0}", parameterNotDone).FirstOrDefault();
            #endregion








            return PartialView("_LandingPagePendency", obj);
        }

        [SessionTimeout]
        public JsonResult GetAttendanceList(int LocationId, string Date, int flag)
        {
            HRDataEntities db = new HRDataEntities();
            var result = db.Sp_GetAttendanceLList(LocationId, Convert.ToDateTime(Date, culture), flag).ToList();
            var result1 = db.Sp_GetWorkLocationInLanding().ToList();
            return Json(new { Data = result, Data1 = result1 }, JsonRequestBehavior.AllowGet);
        }
        [SessionTimeout]
        public ActionResult GetAttendanceForTheMonth(string AttendanceForTheMonth_Type)
        {
            #region Attendance For The Month
            int? EmpId = Convert.ToInt32(Session["UserID"]);
            int? EmpId_AttendanceForTheMonth = 0;
            if (UserEntity.isAdmin == 1)
                EmpId_AttendanceForTheMonth = 0;
            else
                EmpId_AttendanceForTheMonth = EmpId;
            AdminRepository AdminRepository = new AdminRepository();
            if (AttendanceForTheMonth_Type == "Previous")
            {
                //var firstDayCurrentMonth = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);

                //var lastDayLastMonth = firstDayCurrentMonth.AddDays(-1);
                DateTime DateOld = DateTime.Now.Date; string AttendanceForTheMonth_AsOnDate = ""; string AttendanceForTheMonth_Month_Year = "";

                string lastDayLastMonth = "";
                if (DateOld >= Convert.ToDateTime("01-11-2018", culture) && DateOld <= Convert.ToDateTime("25-11-2018", culture))
                {
                    lastDayLastMonth = "31-10-2018";
                }
                else if (DateOld >= Convert.ToDateTime("26-11-2018", culture) && DateOld <= Convert.ToDateTime("25-12-2018", culture))
                {
                    lastDayLastMonth = "25-11-2018";
                }
                else
                {
                    HRDataEntities db = new HRDataEntities();
                    var parameter = new object[] { DateOld };
                    var List_Data = db.Database.SqlQuery<PeriodMasterE>("Sp_GetPeriodMaster {0}", parameter).FirstOrDefault();

                    lastDayLastMonth = Convert.ToDateTime(List_Data.PeriodFrom.Value.AddDays(-1)).ToString("dd-MM-yyyy");
                }

                ViewBag.AttendanceForTheMonth = AdminRepository.GetAttendanceForTheMonth(lastDayLastMonth, EmpId_AttendanceForTheMonth).ToList();
                ViewBag.AttendanceForTheMonth_Type = "Current";

                DateTime Date = Convert.ToDateTime(lastDayLastMonth, culture);
                if (Date >= Convert.ToDateTime("01-10-2018", culture) && Date <= Convert.ToDateTime("31-10-2018", culture))
                {
                    AttendanceForTheMonth_AsOnDate = "01-10-2018" + " to " + Date.ToString("dd-MM-yyyy");
                    AttendanceForTheMonth_Month_Year = "Oct" + " - " + "2018";
                }
                else if (Date >= Convert.ToDateTime("01-11-2018", culture) && Date <= Convert.ToDateTime("25-11-2018", culture))
                {
                    AttendanceForTheMonth_AsOnDate = "01-11-2018" + " to " + Date.ToString("dd-MM-yyyy");
                    AttendanceForTheMonth_Month_Year = "Nov" + " - " + "2018";
                }
                else
                {
                    HRDataEntities db = new HRDataEntities();
                    var parameter = new object[] { Date };
                    var List_Data = db.Database.SqlQuery<PeriodMasterE>("Sp_GetPeriodMaster {0}", parameter).FirstOrDefault();
                    AttendanceForTheMonth_AsOnDate = Convert.ToDateTime(List_Data.PeriodFrom).ToString("dd-MM-yyyy") + " to " + Date.ToString("dd-MM-yyyy");
                    AttendanceForTheMonth_Month_Year = List_Data.MonthYear;
                }
                //if (Date >= Convert.ToDateTime("26-11-2018", culture) && Date <= Convert.ToDateTime("25-12-2018", culture))
                //{
                //    AttendanceForTheMonth_AsOnDate = "26-11-2018" + " to " + Date.ToString("dd-MM-yyyy");
                //    AttendanceForTheMonth_Month_Year = "Dec" + " - " + "2018";
                //}
                //if (Date >= Convert.ToDateTime("26-12-2018", culture) && Date <= Convert.ToDateTime("25-01-2019", culture))
                //{
                //    AttendanceForTheMonth_AsOnDate = "26-12-2018" + " to " + Date.ToString("dd-MM-yyyy");
                //    AttendanceForTheMonth_Month_Year = "Jan" + " - " + "2019";
                //}

                ViewBag.AttendanceForTheMonth_AsOnDate = AttendanceForTheMonth_AsOnDate;
                ViewBag.AttendanceForTheMonth_Month_Year = AttendanceForTheMonth_Month_Year;
            }
            else
            {
                ViewBag.AttendanceForTheMonth = AdminRepository.GetAttendanceForTheMonth(DateTime.Now.ToString("dd-MM-yyyy"), EmpId_AttendanceForTheMonth).ToList();
                ViewBag.AttendanceForTheMonth_Type = "Previous";
                //ViewBag.AttendanceForTheMonth_AsOnDate = DateTime.Now.ToString("dd-MM-yyyy");
                //ViewBag.AttendanceForTheMonth_Month_Year = DateTime.Now.ToString("MMM") + " - " + DateTime.Now.Year.ToString();
                DateTime Date = DateTime.Now.Date; string AttendanceForTheMonth_AsOnDate = ""; string AttendanceForTheMonth_Month_Year = "";
                if (Date >= Convert.ToDateTime("01-10-2018", culture) && Date <= Convert.ToDateTime("31-10-2018", culture))
                {
                    AttendanceForTheMonth_AsOnDate = "01-10-2018" + " to " + Date.ToString("dd-MM-yyyy");
                    AttendanceForTheMonth_Month_Year = "Oct" + " - " + "2018";
                }
                else if (Date >= Convert.ToDateTime("01-11-2018", culture) && Date <= Convert.ToDateTime("25-11-2018", culture))
                {
                    AttendanceForTheMonth_AsOnDate = "01-11-2018" + " to " + Date.ToString("dd-MM-yyyy");
                    AttendanceForTheMonth_Month_Year = "Nov" + " - " + "2018";
                }
                else
                {
                    HRDataEntities db = new HRDataEntities();
                    var parameter = new object[] { Date };
                    var List_Data = db.Database.SqlQuery<PeriodMasterE>("Sp_GetPeriodMaster {0}", parameter).FirstOrDefault();
                    AttendanceForTheMonth_AsOnDate = Convert.ToDateTime(List_Data.PeriodFrom).ToString("dd-MM-yyyy") + " to " + Date.ToString("dd-MM-yyyy");
                    AttendanceForTheMonth_Month_Year = List_Data.MonthYear;
                }
                //if (Date >= Convert.ToDateTime("26-11-2018", culture) && Date <= Convert.ToDateTime("25-12-2018", culture))
                //{
                //    AttendanceForTheMonth_AsOnDate = "26-11-2018" + " to " + Date.ToString("dd-MM-yyyy");
                //    AttendanceForTheMonth_Month_Year = "Dec" + " - " + "2018";
                //}
                //if (Date >= Convert.ToDateTime("26-12-2018", culture) && Date <= Convert.ToDateTime("25-01-2019", culture))
                //{
                //    AttendanceForTheMonth_AsOnDate = "26-12-2018" + " to " + Date.ToString("dd-MM-yyyy");
                //    AttendanceForTheMonth_Month_Year = "Jan" + " - " + "2019";
                //}
                ViewBag.AttendanceForTheMonth_AsOnDate = AttendanceForTheMonth_AsOnDate;
                ViewBag.AttendanceForTheMonth_Month_Year = AttendanceForTheMonth_Month_Year;
            }
            #endregion   
            return PartialView("_Attendanceforthemonth");
        }
        #region UpdateLocation
        [SessionTimeout]
        public ActionResult UpdateLocation(int EmpId, int LocationId, string date, int flag, string DateType)
        {
            HRDataEntities db = new HRDataEntities();
            int createby = Convert.ToInt16(UserEntity.UserID);
            string ipaddress = ControllerContext.HttpContext.Request.UserHostAddress;
            if (LocationId == 1000 || LocationId == 1001)
            {
                if (LocationId == 1000)
                {
                    tbl_LeaveMaster In = new tbl_LeaveMaster();
                    In.EmpId = EmpId;
                    In.DayCount = 1;
                    In.ApproveRejectBy = UserEntity.UserID;
                    In.ApproveRejectCommnet = "Approved By Admin";
                    In.AproveRejectOn = DateTime.Now;
                    In.CreateBy = UserEntity.UserID;
                    In.CreateDate = DateTime.Now;
                    In.LeaveDate = Convert.ToDateTime(date, culture);
                    In.IpAddress = OfficeEntity.IpAddress;
                    In.Remark = "Applied By Admin";
                    In.LeaveFor = 1;
                    In.LeaveType = 2;
                    In.Status = 2;
                    db.tbl_LeaveMaster.Add(In);
                    db.SaveChanges();
                }
                else if (LocationId == 1001)
                {
                    var parameterL = new object[] {1,0, EmpId,Convert.ToDateTime(date,culture),
                            Convert.ToDateTime(date,culture).Month,Convert.ToDateTime(date,culture).Year,Convert.ToDateTime(date,culture).DayOfWeek.ToString(),"Leave By System",Convert.ToInt32(UserEntity.UserID),OfficeEntity.IpAddress};
                    var res = db.Database.SqlQuery<int>("SP_InsertUpdateHoliday {0},{1},{2},{3},{4},{5},{6},{7},{8},{9}", parameterL).FirstOrDefault();
                }
            }
            else
            {

                dynamic result = db.Sp_UpdateTempLocation_New(EmpId, LocationId, Convert.ToDateTime(date, culture), createby, ipaddress);
            }
            int Days = Convert.ToDateTime(date, culture).Day;
            int Months = Convert.ToDateTime(date, culture).Month;
            int years = Convert.ToDateTime(date, culture).Year;
            var s1 = db.tbl_TempEmployeeLocation.Where(x => x.EmpId == EmpId && x.Date.Value.Day == Days && x.Date.Value.Month == Months && x.Date.Value.Year == years).FirstOrDefault();
            string LocationName = db.tbl_WorkLocationMaster.Where(x => x.LocationId == LocationId).Select(x => x.LocationName).FirstOrDefault();
            string OldLocationName = db.tbl_WorkLocationMaster.Where(x => x.LocationId == s1.LocationId).Select(x => x.LocationName).FirstOrDefault();
            var d = db.tbl_UserDetail.Where(x => x.EmpId == EmpId).Select(x => x.ReportingManager).FirstOrDefault();
            var d1 = db.tbl_UserDetail.Where(x => x.EmpId == d).FirstOrDefault();

            var ReportingManager = d1.EmpName;
            var RepotManagerMailId = d1.OfficialEmailId;
            var EmpMailId = db.tbl_UserDetail.Where(x => x.EmpId == EmpId).Select(x => x.OfficialEmailId).FirstOrDefault();
            var EmpName = db.tbl_UserDetail.Where(x => x.EmpId == EmpId).Select(x => x.EmpName).FirstOrDefault();
            if (LocationId == 1000)
                LocationName = "Leave";
            if (LocationId == 1001)
                LocationName = "Holiday";
            if (LocationId == 0)
                MailString.UnAssginWorkLocation(LocationName, date, EmpName, RepotManagerMailId, EmpMailId);
            else
            {
                int sent = 1;
                if (LocationId == 1001)
                    sent = 0;
                if (sent == 1)
                    MailString.ChangeLocation(LocationId, LocationName, date, EmpName, RepotManagerMailId, EmpMailId, OldLocationName);
            }

            //Bind Partial View
            ModelLanding obj = new ModelLanding();
            DateTime Date = DateTime.Now;
            if (DateType == "Next")
                Date = DateTime.Now.AddDays(7);
            obj.DateType = DateType;
            var list = db.GetAdminLandingCalender(Date).ToList();
            obj.AdminCalendarList = (from s in list
                                     select new AdminCalendar
                                     {
                                         Location = s.Location,
                                         LocationId = s.LocationId,
                                         Date1 = s.Date1,
                                         Date2 = s.Date2,
                                         Date3 = s.Date3,
                                         Date4 = s.Date4,
                                         Date5 = s.Date5,
                                         Date6 = s.Date6,
                                         Date7 = s.Date7
                                     }).ToList();

            return PartialView("_AdminNewCalender", obj);
        }
        [SessionTimeout]
        public ActionResult UpdateLocationAtOnce(string AllParameters, string DateType)
        {
            var Parameters = AllParameters.Split('M');
            foreach (var item in Parameters)
            {
                var Parameters_New = item.Split(',');
                if (Parameters_New.GetValue(0).ToString() != "")
                {
                    int EmpId = Convert.ToInt32(Parameters_New.GetValue(0).ToString());
                    int LocationId = Convert.ToInt32(Parameters_New.GetValue(1).ToString());
                    string date = Parameters_New.GetValue(2).ToString().Replace("'", "");
                    int flag = Convert.ToInt32(Parameters_New.GetValue(3).ToString());

                    var result = UpdateLocation(EmpId, LocationId, date, flag, DateType);
                }
            }
            HRDataEntities db = new HRDataEntities();
            //Bind Partial View
            ModelLanding obj = new ModelLanding();
            DateTime Date = DateTime.Now;
            if (DateType == "Next")
                Date = DateTime.Now.AddDays(7);
            obj.DateType = DateType;
            var list = db.GetAdminLandingCalender(Date).ToList();
            obj.AdminCalendarList = (from s in list
                                     select new AdminCalendar
                                     {
                                         Location = s.Location,
                                         LocationId = s.LocationId,
                                         Date1 = s.Date1,
                                         Date2 = s.Date2,
                                         Date3 = s.Date3,
                                         Date4 = s.Date4,
                                         Date5 = s.Date5,
                                         Date6 = s.Date6,
                                         Date7 = s.Date7
                                     }).ToList();

            return PartialView("_AdminNewCalender", obj);
        }
        [SessionTimeout]
        public ActionResult UpdateLocationAtOnce_New(string AllParameters)
        {
            var Parameters = AllParameters.Split('M');
            foreach (var item in Parameters)
            {
                var Parameters_New = item.Split(',');
                if (Parameters_New.GetValue(0).ToString() != "")
                {
                    int EmpId = Convert.ToInt32(Parameters_New.GetValue(0).ToString());
                    int LocationId = Convert.ToInt32(Parameters_New.GetValue(1).ToString());
                    string date = Parameters_New.GetValue(2).ToString().Replace("'", "");
                    int DefaultWorkLocId = Convert.ToInt32(Parameters_New.GetValue(3).ToString());
                    if (LocationId != DefaultWorkLocId)
                    {
                        var result = UpdateLocation(EmpId, LocationId, date, 6, "");
                    }
                }
            }
            return Json("OK", JsonRequestBehavior.AllowGet);
        }
        [SessionTimeout]
        public ActionResult BindAdminCalender(string DateType)
        {
            HRDataEntities db = new HRDataEntities();
            //Bind Partial View
            ModelLanding obj = new ModelLanding();
            DateTime Date = DateTime.Now;
            if (DateType == "Next")
                Date = DateTime.Now.AddDays(7);
            obj.DateType = DateType;
            var list = db.GetAdminLandingCalender(Date).ToList();
            obj.AdminCalendarList = (from s in list
                                     select new AdminCalendar
                                     {
                                         Location = s.Location,
                                         LocationId = s.LocationId,
                                         Date1 = s.Date1,
                                         Date2 = s.Date2,
                                         Date3 = s.Date3,
                                         Date4 = s.Date4,
                                         Date5 = s.Date5,
                                         Date6 = s.Date6,
                                         Date7 = s.Date7
                                     }).ToList();

            return PartialView("_AdminNewCalender", obj);
        }
        [SessionTimeout]
        public JsonResult UnAssignedEmployee(int LocationId, string Date, int flag)
        {
            HRDataEntities db = new HRDataEntities();
            var emplist1 = db.Sp_GetAttendanceLList(LocationId, Convert.ToDateTime(Date, culture), flag).Select(x => x.EmpId).ToList();
            var result = from s in db.tbl_UserDetail.Select(x => new { x.EmpId, x.EmpName, x.InJob })
                         orderby s.EmpName
                         where s.InJob == 1 && emplist1.Contains(s.EmpId)
                         select s;
            return Json(result, JsonRequestBehavior.AllowGet);
        }
        #endregion
        [SessionTimeout]
        public ActionResult MapUnassignEmployee(ModelLanding obj)
        {
            AdminRepository AdminRepository = new AdminRepository();
            string result = AdminRepository.InsertWorkLocationMapping(obj.FromDate, obj.EmpId_U, obj.LocationId, UserEntity.UserID, OfficeEntity.IpAddress);
            using (var db = new HRDataEntities())
            {
                string LocationName = db.tbl_WorkLocationMaster.Where(x => x.LocationId == obj.LocationId).Select(x => x.LocationName).FirstOrDefault();
                var d = db.tbl_UserDetail.Where(x => x.EmpId == obj.EmpId_U).Select(x => x.ReportingManager).FirstOrDefault();
                var d1 = db.tbl_UserDetail.Where(x => x.EmpId == d).FirstOrDefault();

                var ReportingManager = d1.EmpName;
                var RepotManagerMailId = d1.OfficialEmailId;
                var EmpMailId = db.tbl_UserDetail.Where(x => x.EmpId == obj.EmpId_U).Select(x => x.OfficialEmailId).FirstOrDefault();
                var EmpName = db.tbl_UserDetail.Where(x => x.EmpId == obj.EmpId_U).Select(x => x.EmpName).FirstOrDefault();
                MailString.AssginWorkLocation(LocationName, obj.FromDate, EmpName, RepotManagerMailId, EmpMailId);
            }

            return Redirect(Request.UrlReferrer.AbsoluteUri);
        }

        public ActionResult About()
        {
            ViewBag.Message = "Your application description page.";
            PushAndroidNotication objp = new PushAndroidNotication();
            //string TokenId = "esQQX7QdblM:APA91bF3TUBnFFYJ2eBcwN-PryC3O-rjspmNguZ3y4IhKFECxaagPv0z7VWL9q4Cfg3BuycvnfkMa8Y1BNr3T6qP6Nx7n5PglsvrCjIh5wO7IOQkTunHdmprsSLmri_CCCo6EDILPv8P";
            //objp.GetPushNotficationHR(TokenId, "Leave Request 1", "Leave Action", "Leave");
            //objp.GetPushNotficationHR(TokenId, "Leave Request 10", "Leave Action", "Leave");
            //objp.GetPushNotficationHR_Task(TokenId, "Task 1", "L2 Testing", "L2Testing", "2211");
            return View();
        }

        public ActionResult Contact()
        {
            ViewBag.Message = "Your contact page.";

            return View();
        }
        [SessionTimeout]
        public ActionResult NextMonthCalender()
        {
            HRDataEntities db = new HRDataEntities();
            DateTime CurrentDate = DateTime.Now;
            var parameter = new object[] { CurrentDate };
            var List_Data = db.Database.SqlQuery<PeriodMasterE>("Sp_GetPeriodMaster {0}", parameter).FirstOrDefault();

            var parameter1 = new object[] { List_Data.PeriodTo.Value.AddDays(1) };
            var List_Data1 = db.Database.SqlQuery<PeriodMasterE>("Sp_GetPeriodMaster {0}", parameter1).FirstOrDefault();
            ViewBag.CalanderListMonth_Type = "Previous";
            ViewBag.CalMonthName_CalMonthYear = List_Data1.MonthYear;
            ViewBag.CalanderList = db.Sp_GetUserMonthCalender_New(List_Data1.PeriodTo, UserEntity.UserID).ToList();

            return PartialView("_UserCalender");
        }
        [SessionTimeout]
        public ActionResult PrevMonthCalender()
        {
            HRDataEntities db = new HRDataEntities();
            DateTime CurrentDate = DateTime.Now;
            var parameter = new object[] { CurrentDate };
            var List_Data = db.Database.SqlQuery<PeriodMasterE>("Sp_GetPeriodMaster {0}", parameter).FirstOrDefault();
            ViewBag.CalanderListMonth_Type = "Current";
            ViewBag.CalMonthName_CalMonthYear = List_Data.MonthYear;
            ViewBag.CalanderList = db.Sp_GetUserMonthCalender_New(List_Data.PeriodTo, UserEntity.UserID).ToList();
            return PartialView("_UserCalender");
        }
        public ActionResult SiteUnderMaintenance()
        {
            return View();
        }
        public ActionResult NotFound()
        {
            return View();
        }

        [HttpGet]
        public JsonResult GetNotificationList()
        {
            HRDataEntities dbnew = new HRDataEntities();
            var NotificationList = dbnew.Database.SqlQuery<NotificationDataE>("sp_GetNotificationData").ToList();
            return Json(NotificationList, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetTenderCount()
        {
            int? userId = Session["UserID"] != null
                ? Convert.ToInt32(Session["UserID"])
                : (int?)null;

            int active = 0, inactive = 0;

            var efConnStr = ConfigurationManager
                .ConnectionStrings["HRDataEntities"].ConnectionString;

            var sqlConnStr = new EntityConnectionStringBuilder(efConnStr)
                .ProviderConnectionString;

            using (SqlConnection con = new SqlConnection(sqlConnStr))
            {
                using (SqlCommand cmd = new SqlCommand("sp_GetTenderActiveInactiveCount", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@UserId", (object)userId ?? DBNull.Value);

                    con.Open();

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        if (dr.Read())
                        {
                            active = dr["ActiveTenderCount"] != DBNull.Value
                                ? Convert.ToInt32(dr["ActiveTenderCount"])
                                : 0;

                            inactive = dr["InactiveTenderCount"] != DBNull.Value
                                ? Convert.ToInt32(dr["InactiveTenderCount"])
                                : 0;
                        }
                    }
                }
            }

            return Json(new
            {
                ActiveTenderCount = active,
                InactiveTenderCount = inactive
            }, JsonRequestBehavior.AllowGet);
        }


        [HttpGet]
        public JsonResult GetPendingActionCount()
        {
            int userId = Convert.ToInt32(Session["UserID"]);
            int pendingCount = 0;

            var efConnStr = ConfigurationManager
                .ConnectionStrings["HRDataEntities"].ConnectionString;

            var sqlConnStr = new EntityConnectionStringBuilder(efConnStr)
                .ProviderConnectionString;

            using (SqlConnection con = new SqlConnection(sqlConnStr))
            {
                using (SqlCommand cmd = new SqlCommand("sp_GetPendingActionCount", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@UserId", userId);

                    con.Open();

                    var result = cmd.ExecuteScalar();
                    pendingCount = result != null ? Convert.ToInt32(result) : 0;
                }
            }

            return Json(new
            {
                PendingActionCount = pendingCount
            }, JsonRequestBehavior.AllowGet);
        }
    }

}