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
using System.Globalization;
using System.Web.Routing;
using System.Data.Entity;
using HRModel.Login;
using System.Data;
using HR.CalibreWebSol.Models;
using RestSharp;
using Newtonsoft.Json;
using System.Net;
using System.Text;

namespace HR.CalibreWebSol.Controllers
{
    [SessionTimeout]
    public class AttendanceController : ApplicationController<UserDetail_Entity, Role>
    {
        // GET: Attendance
        IFormatProvider culture = new CultureInfo("en-GB", true);
        HRDataEntities db = new HRDataEntities();
        public ActionResult Index()
        {
            return View();
        }
        #region Update Additional Time By Admin
        public ActionResult AdditionalTime(AdditionalTimeModel obj)
        {
            int EmployeeId = Convert.ToInt32(UserEntity.UserID);
            ModelState.Clear();

            if (obj.FromDate == null)
                obj.FromDate = DateTime.Now.ToString("dd/MM-yyyy");
            if (obj.ToDate == null)
                obj.ToDate = DateTime.Now.ToString("dd/MM-yyyy");

            using (var db = new HRDataEntities())
            {
                int?[] arrId = { 1, 2 };
                ViewBag.EmpId = new SelectList(db.tbl_UserDetail.Where(x => x.IsActive == 1 && x.InJob == 1 && arrId.Contains(x.UserType)).OrderBy(x => x.EmpName).ToList(), "EmpId", "EmpName", obj.EmpId);
            }
            if (!string.IsNullOrEmpty(obj.Search))
            {
                DateTime? FromDate = null;
                DateTime? ToDate = null;
                if (obj.FromDate != null)
                    FromDate = Convert.ToDateTime(obj.FromDate, culture);

                if (obj.ToDate != null)
                    ToDate = Convert.ToDateTime(obj.ToDate, culture);

                HR.DBService.Repositories.AttendanceRepository Ats = new DBService.Repositories.AttendanceRepository();
                obj.AttendanceTimeLists = Ats.GetUserAttendaneListForTime(obj.EmpId, FromDate, ToDate);

            }

            return View(obj);
        }
        [HttpPost]
        public ActionResult AdditionalTime(AdditionalTimeModel obj, string SaveAll)
        {
            HR.DBService.Repositories.AttendanceRepository UInfo = new DBService.Repositories.AttendanceRepository();
            if (SaveAll == "saveall")
            {
                if (obj.AttendanceTimeLists != null)
                {
                    string Result = UInfo.InsertUpdateAdditionalTime(obj, Convert.ToInt32(UserEntity.UserID));
                    TempData["msg"] = Result;
                }
            }
            //return RedirectToAction("AdditionalTime", "Attendance");
            return Redirect(Request.UrlReferrer.AbsoluteUri);
        }

        #endregion
        #region User Holiday  Detail By Admin
        public ActionResult UserHoliDay(UserHolidayModel obj)
        {
            int EmployeeId = Convert.ToInt32(UserEntity.UserID);
            ViewBag.SearchHolidayType = new SelectList(SharedDropDown.GetSearchHolidayType(), "Value", "Text", obj.SearchHolidayType).ToList();
            ViewBag.DDYear = new SelectList(SharedDropDown.GetYear().Where(x => Convert.ToInt32(x.Value) <= DateTime.Now.Year), "Value", "Text").ToList();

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
                //    obj.DDMonth = DateTime.Now.Month;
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
                ViewBag.DDMonth = new SelectList(SharedDropDown.GetMonth(), "Value", "Text", obj.DDMonth).ToList();
            }
            using (var db = new HRDataEntities())
            {
                int?[] arrId = { 1, 2 };
                ViewBag.EmpId = new SelectList(db.tbl_UserDetail.Where(x => x.IsActive == 1 && x.InJob == 1 && arrId.Contains(x.UserType)).OrderBy(x => x.EmpName).ToList(), "EmpId", "EmpName", obj.EmpId);
            }
            if (!string.IsNullOrEmpty(obj.Search))
            {
                DateTime dt = System.DateTime.Now;
                string Months = Convert.ToString(obj.DDMonth);

                string dts = "01-" + (Months.Length == 1 ? "0" + Months : Months) + "-" + Convert.ToString(obj.DDYear);
                dt = Convert.ToDateTime(dts, culture);
                HR.DBService.Repositories.AttendanceRepository Ats = new DBService.Repositories.AttendanceRepository();
                obj.UserHolidayLists = Ats.GetUserHoliDayList(obj.EmpId, obj.DDMonth, obj.DDYear, dt, obj.SearchHolidayType);
                //var parameter = new object[] { obj.EmpId, obj.DDMonth,obj.DDYear,dt};
                //obj.UserHolidayLists = db.Database.SqlQuery<UserHolidayList>("Sp_GetUserHoliDayListById {0},{1},{2},{3}", parameter).ToList();
            }

            return View(obj);
        }
        [HttpPost]
        public ActionResult UserHoliDay(UserHolidayModel obj, string SaveAll)
        {
            HR.DBService.Repositories.AttendanceRepository UInfo = new DBService.Repositories.AttendanceRepository();
            if (SaveAll == "saveall")
            {
                if (obj.UserHolidayLists != null)
                {
                    string Result = UInfo.InsertUpdateHoliday(obj, Convert.ToInt32(UserEntity.UserID), OfficeEntity.IpAddress);
                    TempData["msg"] = Result;
                }
            }
            //return RedirectToAction("UserHoliDay", "Attendance");
            return Redirect(Request.UrlReferrer.AbsoluteUri);
        }
        public ActionResult InsertUserHolidayAtLink()
        {
            HRDataEntities dbb = new HRDataEntities();

            var parameter = new object[] { UserEntity.UserID, OfficeEntity.IpAddress };
            var res = dbb.Database.SqlQuery<int>("Sp_InsertUserHolidayByLink {0},{1}", parameter).FirstOrDefault();

            TempData["Msg"] = "Record inserted successfully";
            return Redirect(Request.UrlReferrer.AbsoluteUri);
        }
        #endregion
        #region User Holiday   Detail To ALl Emp By Admin
        public ActionResult UserHoliDayE(UserHolidayModel obj)
        {
            int EmployeeId = Convert.ToInt32(UserEntity.UserID);
            HR.DBService.Repositories.AdminRepository AdminRepository = new DBService.Repositories.AdminRepository();
            ViewBag.Pertainto = AdminRepository.GetHolidayTypeWithOther(null);

            ViewBag.DDYear = new SelectList(SharedDropDown.GetYear().Where(x => Convert.ToInt32(x.Value) <= DateTime.Now.Year), "Value", "Text").ToList();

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
            using (var db = new HRDataEntities())
            {
                int?[] arrId = { 1, 2 };
                //                ViewBag.EmpId = new SelectList(db.tbl_UserDetail.Where(x => x.IsActive == 1 && x.InJob == 1 && arrId.Contains(x.UserType)).OrderBy(x => x.EmpName).ToList(), "EmpId", "EmpName", obj.EmpId);
                var parameterd = new object[] { obj.DDMonth, obj.DDYear, Convert.ToInt32(obj.Pertainto) };
                ViewBag.HolidayId = db.Database.SqlQuery<HolidayCateList>("Sp_GetHolidayListFoEmp {0},{1},{2}", parameterd).ToList();
                if (!string.IsNullOrEmpty(obj.Search))
                {
                    obj.ListOfEmpHolidays = (from s in db.tbl_UserDetail.Where(x => x.IsActive == 1 && x.InJob == 1 && arrId.Contains(x.UserType)).OrderBy(x => x.EmpName).ToList()
                                             select new ListOfEmpHoliday
                                             {
                                                 EmpId = s.EmpId,
                                                 EmpName = s.EmpName,// + "(Emp Code: " + s.EmpCode + ")",
                                                 EmpCode = s.EmpCode,
                                                 SelectedEmpId = false,
                                             }).ToList();
                }
            }


            return View(obj);
        }
        public JsonResult GetHolidayIdName(int SubModuleId, int DDMonth, int DDYear)
        {
            List<SelectListItem> PageNameList = new List<SelectListItem>();
            var parameterd = new object[] { DDMonth, DDYear, SubModuleId };
            var HolidayId = db.Database.SqlQuery<HolidayCateList>("Sp_GetHolidayListFoEmp {0},{1},{2}", parameterd).ToList();
            if (HolidayId != null)
            {
                PageNameList = (from s in HolidayId.OrderBy(x => x.Holiday).ToList()
                                select new SelectListItem
                                {
                                    Value = s.HolidayId.ToString(),
                                    Text = s.Holiday,
                                }).ToList();
            }


            return Json(PageNameList, JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ActionResult UserHoliDayE(UserHolidayModel obj, string SaveAll)
        {
            HR.DBService.Repositories.AttendanceRepository UInfo = new DBService.Repositories.AttendanceRepository();
            if (SaveAll == "saveall")
            {
                if (obj.ListOfEmpHolidays != null)
                {
                    string Result = UInfo.InsertUpdateHolidayEmp(obj, Convert.ToInt32(UserEntity.UserID), OfficeEntity.IpAddress);
                    TempData["msg"] = Result;
                }
                else
                {

                }
            }
            //return RedirectToAction("UserHoliDay", "Attendance");
            return Redirect(Request.UrlReferrer.AbsoluteUri);
        }

        #endregion
        #region Mark Attendance
        [HttpGet]
        public ActionResult MarkAttendance(AttReportModel obj, int? id, string cmd, string name)
        {

            obj.EmpId1 = Convert.ToInt32(UserEntity.UserID);
            var parameters1 = new object[] { obj.EmpId1 };
            var reportemp = db.tbl_UserDetail.Where(x => x.ReportingManager == obj.EmpId1).Select(x => x.EmpId).ToList();

            int IsNowMannualRestrictTime = db.sp_IsNowMannualRestrictTime(null).Select(x => x.Value).FirstOrDefault();
            if (IsNowMannualRestrictTime == 1)
            {
                ViewBag.OuttimeSystem = new SelectList(SharedDropDown.GetInTimeTyoe().Where(x => x.Value != "2"), "Value", "Text").ToList();
            }
            else
            {
                ViewBag.OuttimeSystem = new SelectList(SharedDropDown.GetInTimeTyoe(), "Value", "Text").ToList();
            }
            obj.ActivityList = null;

            #region In Out time
            #region TimeNotOver
            DateTime Today = System.DateTime.Now.Date;

            var TimeNotOverFirst = db.Sp_TimeNotOver("G", obj.EmpId1).FirstOrDefault();

            if (TimeNotOverFirst != null && TimeNotOverFirst.TimeOver != 1)
            {
                ViewBag.TimeNotOverFirst = "YesNotOver";
            }
            var TimeNotOverFirst2 = db.Sp_TimeNotOver("GG", obj.EmpId1).FirstOrDefault();
            if (TimeNotOverFirst2 != null)
            {
                ViewBag.TimeNotOverFirst2 = "YesNotOver2";
            }


            var TimeNotOverOutTime = db.Sp_TimeNotOver("O", obj.EmpId1).FirstOrDefault();
            if (TimeNotOverOutTime != null)
            {
                ViewBag.TimeNotOverOutTime = "YesOutTime";
            }
            #endregion
            obj.EmpIdOnDailyWork = Convert.ToInt32(UserEntity.UserID);
            var CheckTime = db.Sp_CheckAttendancedetail(obj.EmpId1).OrderByDescending(x => x.InTime).FirstOrDefault();
            if (CheckTime != null)
            {
                ViewBag.CheckinTime = CheckTime.InTime;
                ViewBag.CheckOutTime = CheckTime.OutTime;
                var s = db.tbl_AttendanceDetail.Where(x => x.EmpId == obj.EmpId1).OrderByDescending(x => x.InTime).FirstOrDefault();
                if (s != null)
                {
                    obj.InTime = Convert.ToString(s.InTime);
                    obj.OutTimeLocationId = s.InTimeLocationId;
                    obj.LocationId = s.InTimeLocationId;
                }
            }
            var v1 = db.tbl_AttendanceTimeSpentDetail.Where(x => x.EmpId == obj.EmpId1).OrderByDescending(x => x.InTime).FirstOrDefault();
            if (v1 != null)
            {
                if (v1.TimeOver == Convert.ToInt32(2))
                {
                    ViewBag.CheckOutTime2 = "Yes";
                }
            }

            if (ViewBag.CheckOutTime == null)
            {

                if (id != null && id == 1)
                {
                    ViewBag.OpenPopup = "Yes";
                }
                else if (id != null && id == 2)
                {
                    ViewBag.OpenPopupFirst = "Yes";
                }
            }
            var v = db.tbl_AttendanceDetail.Where(x => x.EmpId == obj.EmpId && DbFunctions.TruncateTime(x.WrkDate) == DbFunctions.TruncateTime(DateTime.Now)).FirstOrDefault();
            #endregion

            ViewBag.LocationId = new SelectList(db.tbl_WorkLocationMaster, "LocationId", "LocationName", obj.OutTimeLocationId);
            obj.TodayDateTime = (DateTime.Now).ToString("HH:mm");
            ModelState.Clear();
            return View(obj);
        }
        [HttpPost]
        public ActionResult MarkAttendance(AttReportModel obj, int? id, string cmd)
        {
            // when Change in this also Chaange in Service
            int EmployeeId = Convert.ToInt32(Session["UserID"]);
            obj.EmpId = EmployeeId;
            DateTime NotificationOutTime;
            DateTime? OutTimeTime = null;
            string BodyMessage;
            obj.OuttimeSystem = 1;
            if (cmd == "Intime")
            {
                DateTime? ForInTime = null;
                DateTime today = System.DateTime.Now;
                obj.OuttimeSystem = 1;
                if (obj.OuttimeSystem == 1)
                {
                    obj.InTime = Convert.ToString(System.DateTime.Now);
                    ForInTime = DateTime.Now;
                    NotificationOutTime = Convert.ToDateTime(System.DateTime.Now);
                }
                else
                {
                    obj.InTime = Convert.ToString(obj.InTime);
                    ForInTime = Convert.ToDateTime(obj.InTime, culture);
                    NotificationOutTime = Convert.ToDateTime(ForInTime, culture);
                }
                obj.WrkDate = Convert.ToString(System.DateTime.Now);
                var v = db.tbl_AttendanceDetail.Where(x => x.EmpId == obj.EmpId && x.TimeOver == 1 && DbFunctions.TruncateTime(x.WrkDate) == DbFunctions.TruncateTime(System.DateTime.Now)).FirstOrDefault();
                if (v == null)
                {
                    tbl_AttendanceDetail objuser = new tbl_AttendanceDetail()
                    {
                        ID = obj.ID,
                        EmpId = obj.EmpId,
                        InTime = ForInTime,
                        InTimeIPAddress = HttpContext.Request.UserHostAddress,
                        WrkDate = ForInTime,
                        InTimeLatLong = obj.gUILatitude + " , " + obj.gUILongitude,
                        InTimeCurrentLocation = obj.gUILocation,
                        InTimeLocationId = obj.LocationId,
                        Status1 = "Half Day",
                        Attendancetype = obj.OuttimeSystem,
                        AtttendanceMarkBy = "Self",
                    };
                    db.tbl_AttendanceDetail.Add(objuser);
                    db.SaveChanges();
                    //var CheckLocation = db.tbl_TempEmployeeLocationReport.Where(x => x.Date == DbFunctions.TruncateTime(DateTime.Now) && x.EmpId == obj.EmpId).FirstOrDefault();
                    //if (CheckLocation != null && CheckLocation.LocationId != obj.LocationId && obj.LocationId != 99)
                    //{
                    //    CheckLocation.LocationId = obj.LocationId;
                    //    CheckLocation.UpdateBy = UserEntity.UserID;
                    //    CheckLocation.UpdateDate = DateTime.Now;
                    //    db.Entry(CheckLocation).State = EntityState.Modified;
                    //    db.SaveChanges();
                    //}
                }
                tbl_AttendanceTimeSpentDetail objTSD = new tbl_AttendanceTimeSpentDetail()
                {
                    ID = obj.ID,
                    EmpId = obj.EmpId,
                    InTime = ForInTime,
                    WrkDate = ForInTime,
                };
                db.tbl_AttendanceTimeSpentDetail.Add(objTSD);
                db.SaveChanges();

                //var LeaveCheck = db.tbl_LeaveDetailMaster.Where(x => DbFunctions.TruncateTime(x.FromDate) == DbFunctions.TruncateTime(DateTime.Now) && x.EmpId == UserEntity.UserID && (x.Status == 1 || x.Status == 2)).FirstOrDefault();
                //if (LeaveCheck != null)
                //{
                //    if (LeaveCheck.LeaveFor == 1 && DateTime.Now.TimeOfDay > Convert.ToDateTime("12:00").TimeOfDay)
                //    {
                //        LeaveCheck.LeaveFor = 2;
                //        LeaveCheck.Status = 2;
                //        LeaveCheck.ApproveRejectCumment = "Change at InTime";
                //        LeaveCheck.ApproveRejectBy = UserEntity.UserID;
                //        LeaveCheck.ApproveRejectOn = DateTime.Now;
                //        db.Entry(LeaveCheck).State = EntityState.Modified;
                //        db.SaveChanges();
                //    }
                //    else if (LeaveCheck.LeaveFor == 2 && DateTime.Now.TimeOfDay < Convert.ToDateTime("11:00").TimeOfDay)
                //    {
                //        LeaveCheck.Status = 3;
                //        LeaveCheck.ApproveRejectCumment = "Withdraw by system at Intime";
                //        LeaveCheck.ApproveRejectBy = UserEntity.UserID;
                //        LeaveCheck.ApproveRejectOn = DateTime.Now;
                //        db.Entry(LeaveCheck).State = EntityState.Modified;
                //        db.SaveChanges();
                //    }
                //}

                #region PushNotification
                var Location = db.tbl_WorkLocationMaster.Where(x => x.LocationId == obj.LocationId).FirstOrDefault();
                var GetIntTimedetail = db.tbl_AttendanceDetail.Where(x => x.EmpId == obj.EmpId && DbFunctions.TruncateTime(x.WrkDate) == DbFunctions.TruncateTime(today)).OrderByDescending(y => y.ID).FirstOrDefault();
                var InTimedate = GetIntTimedetail.InTime;
                var eID = db.tbl_UserDetail.Where(x => x.EmpId == obj.EmpId).FirstOrDefault();

                if (eID.Title == 1)
                    BodyMessage = "Mr. " + eID.EmpName + " has marked his In Time at " + Location.LocationName + " on " + today.ToString("dd/M/yyyy", CultureInfo.InvariantCulture) + " at " + NotificationOutTime.ToShortTimeString();
                else if (eID.Title == 2)
                    BodyMessage = "Mrs. " + eID.EmpName + " has marked her In Time at " + Location.LocationName + " on " + today.ToString("dd/M/yyyy", CultureInfo.InvariantCulture) + " at " + NotificationOutTime.ToShortTimeString();
                else
                    BodyMessage = "Miss" + eID.EmpName + " has marked her In Time at " + Location.LocationName + " on " + today.ToString("dd/M/yyyy", CultureInfo.InvariantCulture) + " at " + NotificationOutTime.ToShortTimeString();

                //var SenderData = db.tbl_UserDetail.Where(x => x.EmpId == 1).FirstOrDefault();
                //if (SenderData.EmpId == 1 && SenderData.TokenId != null)
                //{
                //    PushAndroidNotication objp = new PushAndroidNotication();
                //    objp.GetPushNotficationHR(SenderData.TokenId, BodyMessage, "In Time");
                //}
                #endregion
            }
            else
            {

                obj.PreOutTime = Convert.ToString(obj.PreOutTime);
                obj.WrkDate = Convert.ToString(System.DateTime.Now);
                obj.EmpId = obj.EmpId;
                if (obj.TimeOver == 1 && obj.PreOutTime != null && obj.LaterInTime != null)
                {
                    #region Out Time When change location outtime
                    var v = db.tbl_AttendanceDetail.Where(x => x.EmpId == obj.EmpId && DbFunctions.TruncateTime(x.WrkDate) == DbFunctions.TruncateTime(System.DateTime.Now)).OrderByDescending(x => x.InTime).FirstOrDefault();
                    if (obj.OuttimeSystem == 1)
                    {
                        NotificationOutTime = Convert.ToDateTime(System.DateTime.Now);
                    }
                    else
                    {
                        NotificationOutTime = Convert.ToDateTime(obj.OutTime);
                    }
                    obj.ID = v.ID;

                    var flytext = (from x in db.tbl_AttendanceDetail
                                   where x.ID == obj.ID
                                   select x).First();
                    if (flytext != null)
                    {

                        flytext.ID = obj.ID;
                        flytext.EmpId = obj.EmpId;
                        flytext.TimeOver = 2;
                        flytext.OutTimeLocationId = v.InTimeLocationId;
                        flytext.OutTimeIPAddress = HttpContext.Request.UserHostAddress;
                        flytext.OutTime = Convert.ToDateTime(obj.PreOutTime, culture);
                        flytext.Attendancetype = obj.OuttimeSystem;
                        flytext.OutTimeCurrentLocation = obj.gUILocation;
                        flytext.OutTimeLatLong = obj.gUILatitude + " , " + obj.gUILongitude;
                        db.SaveChanges();
                    }

                    var v1 = db.tbl_AttendanceTimeSpentDetail.Where(x => x.EmpId == obj.EmpId && DbFunctions.TruncateTime(x.WrkDate) == DbFunctions.TruncateTime(System.DateTime.Now)).OrderByDescending(x => x.InTime).FirstOrDefault();

                    obj.ID = v1.ID;
                    var flytext1 = (from x in db.tbl_AttendanceTimeSpentDetail
                                    where x.ID == obj.ID
                                    select x).First();
                    if (flytext1 != null)
                    {
                        var Last = db.tbl_AttendanceDetail.Where(x => x.EmpId == obj.EmpId && DbFunctions.TruncateTime(x.WrkDate) == DbFunctions.TruncateTime(System.DateTime.Now)).OrderByDescending(x => x.InTime).FirstOrDefault();
                        if (Last.InTimeLocationId == obj.LocationId)
                        {
                            obj.RemarksDiffrentlocation = null;
                        }
                        flytext1.Remarks = obj.RemarksDiffrentlocation;
                        flytext1.ID = obj.ID;
                        flytext1.EmpId = obj.EmpId;
                        flytext1.OutTime = Convert.ToDateTime(obj.PreOutTime, culture);
                        flytext1.TimeOver = 2;
                        flytext1.Status1 = "Full Day";
                        db.SaveChanges();
                    }
                    var flytext2 = (from x in db.tbl_AttendanceTimeSpentDetail
                                    where x.ID == obj.ID
                                    select x).First();
                    if (flytext2 != null)
                    {
                        flytext2.TimeSpent = db.Database.SqlQuery<LandingModel>("select convert(varchar(5),sum(DateDiff(s, InTime, OutTime))/3600)+':'+convert(varchar(5),sum(DateDiff(s, InTime, OutTime))%3600/60)+':'+convert(varchar(5),(sum(DateDiff(s, InTime, OutTime))%60)) as [TimeSpent] from tbl_AttendanceTimeSpentDetail where ID=" + obj.ID).Select(x => x.TimeSpent).FirstOrDefault();
                        db.SaveChanges();
                    }
                    #endregion
                    #region Out Time When change location intime
                    try
                    {

                        obj.LaterInTime = Convert.ToString(obj.LaterInTime);
                        obj.WrkDate = Convert.ToString(System.DateTime.Now);
                        var v11 = db.tbl_AttendanceDetail.Where(x => x.EmpId == obj.EmpId && x.TimeOver == 1 && DbFunctions.TruncateTime(x.WrkDate) == DbFunctions.TruncateTime(System.DateTime.Now)).FirstOrDefault();
                        if (v11 == null)
                        {
                            tbl_AttendanceDetail objuser = new tbl_AttendanceDetail()
                            {
                                ID = obj.ID,
                                EmpId = obj.EmpId,
                                InTime = Convert.ToDateTime(obj.LaterInTime, culture),
                                InTimeIPAddress = HttpContext.Request.UserHostAddress,
                                WrkDate = Convert.ToDateTime(obj.WrkDate, culture),
                                InTimeLocationId = obj.LocationId,
                                InTimeLatLong = obj.gUILatitude + "," + obj.gUILongitude,
                                InTimeCurrentLocation = obj.gUILocation,
                                Status1 = "Half Day",
                                Attendancetype = obj.OuttimeSystem,
                                AtttendanceMarkBy = "Self",
                            };
                            db.tbl_AttendanceDetail.Add(objuser);
                            db.SaveChanges();
                        }

                        tbl_AttendanceTimeSpentDetail objTSD = new tbl_AttendanceTimeSpentDetail()
                        {
                            ID = obj.ID,
                            EmpId = obj.EmpId,
                            InTime = Convert.ToDateTime(obj.LaterInTime, culture),
                            WrkDate = Convert.ToDateTime(obj.WrkDate, culture),
                        };
                        db.tbl_AttendanceTimeSpentDetail.Add(objTSD);
                        db.SaveChanges();
                    }
                    catch
                    {

                    }
                    var v17 = db.tbl_AttendanceTimeSpentDetail.Where(x => x.EmpId == obj.EmpId && DbFunctions.TruncateTime(x.WrkDate) == DbFunctions.TruncateTime(System.DateTime.Now)).OrderByDescending(x => x.InTime).FirstOrDefault();

                    obj.ID = v17.ID;
                    var flytext11 = (from x in db.tbl_AttendanceTimeSpentDetail
                                     where x.ID == obj.ID
                                     select x).First();
                    if (flytext11 != null)
                    {
                        var Last = db.tbl_AttendanceDetail.Where(x => x.EmpId == obj.EmpId).OrderByDescending(x => x.InTime).FirstOrDefault();
                        if (Last.InTimeLocationId == obj.LocationId)
                        {
                            obj.RemarksDiffrentlocation = null;
                        }
                        flytext11.Remarks = obj.RemarksDiffrentlocation;
                        flytext11.ID = obj.ID;
                        flytext11.EmpId = obj.EmpId;
                        flytext11.OutTime = Convert.ToDateTime(obj.OutTime, culture);
                        flytext11.TimeOver = obj.TimeOver;

                        db.SaveChanges();
                    }
                    var flytext21 = (from x in db.tbl_AttendanceTimeSpentDetail
                                     where x.ID == obj.ID
                                     select x).First();
                    if (flytext21 != null)
                    {
                        flytext21.TimeSpent = db.Database.SqlQuery<LandingModel>("select convert(varchar(5),sum(DateDiff(s, InTime, OutTime))/3600)+':'+convert(varchar(5),sum(DateDiff(s, InTime, OutTime))%3600/60)+':'+convert(varchar(5),(sum(DateDiff(s, InTime, OutTime))%60)) as [TimeSpent] from tbl_AttendanceTimeSpentDetail where ID=" + obj.ID).Select(x => x.TimeSpent).FirstOrDefault();

                        db.SaveChanges();
                    }

                    var v8 = db.tbl_AttendanceDetail.Where(x => x.EmpId == obj.EmpId && DbFunctions.TruncateTime(x.WrkDate) == DbFunctions.TruncateTime(System.DateTime.Now)).OrderByDescending(x => x.InTime).FirstOrDefault();
                    obj.InTime = Convert.ToString(v8.InTime);

                    obj.ID = v8.ID;

                    var flytext8 = (from x in db.tbl_AttendanceDetail
                                    where x.ID == obj.ID
                                    select x).First();
                    if (flytext != null)
                    {
                        flytext8.ID = obj.ID;
                        flytext8.EmpId = obj.EmpId;
                        flytext8.OutTime = Convert.ToDateTime(obj.OutTime, culture);
                        flytext8.TimeOver = obj.TimeOver;
                        flytext8.OutTimeIPAddress = HttpContext.Request.UserHostAddress;
                        flytext8.OutTimeLocationId = obj.OutTimeLocationId;
                        flytext8.OutTimeLocationId = obj.LocationId;
                        flytext8.OutTimeLatLong = obj.gUILatitude + " , " + obj.gUILongitude;
                        flytext8.OutTimeCurrentLocation = obj.gUILocation;
                        flytext8.Attendancetype = obj.OuttimeSystem;
                        db.SaveChanges();
                    }
                    #endregion
                }
                else if (obj.TimeOver == 1)
                {
                    if (obj.OuttimeSystem == 1)
                    {
                        obj.OutTime = Convert.ToString(System.DateTime.Now);
                        OutTimeTime = DateTime.Now;
                        NotificationOutTime = Convert.ToDateTime(System.DateTime.Now);
                    }
                    else
                    {
                        obj.OutTime = Convert.ToString(obj.OutTime);
                        OutTimeTime = Convert.ToDateTime(obj.OutTime, culture);
                        NotificationOutTime = Convert.ToDateTime(obj.OutTime);
                    }
                    #region First Out Time 
                    #region Check
                    var v1 = db.tbl_AttendanceTimeSpentDetail.Where(x => x.EmpId == obj.EmpId && DbFunctions.TruncateTime(x.WrkDate) == DbFunctions.TruncateTime(System.DateTime.Now)).OrderByDescending(x => x.InTime).FirstOrDefault();

                    obj.ID = v1.ID;
                    var flytext1 = (from x in db.tbl_AttendanceTimeSpentDetail
                                    where x.ID == obj.ID
                                    select x).First();
                    if (flytext1 != null)
                    {
                        var Last = db.tbl_AttendanceDetail.Where(x => x.EmpId == obj.EmpId && DbFunctions.TruncateTime(x.WrkDate) == DbFunctions.TruncateTime(System.DateTime.Now)).OrderByDescending(x => x.InTime).FirstOrDefault();
                        if (Last.InTimeLocationId == obj.LocationId)
                        {
                            obj.RemarksDiffrentlocation = null;
                        }
                        flytext1.Remarks = obj.RemarksDiffrentlocation;
                        flytext1.ID = obj.ID;
                        flytext1.EmpId = obj.EmpId;
                        flytext1.OutTime = System.DateTime.Now;// OutTimeTime;
                        flytext1.TimeOver = obj.TimeOver;

                        db.SaveChanges();

                        try
                        {
                            int UserIdOther = Convert.ToInt32(db.tbl_OtherWebsiteEmpId.Where(x => x.EmpId == obj.EmpId && x.WebiteType == "PWD").Select(x => x.UserId).FirstOrDefault());
                            if (UserIdOther != 0)
                            {
                                PWDService.ServiceSoapClient ObjPWD = new PWDService.ServiceSoapClient("ServiceSoap");
                                string TaskDate = DateTime.Now.ToString("yyyy-MM-dd");
                                DataSet ds = ObjPWD.GetUpdateDetail(UserIdOther, TaskDate, "PWDSewaApp", "PWDSewa!$1@7V3*App", "GetLoginDetail");
                                string PWDTask = ds.Tables[0].Rows[0]["TaskDetail"].ToString();
                                var result = db.SP_TempInsertTaskAutometically(obj.EmpId, "PWD", DateTime.Now, PWDTask).FirstOrDefault();
                            }
                        }
                        catch
                        {

                        }
                        try
                        {
                            using (var db = new HRDataEntities())
                            {
                                int UserId_1 = Convert.ToInt32(db.tbl_OtherWebsiteEmpId.Where(x => x.EmpId == obj.EmpId && x.WebiteType == "CPWD").Select(x => x.UserId).FirstOrDefault());
                                if (UserId_1 != 0)
                                {
                                    string UpdationDate = DateTime.Now.ToString("yyyy-MM-dd");
                                    ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12 | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls;
                                    var client = new RestClient(PhysicalFilePath.Link_UpdationStatus);
                                    var request = new RestRequest(Method.GET);
                                    request.AddParameter("UserId", UserId_1);
                                    request.AddParameter("UpdationDate", UpdationDate);
                                    request.AddParameter("OtherSource", "Yes");
                                    IRestResponse Restresponse = client.Execute(request);
                                    string resultjson = Restresponse.Content.ToString();
                                    string CPWDTask = (string)JsonConvert.DeserializeObject(resultjson, typeof(string));
                                    var result = db.SP_TempInsertTaskAutometically(obj.EmpId, "CPWD", DateTime.Now, CPWDTask).FirstOrDefault();
                                }
                            }
                        }
                        catch
                        {

                        }
                    }
                    var flytext2 = (from x in db.tbl_AttendanceTimeSpentDetail
                                    where x.ID == obj.ID
                                    select x).First();
                    if (flytext2 != null)
                    {
                        flytext2.TimeSpent = db.Database.SqlQuery<LandingModel>("select convert(varchar(5),sum(DateDiff(s, InTime, OutTime))/3600)+':'+convert(varchar(5),sum(DateDiff(s, InTime, OutTime))%3600/60)+':'+convert(varchar(5),(sum(DateDiff(s, InTime, OutTime))%60)) as [TimeSpent] from tbl_AttendanceTimeSpentDetail where ID=" + obj.ID).Select(x => x.TimeSpent).FirstOrDefault();

                        db.SaveChanges();
                    }

                    var v = db.tbl_AttendanceDetail.Where(x => x.EmpId == obj.EmpId && DbFunctions.TruncateTime(x.WrkDate) == DbFunctions.TruncateTime(System.DateTime.Now)).OrderByDescending(x => x.InTime).FirstOrDefault();
                    obj.InTime = Convert.ToString(v.InTime);

                    obj.ID = v.ID;

                    var flytext = (from x in db.tbl_AttendanceDetail
                                   where x.ID == obj.ID
                                   select x).First();
                    if (flytext != null)
                    {
                        flytext.ID = obj.ID;
                        flytext.EmpId = obj.EmpId;
                        flytext.OutTime = Convert.ToDateTime(obj.OutTime, culture); //OutTimeTime;
                        flytext.TimeOver = obj.TimeOver;
                        flytext.OutTimeIPAddress = HttpContext.Request.UserHostAddress;
                        flytext.OutTimeLocationId = obj.OutTimeLocationId;
                        flytext.OutTimeLocationId = obj.LocationId;
                        flytext.Attendancetype = obj.OuttimeSystem;
                        flytext.OutTimeLatLong = obj.gUILatitude + " , " + obj.gUILongitude;
                        flytext.Attendancetype = obj.OuttimeSystem;
                        flytext.OutTimeCurrentLocation = obj.gUILocation;
                        db.SaveChanges();
                    }
                    #endregion
                    #endregion


                }
                else
                {
                    if (obj.OuttimeSystem == 1)
                    {
                        obj.OutTime = Convert.ToString(System.DateTime.Now);
                        OutTimeTime = DateTime.Now;
                        NotificationOutTime = Convert.ToDateTime(System.DateTime.Now);

                    }
                    else
                    {
                        obj.OutTime = Convert.ToString(obj.OutTime);
                        OutTimeTime = Convert.ToDateTime(obj.OutTime, culture);
                        NotificationOutTime = Convert.ToDateTime(obj.OutTime);
                    }
                    #region Out Time When Time Is Not Over
                    var v = db.tbl_AttendanceDetail.Where(x => x.EmpId == obj.EmpId && DbFunctions.TruncateTime(x.WrkDate) == DbFunctions.TruncateTime(System.DateTime.Now)).OrderByDescending(x => x.InTime).FirstOrDefault();

                    obj.ID = v.ID;

                    var flytext = (from x in db.tbl_AttendanceDetail
                                   where x.ID == obj.ID
                                   select x).First();
                    if (flytext != null)
                    {

                        flytext.ID = obj.ID;
                        flytext.EmpId = obj.EmpId;
                        flytext.TimeOver = obj.TimeOver;
                        flytext.OutTimeLocationId = obj.OutTimeLocationId;
                        flytext.OutTimeIPAddress = HttpContext.Request.UserHostAddress;
                        flytext.OutTime = Convert.ToDateTime(obj.OutTime, culture);// OutTimeTime;
                        flytext.Attendancetype = obj.OuttimeSystem;
                        flytext.OutTimeLatLong = obj.gUILatitude + " , " + obj.gUILongitude;
                        flytext.OutTimeCurrentLocation = obj.gUILocation;
                        db.SaveChanges();
                    }

                    var v1 = db.tbl_AttendanceTimeSpentDetail.Where(x => x.EmpId == obj.EmpId && DbFunctions.TruncateTime(x.WrkDate) == DbFunctions.TruncateTime(System.DateTime.Now)).OrderByDescending(x => x.InTime).FirstOrDefault();

                    obj.ID = v1.ID;
                    var flytext1 = (from x in db.tbl_AttendanceTimeSpentDetail
                                    where x.ID == obj.ID
                                    select x).First();
                    if (flytext1 != null)
                    {
                        var Last = db.tbl_AttendanceDetail.Where(x => x.EmpId == obj.EmpId && DbFunctions.TruncateTime(x.WrkDate) == DbFunctions.TruncateTime(System.DateTime.Now)).OrderByDescending(x => x.InTime).FirstOrDefault();
                        if (Last.InTimeLocationId == obj.LocationId)
                        {
                            obj.RemarksDiffrentlocation = null;
                        }
                        flytext1.Remarks = obj.RemarksDiffrentlocation;
                        flytext1.ID = obj.ID;
                        flytext1.EmpId = obj.EmpId;
                        flytext1.OutTime = Convert.ToDateTime(obj.OutTime, culture); //OutTimeTime;
                        flytext1.TimeOver = obj.TimeOver;
                        flytext1.Status1 = "Full Day";
                        db.SaveChanges();
                    }
                    var flytext2 = (from x in db.tbl_AttendanceTimeSpentDetail
                                    where x.ID == obj.ID
                                    select x).First();
                    if (flytext2 != null)
                    {
                        flytext2.TimeSpent = db.Database.SqlQuery<LandingModel>("select convert(varchar(5),sum(DateDiff(s, InTime, OutTime))/3600)+':'+convert(varchar(5),sum(DateDiff(s, InTime, OutTime))%3600/60)+':'+convert(varchar(5),(sum(DateDiff(s, InTime, OutTime))%60)) as [TimeSpent] from tbl_AttendanceTimeSpentDetail where ID=" + obj.ID).Select(x => x.TimeSpent).FirstOrDefault();
                        db.SaveChanges();
                    }
                    #endregion


                }

                #region Send Notification
                var dt = db.tbl_AttendanceDetail.Where(x => x.EmpId == obj.EmpId).OrderByDescending(y => y.ID).FirstOrDefault();
                var Location = db.tbl_WorkLocationMaster.Where(x => x.LocationId == obj.LocationId).FirstOrDefault();
                var emp = db.tbl_UserDetail.Where(x => x.EmpId == obj.EmpId).FirstOrDefault();
                if (emp.Title == 1)
                    BodyMessage = "Mr. " + emp.EmpName + " has marked his Out Time at " + Location.LocationName + " on " + NotificationOutTime.ToString("dd/M/yyyy", CultureInfo.InvariantCulture) + " at " + NotificationOutTime.ToShortTimeString();
                else if (emp.Title == 2)
                    BodyMessage = "Mrs. " + emp.EmpName + " has marked her Out Time at " + Location.LocationName + " on " + NotificationOutTime.ToString("dd/M/yyyy", CultureInfo.InvariantCulture) + " at " + NotificationOutTime.ToShortTimeString();
                else
                    BodyMessage = "Miss " + emp.EmpName + " has marked her Out Time at " + Location.LocationName + " on " + NotificationOutTime.ToString("dd/M/yyyy", CultureInfo.InvariantCulture) + " at " + NotificationOutTime.ToShortTimeString();

                //var SenderData = db.tbl_UserDetail.Where(x => x.EmpId == 1).FirstOrDefault();
                //if (SenderData.EmpId == 1 && SenderData.TokenId != null)
                //{
                //    PushAndroidNotication objp = new PushAndroidNotication();
                //    objp.GetPushNotficationHR(SenderData.TokenId, BodyMessage, "Out Time");
                //}
                #endregion
            }
            ViewBag.LocationId = new SelectList(db.tbl_WorkLocationMaster, "LocationId", "LocationName");
            return RedirectToAction("MarkAttendance/0", "Attendance");
        }
        public JsonResult CheckLocation(int? EmpId)
        {
            var Result = db.tbl_WorkLocationMaster.Where(x => x.LocationId == 1).Select(y => new
            {
                y.LocationId,
                y.LocationName

            }).FirstOrDefault();

            return Json(Result, JsonRequestBehavior.AllowGet);
        }
        #endregion
        #region Attendance Report for User
        public ActionResult AttendanceReport(AttReportModel obj, int? id, string cmd, string name)
        {
            obj.EmpId1 = Convert.ToInt32(UserEntity.UserID);
            try
            {
                obj.AttendanceReportList = new List<AttReportReport>();
                ViewBag.Search = new SelectList(SharedDropDown.AttendanceReportType(), "Value", "Text", obj.Status1);
                if (obj.Status1 == null)
                    obj.Status1 = "2";
                DateTime? FromDate = null;
                DateTime? ToDate = null;
                if (obj.FromDate != null)
                    FromDate = Convert.ToDateTime(obj.FromDate, culture);

                if (obj.ToDate != null)
                    ToDate = Convert.ToDateTime(obj.ToDate, culture);
                if (cmd == "Search")
                {

                    HR.DBService.Repositories.AttendanceRepository ATR = new DBService.Repositories.AttendanceRepository();

                    obj.AttendanceReportList = ATR.GetLoginUserAttendanceReport(obj.EmpId1, Convert.ToInt32(UserEntity.UserID), obj.Status1, FromDate, ToDate);
                    obj.SearchRecord = "No Record";
                }
                using (var db = new HRDataEntities())
                {
                    ViewBag.LocationId = new SelectList(db.tbl_WorkLocationMaster, "LocationId", "LocationName", obj.OutTimeLocationId);
                }
                ModelState.Clear();
                return View(obj);
            }
            catch (Exception ex)
            {
                string error = ex.Message;
                return View(obj);
            }
        }
        #endregion
        #region Update Out Time
        [HttpGet]
        public ActionResult UpdatePendingOutTime(OuttimeModel obj, string SearchString)
        {
            int EmployeeId = Convert.ToInt32(UserEntity.UserID);
            ViewBag.OutTime_HH = new SelectList(SharedDropDown.GetHours(), "Value", "Text");
            ViewBag.OutTime_MM = new SelectList(SharedDropDown.GetMinutes(), "Value", "Text");
            ViewBag.OutTime_TT = new SelectList(SharedDropDown.GetAMPM(), "Value", "Text");
            // ViewBag.Out_LocationId = new SelectList(db.tbl_WorkLocationMaster, "LocationId", "LocationName");
            ViewBag.CheckOutTimeP = db.SP_GetPendingOutTimeList(obj.ID, EmployeeId, null, null, obj.OutTimeRemarks, obj.OutTimeIPAddress, obj.TimeOver, obj.InTimeLocationId, obj.OutTimeLocationId, obj.Status1, 1, null, null, "S").ToList();
            {
                var D2 = db.SP_GetPendingOutTimeList(obj.ID, EmployeeId, null, null, obj.OutTimeRemarks, obj.OutTimeIPAddress, obj.TimeOver, obj.InTimeLocationId, obj.OutTimeLocationId, obj.Status1, 1, null, null, "L").ToList();
                obj.OutTimePendingList = (from s in D2
                                          select new OutTimependinglist
                                          {
                                              ID = s.ID,
                                              EmpName = s.EmpName,
                                              EmpId = s.EmpId,
                                              InTime = s.InTime,
                                              WrkDate = s.WrkDate,
                                              InTimeLocationId = s.InTimeLocationId,
                                              TimeOver = Convert.ToInt32(s.TimeOver),
                                              OutTimeLocationId = s.InTimeLocationId,
                                              Status1 = s.Status1,
                                              InTimeLocation = s.InTimeLocation,
                                              OutTimeLocation = s.OutTimeLocation,
                                          }).ToList();
                //obj.OutTimePendingList = null;
                ViewBag.OutTimeLocationId = new SelectList(db.tbl_WorkLocationMaster, "LocationId", "LocationName", obj.OutTimeLocationId);
            }
            //TempData["msg"] = "This link is disable, please contact to administrator.";

            return View(obj);
        }
        [HttpPost]
        public ActionResult UpdatePendingOutTime(OuttimeModel obj)
        {
            try
            {
                for (int i = 0; i <= obj.OutTimePendingList.Count - 1; i++)
                {
                    obj.OutTimePendingList[i].OutTime = obj.OutTimePendingList[i].OutTime_HH + ":" + obj.OutTimePendingList[i].OutTime_MM + " " + obj.OutTimePendingList[i].OutTime_TT;
                    if (obj.OutTimePendingList[i].OutTime != null)
                    {
                        string OT = obj.OutTimePendingList[i].OutTime == "dd/mm/yyyy" ? null : obj.OutTimePendingList[i].OutTime == "" ? null : obj.OutTimePendingList[i].OutTime;
                        DateTime? OutTime = new DateTime();
                        if (OT != null)
                            OutTime = Convert.ToDateTime(obj.OutTimePendingList[i].WrkDate + " " + OT, culture);
                        else
                            OutTime = null;
                        obj.OutTimePendingList[i].OutTimeIPAddress = HttpContext.Request.UserHostAddress;
                        obj.OutTimePendingList[i].TimeOver = 1;
                        var rst = db.SP_GetPendingOutTimeList(obj.OutTimePendingList[i].ID, obj.OutTimePendingList[i].EmpId, null, OutTime, null, obj.OutTimePendingList[i].OutTimeIPAddress, 1, null, obj.OutTimePendingList[i].OutTimeLocationId, null, 1, null, null, "U").FirstOrDefault();
                        int EmpId = obj.OutTimePendingList[i].EmpId;
                        int UId = obj.OutTimePendingList[i].ID;
                        if (!string.IsNullOrEmpty(obj.gUILocation) && !string.IsNullOrEmpty(obj.gUILatitude) && !string.IsNullOrEmpty(obj.gUILongitude))
                        {
                            var cul = db.tbl_AttendanceDetail.Where(x => x.ID == UId && x.EmpId == EmpId).FirstOrDefault();
                            cul.OutTimeCurrentLocation = obj.gUILocation;
                            cul.OutTimeLatLong = obj.gUILatitude + "," + obj.gUILongitude;
                            db.Entry(cul).State = EntityState.Modified;
                            db.SaveChanges();
                        }


                        DateTime workdate = Convert.ToDateTime(obj.OutTimePendingList[i].WrkDate, culture);
                        var v1 = db.tbl_AttendanceTimeSpentDetail.Where(x => x.EmpId == EmpId && x.WrkDate == workdate).FirstOrDefault();
                        int IDD = v1.ID;
                        DateTime intime = Convert.ToDateTime(v1.InTime, culture);
                        DateTime myTimeIntime = default(DateTime).Add(intime.TimeOfDay);
                        DateTime outtime = Convert.ToDateTime(obj.OutTimePendingList[i].OutTime, culture);
                        DateTime myTimeOuttime = default(DateTime).Add(outtime.TimeOfDay);
                        TimeSpan duration = myTimeOuttime.Subtract(myTimeIntime);
                        string Fstatus = "Half Day";
                        var rst1 = db.SP_GetPendingOutTimeList(IDD, Convert.ToInt32(UserEntity.UserID), null, OutTime, null, null, 1, null, null, null, null, duration, Fstatus, "Z").FirstOrDefault();

                        try
                        {
                            int UserId_1 = Convert.ToInt32(db.tbl_OtherWebsiteEmpId.Where(x => x.EmpId == EmpId && x.WebiteType == "PWD").Select(x => x.UserId).FirstOrDefault());
                            if (UserId_1 != 0)
                            {
                                PWDService.ServiceSoapClient ObjPWD = new PWDService.ServiceSoapClient("ServiceSoap");
                                string UpdationDate = Convert.ToDateTime(obj.OutTimePendingList[i].WrkDate, culture).ToString("yyyy-MM-dd");
                                DataSet ds = ObjPWD.GetUpdateDetail(UserId_1, UpdationDate, "PWDSewaApp", "PWDSewa!$1@7V3*App", "GetLoginDetail");
                                string PWDTask = ds.Tables[0].Rows[0]["TaskDetail"].ToString();
                                var rst2 = db.SP_TempInsertTaskAutometically(EmpId, "PWD", Convert.ToDateTime(obj.OutTimePendingList[i].WrkDate, culture), PWDTask).FirstOrDefault();
                            }
                        }
                        catch
                        {

                        }
                        try
                        {
                            using (var db = new HRDataEntities())
                            {
                                int UserId_1 = Convert.ToInt32(db.tbl_OtherWebsiteEmpId.Where(x => x.EmpId == EmpId && x.WebiteType == "CPWD").Select(x => x.UserId).FirstOrDefault());
                                if (UserId_1 != 0)
                                {
                                    string UpdationDate = Convert.ToDateTime(obj.OutTimePendingList[i].WrkDate, culture).ToString("yyyy-MM-dd");
                                    ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12 | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls;
                                    var client = new RestClient(PhysicalFilePath.Link_UpdationStatus);
                                    var request = new RestRequest(Method.GET);
                                    request.AddParameter("UserId", UserId_1);
                                    request.AddParameter("UpdationDate", UpdationDate);
                                    request.AddParameter("OtherSource", "Yes");
                                    IRestResponse Restresponse = client.Execute(request);
                                    string resultjson = Restresponse.Content.ToString();
                                    string CPWDTask = (string)JsonConvert.DeserializeObject(resultjson, typeof(string));
                                    var result = db.SP_TempInsertTaskAutometically(EmpId, "CPWD", Convert.ToDateTime(obj.OutTimePendingList[i].WrkDate, culture), CPWDTask).FirstOrDefault();
                                }
                            }
                        }
                        catch
                        {

                        }


                        try
                        {
                            using (var db = new HRDataEntities())
                            {
                                string Date = obj.OutTimePendingList[i].WrkDate;
                                int EmployeeId = EmpId;

                                var EmpData = db.tbl_UserDetail.Where(x => x.EmpId == EmployeeId).FirstOrDefault();
                                var ReportingManagerData = db.tbl_UserDetail.Where(x => x.EmpId == EmpData.ReportingManager).FirstOrDefault();
                                var AdminData = db.tbl_UserDetail.Where(x => x.EmpId == 1).FirstOrDefault();

                                string Performance = ""; string TaskId_InProgress = ""; string TaskId_PendingForTesting = ""; string TaskId_PendingForLive = "";
                                #region Performance Required
                                var tbl = db.tbl_InTimeOutTimeRules.Where(x => x.EmpId == EmployeeId).FirstOrDefault();
                                if (tbl != null)
                                {
                                    decimal Sys_Percentage_1 = 0; decimal PerRequired_1 = 0;
                                    int PerRequired = 0;
                                    string Sys_Percentage = "0";
                                    PerRequired = Convert.ToInt32(tbl.Per_Required);
                                    //var EmpRerformance = db.Sp_GetPeriodMaster(Convert.ToDateTime(Date, culture)).FirstOrDefault();
                                    //var DateFrom = EmpRerformance.PeriodFrom;
                                    var Rerfomanceval = db.Sp_GetAttendanceForMonth_Adhoc(Convert.ToDateTime(Date, culture), Convert.ToDateTime(Date, culture), EmployeeId, 1).FirstOrDefault();
                                    Sys_Percentage = (Rerfomanceval == null ? "0" : Rerfomanceval.Efficiency);
                                    if (PerRequired != 0)
                                    {
                                        try
                                        {
                                            Sys_Percentage_1 = Convert.ToDecimal(Sys_Percentage);
                                            PerRequired_1 = Convert.ToDecimal(PerRequired);
                                        }
                                        catch
                                        {
                                            Sys_Percentage_1 = 0;
                                            PerRequired_1 = 0;
                                        }
                                    }
                                    else
                                    {
                                        Sys_Percentage_1 = 0;
                                        PerRequired_1 = 0;
                                    }
                                    Performance = (Sys_Percentage_1 == 0 ? "" : Sys_Percentage_1.ToString()) + " / " + (PerRequired_1 == 0 ? "" : PerRequired_1.ToString());
                                }
                                #endregion
                                #region In Progress
                                var InProgresslist = db.sp_GetInProgressList_InMail(EmployeeId).ToList();
                                if (InProgresslist != null && InProgresslist.Count > 0)
                                {
                                    var Sb_TaskId = new StringBuilder();
                                    for (int xxxx = 0; xxxx <= InProgresslist.Count - 1; xxxx++)
                                    {
                                        Sb_TaskId.Append(InProgresslist[xxxx].WorkId.ToString() + ", ");
                                    }
                                    TaskId_InProgress = Sb_TaskId.ToString().Substring(0, Sb_TaskId.Length - 2);
                                }
                                else
                                {
                                    TaskId_InProgress = "";
                                }
                                #endregion
                                #region Pending for Testing
                                var pendingtestinglist = db.Sp_GetPedingForTaskList_InMail(EmployeeId).ToList();
                                if (pendingtestinglist != null && pendingtestinglist.Count > 0)
                                {
                                    var Sb_TaskId = new StringBuilder();
                                    for (int a = 0; a <= pendingtestinglist.Count - 1; a++)
                                    {
                                        Sb_TaskId.Append(pendingtestinglist[a].WorkId.ToString() + ", ");
                                    }
                                    TaskId_PendingForTesting = Sb_TaskId.ToString().Substring(0, Sb_TaskId.Length - 2);
                                }
                                else
                                {
                                    TaskId_PendingForTesting = "";
                                }
                                #endregion
                                #region Pending for Live
                                var pendingLivelist = db.Sp_GetPedingForLiveList_InMail(EmployeeId).ToList();
                                if (pendingLivelist != null && pendingLivelist.Count > 0)
                                {
                                    var Sb_TaskId = new StringBuilder();
                                    for (int b = 0; b <= pendingLivelist.Count - 1; b++)
                                    {
                                        Sb_TaskId.Append(pendingLivelist[b].WorkId.ToString() + ", ");
                                    }
                                    TaskId_PendingForLive = Sb_TaskId.ToString().Substring(0, Sb_TaskId.Length - 2);
                                }
                                else
                                {
                                    TaskId_PendingForLive = "";
                                }
                                #endregion


                                var WorkData = db.Sp_DailyReportWorkList(EmployeeId, Convert.ToDateTime(Date, culture)).ToList();
                                string Data_1 = WorkData.Where(x => x.TypeId == 1).Select(x => x.Description).FirstOrDefault();//Task Completion
                                string Data_2 = WorkData.Where(x => x.TypeId == 5).Select(x => x.Description).FirstOrDefault();//Reason for not creation
                                string Data_3 = Performance;//% Performance
                                string Data_4 = WorkData.Where(x => x.TypeId == 6).Select(x => x.Description).FirstOrDefault();//Reason for low performance
                                string Data_5 = TaskId_InProgress;//Task Inprogress
                                string Data_6 = TaskId_PendingForTesting;//Task Pending for Testing
                                string Data_7 = TaskId_PendingForLive;//Task Pending for Live
                                string Data_8 = WorkData.Where(x => x.TypeId == 2).Select(x => x.Description).FirstOrDefault();//In Time
                                string Data_9 = WorkData.Where(x => x.TypeId == 3).Select(x => x.Description).FirstOrDefault();//Out Time
                                string Data_10 = WorkData.Where(x => x.TypeId == 4).Select(x => x.Description).FirstOrDefault();//Time Spent
                                string reviewer = WorkData.Where(x => x.TypeId == 7).Select(x => x.Description).FirstOrDefault();//Task pending with reviewer
                                string YetToStart = WorkData.Where(x => x.TypeId == 8).Select(x => x.Description).FirstOrDefault();//Task Yet to Start
                                var result = MailString.OutTimeMailReport(Date, EmpData.EmpName, ReportingManagerData.OfficialEmailId, AdminData.OfficialEmailId, EmpData.OfficialEmailId, Data_1, Data_2, Data_3, Data_4, Data_5, Data_6, Data_7, Data_8, Data_9, Data_10, reviewer, YetToStart);
                            }                            
                        }
                        catch
                        {

                        }
                    }
                }
                TempData["Msg"] = CommonMessage.UpdateOuttime;
                TempData["Message"] = "Yes";
            }
            catch
            {
                TempData["Msg2"] = CommonMessage.TryCatchMsg;
            }
            return RedirectToAction("UpdatePendingOutTime");
        }
        [HttpPost]
        public ActionResult SkipPendingOutTime()
        {
            Session["SkipPendingOuttimeCount"] = 1;
            return RedirectToAction("Landing", "Home");
        }
        #endregion
        #region Update Attendance Status By RM
        public ActionResult AttendanceStatusByRM(AttReportModel model, string attUpdate, string attUpdate1, int? fromLanding)
        {
            ModelState.Clear();
            model.fromLanding = Convert.ToInt32(fromLanding);
            //var id = db.SP_AutoInsertInUserData(UserEntity.UserID, DateTime.Now).FirstOrDefault(); // Insert Sunday Into table

            List<WorkLocationE> objlist = new List<WorkLocationE>();
            WorkLocationE obj = new WorkLocationE();
            obj.LocationId = -1;
            obj.LocationName = "Default";
            objlist.Add(obj);

            var LocationList = (from s in db.tbl_WorkLocationMaster
                                select new WorkLocationE
                                {
                                    LocationId = s.LocationId,
                                    LocationName = s.LocationName
                                }).ToList();

            objlist.AddRange(LocationList);

            ViewBag.LocationId = new SelectList(objlist.ToList(), "LocationId", "LocationName", model.LocationId);
            ViewBag.AdminStatus = new SelectList(SharedDropDown.GetStatusRM(), "Value", "Text").ToList();
            ViewBag.SelectedStatusByRM = new SelectList(SharedDropDown.GetStatusRM(), "Value", "Text").ToList();
            model.IsAdmin = UserEntity.isAdmin;
            using (var db = new HRDataEntities())
            {
                int?[] arrId = { 1, 2 };
                int IsAdminId = Convert.ToInt32(UserEntity.UserID);
                if (UserEntity.isAdmin == 1)
                {
                    ViewBag.EmpId = new SelectList(db.tbl_UserDetail.Where(x => x.IsActive == 1 && x.InJob == 1 && arrId.Contains(x.UserType)).OrderBy(x => x.EmpName).ToList(), "EmpId", "EmpName", model.EmpId);
                    var RMEmpId = db.tbl_UserDetail.Where(x => x.IsActive == 1 && x.InJob == 1 && arrId.Contains(x.UserType) && x.ReportingManager != 0).Select(x => x.ReportingManager).ToList();
                    ViewBag.ReportingManagerEmpId = new SelectList(db.tbl_UserDetail.Where(x => RMEmpId.Contains(x.EmpId)).OrderBy(x => x.EmpName).ToList(), "EmpId", "EmpName", model.ReportingManagerEmpId);
                }
                else
                    ViewBag.EmpId = new SelectList(db.tbl_UserDetail.Where(x => x.IsActive == 1 && x.InJob == 1 && x.ReportingManager == IsAdminId && arrId.Contains(x.UserType)).OrderBy(x => x.EmpName).ToList(), "EmpId", "EmpName", model.EmpId);
            }
            if (attUpdate != null)
            {
                DateTime? WrkDate = System.DateTime.Now;
                if (model.WrkDate != "dd/mm/yyyy" && model.WrkDate != "" && model.WrkDate != null)
                    WrkDate = Convert.ToDateTime(model.WrkDate, culture);
                DateTime? WrkDate1 = System.DateTime.Now;
                if (model.WrkDate1 != "dd/mm/yyyy" && model.WrkDate1 != "" && model.WrkDate1 != null)
                {
                    if (Convert.ToDateTime(model.WrkDate1, culture) < WrkDate1)
                        WrkDate1 = Convert.ToDateTime(model.WrkDate1, culture);
                }

                var rmid = UserEntity.UserID;
                int? Empid = null;
                Empid = model.EmpId > 0 ? model.EmpId : Empid;
                var parameter = new object[] { rmid, Empid, WrkDate, WrkDate1, 1, model.ReportingManagerEmpId };
                var result = db.Database.SqlQuery<RMGetdataforUpdate_Result>("Sp_GetdataforUpdate {0},{1},{2},{3},{4},{5}", parameter).ToList();
                model.AttendanceReportList = (from s in result
                                              select new AttReportReport
                                              {
                                                  EmpId = s.EmpId,
                                                  EmpCode = db.tbl_UserDetail.Where(x => x.EmpId == s.EmpId).FirstOrDefault().EmpCode,
                                                  EmpName = s.EmpName,
                                                  WrkDate = Convert.ToDateTime(s.Dates).ToString("dd/MM/yyyy"),
                                                  InTimeNew = s.InTime.ToString(),
                                                  LocationName = s.WorkLocation,
                                                  OutTimeNew = s.OutTime.ToString(),
                                                  OfficeHours = "",
                                                  TotalHours = s.TotalHour,
                                                  Status1 = s.Status,
                                                  RMStatus = s.RMStatus,
                                                  AttStatus = s.AttendanceStatus,
                                                  TotalOfficeTime = s.TotalOfficeTime,
                                                  WorkTimeSpent = s.WorkTimeSpent,
                                                  Efficiency = s.Efficiency,
                                                  SystemStatus = s.SystemStatus,
                                                  ReportingManagerEmpId = s.ReportingManagerEmpId,
                                                  ReportingManagerEmpName = s.ReportingManagerEmpName
                                              }).ToList();
                if (model.AttendanceReportList == null && model.AttendanceReportList.Count == 0)
                    model.SearchRecord = "No Record";


            }
            else
            {
                int Sent = 1;
                if (fromLanding == 1)
                    Sent = 0;
                int? Empid = 0;
                DateTime? WrkDate = Convert.ToDateTime(System.DateTime.Now.AddDays(-1));
                var rmid = UserEntity.UserID;
                var parameter = new object[] { rmid, Empid, WrkDate, WrkDate, Sent, model.ReportingManagerEmpId };
                var result = db.Database.SqlQuery<RMGetdataforUpdate_Result>("Sp_GetdataforUpdate {0},{1},{2},{3},{4},{5}", parameter).ToList();
                model.AttendanceReportList = (from s in result
                                              select new AttReportReport
                                              {
                                                  EmpId = s.EmpId,
                                                  EmpCode = db.tbl_UserDetail.Where(x => x.EmpId == s.EmpId).FirstOrDefault().EmpCode,
                                                  EmpName = s.EmpName,
                                                  WrkDate = Convert.ToDateTime(s.Dates).ToString("dd/MM/yyyy"),
                                                  InTimeNew = s.InTime.ToString(),
                                                  LocationName = s.WorkLocation,
                                                  OutTimeNew = s.OutTime.ToString(),
                                                  OfficeHours = "",
                                                  TotalHours = s.TotalHour,
                                                  Status1 = s.Status,
                                                  RMStatus = s.RMStatus,
                                                  AttStatus = s.AttendanceStatus,
                                                  TotalOfficeTime = s.TotalOfficeTime,
                                                  WorkTimeSpent = s.WorkTimeSpent,
                                                  Efficiency = s.Efficiency,
                                                  SystemStatus = s.SystemStatus,
                                                  ReportingManagerEmpId = s.ReportingManagerEmpId,
                                                  ReportingManagerEmpName = s.ReportingManagerEmpName
                                              }).ToList();

            }

            return View(model);
        }

        [HttpPost]
        public ActionResult AttendanceStatusByRM(AttReportModel model)
        {
            try
            {

                for (int i = 0; i <= model.AttendanceReportList.Count - 1; i++)
                {
                    int newEmpId = model.AttendanceReportList[i].EmpId;
                    DateTime newWrkDate = Convert.ToDateTime(model.AttendanceReportList[i].WrkDate, culture);
                    var newUserStatus = model.AttendanceReportList[i].UserStatus;
                    var newUserStatus1 = model.SelectedStatusByRM;
                    string SystemStatus = model.AttendanceReportList[i].AttStatus;
                    int loginid = Convert.ToInt32(UserEntity.UserID);
                    string Reason = model.ActionReason;
                    string ipaddress = OfficeEntity.IpAddress;
                    decimal? Efficiency = model.AttendanceReportList[i].Efficiency;
                    string EfficiencyStatus = model.AttendanceReportList[i].SystemStatus;
                    if (newUserStatus != false)
                    {
                        {
                            //db.Sp_UpdateStatusByRM(newEmpId, newUserStatus, newWrkDate, loginid, ipaddress);
                            if (newUserStatus1 == EfficiencyStatus)
                                Reason = null;
                            var parameter = new object[] { newEmpId, newUserStatus1, newWrkDate, loginid, ipaddress, SystemStatus, Reason, Efficiency, EfficiencyStatus, model.LocationId };
                            var result = Convert.ToString(db.Database.SqlQuery<int>("Sp_UpdateStatusByRM_New {0},{1},{2},{3},{4},{5},{6},{7},{8},{9}", parameter).FirstOrDefault());
                            //db.Sp_UpdateStatusByRM_New(newEmpId, newUserStatus1, newWrkDate, loginid, ipaddress, SystemStatus, Reason, Efficiency, EfficiencyStatus);
                            TempData["Msg"] = "Status has been updated";
                        }

                    }
                }


                return Redirect(Request.UrlReferrer.AbsoluteUri);
            }
            catch (Exception ex)
            {
                string error = ex.Message;
                return Redirect(Request.UrlReferrer.AbsoluteUri);
            }
        }
        #endregion
        #region Update Out Time by Admin
        [HttpGet]
        public ActionResult PendingOutTimeA(OuttimeModel obj, string SearchString)
        {
            int EmployeeId = Convert.ToInt32(UserEntity.UserID);
            ViewBag.OutTime_HH = new SelectList(SharedDropDown.GetHours(), "Value", "Text");
            ViewBag.OutTime_MM = new SelectList(SharedDropDown.GetMinutes(), "Value", "Text");
            ViewBag.OutTime_TT = new SelectList(SharedDropDown.GetAMPM(), "Value", "Text");
            // ViewBag.Out_LocationId = new SelectList(db.tbl_WorkLocationMaster, "LocationId", "LocationName");
            ViewBag.CheckOutTimeP = db.SP_GetPendingOutTimeList(obj.ID, 0, null, null, obj.OutTimeRemarks, obj.OutTimeIPAddress, obj.TimeOver, obj.InTimeLocationId, obj.OutTimeLocationId, obj.Status1, 1, null, null, "S").ToList();
            {
                var D2 = db.SP_GetPendingOutTimeList(obj.ID, 0, null, null, obj.OutTimeRemarks, obj.OutTimeIPAddress, obj.TimeOver, obj.InTimeLocationId, obj.OutTimeLocationId, obj.Status1, 1, null, null, "L").ToList();
                obj.OutTimePendingList = (from s in D2
                                          select new OutTimependinglist
                                          {
                                              ID = s.ID,
                                              EmpName = s.EmpName,
                                              EmpId = s.EmpId,
                                              InTime = s.InTime,
                                              WrkDate = s.WrkDate,
                                              InTimeLocationId = s.InTimeLocationId,
                                              TimeOver = Convert.ToInt32(s.TimeOver),
                                              OutTimeLocationId = s.InTimeLocationId,
                                              Status1 = s.Status1,
                                              InTimeLocation = s.InTimeLocation,
                                              OutTimeLocation = s.OutTimeLocation,
                                          }).ToList();
                ViewBag.OutTimeLocationId = new SelectList(db.tbl_WorkLocationMaster, "LocationId", "LocationName", obj.OutTimeLocationId);
            }

            return View(obj);
        }
        [HttpPost]
        public ActionResult PendingOutTimeA(OuttimeModel obj)
        {
            try
            {
                for (int i = 0; i <= obj.OutTimePendingList.Count - 1; i++)
                {
                    obj.OutTimePendingList[i].OutTime = obj.OutTimePendingList[i].OutTime_HH + ":" + obj.OutTimePendingList[i].OutTime_MM + " " + obj.OutTimePendingList[i].OutTime_TT;
                    if (obj.OutTimePendingList[i].OutTime != null)
                    {
                        string OT = obj.OutTimePendingList[i].OutTime == "dd/mm/yyyy" ? null : obj.OutTimePendingList[i].OutTime == "" ? null : obj.OutTimePendingList[i].OutTime;
                        DateTime? OutTime = new DateTime();
                        if (OT != null)
                            OutTime = Convert.ToDateTime(obj.OutTimePendingList[i].WrkDate + " " + OT, culture);
                        else
                            OutTime = null;
                        obj.OutTimePendingList[i].OutTimeIPAddress = HttpContext.Request.UserHostAddress;
                        obj.OutTimePendingList[i].TimeOver = 1;
                        var rst = db.SP_GetPendingOutTimeList(obj.OutTimePendingList[i].ID, obj.OutTimePendingList[i].EmpId, null, OutTime, null, obj.OutTimePendingList[i].OutTimeIPAddress, 1, null, obj.OutTimePendingList[i].OutTimeLocationId, null, 1, null, null, "U").FirstOrDefault();
                        int EmpId = obj.OutTimePendingList[i].EmpId;
                        int UId = obj.OutTimePendingList[i].ID;
                        if (!string.IsNullOrEmpty(obj.gUILocation) && !string.IsNullOrEmpty(obj.gUILatitude) && !string.IsNullOrEmpty(obj.gUILongitude))
                        {
                            var cul = db.tbl_AttendanceDetail.Where(x => x.ID == UId && x.EmpId == EmpId).FirstOrDefault();
                            cul.OutTimeCurrentLocation = obj.gUILocation;
                            cul.OutTimeLatLong = obj.gUILatitude + "," + obj.gUILongitude;
                            db.Entry(cul).State = EntityState.Modified;
                            db.SaveChanges();
                        }


                        DateTime workdate = Convert.ToDateTime(obj.OutTimePendingList[i].WrkDate, culture);
                        var v1 = db.tbl_AttendanceTimeSpentDetail.Where(x => x.EmpId == EmpId && x.WrkDate == workdate).FirstOrDefault();
                        int IDD = v1.ID;
                        DateTime intime = Convert.ToDateTime(v1.InTime, culture);
                        DateTime myTimeIntime = default(DateTime).Add(intime.TimeOfDay);
                        DateTime outtime = Convert.ToDateTime(obj.OutTimePendingList[i].OutTime, culture);
                        DateTime myTimeOuttime = default(DateTime).Add(outtime.TimeOfDay);
                        TimeSpan duration = myTimeOuttime.Subtract(myTimeIntime);
                        string Fstatus = "Half Day";
                        var rst1 = db.SP_GetPendingOutTimeList(IDD, Convert.ToInt32(UserEntity.UserID), null, OutTime, null, null, 1, null, null, null, null, duration, Fstatus, "Z").FirstOrDefault();

                        try
                        {
                            int UserId_1 = Convert.ToInt32(db.tbl_OtherWebsiteEmpId.Where(x => x.EmpId == EmpId && x.WebiteType == "PWD").Select(x => x.UserId).FirstOrDefault());
                            if (UserId_1 != 0)
                            {
                                PWDService.ServiceSoapClient ObjPWD = new PWDService.ServiceSoapClient("ServiceSoap");
                                string UpdationDate = Convert.ToDateTime(obj.OutTimePendingList[i].WrkDate, culture).ToString("yyyy-MM-dd");
                                DataSet ds = ObjPWD.GetUpdateDetail(UserId_1, UpdationDate, "PWDSewaApp", "PWDSewa!$1@7V3*App", "GetLoginDetail");
                                string PWDTask = ds.Tables[0].Rows[0]["TaskDetail"].ToString();
                                var rst2 = db.SP_TempInsertTaskAutometically(EmpId, "PWD", Convert.ToDateTime(obj.OutTimePendingList[i].WrkDate, culture), PWDTask).FirstOrDefault();
                            }
                        }
                        catch
                        {

                        }
                        try
                        {
                            using (var db = new HRDataEntities())
                            {
                                int UserId_1 = Convert.ToInt32(db.tbl_OtherWebsiteEmpId.Where(x => x.EmpId == EmpId && x.WebiteType == "CPWD").Select(x => x.UserId).FirstOrDefault());
                                if (UserId_1 != 0)
                                {
                                    string UpdationDate = Convert.ToDateTime(obj.OutTimePendingList[i].WrkDate, culture).ToString("yyyy-MM-dd");
                                    ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12 | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls;
                                    var client = new RestClient(PhysicalFilePath.Link_UpdationStatus);
                                    var request = new RestRequest(Method.GET);
                                    request.AddParameter("UserId", UserId_1);
                                    request.AddParameter("UpdationDate", UpdationDate);
                                    request.AddParameter("OtherSource", "Yes");
                                    IRestResponse Restresponse = client.Execute(request);
                                    string resultjson = Restresponse.Content.ToString();
                                    string CPWDTask = (string)JsonConvert.DeserializeObject(resultjson, typeof(string));
                                    var result = db.SP_TempInsertTaskAutometically(EmpId, "CPWD", Convert.ToDateTime(obj.OutTimePendingList[i].WrkDate, culture), CPWDTask).FirstOrDefault();
                                }
                            }
                        }
                        catch
                        {

                        }
                    }
                }
                //TempData["Msg"] = CommonMessage.UpdateOuttime;
                TempData["Message"] = "Yes";
            }
            catch
            {
                TempData["Msg2"] = CommonMessage.TryCatchMsg;
            }
            return RedirectToAction("PendingOutTimeA");
        }

        #endregion
        #region Add Restriction Region
        public JsonResult AddRestrictionRegion(OuttimeModel obj)
        {
            HRDataEntities db = new HRDataEntities();
            var EmployeeId = Convert.ToInt32(UserEntity.UserID);
            try
            {
                DateTime? Date_1 = null;
                try
                {
                    Date_1 = Convert.ToDateTime(obj.WrkDate, culture);
                }
                catch
                {
                    Date_1 = DateTime.Now;
                }

                tbl_RestrictionRegion tbl = new tbl_RestrictionRegion();
                tbl.EmpId = EmployeeId;
                tbl.Region_1 = obj.Region_1;
                tbl.Region_2 = obj.Region_2;
                tbl.UpdationDate = Date_1;
                tbl.CreateBy = EmployeeId;
                tbl.CreateDate = DateTime.Now;
                tbl.IpAddress = OfficeEntity.IpAddress;
                db.tbl_RestrictionRegion.Add(tbl);
                db.SaveChanges();
                //TempData["Msg"] = "Save Successfully";             
            }
            catch
            {
                TempData["Msg2"] = CommonMessage.TryCatchMsg;
            }
            return Json("ok", JsonRequestBehavior.AllowGet);
        }
        public JsonResult CheckRestriction(string Date,string OutTime_HH,string OutTime_MM,string OutTime_TT)
        {

            string Time = OutTime_HH + ":" + OutTime_MM + " " + OutTime_TT;

            DateTime OutTime = Convert.ToDateTime(Date + " " + Time, culture);
            var EmployeeId = Convert.ToInt32(UserEntity.UserID);

            int ShiftTimingId = 0;

            var attendance = db.tbl_AttendanceDetail.Where(x => x.EmpId == EmployeeId && DbFunctions.TruncateTime(x.WrkDate) == DbFunctions.TruncateTime(OutTime)).OrderByDescending(x => x.ID).FirstOrDefault();
            ShiftTimingId = Convert.ToInt32(attendance.ShiftTimingId);

            string P_OutTime = "05:00 PM";
           
            if (ShiftTimingId == 4)
                P_OutTime = "03:00 PM";
            if (ShiftTimingId == 1)
                P_OutTime = "04:00 PM";
            if (ShiftTimingId == 2)
                P_OutTime = "05:00 PM";
            if (ShiftTimingId == 3)
                P_OutTime = "06:00 PM";
            if (ShiftTimingId == 5)
                P_OutTime = "07:00 PM";
            if (ShiftTimingId == 6)
                P_OutTime = "08:00 PM";

            DateTime Res_OutTime = Convert.ToDateTime(Date + " " + P_OutTime, culture);

            if (attendance.InTime > Res_OutTime)
                Res_OutTime = Convert.ToDateTime(Date + " " + "11:59 PM", culture);

            int Restriction = 0; string Message_1 = ""; string Message_2 = ""; string Message_3 = ""; string Message_4 = ""; string Message_5 = "";
            int TaskCreation = 0;
            int YetToStart = 0;
            int PendingForTesting = 0;
            int InProgress = 0;
            int Per_Required = 0;
            int PendingForLive = 0;
            int FailTask = 0;

            int TodayTaskCreation = 0;

            int YetToStartDay = 0;
            int PendingForTestingDay = 0;
            int InProgressDay = 0;
            string Sys_Percentage = "0";
            int PerRequired = 0;
            int PendingForLiveDay = 0;

            string TaskId_YetToStart = "";
            string TaskId_PendingForTesting = "";
            string TaskId_InProgress = "";
            string TaskId_PendingForLive = "";
            string TaskId_FailTask = "";
            if (OutTime <= Res_OutTime)
            {                
                HRDataEntities db = new HRDataEntities();
               
                var tbl = db.tbl_InTimeOutTimeRules.Where(x => x.EmpId == EmployeeId).FirstOrDefault();
                if (tbl != null)
                {
                    #region Task Creation                       
                    var task_creat = db.tbl_InTimeOutTimeRules.Where(x => x.EmpId == EmployeeId && x.TaskCreation == 1).ToList();

                    if (task_creat != null)
                    {
                        TaskCreation = 1;
                        var dailywork = db.Sp_DailyWorkList(EmployeeId, Convert.ToDateTime(Date, culture)).FirstOrDefault();
                        if (dailywork == null)
                        {
                            TaskCreation = 1;
                        }
                        else
                        {
                            TaskCreation = 0;
                        }
                    }
                    #endregion
                    #region Yet To Strat             
                    YetToStartDay = Convert.ToInt32(tbl.YetToStart);
                    if (YetToStartDay == 0)
                        YetToStart = 0;
                    else
                    {
                        var yet = db.Sp_GetWorkYetToStartList(EmployeeId, YetToStartDay).ToList();
                        if (yet != null && yet.Count > 0)
                        {
                            var Sb_TaskId = new StringBuilder();
                            for (int i = 0; i <= yet.Count - 1; i++)
                            {
                                Sb_TaskId.Append(yet[i].WorkId.ToString() + ", ");
                            }
                            TaskId_YetToStart = Sb_TaskId.ToString().Substring(0, Sb_TaskId.Length - 2);

                            YetToStart = 1;
                        }
                        else
                        {
                            YetToStart = 0;
                        }
                    }
                    #endregion
                    #region Pending For Testing          
                    PendingForTestingDay = Convert.ToInt32(tbl.PendingForTesting);
                    if (PendingForTestingDay == 0)
                        PendingForTesting = 0;
                    else
                    {
                        var pendingtestinglist = db.Sp_GetPedingForTaskList(EmployeeId, PendingForTestingDay).ToList();
                        if (pendingtestinglist != null && pendingtestinglist.Count > 0)
                        {
                            var Sb_TaskId = new StringBuilder();
                            for (int i = 0; i <= pendingtestinglist.Count - 1; i++)
                            {
                                Sb_TaskId.Append(pendingtestinglist[i].WorkId.ToString() + ", ");
                            }
                            TaskId_PendingForTesting = Sb_TaskId.ToString().Substring(0, Sb_TaskId.Length - 2);

                            PendingForTesting = 1;
                        }
                        else
                        {
                            PendingForTesting = 0;
                        }
                    }
                    #endregion
                    #region InProgress          
                    InProgressDay = Convert.ToInt32(tbl.InProgress);
                    if (InProgressDay == 0)
                        InProgress = 0;
                    else
                    {
                        var InProgresslist = db.sp_GetInProgressList(EmployeeId, InProgressDay).ToList();
                        if (InProgresslist != null && InProgresslist.Count > 0)
                        {
                            var Sb_TaskId = new StringBuilder();
                            for (int i = 0; i <= InProgresslist.Count - 1; i++)
                            {
                                Sb_TaskId.Append(InProgresslist[i].WorkId.ToString() + ", ");
                            }
                            TaskId_InProgress = Sb_TaskId.ToString().Substring(0, Sb_TaskId.Length - 2);

                            InProgress = 1;
                        }
                        else
                        {
                            InProgress = 0;
                        }
                    }
                    #endregion
                    #region Pending For Live          
                    PendingForLiveDay = Convert.ToInt32(tbl.PendingForLive);
                    if (PendingForLiveDay == 0)
                        PendingForLive = 0;
                    else
                    {
                        var pendingLivelist = db.Sp_GetPedingForLiveList(EmployeeId, PendingForLiveDay).ToList();
                        if (pendingLivelist != null && pendingLivelist.Count > 0)
                        {
                            var Sb_TaskId = new StringBuilder();
                            for (int i = 0; i <= pendingLivelist.Count - 1; i++)
                            {
                                Sb_TaskId.Append(pendingLivelist[i].WorkId.ToString() + ", ");
                            }
                            TaskId_PendingForLive = Sb_TaskId.ToString().Substring(0, Sb_TaskId.Length - 2);

                            PendingForLive = 1;
                        }
                        else
                        {
                            PendingForLive = 0;
                        }
                    }
                    #endregion
                    #region Performance Required
                    PerRequired = Convert.ToInt32(tbl.Per_Required);
                    //var EmpRerformance = db.Sp_GetPeriodMaster(Convert.ToDateTime(Date, culture)).FirstOrDefault();
                    //var DateFrom = EmpRerformance.PeriodFrom;
                    var Rerfomanceval = db.Sp_GetAttendanceForMonth_Adhoc(Convert.ToDateTime(Date, culture), Convert.ToDateTime(Date, culture), EmployeeId, 1).FirstOrDefault();
                    Sys_Percentage = (Rerfomanceval == null ? "0" : Rerfomanceval.Efficiency);
                    if (PerRequired != 0)
                    {
                        try
                        {
                            decimal Sys_Percentage_1 = Convert.ToDecimal(Sys_Percentage);
                            decimal PerRequired_1 = Convert.ToDecimal(PerRequired);

                            if (Sys_Percentage_1 < PerRequired_1)
                                Per_Required = 1;
                            else
                                Per_Required = 0;
                        }
                        catch
                        {
                            Per_Required = 0;
                        }
                    }
                    else
                    {
                        Per_Required = 0;
                    }
                    #endregion
                    #region FailTask          
                    var FailTasklist = db.sp_GetFailTaskmorethanthreetimesList(EmployeeId).ToList();
                    if (FailTasklist != null && FailTasklist.Count > 0)
                    {
                        var Sb_TaskId = new StringBuilder();
                        for (int i = 0; i <= FailTasklist.Count - 1; i++)
                        {
                            Sb_TaskId.Append(FailTasklist[i].WorkId.ToString() + ", ");
                        }
                        TaskId_FailTask = Sb_TaskId.ToString().Substring(0, Sb_TaskId.Length - 2);

                        FailTask = 1;
                    }
                    else
                    {
                        FailTask = 0;
                    }
                    #endregion
                }
                #region Task Creation                       
                var taskcreat = db.tbl_InTimeOutTimeRules.Where(x => x.EmpId == EmployeeId && x.TaskCreation == 1).ToList();
                if (taskcreat != null)
                {
                    var taskcount = db.Sp_CheckTaskCreationInMonth(EmployeeId).FirstOrDefault();
                    if (taskcount == 0)
                    {
                        TodayTaskCreation = 1;
                    }
                }
                #endregion

                if (TaskCreation == 1 || YetToStart == 1 || PendingForTesting == 1 || InProgress == 1 || Per_Required == 1 || PendingForLive == 1 || FailTask == 1 || TodayTaskCreation == 1)
                {
                    var Res_Message = db.sp_GetRestrictionMessage().ToList();


                    if (YetToStart == 1)
                    {
                        Restriction = 2;// Yet to Start
                        Message_2 = string.Format(Res_Message.Where(x => x.MessageType == 2).Select(x => x.Message).FirstOrDefault(), YetToStartDay, TaskId_YetToStart) + " 2222222222.";
                    }
                    if (PendingForTesting == 1)
                    {
                        Restriction = 2;// Pending for Testing
                        Message_3 = string.Format(Res_Message.Where(x => x.MessageType == 3).Select(x => x.Message).FirstOrDefault(), PendingForTestingDay, TaskId_PendingForTesting) + " 3333333333.";
                    }
                    if (InProgress == 1)
                    {
                        Restriction = 2;// In Progress
                        Message_4 = string.Format(Res_Message.Where(x => x.MessageType == 4).Select(x => x.Message).FirstOrDefault(), InProgressDay, TaskId_InProgress) + " 4444444444.";
                    }
                    if (PendingForLive == 1)
                    {
                        Restriction = 2;// Pending for Live
                        Message_3 = string.Format(Res_Message.Where(x => x.MessageType == 7).Select(x => x.Message).FirstOrDefault(), PendingForLiveDay, TaskId_PendingForLive) + " 5555555555.";
                    }
                    if (FailTask == 1)
                    {
                        Restriction = 2;// In Progress
                        Message_4 = string.Format(Res_Message.Where(x => x.MessageType == 8).Select(x => x.Message).FirstOrDefault(), TaskId_FailTask) + " 6666666666.";
                    }
                    if (TodayTaskCreation == 1)
                    {
                        Restriction = 2;// Task Not Created
                        Message_4 = string.Format(Res_Message.Where(x => x.MessageType == 9).Select(x => x.Message).FirstOrDefault(), TaskId_FailTask);
                    }

                    if (Restriction == 0)
                    {
                        if (TaskCreation == 1)
                        {
                            Restriction = 1;
                            Message_1 = Res_Message.Where(x => x.MessageType == 1).Select(x => x.Message).FirstOrDefault();
                        }
                        if (Per_Required == 1)
                        {
                            Restriction = 1;
                            Message_5 = string.Format(Res_Message.Where(x => x.MessageType == 5).Select(x => x.Message).FirstOrDefault(), Sys_Percentage, PerRequired);
                        }
                    }
                }
                else
                {
                    Restriction = 0;
                }
            }
            else
            {
                Restriction = 2;
                Message_2 = "Pending Out Time not allowed after "+ P_OutTime;
            }

            return Json(new
            {
                Restriction = Restriction,
                Message_1 = Message_1,
                Message_2 = Message_2,
                Message_2_Day = YetToStartDay,
                Message_3 = Message_3,
                Message_3_Day = PendingForTestingDay,
                Message_4 = Message_4,
                Message_4_Day = InProgressDay,
                Message_5 = Message_5
            }, JsonRequestBehavior.AllowGet);
        }
        #endregion
    }
}