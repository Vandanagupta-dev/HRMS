using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using HRModel;
using HR.DataBase;
using HR.DBService;
using HR.SharedService;
using System.Web.Security;
using HRModel.ProfileInfo;
using HRModel.Admin;
using System.Web.Routing;
using HR.CalibreWebSol.Models;
using HR.DBService.Repositories;
using System.Globalization;

namespace HR.CalibreWebSol.Controllers
{
    [SessionTimeout]
    public class PersonalInfoController : ApplicationController<UserDetail_Entity, Role>
    {
        // GET: PersonalInfo
        IFormatProvider culture = new CultureInfo("en-GB", true);
        CommonRepository CommonRepository = new CommonRepository();        
       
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
        #region AddUserByAdmin
        public ActionResult AddUser(AddUserModel obj, string Seahrch)
        {
            //if (!PageNotAccess())
            //{
            //    return RedirectToAction("PageNotFound", "Common");
            //}
            obj.JobStatus = obj.JobStatus == null ? 1 : obj.JobStatus;
            HR.DBService.Repositories.UserInfoRepository UInfo = new DBService.Repositories.UserInfoRepository();
            if (obj.Search == "Search")
            {
                obj.UserLists = UInfo.GetUserListForAdmin(obj);
            }
            ViewBag.CompanyId1 = new SelectList(UInfo.GetcompanyListDrp().ToList(), "Value", "Text").ToList();
            ViewBag.CompanyId11 = new SelectList(UInfo.GetcompanyListDrp().ToList(), "Value", "Text").ToList();
            if (obj.Search == null)
                obj.employeeStatus = 1;
            obj.employeeStatus = obj.employeeStatus == 2 ? 0 : obj.employeeStatus;
            using (var db = new HRDataEntities())
            {
                ViewBag.UserIdSearch = new SelectList(db.tbl_UserDetail.Where(x => x.InJob == obj.employeeStatus), "EmpId", "EmpName", obj.UserIdSearch).OrderBy(x => x.Text).ToList();
                ViewBag.Department = new SelectList(db.tbl_DepartmentMaster.Where(x => x.Isactive == 1), "DepartmentId", "DepartmentName").ToList();
                ViewBag.Designation = new SelectList(db.tbl_DesignationMaster.Where(x => x.Isactive == 1), "DesignationId", "Designation").ToList();
                ViewBag.WorkLocation = new SelectList(db.tbl_WorkLocationMaster.Where(x => x.IsActive == 1), "LocationId", "LocationName").ToList();
                ViewBag.ReportingManager = new SelectList(db.tbl_UserDetail.Where(x => x.IsActive == 1), "EmpId", "EmpName").ToList();
                ViewBag.UserType = new SelectList(db.tbl_LoginUesrType.Where(x => x.IsActive == 1), "LTId", "UserType").ToList();

            }

            ViewBag.Gender = new SelectList(SharedDropDown.GetGender().ToList(), "Value", "Text").ToList();
            ViewBag.Title = new SelectList(SharedDropDown.GetTitle().ToList(), "Value", "Text", obj.Title).ToList();
            ViewBag.Title1 = new SelectList(SharedDropDown.GetTitle().ToList(), "Value", "Text", obj.Title1).ToList();
            ViewBag.Title11 = new SelectList(SharedDropDown.GetTitle().ToList(), "Value", "Text", obj.Title11).ToList();
            ViewBag.MaritalStatus = new SelectList(SharedDropDown.GetMaritalStatus().ToList(), "Value", "Text", obj.MaritalStatus).ToList();
            ViewBag.Experience = new SelectList(SharedDropDown.GetYESNO().ToList(), "Value", "Text", obj.Experience).ToList();
            ViewBag.JobStatus = new SelectList(SharedDropDown.GetJobStatus().ToList(), "Value", "Text", obj.JobStatus).ToList();

            return View(obj);

        }
        [HttpPost]
        public ActionResult AddUser(AddUserModel obj, string AddType, int? ab, HttpPostedFileBase fileUpload)
        {
            string Designation = "";
            using (var db = new HRDataEntities())
            {
                Designation = db.tbl_DesignationMaster.Where(x => x.DesignationId == obj.P_Designation).Select(x => x.Designation).FirstOrDefault();
            }
            string Pass = RandomCreation.Password();
            string LoginId = RandomCreation.UserId(6);
            string UniquePin = RandomCreation.UserId(5);
            HR.DBService.Repositories.UserInfoRepository UInfo = new DBService.Repositories.UserInfoRepository();
            if (AddType == "Partial")
            {
                int Id = UInfo.AddUserDetail(obj, AddType, Convert.ToInt32(UserEntity.UserID), OfficeEntity.IpAddress, Pass, LoginId, UniquePin);
                if (obj.SendMailP == "SendMailP")
                {
                    string ReportingTime = null;
                    string DateOfJoing = Convert.ToDateTime(obj.P_DOJ, culture).ToString("dd/MM/yyyy");
                    string ReportingManager = null;
                    string WorkLocation = null;
                    MailString.PartialAddUserMailString(obj.P_Emial, obj.P_Name, LoginId, Pass, ReportingTime, ReportingManager, DateOfJoing, WorkLocation, UniquePin, Designation);
                }
                if (obj.SendMailP1 == "SendMailP1")
                {

                }

                TempData["Msg"] = "User Created Successfully";
            }
            else if (AddType == "Full")
            {
                if (fileUpload != null)
                {
                    if (fileUpload.ContentLength > 0)
                    {
                        string[] allowedfileextensions = new string[] { ".jpg", ".png", ".jpeg", ".JPG", ".PNG", ".JPEG", ".bmp", ".BMP", ".pdf" };
                        if (!allowedfileextensions.Contains(fileUpload.FileName.Substring(fileUpload.FileName.LastIndexOf('.'))))
                        {
                            TempData["Msg"] = "Selected File Type Not Supported";
                            return Redirect(Request.UrlReferrer.AbsoluteUri);
                        }
                        else
                        {
                            string fileName = UploadFile.UploadAnyDocument(fileUpload, PhysicalFilePath.PathName, PhysicalFilePath.Folder_ProfileImage, "Profile_");
                            if (fileName != null)
                            {
                                obj.UserImage = fileName;
                            }
                            else
                            {
                                TempData["msg2"] = "Error In File Upload";
                                return Redirect(Request.UrlReferrer.AbsoluteUri);
                            }
                        }
                    }
                }
                int Id = UInfo.AddUserDetail(obj, AddType, Convert.ToInt32(UserEntity.UserID), OfficeEntity.IpAddress, Pass, LoginId, UniquePin);

                if (obj.SendMailF == "SendMailF")
                {
                    var MailId = obj.OfficeMailId == null ? obj.ParMailId : obj.OfficeMailId;
                    string DateOfJoing = Convert.ToDateTime(obj.DOJ).ToString("dd/MM/yyyy");

                    MailString.PartialAddUserMailString(MailId, obj.EmpName, LoginId, Pass, null, null, DateOfJoing, null, UniquePin, Designation);
                }
                if (obj.SendMailF1 == "SendMailF1")
                {
                    //var MailId = obj.OfficeMailId == null ? obj.ParMailId : obj.OfficeMailId;
                    //string DateOfJoing = Convert.ToDateTime(obj.DOJ).ToString("dd/MM/yyyy");

                    //MailString.PartialAddUserMailString(MailId, obj.EmpName, LoginId, Pass, null, null, DateOfJoing, null, UniquePin, Designation);
                }

                TempData["Msg"] = "User Created Successfully";
            }

            return Redirect(Request.UrlReferrer.AbsoluteUri);
        }

        public ActionResult UpdateUser(AddUserModel obj, HttpPostedFileBase fileUpload)
        {

            if (obj.EmpIdUpdate != 0)
            {
                if (fileUpload != null)
                {
                    if (fileUpload.ContentLength > 0)
                    {
                        string[] allowedfileextensions = new string[] { ".jpg", ".png", ".jpeg", ".JPG", ".PNG", ".JPEG", ".bmp", ".BMP", ".pdf" };
                        if (!allowedfileextensions.Contains(fileUpload.FileName.Substring(fileUpload.FileName.LastIndexOf('.'))))
                        {
                            TempData["Msg"] = "Selected File Type Not Supported";
                            return Redirect(Request.UrlReferrer.AbsoluteUri);
                        }
                        else
                        {
                            string fileName = UploadFile.UploadAnyDocument(fileUpload, PhysicalFilePath.PathName, PhysicalFilePath.Folder_ProfileImage, "Profile_");
                            if (fileName != null)
                            {
                                obj.UserImage = fileName;
                            }
                            else
                            {
                                TempData["msg2"] = "Error In File Upload";
                                return Redirect(Request.UrlReferrer.AbsoluteUri);
                            }
                        }
                    }
                }
                HR.DBService.Repositories.UserInfoRepository UInfo = new DBService.Repositories.UserInfoRepository();
                int Id = UInfo.UpdateUserDetail(obj, Convert.ToInt32(UserEntity.UserID), OfficeEntity.IpAddress);
                TempData["Msg"] = CommonMessage.Update;
            }
            else
            {
                TempData["Msg"] = CommonMessage.Catchmsg;
            }

            return Redirect(Request.UrlReferrer.AbsoluteUri);
        }
        public JsonResult StatusChangeEmployee(int Id)
        {
            string Status = "no";
            HR.DBService.Repositories.UserInfoRepository UInfo = new DBService.Repositories.UserInfoRepository();
            int Ids = UInfo.StatusChangeEmployee(Id, Convert.ToInt32(UserEntity.UserID), OfficeEntity.IpAddress);

            Status = "ok";
            return Json(Status, JsonRequestBehavior.AllowGet);
        }

        public JsonResult StatusChangeRoll(int Id)
        {
            string Status = "no";
            HR.DBService.Repositories.UserInfoRepository UInfo = new DBService.Repositories.UserInfoRepository();
            int Ids = UInfo.StatusChangeRoll(Id, Convert.ToInt32(UserEntity.UserID), OfficeEntity.IpAddress);
            Status = "ok";
            return Json(Status, JsonRequestBehavior.AllowGet);
        }

        public ActionResult UpdateJobResignStatus(int? EmpIdUpdate, string ResignationDate, string RelievingDate, string RelievingDateasperletter, int? RelievingLetterIssued, int? ExprienceLetterIssued)
        {
            HR.DBService.Repositories.UserInfoRepository UInfo = new DBService.Repositories.UserInfoRepository();
            int Ids = UInfo.UpdateJobResignStatus(Convert.ToInt32(UserEntity.UserID), OfficeEntity.IpAddress, EmpIdUpdate, ResignationDate, RelievingDate, RelievingDateasperletter, RelievingLetterIssued, ExprienceLetterIssued);
            return RedirectToAction("AddUser");
        }
        public JsonResult GetEmployeeStatus(int EMpId)
        {
            EMpId = EMpId == 2 ? 0 : EMpId;
            HRDataEntities ctx = new HRDataEntities();
            var active = from s in ctx.tbl_UserDetail
                         orderby (s.EmpName)
                         where s.InJob == EMpId
                         select s;
            return Json(new SelectList(active.ToArray(), "EmpId", "EmpName"), JsonRequestBehavior.AllowGet);
        }
        #endregion
        #region Get the list of employee for view profile
        public ActionResult UserListProfile(EmpProfileModel obj)
        {
            ModelState.Clear();
            using (var db = new HRDataEntities())
            {
                int?[] arrId = { 1, 2 };

                ViewBag.userType = new SelectList(db.tbl_LoginUesrType.Where(x => arrId.Contains(x.LTId)).OrderBy(x => x.LTId), "LTId", "UserType", obj.userType).ToList();
                ViewBag.Status = new SelectList(SharedDropDown.GetUserStatusNew(), "Value", "Text", obj.Status).ToList();

            }
            HR.DBService.Repositories.UserInfoRepository UInfo = new DBService.Repositories.UserInfoRepository();

            if (obj.Search != null)
            {
                int Status = 0;
                Status = obj.Status == 1 ? 1 : obj.Status == 2 ? 0 : -1;
                obj.EMpProfileLists = UInfo.GetEmpListtoAdmin(obj.userType, Status, obj.EmpId, obj.RestrictCommunication);
                using (var db = new HRDataEntities())
                {
                    ViewBag.EmpId = new SelectList(db.tbl_UserDetail.Where(x => x.UserType == obj.userType && (Status == -1 || x.InJob == Status)).OrderBy(x => x.EmpName), "EmpId", "EmpName").ToList();
                }

            }
            else
            {
                using (var db = new HRDataEntities())
                {
                    obj.userType = 1;
                    obj.Status = 1;
                    ViewBag.EmpId = new SelectList(db.tbl_UserDetail.Where(x => x.UserType == 1 && x.InJob == 1).OrderBy(x => x.EmpName), "EmpId", "EmpName").ToList();

                }
            }
            ViewBag.RestrictCommunication = new SelectList(SharedDropDown.GetYESNO2().ToList(), "Value", "Text", obj.RestrictCommunication).ToList();

            ModelState.Clear();
            return View(obj);
        }
        public JsonResult GetEMpListbyUserType(int userType, int status)
        {
            List<SelectListItem> EMpList = new List<SelectListItem>();
            HRDataEntities ctx = new HRDataEntities();
            if (status == -1)
            {
                var rs = ctx.tbl_UserDetail.Where(x => x.UserType == userType).OrderBy(x => x.EmpName).ToList();
                if (rs != null && rs.Count > 0)
                {
                    SelectListItem t = new SelectListItem();
                    t.Value = "0";
                    t.Text = "--All--";
                    EMpList.Add(t);
                    foreach (var s in rs)
                    {
                        SelectListItem t1 = new SelectListItem
                        {
                            Value = s.EmpId.ToString(),
                            Text = s.EmpName,
                        };
                        EMpList.Add(t1);
                    }

                }


            }
            else if (status == 2)
            {
                var rs = ctx.tbl_UserDetail.Where(x => x.UserType == userType && x.InJob == 0).OrderBy(x => x.EmpName).ToList();
                if (rs != null && rs.Count > 0)
                {
                    SelectListItem t = new SelectListItem();
                    t.Value = "0";
                    t.Text = "--All--";
                    EMpList.Add(t);
                    foreach (var s in rs)
                    {
                        SelectListItem t1 = new SelectListItem
                        {
                            Value = s.EmpId.ToString(),
                            Text = s.EmpName,
                        };
                        EMpList.Add(t1);
                    }

                }


            }
            else
            {
                var rs = ctx.tbl_UserDetail.Where(x => x.UserType == userType && x.InJob == 1).OrderBy(x => x.EmpName).ToList();
                if (rs != null && rs.Count > 0)
                {
                    SelectListItem t = new SelectListItem();
                    t.Value = "0";
                    t.Text = "--All--";
                    EMpList.Add(t);
                    foreach (var s in rs)
                    {
                        SelectListItem t1 = new SelectListItem
                        {
                            Value = s.EmpId.ToString(),
                            Text = s.EmpName,
                        };
                        EMpList.Add(t1);
                    }
                    //EMpList = (from s in rs
                    //           select new SelectListItem
                    //           {
                    //               Value = s.EmpId.ToString(),
                    //               Text = s.EmpName,
                    //           }).ToList();
                }

            }


            if (EMpList != null && EMpList.Count > 0)
            {

            }
            else
            {
                SelectListItem t = new SelectListItem();
                t.Value = "0";
                t.Text = "--Select--";
                EMpList.Add(t);

            }


            return Json(EMpList, JsonRequestBehavior.AllowGet);
        }
        public ActionResult updateRestrictCommunicaion(int empID, int RestrictStatus)
        {
            int typeRestrict = 0;
            HRDataEntities db = new HRDataEntities();

            if (RestrictStatus == 0)
            {
                typeRestrict = 1;
            }
            else
            {
                typeRestrict = 0;
            }
            var updaterestrict = db.tbl_UserDetail.Where(x => x.EmpId == empID).FirstOrDefault();
            updaterestrict.RestrictCommunication = typeRestrict;
            db.SaveChanges();
            TempData["Msg"] = "Update Successfully.";
            return Redirect(Request.UrlReferrer.AbsoluteUri);
        }
        #endregion
        #region User Profile
        public ActionResult UserProfile(ProfileModel obj)
        {

            HR.DBService.Repositories.UserInfoRepository LoginR = new DBService.Repositories.UserInfoRepository();
            obj = LoginR.GetUserCompleteData(obj.EmpId);
            ViewBag.Title = new SelectList(SharedDropDown.GetTitle().ToList(), "Value", "Text", obj.Title).ToList();
            ViewBag.MaritalStatus = new SelectList(SharedDropDown.GetMaritalStatus().ToList(), "Value", "Text", obj.MaritalStatus).ToList();
            ViewBag.Gender = new SelectList(SharedDropDown.GetGender().ToList(), "Value", "Text", obj.Gender).ToList();
            using (var db = new HRDataEntities())
            {

                ViewBag.Department = new SelectList(db.tbl_DepartmentMaster.Where(x => x.Isactive == 1), "DepartmentId", "DepartmentName", obj.Department).ToList();
                ViewBag.Designation = new SelectList(db.tbl_DesignationMaster.Where(x => x.Isactive == 1 && x.DepartmentId == obj.Department), "DesignationId", "Designation", obj.Designation).ToList();
            }
            ViewBag.Experience = new SelectList(SharedDropDown.GetYESNO().ToList(), "Value", "Text", obj.Experience).ToList();
            return View(obj);
        }
        [HttpPost]
        public ActionResult UserProfile(ProfileModel obj, HttpPostedFileBase ProfilePhoto)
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
                        return Redirect(Request.UrlReferrer.AbsoluteUri);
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
                            return Redirect(Request.UrlReferrer.AbsoluteUri);
                        }
                    }
                }
                else
                {
                    TempData["Msg"] = "Error In File Upload.";
                    return Redirect(Request.UrlReferrer.AbsoluteUri);
                }
            }
            if (obj.ProfilePic != null)
            {
                LoginR.UpdateProfilePics(obj.EmpId);
            }
            int id = LoginR.UpdateUserProfileAdmin(obj, EmpId, OfficeEntity.IpAddress);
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
            return Redirect(Request.UrlReferrer.AbsoluteUri);

        }
        #endregion
        #region ChangePassword
        public ActionResult ChangePassword(string CheckPass)
        {
            ViewBag.MessageForIPAddress = "For security purposes, Your IP address " + ControllerContext.HttpContext.Request.UserHostAddress + " and access date & time " + DateTime.Now.Day.ToString() + " " + getMonthName(DateTime.Now.Month) + " " + DateTime.Now.Year + " at " + DateTime.Now.ToString("T") + " IST " + " have been logged.";
            if (Convert.ToString(Session["PasswordChanged"]) == "1")
            {
                Session["PasswordChanged"] = 0;
                AbandonSession();
                return RedirectToAction("Index", "Home");
            }
            else
            {
                Session["PasswordChanged"] = 0;
                return View();
            }

        }

        [HttpPost]
        public ActionResult ChangePassword(ChangePassword obj)
        {
            //int I = 0;
            var PassE = RandomCreation.Encrypt(obj.OldPassword);

            string email = UserEntity.OfficialEmailId != null ? UserEntity.OfficialEmailId : UserEntity.PersonalEmailId;
            if (obj.OldPassword != null && obj.ConfirmPassword != null)
            {
                var C_PassE = RandomCreation.Encrypt(obj.ConfirmPassword);
                var OldPassE = RandomCreation.Encrypt(obj.OldPassword);
                HR.DBService.Repositories.UserInfoRepository LoginR = new DBService.Repositories.UserInfoRepository();

                int id = LoginR.ChangePassword(Convert.ToInt32(UserEntity.UserID), C_PassE, OldPassE, OfficeEntity.IpAddress);
                if (id == 1)
                {                    
                    DateTime CurrentDateTime = DateTime.Now;
                    string CurrentDate = CurrentDateTime.ToString("dd-MM-yyyy").Replace(".", "-").Replace("/", "-");
                    string CurrentTime = CurrentDateTime.ToString("hh:mm:ss tt");
                    string IpAddress = ControllerContext.HttpContext.Request.UserHostAddress;

                    MailString.ChangePasswordMail(UserEntity.UserName, email, CurrentDate, CurrentTime, IpAddress);
                    Session["PasswordChanged"] = 1;
                    Redirect(Request.UrlReferrer.AbsoluteUri);
                }
                else
                {
                    TempData["msg"] = "Please enter correct old password.";
                }

            }
            else
            {
                TempData["msg"] = "Please enter correct data.";
            }

            ModelState.Clear();
            return View(obj);
        }
        private string getMonthName(int Month)
        {
            if (Month == 1)
                return "January";
            else if (Month == 2)
                return "Febuary";
            else if (Month == 3)
                return "Mar";
            else if (Month == 4)
                return "April";
            else if (Month == 5)
                return "May";
            else if (Month == 6)
                return "June";
            else if (Month == 7)
                return "July";
            else if (Month == 8)
                return "August";
            else if (Month == 9)
                return "September";
            else if (Month == 10)
                return "October";
            else if (Month == 11)
                return "November";
            else if (Month == 12)
                return "December";
            else
                return "";
        }
        #endregion
        #region Profile
        public ActionResult MyProfile()
        {
            ProfileModel obj = new ProfileModel();
            HR.DBService.Repositories.UserInfoRepository LoginR = new DBService.Repositories.UserInfoRepository();
            obj = LoginR.GetUserCompleteData(Convert.ToInt32(UserEntity.UserID));
            ViewBag.Title = new SelectList(SharedDropDown.GetTitle().ToList(), "Value", "Text", obj.Title).ToList();
            ViewBag.MaritalStatus = new SelectList(SharedDropDown.GetMaritalStatus().ToList(), "Value", "Text", obj.MaritalStatus).ToList();
            ViewBag.Gender = new SelectList(SharedDropDown.GetGender().ToList(), "Value", "Text", obj.Gender).ToList();
            using (var db = new HRDataEntities())
            {

                ViewBag.Department = new SelectList(db.tbl_DepartmentMaster.Where(x => x.Isactive == 1), "DepartmentId", "DepartmentName", obj.Department).ToList();
                ViewBag.Designation = new SelectList(db.tbl_DesignationMaster.Where(x => x.Isactive == 1 && x.DepartmentId == obj.Department), "DesignationId", "Designation", obj.Designation).ToList();
            }
            ViewBag.Experience = new SelectList(SharedDropDown.GetYESNO().ToList(), "Value", "Text", obj.Experience).ToList();
            return View(obj);
        }
        [HttpPost]
        public ActionResult MyProfile(ProfileModel obj, HttpPostedFileBase ProfilePhoto)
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
                        return Redirect(Request.UrlReferrer.AbsoluteUri);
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
                            return Redirect(Request.UrlReferrer.AbsoluteUri);
                        }
                    }
                }
                else
                {
                    TempData["Msg"] = "Error In File Upload.";
                    return Redirect(Request.UrlReferrer.AbsoluteUri);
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
            return Redirect(Request.UrlReferrer.AbsoluteUri);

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
                        return Redirect(Request.UrlReferrer.AbsoluteUri);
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
                            return Redirect(Request.UrlReferrer.AbsoluteUri);
                        }
                    }
                }
                else
                {
                    TempData["Msg"] = "Error In File Upload.";
                    return Redirect(Request.UrlReferrer.AbsoluteUri);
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
            return Redirect(Request.UrlReferrer.AbsoluteUri);

        }
        #endregion
        #region EducationDetail
        public ActionResult EducationDetail()

        {
            EducationModel obj = new EducationModel();
            using (var db = new HRDataEntities())
            {
                ViewBag.EducationType = new SelectList(db.tbl_EducationTypeMaster.Where(x => x.Status == 1), "ETId", "EducationType").ToList();
                ViewBag.Qualification = new SelectList(db.tbl_QualificationMaster.Where(x => x.Status == 5), "QId", "Qualification").ToList();
            }
            HR.DBService.Repositories.UserInfoRepository UInfo = new DBService.Repositories.UserInfoRepository();
            obj.EducationList = UInfo.GetUserEducationDetail(Convert.ToInt32(UserEntity.UserID));

            return View(obj);
        }

        public JsonResult GetQualification(int EId)
        {
            HR.DBService.Repositories.UserInfoRepository UInfo = new DBService.Repositories.UserInfoRepository();
            var Result = UInfo.GetQulaficationList(EId).Select(x => new { x.QId, x.Qualification }).ToList();

            return Json(Result, JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ActionResult EducationDetail(EducationModel obj, HttpPostedFileBase EduFile)
        {
            HR.DBService.Repositories.UserInfoRepository UInfo = new DBService.Repositories.UserInfoRepository();
            int UserId = Convert.ToInt32(UserEntity.UserID);
            if (obj.UpdateEduId == 0)
            {
                var Check1 = UInfo.CheckUserEducationData(obj.PassingYear, UserId);
                if (Check1 != null)
                {
                    TempData["Msg"] = "Passing Year Record Already Exist";
                    return Redirect(Request.UrlReferrer.AbsoluteUri);
                }
                var Check = UInfo.CheckUserEducationData(obj.PassingYear, UserId, obj.EducationType, obj.Qualification, obj.Stream);
                if (Check == null)
                {
                    if (EduFile != null)
                    {
                        if (EduFile.ContentLength > 0)
                        {
                            string[] allowedfileextensions = new string[] { ".jpg", ".png", ".jpeg", ".JPG", ".PNG", ".JPEG", ".bmp", ".BMP", ".pdf" };
                            if (!allowedfileextensions.Contains(EduFile.FileName.Substring(EduFile.FileName.LastIndexOf('.'))))
                            {
                                TempData["Msg"] = "Selected File Type Not Supported";
                                return Redirect(Request.UrlReferrer.AbsoluteUri);
                            }
                            else
                            {
                                string fileName = UploadFile.UploadAnyDocument(EduFile, PhysicalFilePath.PathName, PhysicalFilePath.Folder_PD, "Education_");
                                if (fileName != null)
                                {
                                    obj.Document = fileName;
                                }
                                else
                                {
                                    TempData["Msg"] = "Error In File Upload";
                                    return Redirect(Request.UrlReferrer.AbsoluteUri);
                                }
                            }
                        }
                    }

                    //if (obj.EducationType == 1 && obj.Document != null) // Secondary
                    //{
                    //    int Id = UInfo.UpdateUserEducationDocument(6, UserId);
                    //}
                    //if (obj.EducationType == 2 && obj.Document != null) //Hiegher Secondary
                    //{
                    //    int Id = UInfo.UpdateUserEducationDocument(7, UserId);
                    //}
                    //if (obj.EducationType == 3 && obj.Document != null) // Graduate
                    //{
                    //    int Id = UInfo.UpdateUserEducationDocument(8, UserId);
                    //}
                    //if (obj.EducationType == 4 && obj.Document != null) //Post greduate
                    //{
                    //    int Id = UInfo.UpdateUserEducationDocument(9, UserId);
                    //}

                    int Ids = UInfo.InsertEducationData(obj, UserId, OfficeEntity.IpAddress);
                    TempData["Msg"] = CommonMessage.Save;
                }
                else
                    TempData["Msg"] = CommonMessage.AlredyExist;
            }
            else if (obj.UpdateEduId > 0)
            {
                var Chk = UInfo.CheckUserEducationData(obj.PassingYear, UserId, obj.UpdateEduId);
                if (Chk == null)
                {
                    int Ids = UInfo.UpdateEducationData(obj, UserId, OfficeEntity.IpAddress);
                    TempData["Msg"] = "Education Detail Updated Successfully";
                }
                else
                {
                    TempData["Msg"] = "Passing Year Record Already Exist";
                    return Redirect(Request.UrlReferrer.AbsoluteUri);
                }
            }

            return Redirect(Request.UrlReferrer.AbsoluteUri);

        }

        public ActionResult UploadEduDoc(EducationModel obj, HttpPostedFileBase EduFile)
        {
            if (EduFile != null)
            {
                if (EduFile.ContentLength > 0)
                {
                    string[] allowedfileextensions = new string[] { ".jpg", ".png", ".jpeg", ".JPG", ".PNG", ".JPEG", ".bmp", ".BMP", ".pdf" };
                    if (!allowedfileextensions.Contains(EduFile.FileName.Substring(EduFile.FileName.LastIndexOf('.'))))
                    {
                        TempData["Msg"] = "Selected File Type Not Supported";
                        return RedirectToAction("EducationDetail", "PersonalInfo");
                    }
                    else
                    {
                        string fileName = UploadFile.UploadAnyDocument(EduFile, PhysicalFilePath.PathName, PhysicalFilePath.Folder_PD, "Education_");
                        if (fileName != null)
                        {
                            obj.Document = fileName;
                        }
                        else
                        {
                            TempData["Msg"] = "Error In File Upload";
                            return RedirectToAction("EducationDetail", "PersonalInfo");
                        }
                    }
                }
            }

            if (!string.IsNullOrEmpty(obj.Document))
            {
                HR.DBService.Repositories.UserInfoRepository UInfo = new DBService.Repositories.UserInfoRepository();
                int Id = UInfo.UpdateEducationDocument(obj, Convert.ToInt32(UserEntity.UserID), OfficeEntity.IpAddress);
                if (Id == 1)
                    TempData["Msg"] = "File Uploaded Successfully";
                else
                    TempData["Msg"] = "Error In File Upload";
            }
            else
            {
                TempData["Msg"] = "Please Select File for Upload";
                return RedirectToAction("EducationDetail", "PersonalInfo");
            }

            return RedirectToAction("EducationDetail");
        }
        #endregion
        #region User FamilyDetail
        [HttpGet]
        public ActionResult FamilyDetail(FamilyDetail obj)
        {
            int EmployeeId = Convert.ToInt32(Session["UserID"]);
            HR.DBService.Repositories.UserInfoRepository UInfo = new DBService.Repositories.UserInfoRepository();
            obj.FamilyDetailList = UInfo.GetUserFamilyDetail(EmployeeId);
            ViewBag.FamilyDDId = new SelectList(SharedDropDown.GetFamilyDD(), "Value", "Text", obj.FamilyDDId).ToList();
            return View(obj);
        }
        [HttpPost]
        public ActionResult FamilyDetail(FamilyDetail obj, string abc)
        {
            int EmployeeId = Convert.ToInt32(Session["UserID"]);
            ViewBag.FamilyDDId = new SelectList(SharedDropDown.GetFamilyDD(), "Value", "Text", obj.FamilyDDId).ToList();
            string Family = SharedDropDown.GetFamilyDD().Where(x => x.Value == obj.FamilyDDId.ToString()).Select(x => x.Text).FirstOrDefault();
            HR.DBService.Repositories.UserInfoRepository UInfo = new DBService.Repositories.UserInfoRepository();
            if (obj.FamilyDDId == 1)
            {
                var Chack = UInfo.CheckUserFamilyData("Father", EmployeeId, 0);
                if (Chack != null)
                {
                    TempData["Msg"] = "Father Name Already Exist";
                    return Redirect(Request.UrlReferrer.AbsoluteUri);
                }
            }
            else if (obj.FamilyDDId == 2)
            {
                var Chack = UInfo.CheckUserFamilyData("Mother", EmployeeId, 0);
                if (Chack != null)
                {
                    TempData["Msg"] = "Mother Name Already Exist";
                    return Redirect(Request.UrlReferrer.AbsoluteUri);
                }
            }
            else if (obj.FamilyDDId == 3)
            {
                var Chack = UInfo.CheckUserFamilyData("Husband", EmployeeId, 0);
                if (Chack != null)
                {
                    TempData["Msg"] = "Husband Name Already Exist";
                    return Redirect(Request.UrlReferrer.AbsoluteUri);
                }
            }
            else if (obj.FamilyDDId == 4)
            {
                var Chack = UInfo.CheckUserFamilyData("Wife", EmployeeId, 0);
                if (Chack != null)
                {
                    TempData["Msg"] = "Wife Name Already Exist";
                    return Redirect(Request.UrlReferrer.AbsoluteUri);
                }
            }
            obj.EmpId = EmployeeId;

            int Id = UInfo.insertUserFamilyData(obj, Family, EmployeeId, OfficeEntity.IpAddress);

            TempData["Msg"] = "Saved Successfully";


            return Redirect(Request.UrlReferrer.AbsoluteUri);
        }
        #endregion
        #region User Family Detail By Admin
        [HttpGet]
        public ActionResult UserFamilyDetail(FamilyDetail obj)
        {
            using (var db = new HRDataEntities())
            {
                int?[] arrId = { 1, 2 };
                ViewBag.EmpId = new SelectList(db.tbl_UserDetail.Where(x => x.IsActive == 1 && arrId.Contains(x.UserType)).OrderBy(x => x.EmpName), "EmpId", "EmpName", obj.EmpId).ToList();
                ViewBag.UEmpId = new SelectList(db.tbl_UserDetail.Where(x => x.IsActive == 1 && arrId.Contains(x.UserType)).OrderBy(x => x.EmpName), "EmpId", "EmpName", obj.EmpId).ToList();
            }
            ViewBag.FamilyDDId = new SelectList(SharedDropDown.GetFamilyDD(), "Value", "Text", obj.FamilyDDId).ToList();
            if (obj.Search != null)
            {

                HR.DBService.Repositories.UserInfoRepository UInfo = new DBService.Repositories.UserInfoRepository();
                obj.FamilyDetailList = UInfo.GetUserFamilyDetail(obj.EmpId);

            }
            return View(obj);
        }
        [HttpPost]
        public ActionResult UserFamilyDetail(FamilyDetail obj, string abc)
        {
            ViewBag.FamilyDDId = new SelectList(SharedDropDown.GetFamilyDD(), "Value", "Text", obj.FamilyDDId).ToList();
            string Family = SharedDropDown.GetFamilyDD().Where(x => x.Value == obj.FamilyDDId.ToString()).Select(x => x.Text).FirstOrDefault();
            HR.DBService.Repositories.UserInfoRepository UInfo = new DBService.Repositories.UserInfoRepository();
            if (obj.FamilyDDId == 1)
            {
                var Chack = UInfo.CheckUserFamilyData("Father", obj.UEmpId, obj.FamilyId);
                if (Chack != null)
                {
                    TempData["Msg"] = "Father Name Already Exist";
                    return Redirect(Request.UrlReferrer.AbsoluteUri);
                }
            }
            else if (obj.FamilyDDId == 2)
            {
                var Chack = UInfo.CheckUserFamilyData("Mother", obj.UEmpId, obj.FamilyId);
                if (Chack != null)
                {
                    TempData["Msg"] = "Mother Name Already Exist";
                    return Redirect(Request.UrlReferrer.AbsoluteUri);
                }
            }
            else if (obj.FamilyDDId == 3)
            {
                var Chack = UInfo.CheckUserFamilyData("Husband", obj.UEmpId, obj.FamilyId);
                if (Chack != null)
                {
                    TempData["Msg"] = "Husband Name Already Exist";
                    return Redirect(Request.UrlReferrer.AbsoluteUri);
                }
            }
            else if (obj.FamilyDDId == 4)
            {
                var Chack = UInfo.CheckUserFamilyData("Wife", obj.UEmpId, obj.FamilyId);
                if (Chack != null)
                {
                    TempData["Msg"] = "Wife Name Already Exist";
                    return Redirect(Request.UrlReferrer.AbsoluteUri);
                }
            }
            obj.EmpId = obj.UEmpId;
            if (obj.FamilyId == 0)
            {
                int Id = UInfo.insertUserFamilyData(obj, Family, Convert.ToInt32(UserEntity.UserID), OfficeEntity.IpAddress);
            }
            else
            {
                int Id = UInfo.UpdateUserFamilyData(obj, Family, Convert.ToInt32(UserEntity.UserID), OfficeEntity.IpAddress);
            }            
            TempData["Msg"] = "Saved Suucessfully";
            return Redirect(Request.UrlReferrer.AbsoluteUri);
        }
        #endregion
        #region EmploymentServiceDetail
        public ActionResult EmploymentServiceDetail(EmploymentServiceModel obj)
        {

            HR.DBService.Repositories.UserInfoRepository UInfo = new DBService.Repositories.UserInfoRepository();
            obj.EmploymentList = UInfo.GetEmploymentServiceDetail(Convert.ToInt32(UserEntity.UserID));
            ModelState.Clear();
            return View(obj);
        }
        [HttpPost]
        public ActionResult EmploymentServiceDetail(EmploymentServiceModel obj, HttpPostedFileBase OfferLater, HttpPostedFileBase ExprienceLatter, HttpPostedFileBase SalarySlip, HttpPostedFileBase ReleavingLatter)
        {
            var AV = Request.Files.Count;
            string[] allowedfileextensions = new string[] { ".jpg", ".png", ".jpeg", ".JPG", ".PNG", ".JPEG", ".bmp", ".BMP", ".pdf", ".doc", ".docx" };
            if (OfferLater != null)
            {
                if (OfferLater.ContentLength > 0)
                {

                    if (!allowedfileextensions.Contains(OfferLater.FileName.Substring(OfferLater.FileName.LastIndexOf('.'))))
                    {
                        TempData["Msg"] = "Selected File Type Not Supported";
                        return Redirect(Request.UrlReferrer.AbsoluteUri);
                    }
                    else
                    {
                        string fileName = UploadFile.UploadAnyDocument(OfferLater, PhysicalFilePath.PathName, PhysicalFilePath.Folder_PD, "ES_");
                        if (fileName != null)
                        {
                            obj.OfferLater = fileName;
                        }
                        else
                        {
                            TempData["msg2"] = "Error In File Upload";
                            return Redirect(Request.UrlReferrer.AbsoluteUri);
                        }
                    }
                }
                else
                {
                    TempData["Msg"] = "Error In File Upload";
                    return Redirect(Request.UrlReferrer.AbsoluteUri);
                }
            }
            if (ExprienceLatter != null)
            {
                //string[] allowedfileextensions = new string[] { ".jpg", ".png", ".jpeg", ".JPG", ".PNG", ".JPEG", ".bmp", ".BMP", ".pdf" };
                if (!allowedfileextensions.Contains(ExprienceLatter.FileName.Substring(ExprienceLatter.FileName.LastIndexOf('.'))))
                {
                    TempData["Msg"] = "Selected File Type Not Supported";
                    return Redirect(Request.UrlReferrer.AbsoluteUri);
                }
                else
                {
                    string fileName = UploadFile.UploadAnyDocument(ExprienceLatter, PhysicalFilePath.PathName, PhysicalFilePath.Folder_PD, "ES_");
                    if (fileName != null)
                    {
                        obj.ExprienceLatter = fileName;
                    }
                    else
                    {
                        TempData["msg2"] = "Error In File Upload";
                        return Redirect(Request.UrlReferrer.AbsoluteUri);
                    }
                }
            }
            if (SalarySlip != null)
            {
                //string[] allowedfileextensions = new string[] { ".jpg", ".png", ".jpeg", ".JPG", ".PNG", ".JPEG", ".bmp", ".BMP", ".pdf" };
                if (!allowedfileextensions.Contains(SalarySlip.FileName.Substring(SalarySlip.FileName.LastIndexOf('.'))))
                {
                    TempData["Msg"] = "Selected File Type Not Supported";
                    return Redirect(Request.UrlReferrer.AbsoluteUri);
                }
                else
                {
                    string fileName = UploadFile.UploadAnyDocument(SalarySlip, PhysicalFilePath.PathName, PhysicalFilePath.Folder_PD, "ES_");
                    if (fileName != null)
                    {
                        obj.SalarySlip = fileName;
                    }
                    else
                    {
                        TempData["msg2"] = "Error In File Upload";
                        return Redirect(Request.UrlReferrer.AbsoluteUri);
                    }
                }
            }
            if (ReleavingLatter != null)
            {
                //string[] allowedfileextensions = new string[] { ".jpg", ".png", ".jpeg", ".JPG", ".PNG", ".JPEG", ".bmp", ".BMP", ".pdf" };
                if (!allowedfileextensions.Contains(ReleavingLatter.FileName.Substring(ReleavingLatter.FileName.LastIndexOf('.'))))
                {
                    TempData["Msg"] = "Selected File Type Not Supported";
                    return Redirect(Request.UrlReferrer.AbsoluteUri);
                }
                else
                {
                    string fileName = UploadFile.UploadAnyDocument(ReleavingLatter, PhysicalFilePath.PathName, PhysicalFilePath.Folder_PD, "ES_");
                    if (fileName != null)
                    {
                        obj.ReleavingLatter = fileName;
                    }
                    else
                    {
                        TempData["msg2"] = "Error In File Upload";
                        return Redirect(Request.UrlReferrer.AbsoluteUri);
                    }
                }
            }
            else
            {
                obj.Document = null;
            }
            HR.DBService.Repositories.UserInfoRepository UInfo = new DBService.Repositories.UserInfoRepository();
            if (obj.EmploymentId == 0)
            {

                //obj.EmpId = Convert.ToInt32(UserEntity.UserID);
                int Id = UInfo.InsertEmploymentServiceDetail(obj, Convert.ToInt32(UserEntity.UserID), OfficeEntity.IpAddress);
                TempData["Msg"] = CommonMessage.Save;
            }
            else
            {
                int Id = UInfo.UpdateEmploymentServiceDetail(obj, Convert.ToInt32(UserEntity.UserID), OfficeEntity.IpAddress);
                TempData["Msg"] = CommonMessage.Update;
            }

            return Redirect(Request.UrlReferrer.AbsoluteUri);
        }
        public ActionResult UploadExprienceDoc(EmploymentServiceModel obj, HttpPostedFileBase OfferLetter, HttpPostedFileBase ExperienceLetter, HttpPostedFileBase SalarySlip, HttpPostedFileBase ReleavingLetter)
        {
            string[] allowedfileextensions = new string[] { ".jpg", ".png", ".jpeg", ".JPG", ".PNG", ".JPEG", ".bmp", ".BMP", ".pdf" };
            if (OfferLetter != null)
            {
                if (OfferLetter.ContentLength > 0)
                {

                    if (!allowedfileextensions.Contains(OfferLetter.FileName.Substring(OfferLetter.FileName.LastIndexOf('.'))))
                    {
                        TempData["Msg"] = "Selected File Type Not Supported";
                        return Redirect(Request.UrlReferrer.AbsoluteUri);
                    }
                    else
                    {
                        string fileName = UploadFile.UploadAnyDocument(OfferLetter, PhysicalFilePath.PathName, PhysicalFilePath.Folder_PD, "ES_");
                        if (fileName != null)
                        {
                            obj.OfferLater = fileName;
                        }
                        else
                        {
                            TempData["msg2"] = "Error In File Upload";
                            return Redirect(Request.UrlReferrer.AbsoluteUri);
                        }
                    }
                }
                else
                {
                    TempData["Msg"] = "Error In File Upload";
                    return Redirect(Request.UrlReferrer.AbsoluteUri);
                }
            }
            if (ExperienceLetter != null)
            {
                //string[] allowedfileextensions = new string[] { ".jpg", ".png", ".jpeg", ".JPG", ".PNG", ".JPEG", ".bmp", ".BMP", ".pdf" };
                if (!allowedfileextensions.Contains(ExperienceLetter.FileName.Substring(ExperienceLetter.FileName.LastIndexOf('.'))))
                {
                    TempData["Msg"] = "Selected File Type Not Supported";
                    return Redirect(Request.UrlReferrer.AbsoluteUri);
                }
                else
                {
                    string fileName = UploadFile.UploadAnyDocument(ExperienceLetter, PhysicalFilePath.PathName, PhysicalFilePath.Folder_PD, "ES_");
                    if (fileName != null)
                    {
                        obj.ExprienceLatter = fileName;
                    }
                    else
                    {
                        TempData["msg2"] = "Error In File Upload";
                        return Redirect(Request.UrlReferrer.AbsoluteUri);
                    }
                }
            }
            if (SalarySlip != null)
            {
                //string[] allowedfileextensions = new string[] { ".jpg", ".png", ".jpeg", ".JPG", ".PNG", ".JPEG", ".bmp", ".BMP", ".pdf" };
                if (!allowedfileextensions.Contains(SalarySlip.FileName.Substring(SalarySlip.FileName.LastIndexOf('.'))))
                {
                    TempData["Msg"] = "Selected File Type Not Supported";
                    return Redirect(Request.UrlReferrer.AbsoluteUri);
                }
                else
                {
                    string fileName = UploadFile.UploadAnyDocument(SalarySlip, PhysicalFilePath.PathName, PhysicalFilePath.Folder_PD, "ES_");
                    if (fileName != null)
                    {
                        obj.SalarySlip = fileName;
                    }
                    else
                    {
                        TempData["msg2"] = "Error In File Upload";
                        return Redirect(Request.UrlReferrer.AbsoluteUri);
                    }
                }
            }
            if (ReleavingLetter != null)
            {
                //string[] allowedfileextensions = new string[] { ".jpg", ".png", ".jpeg", ".JPG", ".PNG", ".JPEG", ".bmp", ".BMP", ".pdf" };
                if (!allowedfileextensions.Contains(ReleavingLetter.FileName.Substring(ReleavingLetter.FileName.LastIndexOf('.'))))
                {
                    TempData["Msg"] = "Selected File Type Not Supported";
                    return Redirect(Request.UrlReferrer.AbsoluteUri);
                }
                else
                {
                    string fileName = UploadFile.UploadAnyDocument(ReleavingLetter, PhysicalFilePath.PathName, PhysicalFilePath.Folder_PD, "ES_");
                    if (fileName != null)
                    {
                        obj.ReleavingLatter = fileName;
                    }
                    else
                    {
                        TempData["Msg"] = "Error In File Upload";
                        return Redirect(Request.UrlReferrer.AbsoluteUri);
                    }
                }
            }
            else
            {
                obj.Document = null;
            }
            HR.DBService.Repositories.UserInfoRepository UInfo = new DBService.Repositories.UserInfoRepository();
            int Id = UInfo.UpdateEmployeementDocument(obj, Convert.ToInt32(UserEntity.UserID), OfficeEntity.IpAddress);
            TempData["Msg"] = "File Uploaded Successfully";
            return Redirect(Request.UrlReferrer.AbsoluteUri);
        }
        #endregion
        #region EmploymentServiceDetailByAdmin
        public ActionResult UserExpServiceDetail(EmploymentServiceModel obj)
        {
            ModelState.Clear();
            using (var db = new HRDataEntities())
            {
                int?[] arrid = { 1, 2 };
                ViewBag.EmpId = new SelectList(db.tbl_UserDetail.Where(x => x.IsActive == 1 && arrid.Contains(x.UserType)).OrderBy(x => x.EmpName), "EmpId", "EmpName", obj.EmpId).ToList();
                ViewBag.UEmpId = new SelectList(db.tbl_UserDetail.Where(x => x.IsActive == 1 && arrid.Contains(x.UserType)).OrderBy(x => x.EmpName), "EmpId", "EmpName", obj.EmpId).ToList();
                ViewBag.AEmpId = new SelectList(db.tbl_UserDetail.Where(x => x.IsActive == 1 && arrid.Contains(x.UserType)).OrderBy(x => x.EmpName), "EmpId", "EmpName", obj.EmpId).ToList();
            }
            HR.DBService.Repositories.UserInfoRepository UInfo = new DBService.Repositories.UserInfoRepository();

            if (obj.Search != null)
            {

                obj.EmploymentList = UInfo.GetEmploymentServiceDetail(obj.EmpId);

            }

            ModelState.Clear();
            return View(obj);
        }
        [HttpPost]
        public ActionResult UserExpServiceDetail(EmploymentServiceModel obj, HttpPostedFileBase OfferLater, HttpPostedFileBase ExprienceLatter, HttpPostedFileBase SalarySlip, HttpPostedFileBase ReleavingLatter)
        {
            if (OfferLater != null)
            {
                if (OfferLater.ContentLength > 0)
                {
                    string[] allowedfileextensions = new string[] { ".jpg", ".png", ".jpeg", ".JPG", ".PNG", ".JPEG", ".bmp", ".BMP", ".pdf" };
                    if (!allowedfileextensions.Contains(OfferLater.FileName.Substring(OfferLater.FileName.LastIndexOf('.'))))
                    {
                        TempData["Msg"] = "Selected File Type Not Supported";
                        return Redirect(Request.UrlReferrer.AbsoluteUri);
                    }
                    else
                    {
                        string fileName = UploadFile.UploadAnyDocument(OfferLater, PhysicalFilePath.PathName, PhysicalFilePath.Folder_PD, "ES_");
                        if (fileName != null)
                        {
                            obj.OfferLater = fileName;
                        }
                        else
                        {
                            TempData["Msg"] = "Error In File Upload";
                            return Redirect(Request.UrlReferrer.AbsoluteUri);
                        }
                    }
                }
                else
                {
                    TempData["Msg"] = "Error In File Upload";
                    return Redirect(Request.UrlReferrer.AbsoluteUri);
                }
            }
            if (ExprienceLatter != null)
            {
                string[] allowedfileextensions = new string[] { ".jpg", ".png", ".jpeg", ".JPG", ".PNG", ".JPEG", ".bmp", ".BMP", ".pdf" };
                if (!allowedfileextensions.Contains(ExprienceLatter.FileName.Substring(ExprienceLatter.FileName.LastIndexOf('.'))))
                {
                    TempData["Msg"] = "Selected File Type Not Supported";
                    return Redirect(Request.UrlReferrer.AbsoluteUri);
                }
                else
                {
                    string fileName = UploadFile.UploadAnyDocument(ExprienceLatter, PhysicalFilePath.PathName, PhysicalFilePath.Folder_PD, "ES_");
                    if (fileName != null)
                    {
                        obj.ExprienceLatter = fileName;
                    }
                    else
                    {
                        TempData["Msg"] = "Error In File Upload";
                        return Redirect(Request.UrlReferrer.AbsoluteUri);
                    }
                }
            }
            if (SalarySlip != null)
            {
                string[] allowedfileextensions = new string[] { ".jpg", ".png", ".jpeg", ".JPG", ".PNG", ".JPEG", ".bmp", ".BMP", ".pdf" };
                if (!allowedfileextensions.Contains(SalarySlip.FileName.Substring(SalarySlip.FileName.LastIndexOf('.'))))
                {
                    TempData["Msg"] = "Selected File Type Not Supported";
                    return Redirect(Request.UrlReferrer.AbsoluteUri);
                }
                else
                {
                    string fileName = UploadFile.UploadAnyDocument(SalarySlip, PhysicalFilePath.PathName, PhysicalFilePath.Folder_PD, "ES_");
                    if (fileName != null)
                    {
                        obj.SalarySlip = fileName;
                    }
                    else
                    {
                        TempData["Msg"] = "Error In File Upload";
                        return Redirect(Request.UrlReferrer.AbsoluteUri);
                    }
                }
            }
            if (ReleavingLatter != null)
            {
                string[] allowedfileextensions = new string[] { ".jpg", ".png", ".jpeg", ".JPG", ".PNG", ".JPEG", ".bmp", ".BMP", ".pdf" };
                if (!allowedfileextensions.Contains(ReleavingLatter.FileName.Substring(ReleavingLatter.FileName.LastIndexOf('.'))))
                {
                    TempData["Msg"] = "Selected File Type Not Supported";
                    return Redirect(Request.UrlReferrer.AbsoluteUri);
                }
                else
                {
                    string fileName = UploadFile.UploadAnyDocument(ReleavingLatter, PhysicalFilePath.PathName, PhysicalFilePath.Folder_PD, "ES_");
                    if (fileName != null)
                    {
                        obj.ReleavingLatter = fileName;
                    }
                    else
                    {
                        TempData["Msg"] = "Error In File Upload";
                        return Redirect(Request.UrlReferrer.AbsoluteUri);
                    }
                }
            }
            HR.DBService.Repositories.UserInfoRepository UInfo = new DBService.Repositories.UserInfoRepository();
            if (obj.EmploymentId == 0)
            {
                obj.EmpId = obj.AEmpId;
                int Id = UInfo.InsertEmploymentServiceDetail(obj, Convert.ToInt32(UserEntity.UserID), OfficeEntity.IpAddress);
                TempData["Msg"] = CommonMessage.Save;
            }
            else
            {
                //obj.EmpId = obj.UEmpId;
                int Id = UInfo.UpdateEmploymentServiceDetail(obj, Convert.ToInt32(UserEntity.UserID), OfficeEntity.IpAddress);
                TempData["Msg"] = CommonMessage.Update;
            }

            return Redirect(Request.UrlReferrer.AbsoluteUri);
        }

        public ActionResult UploadExprienceDoc1(EmploymentServiceModel obj, HttpPostedFileBase OfferLetter, HttpPostedFileBase ExperienceLetter, HttpPostedFileBase SalarySlip, HttpPostedFileBase ReleavingLetter)
        {
            if (OfferLetter != null)
            {
                if (OfferLetter.ContentLength > 0)
                {
                    string[] allowedfileextensions = new string[] { ".jpg", ".png", ".jpeg", ".JPG", ".PNG", ".JPEG", ".bmp", ".BMP", ".pdf" };
                    if (!allowedfileextensions.Contains(OfferLetter.FileName.Substring(OfferLetter.FileName.LastIndexOf('.'))))
                    {
                        TempData["Msg"] = "Selected File Type Not Supported";
                        return RedirectToAction("UserExpServiceDetail", "PersonalInfo");
                    }
                    else
                    {
                        string fileName = UploadFile.UploadAnyDocument(OfferLetter, PhysicalFilePath.PathName, PhysicalFilePath.Folder_PD, "ES_");
                        if (fileName != null)
                        {
                            obj.OfferLater = fileName;
                        }
                        else
                        {
                            TempData["Msg"] = "Error In File Upload";
                            return RedirectToAction("UserExpServiceDetail", "PersonalInfo");
                        }
                    }
                }
                else
                {
                    TempData["Msg"] = "Error In File Upload";
                    return RedirectToAction("UserExpServiceDetail", "PersonalInfo");
                }
            }
            if (ExperienceLetter != null)
            {
                string[] allowedfileextensions = new string[] { ".jpg", ".png", ".jpeg", ".JPG", ".PNG", ".JPEG", ".bmp", ".BMP", ".pdf" };
                if (!allowedfileextensions.Contains(ExperienceLetter.FileName.Substring(ExperienceLetter.FileName.LastIndexOf('.'))))
                {
                    TempData["Msg"] = "Selected File Type Not Supported";
                    return RedirectToAction("UserExpServiceDetail", "PersonalInfo");
                }
                else
                {
                    string fileName = UploadFile.UploadAnyDocument(ExperienceLetter, PhysicalFilePath.PathName, PhysicalFilePath.Folder_PD, "ES_");
                    if (fileName != null)
                    {
                        obj.ExprienceLatter = fileName;
                    }
                    else
                    {
                        TempData["Msg"] = "Error In File Upload";
                        return RedirectToAction("UserExpServiceDetail", "PersonalInfo");
                    }
                }
            }
            if (SalarySlip != null)
            {
                string[] allowedfileextensions = new string[] { ".jpg", ".png", ".jpeg", ".JPG", ".PNG", ".JPEG", ".bmp", ".BMP", ".pdf" };
                if (!allowedfileextensions.Contains(SalarySlip.FileName.Substring(SalarySlip.FileName.LastIndexOf('.'))))
                {
                    TempData["Msg"] = "Selected File Type Not Supported";
                    return RedirectToAction("UserExpServiceDetail", "PersonalInfo");
                }
                else
                {
                    string fileName = UploadFile.UploadAnyDocument(SalarySlip, PhysicalFilePath.PathName, PhysicalFilePath.Folder_PD, "ES_");
                    if (fileName != null)
                    {
                        obj.SalarySlip = fileName;
                    }
                    else
                    {
                        TempData["Msg"] = "Error In File Upload";
                        return RedirectToAction("UserExpServiceDetail", "PersonalInfo");
                    }
                }
            }
            if (ReleavingLetter != null)
            {
                string[] allowedfileextensions = new string[] { ".jpg", ".png", ".jpeg", ".JPG", ".PNG", ".JPEG", ".bmp", ".BMP", ".pdf" };
                if (!allowedfileextensions.Contains(ReleavingLetter.FileName.Substring(ReleavingLetter.FileName.LastIndexOf('.'))))
                {
                    TempData["Msg"] = "Selected File Type Not Supported";
                    return RedirectToAction("UserExpServiceDetail", "PersonalInfo");
                }
                else
                {
                    string fileName = UploadFile.UploadAnyDocument(ReleavingLetter, PhysicalFilePath.PathName, PhysicalFilePath.Folder_PD, "ES_");
                    if (fileName != null)
                    {
                        obj.ReleavingLatter = fileName;
                    }
                    else
                    {
                        TempData["Msg"] = "Error In File Upload";
                        return RedirectToAction("UserExpServiceDetail", "PersonalInfo");
                    }
                }
            }
            else
            {
                obj.Document = null;
            }

            HR.DBService.Repositories.UserInfoRepository UInfo = new DBService.Repositories.UserInfoRepository();
            int Id = UInfo.UpdateEmployeementDocument(obj, Convert.ToInt32(UserEntity.UserID), OfficeEntity.IpAddress);


            TempData["Msg"] = "File Uploaded Successfully";
            return RedirectToAction("UserExpServiceDetail", "PersonalInfo");
        }
        #endregion
        #region Bank Detail By User
        public ActionResult BankDetail(BankModel obj)
        {
            //ViewBag.BankStatus = new SelectList(SharedDropDown.GetDropDownBankStatus().ToList(), "Value", "Text", obj.IsActive).ToList();
            HR.DBService.Repositories.UserInfoRepository UInfo = new DBService.Repositories.UserInfoRepository();
            obj.bankLists = UInfo.GetUserBankList(Convert.ToInt32(UserEntity.UserID));

            var Result = UInfo.GetUserBankDateList(Convert.ToInt32(UserEntity.UserID)).FirstOrDefault();

            if (Result != null)
            {
                obj.ActiveFrom_New = Result.ActiveFrom;
            }

            ModelState.Clear();
            return View(obj);
        }
        [HttpPost]
        public ActionResult BankDetail(BankModel obj, HttpPostedFileBase EduFile1)
        {
            var AV = Request.Files.Count;
            string[] allowedfileextensions = new string[] { ".jpg", ".png", ".jpeg", ".JPG", ".PNG", ".JPEG", ".bmp", ".BMP", ".pdf", ".doc", ".docx", ".PDF" };
            if (EduFile1 != null)
            {
                if (EduFile1.ContentLength > 0)
                {

                    if (!allowedfileextensions.Contains(EduFile1.FileName.Substring(EduFile1.FileName.LastIndexOf('.'))))
                    {
                        TempData["Msg"] = "Selected File Type Not Supported";
                        return Redirect(Request.UrlReferrer.AbsoluteUri);
                    }
                    else
                    {
                        string fileName = UploadFile.UploadAnyDocument(EduFile1, PhysicalFilePath.PathName, PhysicalFilePath.Folder_Bank, "Bank_");
                        if (fileName != null)
                        {
                            obj.RefDocument = fileName;
                        }
                        else
                        {
                            TempData["msg2"] = "Error In File Upload";
                            return Redirect(Request.UrlReferrer.AbsoluteUri);
                        }
                    }
                }
                else
                {
                    TempData["Msg"] = "Error In File Upload";
                    return Redirect(Request.UrlReferrer.AbsoluteUri);
                }
            }
            else
            {
                obj.RefDocument = null;
            }

            HR.DBService.Repositories.UserInfoRepository UInfo = new DBService.Repositories.UserInfoRepository();
            if (obj.UpdateId == 0)
            {

                //obj.EmpId = Convert.ToInt32(UserEntity.UserID);
                int Id = UInfo.InsertBankDetail(obj, Convert.ToInt32(UserEntity.UserID), OfficeEntity.IpAddress);
                if (Id == 2)
                {
                    TempData["Msg"] = CommonMessage.AlredyExist;
                }
                else
                {
                    TempData["Msg"] = CommonMessage.Save;
                }
            }
            else
            {
                int Id = UInfo.UpdateBankDetail(obj, Convert.ToInt32(UserEntity.UserID), OfficeEntity.IpAddress);
                if (Id == 2)
                {
                    TempData["Msg"] = CommonMessage.AlredyExist;
                }
                else
                {
                    TempData["Msg"] = CommonMessage.Update;
                }
            }

            return Redirect(Request.UrlReferrer.AbsoluteUri);
        }
        public ActionResult UploadBankDoc(BankModel obj, HttpPostedFileBase EduFile)
        {
            string[] allowedfileextensions = new string[] { ".jpg", ".png", ".jpeg", ".JPG", ".PNG", ".JPEG", ".bmp", ".BMP", ".pdf", ".doc", ".docx", ".PDF" };
            if (EduFile != null)
            {
                if (EduFile.ContentLength > 0)
                {

                    if (!allowedfileextensions.Contains(EduFile.FileName.Substring(EduFile.FileName.LastIndexOf('.'))))
                    {
                        TempData["Msg"] = "Selected File Type Not Supported";
                        return Redirect(Request.UrlReferrer.AbsoluteUri);
                    }
                    else
                    {
                        string fileName = UploadFile.UploadAnyDocument(EduFile, PhysicalFilePath.PathName, PhysicalFilePath.Folder_Bank, "Bank_");
                        if (fileName != null)
                        {
                            obj.RefDocument = fileName;
                        }
                        else
                        {
                            TempData["msg2"] = "Error In File Upload";
                            return Redirect(Request.UrlReferrer.AbsoluteUri);
                        }
                    }
                }
                else
                {
                    TempData["Msg"] = "Error In File Upload";
                    return Redirect(Request.UrlReferrer.AbsoluteUri);
                }
            }
            else
            {
                obj.RefDocument = null;
            }
            HR.DBService.Repositories.UserInfoRepository UInfo = new DBService.Repositories.UserInfoRepository();
            int Id = UInfo.UpdateBankDocument(obj, Convert.ToInt32(UserEntity.UserID), OfficeEntity.IpAddress);
            TempData["Msg"] = "File Uploaded Successfully";
            return Redirect(Request.UrlReferrer.AbsoluteUri);
        }

        public JsonResult GetBankDetail(int EId)
        {
            HR.DBService.Repositories.UserInfoRepository UInfo = new DBService.Repositories.UserInfoRepository();
            var Result = UInfo.GetUserBankList(Convert.ToInt32(UserEntity.UserID)).Where(x => x.UpdateId == EId).FirstOrDefault();
            return Json(Result, JsonRequestBehavior.AllowGet);
        }
        //public JsonResult GetBankDetail_Date()
        //{
        //    HR.DBService.Repositories.UserInfoRepository UInfo = new DBService.Repositories.UserInfoRepository();
        //    var Result = UInfo.GetUserBankDateList(Convert.ToInt32(UserEntity.UserID)).FirstOrDefault();
        //    return Json(Result, JsonRequestBehavior.AllowGet);
        //}
        #endregion
        #region Bank  Detail By Admin
        public ActionResult BankDetailA(BankModel obj)
        {
            ModelState.Clear();
            using (var db = new HRDataEntities())
            {
                //   int?[] arrid = { 1, 2 };
                ViewBag.EmpId = new SelectList(db.tbl_UserDetail.Where(x => x.IsActive == 1).OrderBy(x => x.EmpName), "EmpId", "EmpName", obj.EmpId).ToList();
            }
            HR.DBService.Repositories.UserInfoRepository UInfo = new DBService.Repositories.UserInfoRepository();

            if (obj.Search != null)
            {

                obj.bankLists = UInfo.GetUserBankList(obj.EmpId);

            }

            ModelState.Clear();
            return View(obj);
        }
        [HttpPost]
        public ActionResult BankDetailA(BankModel obj, HttpPostedFileBase EduFile1)
        {
            if (EduFile1 != null)
            {
                if (EduFile1.ContentLength > 0)
                {
                    string[] allowedfileextensions = new string[] { ".jpg", ".png", ".jpeg", ".JPG", ".PNG", ".JPEG", ".bmp", ".BMP", ".pdf", ".doc", ".docx", ".PDF" };
                    if (!allowedfileextensions.Contains(EduFile1.FileName.Substring(EduFile1.FileName.LastIndexOf('.'))))
                    {
                        TempData["Msg"] = "Selected File Type Not Supported";
                        return Redirect(Request.UrlReferrer.AbsoluteUri);
                    }
                    else
                    {
                        string fileName = UploadFile.UploadAnyDocument(EduFile1, PhysicalFilePath.PathName, PhysicalFilePath.Folder_Bank, "Bank_");
                        if (fileName != null)
                        {
                            obj.RefDocument = fileName;
                        }
                        else
                        {
                            TempData["Msg"] = "Error In File Upload";
                            return Redirect(Request.UrlReferrer.AbsoluteUri);
                        }
                    }
                }
                else
                {
                    TempData["Msg"] = "Error In File Upload";
                    return Redirect(Request.UrlReferrer.AbsoluteUri);
                }
            }

            HR.DBService.Repositories.UserInfoRepository UInfo = new DBService.Repositories.UserInfoRepository();
            if (obj.UpdateId == 0)
            {
                int Id = UInfo.InsertBankDetail_A(obj, Convert.ToInt32(UserEntity.UserID), OfficeEntity.IpAddress);
                TempData["Msg"] = CommonMessage.Save;
            }
            else
            {
                int Id = UInfo.UpdateBankDetail(obj, Convert.ToInt32(UserEntity.UserID), OfficeEntity.IpAddress);
                TempData["Msg"] = CommonMessage.Update;
            }

            return Redirect(Request.UrlReferrer.AbsoluteUri);
        }

        public ActionResult UploadBankDocA(BankModel obj, HttpPostedFileBase EduFile)
        {
            if (EduFile != null)
            {
                if (EduFile.ContentLength > 0)
                {
                    string[] allowedfileextensions = new string[] { ".jpg", ".png", ".jpeg", ".JPG", ".PNG", ".JPEG", ".bmp", ".BMP", ".pdf", ".doc", ".docx", ".PDF" };
                    if (!allowedfileextensions.Contains(EduFile.FileName.Substring(EduFile.FileName.LastIndexOf('.'))))
                    {
                        TempData["Msg"] = "Selected File Type Not Supported";
                        return Redirect(Request.UrlReferrer.AbsoluteUri);
                    }
                    else
                    {
                        string fileName = UploadFile.UploadAnyDocument(EduFile, PhysicalFilePath.PathName, PhysicalFilePath.Folder_Bank, "Bank_");
                        if (fileName != null)
                        {
                            obj.RefDocument = fileName;
                        }
                        else
                        {
                            TempData["Msg"] = "Error In File Upload";
                            return Redirect(Request.UrlReferrer.AbsoluteUri);
                        }
                    }
                }
                else
                {
                    TempData["Msg"] = "Error In File Upload";
                    return Redirect(Request.UrlReferrer.AbsoluteUri);
                }
            }
            else
            {
                obj.RefDocument = null;
            }

            HR.DBService.Repositories.UserInfoRepository UInfo = new DBService.Repositories.UserInfoRepository();
            int Id = UInfo.UpdateBankDocument(obj, Convert.ToInt32(UserEntity.UserID), OfficeEntity.IpAddress);


            TempData["Msg"] = "File Uploaded Successfully";
            return Redirect(Request.UrlReferrer.AbsoluteUri);
        }
        #endregion
        #region EducationDetail by Admin
        public ActionResult EducationDetailA(EducationModel obj)
        {

            using (var db = new HRDataEntities())
            {
                ViewBag.EducationType = new SelectList(db.tbl_EducationTypeMaster.Where(x => x.Status == 1), "ETId", "EducationType").ToList();
                ViewBag.Qualification = new SelectList(db.tbl_QualificationMaster.Where(x => x.Status == 5), "QId", "Qualification").ToList();
                int?[] arrid = { 1, 2 };
                ViewBag.EmpId = new SelectList(db.tbl_UserDetail.Where(x => x.IsActive == 1 && arrid.Contains(x.UserType)).OrderBy(x => x.EmpName), "EmpId", "EmpName", obj.EmpId).ToList();
                ViewBag.UEmpId = new SelectList(db.tbl_UserDetail.Where(x => x.IsActive == 1 && arrid.Contains(x.UserType)).OrderBy(x => x.EmpName), "EmpId", "EmpName", obj.UEmpId).ToList();
            }
            HR.DBService.Repositories.UserInfoRepository UInfo = new DBService.Repositories.UserInfoRepository();
            if (obj.Search != null)
            {
                obj.EducationList = UInfo.GetUserEducationDetail(obj.EmpId);
            }


            return View(obj);
        }


        [HttpPost]
        public ActionResult EducationDetailA(EducationModel obj, HttpPostedFileBase EduFileA)
        {
            HR.DBService.Repositories.UserInfoRepository UInfo = new DBService.Repositories.UserInfoRepository();
            int UserId = Convert.ToInt32(UserEntity.UserID);
            var Check1 = UInfo.CheckUserEducationData(obj.PassingYear, obj.UEmpId);
            if (Check1 != null)
            {
                TempData["Msg"] = "Passing Year Record Already Exist";
                //return RedirectToAction("EducationDetail", "PersonalInfo");
                return Redirect(Request.UrlReferrer.AbsoluteUri);
            }
            var Check = UInfo.CheckUserEducationData(obj.PassingYear, obj.UEmpId, obj.EducationType, obj.Qualification, obj.Stream);
            if (Check == null)
            {
                if (EduFileA != null)
                {
                    if (EduFileA.ContentLength > 0)
                    {
                        string[] allowedfileextensions = new string[] { ".jpg", ".png", ".jpeg", ".JPG", ".PNG", ".JPEG", ".bmp", ".BMP", ".pdf" };
                        if (!allowedfileextensions.Contains(EduFileA.FileName.Substring(EduFileA.FileName.LastIndexOf('.'))))
                        {
                            TempData["Msg"] = "Selected File Type Not Supported";
                            //return RedirectToAction("EducationDetail", "PersonalInfo");
                            return Redirect(Request.UrlReferrer.AbsoluteUri);
                        }
                        else
                        {
                            string fileName = UploadFile.UploadAnyDocument(EduFileA, PhysicalFilePath.PathName, PhysicalFilePath.Folder_PD, "Education_");
                            if (fileName != null)
                            {
                                obj.Document = fileName;
                            }
                            else
                            {
                                TempData["Msg"] = "Error In File Upload";
                                //return RedirectToAction("EducationDetail", "PersonalInfo");
                                return Redirect(Request.UrlReferrer.AbsoluteUri);
                            }
                        }
                    }
                }

                //if (obj.EducationType == 1 && obj.Document != null) // Secondary
                //{
                //    int Id = UInfo.UpdateUserEducationDocument(6, UserId);
                //}
                //if (obj.EducationType == 2 && obj.Document != null) //Hiegher Secondary
                //{
                //    int Id = UInfo.UpdateUserEducationDocument(7, UserId);
                //}
                //if (obj.EducationType == 3 && obj.Document != null) // Graduate
                //{
                //    int Id = UInfo.UpdateUserEducationDocument(8, UserId);
                //}
                //if (obj.EducationType == 4 && obj.Document != null) //Post greduate
                //{
                //    int Id = UInfo.UpdateUserEducationDocument(9, UserId);
                //}

                int Ids = UInfo.InsertEducationDataA(obj, UserId, OfficeEntity.IpAddress);
                TempData["Msg"] = CommonMessage.Save;
            }
            else
                TempData["Msg"] = CommonMessage.AlredyExist;


            //return RedirectToAction("EducationDetail", "PersonalInfo");
            return Redirect(Request.UrlReferrer.AbsoluteUri);
        }
        [HttpPost]
        public ActionResult EducationDetailAU(EducationModel obj, HttpPostedFileBase EduFileU)
        {
            HR.DBService.Repositories.UserInfoRepository UInfo = new DBService.Repositories.UserInfoRepository();
            int UserId = Convert.ToInt32(UserEntity.UserID);

            var Chk = UInfo.CheckUserEducationData(obj.PassingYear, obj.UEmpId, obj.UpdateEduId);
            if (Chk == null)
            {
                int Ids = UInfo.UpdateEducationData(obj, UserId, OfficeEntity.IpAddress);
                TempData["Msg"] = "Education Detail Updated Successfully";
            }
            else
            {
                TempData["Msg"] = "Passing Year Record Already Exist";
                //return RedirectToAction("EducationDetail", "PersonalInfo");
                return Redirect(Request.UrlReferrer.AbsoluteUri);
            }


            //return RedirectToAction("EducationDetail", "PersonalInfo");
            return Redirect(Request.UrlReferrer.AbsoluteUri);

        }

        public ActionResult UploadEduDocA(EducationModel obj, HttpPostedFileBase EduFile)
        {
            if (EduFile != null)
            {
                if (EduFile.ContentLength > 0)
                {
                    string[] allowedfileextensions = new string[] { ".jpg", ".png", ".jpeg", ".JPG", ".PNG", ".JPEG", ".bmp", ".BMP", ".pdf" };
                    if (!allowedfileextensions.Contains(EduFile.FileName.Substring(EduFile.FileName.LastIndexOf('.'))))
                    {
                        TempData["Msg"] = "Selected File Type Not Supported";
                        //return RedirectToAction("EducationDetail", "PersonalInfo");
                        return Redirect(Request.UrlReferrer.AbsoluteUri);
                    }
                    else
                    {
                        string fileName = UploadFile.UploadAnyDocument(EduFile, PhysicalFilePath.PathName, PhysicalFilePath.Folder_PD, "Education_");
                        if (fileName != null)
                        {
                            obj.Document = fileName;
                        }
                        else
                        {
                            TempData["Msg"] = "Error In File Upload";
                            //return RedirectToAction("EducationDetail", "PersonalInfo");
                            return Redirect(Request.UrlReferrer.AbsoluteUri);
                        }
                    }
                }
            }

            if (!string.IsNullOrEmpty(obj.Document))
            {
                HR.DBService.Repositories.UserInfoRepository UInfo = new DBService.Repositories.UserInfoRepository();
                int Id = UInfo.UpdateEducationDocument(obj, Convert.ToInt32(UserEntity.UserID), OfficeEntity.IpAddress);
                if (Id == 1)
                    TempData["Msg"] = "File Uploaded Successfully";
                else
                    TempData["Msg"] = "Error In File Upload";
            }
            else
            {
                TempData["Msg"] = "Please Select File for Upload";
                //return RedirectToAction("EducationDetail", "PersonalInfo");
                return Redirect(Request.UrlReferrer.AbsoluteUri);
            }

            //return RedirectToAction("EducationDetail");
            return Redirect(Request.UrlReferrer.AbsoluteUri);
        }
        #endregion
        #region Address Detail By User
        public ActionResult UserAddressDetail(UserAddressModel obj)
        {

            HR.DBService.Repositories.UserInfoRepository UInfo = new DBService.Repositories.UserInfoRepository();
            obj.AddressLists = UInfo.GetUserAddressList(Convert.ToInt32(UserEntity.UserID));
            ViewBag.AddressType = new SelectList(SharedDropDown.GetAddressType().ToList(), "Value", "Text").ToList();

            ModelState.Clear();
            return View(obj);
        }
        [HttpPost]
        public ActionResult UserAddressDetail(UserAddressModel obj, HttpPostedFileBase EduFile1)
        {
            var AV = Request.Files.Count;
            string[] allowedfileextensions = new string[] { ".jpg", ".png", ".jpeg", ".JPG", ".PNG", ".JPEG", ".bmp", ".BMP", ".pdf", ".doc", ".docx", ".PDF" };
            if (EduFile1 != null)
            {
                if (EduFile1.ContentLength > 0)
                {

                    if (!allowedfileextensions.Contains(EduFile1.FileName.Substring(EduFile1.FileName.LastIndexOf('.'))))
                    {
                        TempData["Msg"] = "Selected File Type Not Supported";
                        return Redirect(Request.UrlReferrer.AbsoluteUri);
                    }
                    else
                    {
                        string fileName = UploadFile.UploadAnyDocument(EduFile1, PhysicalFilePath.PathName, PhysicalFilePath.Folder_PD, "Ad_");
                        if (fileName != null)
                        {
                            obj.RefDocument = fileName;
                        }
                        else
                        {
                            TempData["msg2"] = "Error In File Upload";
                            return Redirect(Request.UrlReferrer.AbsoluteUri);
                        }
                    }
                }
                else
                {
                    TempData["Msg"] = "Error In File Upload";
                    return Redirect(Request.UrlReferrer.AbsoluteUri);
                }
            }
            else
            {
                obj.RefDocument = null;
            }
            HR.DBService.Repositories.UserInfoRepository UInfo = new DBService.Repositories.UserInfoRepository();
            if (obj.UpdateId == 0)
            {

                //obj.EmpId = Convert.ToInt32(UserEntity.UserID);
                int Id = UInfo.InsertAddressDetail(obj, Convert.ToInt32(UserEntity.UserID), OfficeEntity.IpAddress);
                TempData["Msg"] = CommonMessage.Save;
            }
            else
            {
                int Id = UInfo.UpdateaddressDetail(obj, Convert.ToInt32(UserEntity.UserID), OfficeEntity.IpAddress);
                TempData["Msg"] = CommonMessage.Update;
            }

            return Redirect(Request.UrlReferrer.AbsoluteUri);
        }
        public ActionResult UploadAddressDoc(UserAddressModel obj, HttpPostedFileBase EduFile)
        {
            string[] allowedfileextensions = new string[] { ".jpg", ".png", ".jpeg", ".JPG", ".PNG", ".JPEG", ".bmp", ".BMP", ".pdf", ".doc", ".docx", ".PDF" };
            if (EduFile != null)
            {
                if (EduFile.ContentLength > 0)
                {

                    if (!allowedfileextensions.Contains(EduFile.FileName.Substring(EduFile.FileName.LastIndexOf('.'))))
                    {
                        TempData["Msg"] = "Selected File Type Not Supported";
                        return Redirect(Request.UrlReferrer.AbsoluteUri);
                    }
                    else
                    {
                        string fileName = UploadFile.UploadAnyDocument(EduFile, PhysicalFilePath.PathName, PhysicalFilePath.Folder_PD, "Ad_");
                        if (fileName != null)
                        {
                            obj.RefDocument = fileName;
                        }
                        else
                        {
                            TempData["msg2"] = "Error In File Upload";
                            return Redirect(Request.UrlReferrer.AbsoluteUri);
                        }
                    }
                }
                else
                {
                    TempData["Msg"] = "Error In File Upload";
                    return Redirect(Request.UrlReferrer.AbsoluteUri);
                }
            }
            else
            {
                obj.RefDocument = null;
            }
            HR.DBService.Repositories.UserInfoRepository UInfo = new DBService.Repositories.UserInfoRepository();
            int Id = UInfo.UpdateAddressDocument(obj, Convert.ToInt32(UserEntity.UserID), OfficeEntity.IpAddress);
            TempData["Msg"] = "File Uploaded Successfully";
            return Redirect(Request.UrlReferrer.AbsoluteUri);
        }
        #endregion
        #region Address  Detail By Admin
        public ActionResult UserAddressDetailA(UserAddressModel obj)
        {
            ModelState.Clear();
            using (var db = new HRDataEntities())
            {
                //int?[] arrid = { 1, 2 };
                ViewBag.EmpId = new SelectList(db.tbl_UserDetail.Where(x => x.IsActive == 1).OrderBy(x => x.EmpName), "EmpId", "EmpName", obj.EmpId).ToList(); ;
            }
            HR.DBService.Repositories.UserInfoRepository UInfo = new DBService.Repositories.UserInfoRepository();

            ViewBag.AddressType = new SelectList(SharedDropDown.GetAddressType().ToList(), "Value", "Text").ToList();
            if (obj.Search != null)
            {

                obj.AddressLists = UInfo.GetUserAddressList(Convert.ToInt32(obj.EmpId));

            }

            ModelState.Clear();
            return View(obj);
        }
        [HttpPost]
        public ActionResult UserAddressDetailA(UserAddressModel obj, HttpPostedFileBase EduFile1)
        {
            if (EduFile1 != null)
            {
                if (EduFile1.ContentLength > 0)
                {
                    string[] allowedfileextensions = new string[] { ".jpg", ".png", ".jpeg", ".JPG", ".PNG", ".JPEG", ".bmp", ".BMP", ".pdf", ".doc", ".docx", ".PDF" };
                    if (!allowedfileextensions.Contains(EduFile1.FileName.Substring(EduFile1.FileName.LastIndexOf('.'))))
                    {
                        TempData["Msg"] = "Selected File Type Not Supported";
                        return Redirect(Request.UrlReferrer.AbsoluteUri);
                    }
                    else
                    {
                        string fileName = UploadFile.UploadAnyDocument(EduFile1, PhysicalFilePath.PathName, PhysicalFilePath.Folder_PD, "Ad_");
                        if (fileName != null)
                        {
                            obj.RefDocument = fileName;
                        }
                        else
                        {
                            TempData["Msg"] = "Error In File Upload";
                            return Redirect(Request.UrlReferrer.AbsoluteUri);
                        }
                    }
                }
                else
                {
                    TempData["Msg"] = "Error In File Upload";
                    return Redirect(Request.UrlReferrer.AbsoluteUri);
                }
            }

            HR.DBService.Repositories.UserInfoRepository UInfo = new DBService.Repositories.UserInfoRepository();
            if (obj.UpdateId == 0)
            {
                int Id = UInfo.InsertAddressDetail(obj, Convert.ToInt32(UserEntity.UserID), OfficeEntity.IpAddress);
                TempData["Msg"] = CommonMessage.Save;
            }
            else
            {
                int Id = UInfo.UpdateaddressDetail(obj, Convert.ToInt32(UserEntity.UserID), OfficeEntity.IpAddress);
                TempData["Msg"] = CommonMessage.Update;
            }

            return Redirect(Request.UrlReferrer.AbsoluteUri);
        }

        public ActionResult UploadAddressDocA(UserAddressModel obj, HttpPostedFileBase EduFile)
        {
            if (EduFile != null)
            {
                if (EduFile.ContentLength > 0)
                {
                    string[] allowedfileextensions = new string[] { ".jpg", ".png", ".jpeg", ".JPG", ".PNG", ".JPEG", ".bmp", ".BMP", ".pdf", ".doc", ".docx", ".PDF" };
                    if (!allowedfileextensions.Contains(EduFile.FileName.Substring(EduFile.FileName.LastIndexOf('.'))))
                    {
                        TempData["Msg"] = "Selected File Type Not Supported";
                        return Redirect(Request.UrlReferrer.AbsoluteUri);
                    }
                    else
                    {
                        string fileName = UploadFile.UploadAnyDocument(EduFile, PhysicalFilePath.PathName, PhysicalFilePath.Folder_PD, "Ad_");
                        if (fileName != null)
                        {
                            obj.RefDocument = fileName;
                        }
                        else
                        {
                            TempData["Msg"] = "Error In File Upload";
                            return Redirect(Request.UrlReferrer.AbsoluteUri);
                        }
                    }
                }
                else
                {
                    TempData["Msg"] = "Error In File Upload";
                    return Redirect(Request.UrlReferrer.AbsoluteUri);
                }
            }
            else
            {
                obj.RefDocument = null;
            }

            HR.DBService.Repositories.UserInfoRepository UInfo = new DBService.Repositories.UserInfoRepository();
            int Id = UInfo.UpdateAddressDocument(obj, Convert.ToInt32(UserEntity.UserID), OfficeEntity.IpAddress);


            TempData["Msg"] = "File Uploaded Successfully";
            return Redirect(Request.UrlReferrer.AbsoluteUri);
        }
        #endregion
        #region Other Detail By User
        public ActionResult UserOtherDetail(UserOtherDetailModel obj)
        {

            HR.DBService.Repositories.UserInfoRepository UInfo = new DBService.Repositories.UserInfoRepository();
            obj.UserOtherDetailLists = UInfo.GetUserOtherDetailList(Convert.ToInt32(UserEntity.UserID));
            using (var db = new HRDataEntities())
            {
                ViewBag.DetailTypeId = new SelectList(db.tbl_OtherDetailType.Where(x => x.Id != 0), "Id", "TypeName").ToList();
            }


            ModelState.Clear();
            return View(obj);
        }
        [HttpPost]
        public ActionResult UserOtherDetail(UserOtherDetailModel obj, HttpPostedFileBase EduFile1)
        {
            var AV = Request.Files.Count;
            string[] allowedfileextensions = new string[] { ".jpg", ".png", ".jpeg", ".JPG", ".PNG", ".JPEG", ".bmp", ".BMP", ".pdf", ".doc", ".docx", ".PDF" };
            if (EduFile1 != null)
            {
                if (EduFile1.ContentLength > 0)
                {

                    if (!allowedfileextensions.Contains(EduFile1.FileName.Substring(EduFile1.FileName.LastIndexOf('.'))))
                    {
                        TempData["Msg"] = "Selected File Type Not Supported";
                        return Redirect(Request.UrlReferrer.AbsoluteUri);
                    }
                    else
                    {
                        string fileName = UploadFile.UploadAnyDocument(EduFile1, PhysicalFilePath.PathName, PhysicalFilePath.Folder_PD, "OD_");
                        if (fileName != null)
                        {
                            obj.RefDocument = fileName;
                        }
                        else
                        {
                            TempData["msg2"] = "Error In File Upload";
                            return Redirect(Request.UrlReferrer.AbsoluteUri);
                        }
                    }
                }
                else
                {
                    TempData["Msg"] = "Error In File Upload";
                    return Redirect(Request.UrlReferrer.AbsoluteUri);
                }
            }
            else
            {
                obj.RefDocument = null;
            }
            HR.DBService.Repositories.UserInfoRepository UInfo = new DBService.Repositories.UserInfoRepository();
            if (obj.DetailTypeId == 1)
                obj.DetailType = obj.PanNo;
            if (obj.DetailTypeId == 2)
                obj.DetailType = obj.AadhaarNo;
            if (obj.DetailTypeId == 3)
                obj.DetailType = obj.UAN_NO;
            if (obj.DetailTypeId == 4)
                obj.DetailType = obj.ESIC_No;
            if (obj.DetailTypeId == 5)
                obj.DetailType = obj.GSTNo;
            if (obj.DetailTypeId == 6)
                obj.DetailType = obj.TIN;
            if (obj.DetailTypeId == 7)
                obj.DetailType = obj.TAN;
            if (obj.DetailTypeId == 8)
                obj.DetailType = obj.ContactNO;

            if (obj.UpdateId == 0)
            {
                //obj.EmpId = Convert.ToInt32(UserEntity.UserID);
                int Id = UInfo.InsertUesrOtherDetail(obj, Convert.ToInt32(UserEntity.UserID), OfficeEntity.IpAddress);
                TempData["Msg"] = CommonMessage.Save;
            }
            else
            {
                int Id = UInfo.UpdateUserOtherDetail(obj, Convert.ToInt32(UserEntity.UserID), OfficeEntity.IpAddress);
                TempData["Msg"] = CommonMessage.Update;
            }

            return Redirect(Request.UrlReferrer.AbsoluteUri);
        }
        public ActionResult UploadOtherDetailDoc(UserOtherDetailModel obj, HttpPostedFileBase EduFile)
        {
            string[] allowedfileextensions = new string[] { ".jpg", ".png", ".jpeg", ".JPG", ".PNG", ".JPEG", ".bmp", ".BMP", ".pdf", ".doc", ".docx", ".PDF" };
            if (EduFile != null)
            {
                if (EduFile.ContentLength > 0)
                {

                    if (!allowedfileextensions.Contains(EduFile.FileName.Substring(EduFile.FileName.LastIndexOf('.'))))
                    {
                        TempData["Msg"] = "Selected File Type Not Supported";
                        return Redirect(Request.UrlReferrer.AbsoluteUri);
                    }
                    else
                    {
                        string fileName = UploadFile.UploadAnyDocument(EduFile, PhysicalFilePath.PathName, PhysicalFilePath.Folder_PD, "OD_");
                        if (fileName != null)
                        {
                            obj.RefDocument = fileName;
                        }
                        else
                        {
                            TempData["msg2"] = "Error In File Upload";
                            return Redirect(Request.UrlReferrer.AbsoluteUri);
                        }
                    }
                }
                else
                {
                    TempData["Msg"] = "Error In File Upload";
                    return Redirect(Request.UrlReferrer.AbsoluteUri);
                }
            }
            else
            {
                obj.RefDocument = null;
            }
            HR.DBService.Repositories.UserInfoRepository UInfo = new DBService.Repositories.UserInfoRepository();
            int Id = UInfo.UpdateOtherDetailDocument(obj, Convert.ToInt32(UserEntity.UserID), OfficeEntity.IpAddress);
            TempData["Msg"] = "File Uploaded Successfully";
            return Redirect(Request.UrlReferrer.AbsoluteUri);
        }
        #endregion
        #region Other  Detail By Admin
        public ActionResult UserOtherDetailA(UserOtherDetailModel obj)
        {
            ModelState.Clear();
            using (var db = new HRDataEntities())
            {
                //int?[] arrid = { 1, 2 };
                ViewBag.EmpId = new SelectList(db.tbl_UserDetail.Where(x => x.IsActive == 1).OrderBy(x => x.EmpName), "EmpId", "EmpName", obj.EmpId).ToList();
                ViewBag.DetailTypeId = new SelectList(db.tbl_OtherDetailType.Where(x => x.Id != 0), "Id", "TypeName").ToList();
            }

            HR.DBService.Repositories.UserInfoRepository UInfo = new DBService.Repositories.UserInfoRepository();
            if (obj.Search != null)
            {

                obj.UserOtherDetailLists = UInfo.GetUserOtherDetailList(Convert.ToInt32(obj.EmpId));

            }

            ModelState.Clear();
            return View(obj);
        }
        [HttpPost]
        public ActionResult UserOtherDetailA(UserOtherDetailModel obj, HttpPostedFileBase EduFile1)
        {
            if (EduFile1 != null)
            {
                if (EduFile1.ContentLength > 0)
                {
                    string[] allowedfileextensions = new string[] { ".jpg", ".png", ".jpeg", ".JPG", ".PNG", ".JPEG", ".bmp", ".BMP", ".pdf", ".doc", ".docx", ".PDF" };
                    if (!allowedfileextensions.Contains(EduFile1.FileName.Substring(EduFile1.FileName.LastIndexOf('.'))))
                    {
                        TempData["Msg"] = "Selected File Type Not Supported";
                        return Redirect(Request.UrlReferrer.AbsoluteUri);
                    }
                    else
                    {
                        string fileName = UploadFile.UploadAnyDocument(EduFile1, PhysicalFilePath.PathName, PhysicalFilePath.Folder_PD, "OD_");
                        if (fileName != null)
                        {
                            obj.RefDocument = fileName;
                        }
                        else
                        {
                            TempData["Msg"] = "Error In File Upload";
                            return Redirect(Request.UrlReferrer.AbsoluteUri);
                        }
                    }
                }
                else
                {
                    TempData["Msg"] = "Error In File Upload";
                    return Redirect(Request.UrlReferrer.AbsoluteUri);
                }
            }

            HR.DBService.Repositories.UserInfoRepository UInfo = new DBService.Repositories.UserInfoRepository();
            if (obj.DetailTypeId == 1)
                obj.DetailType = obj.PanNo;
            if (obj.DetailTypeId == 2)
                obj.DetailType = obj.AadhaarNo;
            if (obj.DetailTypeId == 3)
                obj.DetailType = obj.UAN_NO;
            if (obj.DetailTypeId == 4)
                obj.DetailType = obj.ESIC_No;
            if (obj.DetailTypeId == 5)
                obj.DetailType = obj.GSTNo;
            if (obj.DetailTypeId == 6)
                obj.DetailType = obj.TIN;
            if (obj.DetailTypeId == 7)
                obj.DetailType = obj.TAN;
            if (obj.DetailTypeId == 8)
                obj.DetailType = obj.ContactNO;
            if (obj.UpdateId == 0)
            {
                int Id = UInfo.InsertUesrOtherDetail(obj, Convert.ToInt32(UserEntity.UserID), OfficeEntity.IpAddress);
                TempData["Msg"] = CommonMessage.Save;
            }
            else
            {
                int Id = UInfo.UpdateUserOtherDetail(obj, Convert.ToInt32(UserEntity.UserID), OfficeEntity.IpAddress);
                TempData["Msg"] = CommonMessage.Update;
            }

            return Redirect(Request.UrlReferrer.AbsoluteUri);
        }

        public ActionResult UploadOtherDetailDocA(UserOtherDetailModel obj, HttpPostedFileBase EduFile)
        {
            if (EduFile != null)
            {
                if (EduFile.ContentLength > 0)
                {
                    string[] allowedfileextensions = new string[] { ".jpg", ".png", ".jpeg", ".JPG", ".PNG", ".JPEG", ".bmp", ".BMP", ".pdf", ".doc", ".docx", ".PDF" };
                    if (!allowedfileextensions.Contains(EduFile.FileName.Substring(EduFile.FileName.LastIndexOf('.'))))
                    {
                        TempData["Msg"] = "Selected File Type Not Supported";
                        return Redirect(Request.UrlReferrer.AbsoluteUri);
                    }
                    else
                    {
                        string fileName = UploadFile.UploadAnyDocument(EduFile, PhysicalFilePath.PathName, PhysicalFilePath.Folder_PD, "OD_");
                        if (fileName != null)
                        {
                            obj.RefDocument = fileName;
                        }
                        else
                        {
                            TempData["Msg"] = "Error In File Upload";
                            return Redirect(Request.UrlReferrer.AbsoluteUri);
                        }
                    }
                }
                else
                {
                    TempData["Msg"] = "Error In File Upload";
                    return Redirect(Request.UrlReferrer.AbsoluteUri);
                }
            }
            else
            {
                obj.RefDocument = null;
            }

            HR.DBService.Repositories.UserInfoRepository UInfo = new DBService.Repositories.UserInfoRepository();
            int Id = UInfo.UpdateOtherDetailDocument(obj, Convert.ToInt32(UserEntity.UserID), OfficeEntity.IpAddress);


            TempData["Msg"] = "File Uploaded Successfully";
            return Redirect(Request.UrlReferrer.AbsoluteUri);
        }
        #endregion
        #region Expensive
        [HttpGet]
        public ActionResult Expensive(int? AccountHeadId, ExpensiveModal objExp)
        {
            objExp.Date_Txt = (Convert.ToDateTime(DateTime.Now)).ToString("dd/MM/yyyy");
            objExp.Date_Txt2 = (Convert.ToDateTime(DateTime.Now)).ToString("dd/MM/yyyy");

            objExp.Date_From = (Convert.ToDateTime(DateTime.Now.AddDays(-5))).ToString("dd/MM/yyyy");
            objExp.Date_To = (Convert.ToDateTime(DateTime.Now)).ToString("dd/MM/yyyy");

            ViewBag.AccountHeadId = new SelectList(CommonRepository.GetAccountHead(), "AccountHeadId", "AccountHead", objExp.AccountHeadId);
            ViewBag.ModeId = new SelectList(SharedDropDown.GetModeDropdown().ToList(), "Value", "Text").ToList();

            return View(objExp);
        }

        [HttpPost]
        public ActionResult Expensive(ExpensiveModal objExp)
        {
            if (objExp.Date_Txt != null && objExp.Date_Txt != "dd/mm/yyyy")
                objExp.SalesDate = Convert.ToDateTime(objExp.Date_Txt, culture);

            if (objExp.SalesDate.Date <= DateTime.Now.Date)
            {
                objExp.ID = 0;
                TempData["Msg"] = "Save Successfully";

                var parameters = new object[] { objExp.ID, objExp.SalesDate, objExp.RefrenceNo, objExp.AccountHeadId, objExp.Rate_Per, objExp.Taxable_Value, objExp.Integrated_Tax, objExp.Central_Tax, objExp.State_UT_tax, objExp.Cess, objExp.ModeId, objExp.ClientId, objExp.CreateBy, objExp.IpAddress };
                try
                {
                    var data = db.Database.SqlQuery<int>("Sp_UpdateExpense {0},{1},{2},{3},{4},{5},{6},{7},{8},{9},{10},{11},{12},{13}", parameters).FirstOrDefault();
                }
                catch (Exception exp)
                {
                    string ex_message = exp.Message;
                }
                return Json(new { MsgType = "Success", URL = Request.UrlReferrer.AbsoluteUri }, JsonRequestBehavior.AllowGet);
            }
            else
            {
                return Json(new { MsgType = "Future_SalesDate", URL = Request.UrlReferrer.AbsoluteUri }, JsonRequestBehavior.AllowGet);
            }
        }
        [HttpPost]
        public ActionResult ExpensiveUpdate(ExpensiveModal objExp)
        {
            if (objExp.Date_Txt != null && objExp.Date_Txt != "dd/mm/yyyy")
                objExp.SalesDate = Convert.ToDateTime(objExp.Date_Txt, culture);

            string SuccessMsg = "Update Successfully";

            if (objExp.SalesDate.Date <= DateTime.Now.Date)
            {
                var parameters = new object[] { objExp.ID, objExp.SalesDate, objExp.RefrenceNo, objExp.AccountHeadId, objExp.Rate_Per, objExp.Taxable_Value, objExp.Integrated_Tax, objExp.Central_Tax, objExp.State_UT_tax, objExp.Cess, objExp.ModeId, objExp.ClientId, objExp.CreateBy, objExp.IpAddress };

                try
                {
                    var data = db.Database.SqlQuery<int>("Sp_UpdateExpense {0},{1},{2},{3},{4},{5},{6},{7},{8},{9},{10},{11},{12},{13}", parameters).FirstOrDefault();
                }
                catch (Exception exp)
                {
                    string ex_message = exp.Message;
                }
                return Json(new { MsgType = "Success", Msg = SuccessMsg, URL = Request.UrlReferrer.AbsoluteUri }, JsonRequestBehavior.AllowGet);
            }
            else
            {
                return Json(new { MsgType = "Future_SalesDate", URL = Request.UrlReferrer.AbsoluteUri }, JsonRequestBehavior.AllowGet);
            }
        }
        public JsonResult AutoCompleteClient(string term)
        {
            var DataList1 = CommonRepository.GetExpenseDetails(term).ToList();
            var DataList = (from u in DataList1
                            select new
                            {
                                id = u.ClientId,
                                value = u.ClientDetail
                            }).Distinct();
            return Json(DataList.OrderBy(x => x.value).ToList(), JsonRequestBehavior.AllowGet);
        }
        public ActionResult GetExpensiveList(string Date_From, string Date_To)
        {
            ExpensiveModal objExp = new ExpensiveModal();
            DateTime? DateFrom = null;
            if (Date_From != null && Date_From != "dd/mm/yyyy")
                DateFrom = Convert.ToDateTime(Date_From, culture);

            DateTime? DateTo = null;
            if (Date_To != null && Date_To != "dd/mm/yyyy")
                DateTo = Convert.ToDateTime(Date_To, culture);

            var param = new object[] { DateFrom, DateTo };
            objExp.ExpenseDetailsList = db.Database.SqlQuery<ExpenseEList>("Sp_GetSelectExpenseDetail {0},{1}", param).ToList();

            return PartialView("_ExpensiveList", objExp);
        }
        public ActionResult GetExpensiveListForLinked(string Date_From, string Date_To)
        {
            ExpensiveModal objExp = new ExpensiveModal();
            DateTime? DateFrom = null;
            if (Date_From != null && Date_From != "dd/mm/yyyy")
                DateFrom = Convert.ToDateTime(Date_From, culture);

            DateTime? DateTo = null;
            if (Date_To != null && Date_To != "dd/mm/yyyy")
                DateTo = Convert.ToDateTime(Date_To, culture);

            var param = new object[] { DateFrom, DateTo };
            objExp.ExpenseDetailsList = db.Database.SqlQuery<ExpenseEList>("Sp_GetSelectExpenseDetail_ForLinked {0},{1}", param).ToList();
            objExp.ForLinked = 1;
            return PartialView("_ExpensiveList", objExp);
        }
        #endregion
      
        #region  RestrictINTIME
        [HttpGet]
        public ActionResult RestrictINTIME(RestrictINTIME OBJT)
        {
            if (OBJT.FromDate == null)
                OBJT.FromDate = DateTime.Now.ToString("dd/MM-yyyy");
            if (OBJT.ToDate == null)
                OBJT.ToDate = DateTime.Now.AddDays(5).ToString("dd/MM-yyyy");

            if (OBJT.DateIN == null)
                OBJT.DateIN = DateTime.Now;
            if (OBJT.TODate1 == null)
                OBJT.TODate1 = DateTime.Now;

            using (var db = new HRDataEntities())
            {
                ViewBag.EmpId = new SelectList(db.tbl_UserDetail.Where(x => x.IsActive == 1 && x.InJob == 1).OrderBy(x => x.EmpName).ToList(), "EmpId", "EmpName", OBJT.EmpId);
                ViewBag.RestrictionStatus = new SelectList(SharedDropDown.GetEnable().ToList(), "Value", "Text", OBJT.Status).ToList();
            }

            var parameters = new object[] { Convert.ToDateTime(OBJT.FromDate, culture), Convert.ToDateTime(OBJT.ToDate, culture) };
            OBJT.RestrictINTIMEListsDetails = db.Database.SqlQuery<RestrictINTIMEList>("Sp_GetSelectIntimeRestriction {0},{1}", parameters).ToList();

            Session["Back"] = Request.Url.AbsoluteUri;
            return View(OBJT);
        }

        [HttpPost]
        public ActionResult RestrictINTIME(RestrictINTIME OBJT, string RestrictionDate1)
        {
            DateTime? RestrictionDate = null;
            if (OBJT.DateIN != null )
                RestrictionDate = Convert.ToDateTime(OBJT.DateIN, culture);

            DateTime? RestrictionToDate = null;
            if (OBJT.TODate1 != null )
                RestrictionToDate = Convert.ToDateTime(OBJT.TODate1, culture);

            var parameters = new object[] { OBJT.EmpId, RestrictionDate, RestrictionToDate, OBJT.Reason, 1, OBJT.CreateBy, OBJT.IpAddress };

            var data = db.Database.SqlQuery<int>("Sp_UpdateIntimeRestriction {0},{1},{2},{3},{4},{5},{6}", parameters).FirstOrDefault();
            if (data == 1)
                TempData["Msg"] = "Save Successfully";
            else
                TempData["Msg"] = "Already exists";

            return Redirect(Request.UrlReferrer.AbsoluteUri);
        }
        public ActionResult StatusChangeEmployeeRSIntime(int RSId)
        {
            var parameters = new object[] { RSId };
            int Ids = db.Database.SqlQuery<int>("Sp_UpdateStatusIntimeRestriction {0}", parameters).FirstOrDefault();
            TempData["Msg"] = "Status Update Successfully";

            return Redirect(Request.UrlReferrer.AbsoluteUri);
        }

        #endregion
        #region  Leave
        [HttpGet]
        public ActionResult LeaveMark(LeaveModal OBJT)
        {
            if (OBJT.FromDate == null)
                OBJT.FromDate = DateTime.Now.ToString("dd/MM/yyyy");

            DateTime? FromDate = Convert.ToDateTime(OBJT.FromDate, culture);

            if (OBJT.FromDate != null)
            {
                var parameters = new object[] { FromDate };
                OBJT.LeaveModalDetails = db.Database.SqlQuery<LeaveModalList>("SP_GetActiveEmployeeForMarkLeave_1 {0}", parameters).ToList();
                OBJT.LeaveModalDetails1 = db.Database.SqlQuery<LeaveModalList>("SP_GetActiveEmployeeForMarkLeaveForRemove {0}", parameters).ToList();
            }

            Session["Back"] = Request.Url.AbsoluteUri;
            return View(OBJT);
        }
        [HttpPost]
        public ActionResult LeaveMarkPost(LeaveModal OBJT)
        {

            DateTime? FromDate = Convert.ToDateTime(OBJT.FromDate, culture);

            foreach (var item in OBJT.LeaveModalDetails)
            {
                if (item.SelectEmpId == true)
                {

                    var parameters = new object[] { item.EmpId, Convert.ToDateTime(FromDate, culture) };
                    var data = db.Database.SqlQuery<int>("SP_UpdateLeaveInAttendanceDetail {0},{1}", parameters).FirstOrDefault();

                    tbl_LeaveMaster In = new tbl_LeaveMaster();
                    In.EmpId = item.EmpId;
                    In.DayCount = 1;
                    In.ApproveRejectBy = UserEntity.UserID;
                    In.ApproveRejectCommnet = "Approved By Admin";
                    In.AproveRejectOn = DateTime.Now;
                    In.CreateBy = UserEntity.UserID;
                    In.CreateDate = DateTime.Now;
                    In.LeaveDate = Convert.ToDateTime(FromDate, culture);
                    In.IpAddress = OfficeEntity.IpAddress;
                    In.Remark = "Applied By Admin";
                    In.LeaveFor = 1;
                    In.LeaveType = 2;
                    In.Status = 2;
                    db.tbl_LeaveMaster.Add(In);
                    db.SaveChanges();
                }
            }
            TempData["Msg"] = "Leave Marks Successfully";
            return Redirect(Request.UrlReferrer.AbsoluteUri);
        }
        public ActionResult LeaveMarkRemove(LeaveModal OBJT)
        {
            DateTime? LeaveDate = Convert.ToDateTime(OBJT.LeaveDate, culture);
            var parameters = new object[] { OBJT.EmpId, LeaveDate };
            var data = db.Database.SqlQuery<int>("SP_RemoveLeaveMasterData {0},{1}", parameters).FirstOrDefault();
            //var data = db.tbl_LeaveMaster.Where(x => x.EmpId == OBJT.EmpId && x.LeaveDate.Value.Date == LeaveDate.Value.Date).FirstOrDefault();
            //db.tbl_LeaveMaster.Remove(data);
            //db.SaveChanges();
            TempData["Msg"] = "Removed Successfully";
            return Redirect(Request.UrlReferrer.AbsoluteUri);
        }
        #endregion
        #region Update Auto Employee
        public ActionResult UpdateAutoEmployee(UpdateAutoEmployee obj)
        {
            using (var db = new HRDataEntities())
            {
                int?[] arrId = { 1, 2 };
                ViewBag.EmpId = new SelectList(db.tbl_UserDetail.Where(x => x.IsActive == 1 && x.InJob == 1 && arrId.Contains(x.UserType)).OrderBy(x => x.EmpName).ToList(), "EmpId", "EmpName", obj.EmpId);
                //ViewBag.AttendanceType = new SelectList(SharedDropDown.GetUpdateAuto().ToList(), "Value", "Text", obj.Status).ToList();
            }
            if (obj.Search != null)
            {
                using (var db = new HRDataEntities())
                {
                    obj.UpdateAutoEmployeeList = (from r in db.tbl_UserDetail.Where(x => x.IsActive == 1 && x.InJob == 1 && (obj.EmpId == 0 || x.EmpId == obj.EmpId)).OrderBy(z => z.Id).ToList()
                                                  select new UpdateAutoEmployeeUser
                                                  {
                                                      EmpId = r.EmpId,
                                                      EmpCode = r.EmpCode,
                                                      EmpName = r.EmpName,
                                                      AttendanceType = r.AttendanceType,
                                                  }).ToList();
                }
            }

            return View(obj);
        }


        public ActionResult StatusChangeEmployeeUpdate(int EmpId, string AttendanceType)
        {

            if (AttendanceType == "Update")
            {
                AttendanceType = "Auto";
                var parameters = new object[] { Convert.ToInt32(UserEntity.UserID), OfficeEntity.IpAddress };
                int Ids = db.Database.SqlQuery<int>("Sp_InsertUserHolidayByLink {0},{1}", parameters).FirstOrDefault();
                int Idu = db.Database.SqlQuery<int>("SP_Insert_HolidayData_OtherEmp_1").FirstOrDefault();
            }
            else
            {
                AttendanceType = null;
            }

            var dd = db.tbl_UserDetail.Where(x => x.EmpId == EmpId).FirstOrDefault();
            dd.AttendanceType = AttendanceType;
            db.SaveChanges();

            TempData["Msg"] = "Status Update Successfully";

            return Redirect(Request.UrlReferrer.AbsoluteUri);
        }

        #endregion
        #region ExpansePurchase

        public ActionResult ExpancePurchase(int? AccountHeadId, ExpensePurchaseModel objExp)
        {
            objExp.dateofPurchase = Convert.ToDateTime(objExp.dateofPurchase, culture).ToString("dd-mm-yyyy");

            ViewBag.AccountHeadId = new SelectList(CommonRepository.GetAccountHead(), "AccountHeadId", "AccountHead", objExp.AccountHeadId);
            Session["ExpencePurchase"] = null;
            return View();

        }


        public JsonResult ExpencePurchase12(int Tax_CGST, decimal Amount, int Tax_SGST, int Tax_CESS, decimal CGSTAmount, decimal SGSTAmount, decimal CessAmount, decimal GrossAmount, int Igsttax, decimal IgstAmount, string HSNCode, decimal rate, int Quantity)
        {

            List<ExpenseData> objMultiple = new List<ExpenseData>();
            if (Session["ExpencePurchase"] != null)
                objMultiple = ((List<ExpenseData>)Session["ExpencePurchase"]);


            objMultiple.Add(new ExpenseData
            {
                Amount = Amount,
                cgstAmount = CGSTAmount,
                sgstAmount = SGSTAmount,
                taxCessAmount = CessAmount,
                Taxcgst = Tax_CGST,
                Taxsgst = Tax_SGST,
                taxCess = Tax_CESS,
                GrossAmount = GrossAmount,
                IGSTTax = Igsttax,
                IGSTAmount = IgstAmount,
                Rate = rate,
                Quantity = Quantity,
                HSNCODE = HSNCode,


            });

            Session["ExpencePurchase"] = objMultiple;
            return Json(objMultiple, JsonRequestBehavior.AllowGet);



        }

        [HttpPost]
        public ActionResult UpdateExpansePurchaseData(ExpensePurchaseModel objExp)
        {
            tbl_ExpensePurchase Insert = new tbl_ExpensePurchase();
            Insert.Date = Convert.ToDateTime(objExp.dateofPurchase, culture);
            Insert.CreateBy = Convert.ToInt32(UserEntity.UserID);
            Insert.CreateDate = DateTime.Now;
            Insert.GrossAmount = objExp.GrossAmount;
            Insert.BillNo = objExp.RefrenceNo;
            Insert.RoundOff = objExp.roundoff;
            Insert.Description = objExp.Description;
            Insert.AccoundHeadId = objExp.AccountHeadId;
            Insert.IPAddress = OfficeEntity.IpAddress;
            Insert.PartyId = objExp.ClientId;
            db.tbl_ExpensePurchase.Add(Insert);
            db.SaveChanges();


            var maxid = db.tbl_ExpensePurchase.Max(x => x.id);

            List<ExpenseData> objMultiple = new List<ExpenseData>();
            if (Session["ExpencePurchase"] != null)
                objMultiple = ((List<ExpenseData>)Session["ExpencePurchase"]);

            foreach (var item in objMultiple)
            {
                tbl_ExpensePurchaseDetail obj = new tbl_ExpensePurchaseDetail();
                obj.ExpanceId = maxid;

                obj.Amount = item.Amount;
                obj.HSNCode = item.HSNCODE;
                obj.Rate = item.Rate;
                obj.Quantity = item.Quantity;
                obj.cgstAmount = item.cgstAmount;
                obj.sgstAmount = item.sgstAmount;
                obj.taxCessAmount = item.taxCessAmount;
                obj.Taxcgst = item.Taxcgst;
                obj.Taxsgst = item.Taxsgst;
                obj.taxCess = item.taxCess;
                obj.CreateBy = Convert.ToInt32(UserEntity.UserID);
                obj.CreateDate = DateTime.Now;
                obj.Ipaddress = OfficeEntity.IpAddress;
                obj.igstAmount = item.IGSTAmount;
                obj.IgstTax = item.IGSTTax;
                db.tbl_ExpensePurchaseDetail.Add(obj);
                db.SaveChanges();

            }

            TempData["Msg"] = CommonMessage.Save;
            Session["ExpencePurchase"] = null;
            return RedirectToAction("ExpancePurchase", "PersonalInfo");
        }

        #endregion
        #region SearchExpansePurchase
        public ActionResult SearchExpancePurchase(ExpensePurchaseModel objExp)
        {
            if (objExp.FromDate == null)
                objExp.FromDate = Convert.ToDateTime(DateTime.Now).ToString("dd/MM/yyyy");
            if (objExp.ToDate == null)
                objExp.ToDate = Convert.ToDateTime(DateTime.Now).ToString("dd/MM/yyyy");


            using (var db = new HRDataEntities())
            {

                var parameters = new object[] { objExp.ClientId, Convert.ToDateTime(objExp.FromDate, culture), Convert.ToDateTime(objExp.ToDate, culture), };
                var data = db.Database.SqlQuery<ExpenseData>("SP_ExpancePurchase1 {0},{1},{2}", parameters).ToList();
                objExp.ExpenseList = data;
            }



            return View(objExp);

        }

        public JsonResult GetDataSearchExpansePurchase(int id)
        {
            var emp = db.Database.SqlQuery<ExpenseData>("sp_searchExpancePurchase " + id).ToList();
            return Json(emp, JsonRequestBehavior.AllowGet);
        }


        #endregion



    }
}
