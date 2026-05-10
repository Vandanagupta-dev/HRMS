using HR.CalibreWebSol.Models;
using HR.DataBase;
using HR.DBService;
using HR.DBService.Repositories;
using HR.SharedService;
using HRModel;
using HRModel.Admin;
using HRModel.ProfileInfo;
using HRModel.Report;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Routing;
using System.Web.Security;

namespace HR.CalibreWebSol.Controllers
{
    [SessionTimeout]
    public class ReportController : ApplicationController<UserDetail_Entity, Role>
    {
        // GET: Report
        IFormatProvider culture = new CultureInfo("en-GB", true);
        CommonRepository CommonRepository = new CommonRepository();
        public ActionResult TodayWorkReport(ReportModal obj)
        {
            int EmpId = 0;
            if(UserEntity.isAdmin==0)
            {
                EmpId = Convert.ToInt32(UserEntity.UserID);
            }
            


                using (var ctx = new HRDataEntities())
                {
                var parameter = new object[] { EmpId };
                var List=ctx.GetWorkReportOfUser_CurrentDate(EmpId).OrderBy(x => x.Status).ToList();
                //var List = ctx.Database.SqlQuery<GetWorkReportOfUser_Result>("GetWorkReportOfUser_CurrentDate {0}", parameter).OrderBy(x=>x.Status).ToList();
                obj.WorkReportOfUserList = (from s in List
                                                select new WorkReportOfUser
                                                {
                                                    Module = s.Module,
                                                    Sub_Module = s.Sub_Module,
                                                    Page = s.Page,
                                                    Date = s.Date,
                                                    Name = s.Name,
                                                    Task_Description = s.Task_Description,
                                                    Date_and_Time_of_Start = s.Date_and_Time_of_Start,
                                                    Date_and_Time_of_Completion = s.Date_and_Time_of_Completion,
                                                    Time_Spent = s.Time_Spent,
                                                    Testing_Level_1_Date = s.Testing_Level_1_Date,
                                                    Testing_Level_1_By = s.Testing_Level_1_By,
                                                    Testing_Level_2_Date = s.Testing_Level_2_Date,
                                                    Testing_Level_2_By = s.Testing_Level_2_By,
                                                    Status = s.Status,

                                                }).ToList();
                }
            
            ModelState.Clear();
            return View(obj);
        }
        public ActionResult DailyWorkReport(ReportModal obj)
        {
            using (var db = new HRDataEntities())
            {
                int?[] arrId = { 1, 2 };
                ViewBag.EmpId = new SelectList(db.tbl_UserDetail.Where(x => x.IsActive == 1 && x.InJob==1 && arrId.Contains(x.UserType)).OrderBy(x => x.EmpName).ToList(), "EmpId", "EmpName", obj.EmpId);
            }
            ViewBag.Status = new SelectList(SharedDropDown.GetDailyWorkStaus1(), "Value", "Text", obj.Status).ToList();
            ViewBag.Status1 = new SelectList(SharedDropDown.WorkReportType1(), "Value", "Text", obj.Status1).ToList();
            if (obj.Search != null)
            {
                DateTime? DtW = null;
                DateTime? DtWF=null;
                DateTime? DtWT=null;
                if (!string.IsNullOrEmpty(obj.WorkDate))
                    DtW = Convert.ToDateTime(obj.WorkDate, culture);
                if (!string.IsNullOrEmpty(obj.FromDate))
                    DtWF = Convert.ToDateTime(obj.FromDate, culture);
                if (!string.IsNullOrEmpty(obj.ToDate))
                    DtWT = Convert.ToDateTime(obj.ToDate, culture);

                using (var ctx = new HRDataEntities())
                {
                    obj.WorkReportOfUserList = (from s in ctx.GetWorkReportOfUser(obj.EmpId, DtW, DtWF, DtWT, obj.Status).ToList()
                                                select new WorkReportOfUser
                                                {
                                                    Module = s.Module,
                                                    Sub_Module = s.Sub_Module,
                                                    Page = s.Page,
                                                    Date = s.Date,
                                                    Name = s.Name,
                                                    Task_Description = s.Task_Description,
                                                    Date_and_Time_of_Start = s.Date_and_Time_of_Start,
                                                    Date_and_Time_of_Completion = s.Date_and_Time_of_Completion,
                                                    Actual_Date_and_Time_of_Completion = s.Actual_Date_and_Time_of_Completion,
                                                    Time_Spent = s.Time_Spent,
                                                    Testing_Level_1_Date = s.Testing_Level_1_Date,
                                                    Testing_Level_1_By = s.Testing_Level_1_By,
                                                    Testing_Level_2_Date = s.Testing_Level_2_Date,
                                                    Testing_Level_2_By = s.Testing_Level_2_By,
                                                    Status = s.Status,

                                                }).ToList();
                }

            }
            else
            {
                string Wdate = System.DateTime.Now.ToString();
                DateTime? DtW;
                DtW = Convert.ToDateTime(Wdate, culture);
                using (var ctx = new HRDataEntities())
                {
                    obj.WorkReportOfUserList = (from s in ctx.GetWorkReportOfUser(0, DtW, null, null, 0).ToList()
                                                select new WorkReportOfUser
                                                {
                                                    Module=s.Module,
                                                    Sub_Module=s.Sub_Module,
                                                    Page=s.Page,
                                                    Date=s.Date,
                                                    Name=s.Name,
                                                    Task_Description=s.Task_Description,
                                                    Date_and_Time_of_Start=s.Date_and_Time_of_Start,
                                                    Date_and_Time_of_Completion=s.Date_and_Time_of_Completion,
                                                    Actual_Date_and_Time_of_Completion = s.Actual_Date_and_Time_of_Completion,
                                                    Time_Spent =s.Time_Spent,
                                                    Testing_Level_1_Date=s.Testing_Level_1_Date,
                                                    Testing_Level_1_By=s.Testing_Level_1_By,
                                                    Testing_Level_2_Date=s.Testing_Level_2_Date,
                                                    Testing_Level_2_By=s.Testing_Level_2_By,
                                                    Status=s.Status,

                                                }).ToList();
                }
            }
            ModelState.Clear();
            return View(obj);
        }
        public ActionResult AttendanceReport(ReportModal obj)
        {
            using (var db = new HRDataEntities())
            {
                int?[] arrId = { 1, 2 };
                ViewBag.EmpId = new SelectList(db.tbl_UserDetail.Where(x => x.IsActive == 1 && x.InJob==1 && arrId.Contains(x.UserType)).OrderBy(x => x.EmpName).ToList(), "EmpId", "EmpName", obj.EmpId);
            }
            ViewBag.Status = new SelectList(SharedDropDown.AttendanceReportType(), "Value", "Text", obj.Status).ToList();
            if (obj.Search != null)
            {
                DateTime? WorkDate = null;
                string dt = System.DateTime.Now.ToString();
                DateTime? FromDate = null;
                DateTime? ToDate = null;
                if (obj.Status == 1)
                {
                     dt = System.DateTime.Now.AddDays(-1).ToString();
                    WorkDate = Convert.ToDateTime(dt, culture);
                }
                else if (obj.Status == 2)
                {
                    dt = System.DateTime.Now.ToString();
                    WorkDate = Convert.ToDateTime(dt, culture);
                }
                else if (obj.Status == 3)
                {
                    dt = System.DateTime.Now.AddDays(-7).ToString();
                    FromDate = Convert.ToDateTime(dt, culture);
                    dt = System.DateTime.Now.AddDays(-1).ToString();
                    ToDate = Convert.ToDateTime(dt, culture);
                }
                else if (obj.Status == 4)
                {
                    DateTime firstDayLastMonth = DateTime.Now.AddDays(1 - DateTime.Now.Day).AddMonths(-1);
                    DateTime lastDayLastMonth = new DateTime(firstDayLastMonth.Year, firstDayLastMonth.Month, DateTime.DaysInMonth(firstDayLastMonth.Year, firstDayLastMonth.Month));
                    FromDate = Convert.ToDateTime(firstDayLastMonth, culture);
                    ToDate = Convert.ToDateTime(lastDayLastMonth, culture);
                }
                else if (obj.Status == 5)
                {
                    if (obj.FromDate != null)
                        FromDate = Convert.ToDateTime(obj.FromDate, culture);

                    if (obj.ToDate != null)
                        ToDate = Convert.ToDateTime(obj.ToDate, culture);
                }
                else
                {
                    WorkDate = Convert.ToDateTime(dt, culture);
                }

                using (var ctx = new HRDataEntities())
                {
                    obj.AttendanceReportofUserList = (from s in ctx.GetAttendanceReportofUser(obj.EmpId, WorkDate, FromDate, ToDate).ToList()
                                                      select new AttendanceReportofUser
                                                      {
                                                          Date_of_Work = s.Date_of_Work,
                                                          ID = Convert.ToInt32(s.ID),
                                                          InTime = (s.InTime == null ? "" : s.InTime.Replace("ActualPathName", PhysicalFilePath.ActualPathName).Replace("Folder_OtherDoc", PhysicalFilePath.Folder_OtherDoc)),
                                                          In_Time_Location = s.In_Time_Location,
                                                          In_Time_Updation_Date = s.In_Time_Updation_Date,
                                                          Name = s.Name,
                                                          OutTime = (s.OutTime == null ? "" : s.OutTime.Replace("ActualPathName", PhysicalFilePath.ActualPathName).Replace("Folder_OtherDoc", PhysicalFilePath.Folder_OtherDoc)),
                                                          Out_Time_Location = s.Out_Time_Location,
                                                          Out_Time_Updation_Date = s.Out_Time_Updation_Date,
                                                          Time_Spent = s.Time_Spent,

                                                      }).ToList();
                }

            }
            else
            {
                using (var ctx = new HRDataEntities())
                {
                    obj.AttendanceReportofUserList = (from s in ctx.GetAttendanceReportofUser(obj.EmpId, DateTime.Now, null, null).ToList()
                                                      select new AttendanceReportofUser
                                                      {
                                                          Date_of_Work = s.Date_of_Work,
                                                          ID = Convert.ToInt32(s.ID),
                                                          InTime = (s.InTime == null ? "" : s.InTime.Replace("ActualPathName", PhysicalFilePath.ActualPathName).Replace("Folder_OtherDoc", PhysicalFilePath.Folder_OtherDoc)),
                                                          In_Time_Location = s.In_Time_Location,
                                                          In_Time_Updation_Date = s.In_Time_Updation_Date,
                                                          Name = s.Name,
                                                          OutTime = (s.OutTime == null ? "" : s.OutTime.Replace("ActualPathName", PhysicalFilePath.ActualPathName).Replace("Folder_OtherDoc", PhysicalFilePath.Folder_OtherDoc)),
                                                          Out_Time_Location = s.Out_Time_Location,
                                                          Out_Time_Updation_Date = s.Out_Time_Updation_Date,
                                                          Time_Spent = s.Time_Spent,

                                                      }).ToList();
                }
            }
            ModelState.Clear();
            return View(obj);
        }

        #region MonthEndAttendanceReport
        public ActionResult MonthEndAttendanceReport(MonthEndAttendanceReportModel obj)
        {
            int EmployeeId = Convert.ToInt32(UserEntity.UserID);
            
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
                    obj.DDMonth = DateTime.Now.Month - 1;
                }
            }
            if (obj.DDYear == DateTime.Now.Year)
            {
                if (DateTime.Now.Month == 1)
                {
                    ViewBag.DDMonth = new SelectList(SharedDropDown.GetMonth(), "Value", "Text").ToList();
                }
                else
                {
                    ViewBag.DDMonth = new SelectList(SharedDropDown.GetMonth().Where(x => Convert.ToInt16(x.Value) < DateTime.Now.Month), "Value", "Text").ToList();
                }
            }
            else
            {
                ViewBag.DDMonth = new SelectList(SharedDropDown.GetMonth(), "Value", "Text").ToList();
            }
            HRDataEntities db = new HRDataEntities();
            //ViewBag.StatusByEmp = new SelectList(SharedDropDown.GetStatus2(), "Value", "Text").ToList();
            int Month = DateTime.Now.AddMonths(-1).Month;
            int Year = DateTime.Now.AddMonths(-1).Year;
            if (!db.tbl_MonthEndAttendanceReport.Any(x => x.EmpId == UserEntity.UserID && x.Month == Month && x.Year == Year))
            {
                var parameter = new object[] { UserEntity.UserID, Year, Month };
                //obj.MoreCheck = 1;
                var D1 = db.Database.SqlQuery<Sp_GetMonthlyReport_New_FortheEndMonth>("Sp_GetMonthlyReport_New_FortheEndMonth {0},{1},{2}", parameter).ToList();
                //var D1 = db.Sp_GetMonthlyReport_New_FortheEndMonth(UserEntity.UserID, Year, Month).ToList();
            }
            var D2 = db.tbl_MonthEndAttendanceReport.Where(x => x.EmpId == UserEntity.UserID && x.Month == Month && x.Year == Year).ToList();
            obj.MonthEndAttendanceReportDataList = (from s in D2
                                                    select new MonthEndAttendanceReportData
                                                    {
                                                        ReportId = s.ReportId,
                                                        EmpId = s.EmpId,
                                                        EmpName = s.EmpName,
                                                        WorkDate = Convert.ToDateTime(s.WorkDate, culture).ToString("dd/MM/yyyy"),
                                                        Location = s.WorkLocation,
                                                        FirstInTime = s.FirstInTime.ToString() == "00:00:00" ? null : s.FirstInTime.ToString(),
                                                        LastOutTime = s.LastOutTime.ToString() == "00:00:00" ? null : s.LastOutTime.ToString(),
                                                        LocationId = s.WorkLocationId,
                                                        InTimeGPSLocation = s.InTimeGPSLocation,
                                                        OutTimeGPSLocation = s.OutTimeGPSLocation,
                                                        TimeSpent = s.TimeSpent.ToString() == "00:00:00" ? null : s.TimeSpent.ToString(),
                                                        SystemStatus = s.SystemStatus,
                                                        StatusByRM = s.RMStatus,
                                                        StatusByEmp = s.StatusByEmployee,
                                                        StatusByAdmin = s.AdminStatus,
                                                        IsMultipleInTime = s.IsMultipleInTime
                                                    }).ToList();
            obj.MoreCheck = 0;
            obj.TotalDay = obj.MonthEndAttendanceReportDataList.Count();
            obj.FullDay = obj.MonthEndAttendanceReportDataList.Where(x => (x.StatusByAdmin == null ? x.StatusByRM : x.StatusByAdmin) == "Full Day").Count();
            obj.HalfDay = obj.MonthEndAttendanceReportDataList.Where(x => (x.StatusByAdmin == null ? x.StatusByRM : x.StatusByAdmin) == "Half Day").Count();
            obj.Holiday = obj.MonthEndAttendanceReportDataList.Where(x => (x.StatusByAdmin == null ? x.StatusByRM : x.StatusByAdmin) == "Holiday").Count();
            obj.Leave = obj.MonthEndAttendanceReportDataList.Where(x => (x.StatusByAdmin == null ? x.StatusByRM : x.StatusByAdmin) == "Leave").Count();
            obj.Sunday = obj.MonthEndAttendanceReportDataList.Where(x => (x.StatusByAdmin == null ? x.StatusByRM : x.StatusByAdmin) == "Sunday").Count();
            obj.Absent = obj.MonthEndAttendanceReportDataList.Where(x => (x.StatusByAdmin == null ? x.StatusByRM : x.StatusByAdmin) == "Absent").Count();
            
            return View(obj);

        }

        #endregion
        #region User work report
        public ActionResult UserDailyWorkReport(ReportModal obj)
        {
            //using (var db = new HRDataEntities())
            //{
            //    int?[] arrId = { 1, 2 };
            //    ViewBag.EmpId = new SelectList(db.tbl_UserDetail.Where(x => x.IsActive == 1 && arrId.Contains(x.UserType)).OrderBy(x => x.EmpName).ToList(), "EmpId", "EmpName", obj.EmpId);
            //}
            ViewBag.Status = new SelectList(SharedDropDown.GetDailyWorkStaus1(), "Value", "Text", obj.Status).ToList();
            ViewBag.Status1 = new SelectList(SharedDropDown.WorkReportType1(), "Value", "Text", obj.Status1).ToList();
            obj.EmpId = Convert.ToInt32(UserEntity.UserID);
            if (obj.Search != null)
            {
                DateTime? DtW = null;
                DateTime? DtWF = null;
                DateTime? DtWT = null;
                if (!string.IsNullOrEmpty(obj.WorkDate))
                    DtW = Convert.ToDateTime(obj.WorkDate, culture);
                if (!string.IsNullOrEmpty(obj.FromDate))
                    DtWF = Convert.ToDateTime(obj.FromDate, culture);
                if (!string.IsNullOrEmpty(obj.ToDate))
                    DtWT = Convert.ToDateTime(obj.ToDate, culture);

                using (var ctx = new HRDataEntities())
                {
                    obj.WorkReportOfUserList = (from s in ctx.GetWorkReportOfUser(obj.EmpId, DtW, DtWF, DtWT, obj.Status).ToList()
                                                select new WorkReportOfUser
                                                {
                                                    Module = s.Module,
                                                    Sub_Module = s.Sub_Module,
                                                    Page = s.Page,
                                                    Date = s.Date,
                                                    Name = s.Name,
                                                    Task_Description = s.Task_Description,
                                                    Date_and_Time_of_Start = s.Date_and_Time_of_Start,
                                                    Date_and_Time_of_Completion = s.Date_and_Time_of_Completion,
                                                    Time_Spent = s.Time_Spent,
                                                    Testing_Level_1_Date = s.Testing_Level_1_Date,
                                                    Testing_Level_1_By = s.Testing_Level_1_By,
                                                    Testing_Level_2_Date = s.Testing_Level_2_Date,
                                                    Testing_Level_2_By = s.Testing_Level_2_By,
                                                    Status = s.Status,

                                                }).ToList();
                }

            }
            else
            {
                string Wdate = System.DateTime.Now.ToString();
                DateTime? DtW;
                DtW = Convert.ToDateTime(Wdate, culture);
                using (var ctx = new HRDataEntities())
                {
                    obj.WorkReportOfUserList = (from s in ctx.GetWorkReportOfUser(obj.EmpId, DtW, null, null, 0).ToList()
                                                select new WorkReportOfUser
                                                {
                                                    Module = s.Module,
                                                    Sub_Module = s.Sub_Module,
                                                    Page = s.Page,
                                                    Date = s.Date,
                                                    Name = s.Name,
                                                    Task_Description = s.Task_Description,
                                                    Date_and_Time_of_Start = s.Date_and_Time_of_Start,
                                                    Date_and_Time_of_Completion = s.Date_and_Time_of_Completion,
                                                    Time_Spent = s.Time_Spent,
                                                    Testing_Level_1_Date = s.Testing_Level_1_Date,
                                                    Testing_Level_1_By = s.Testing_Level_1_By,
                                                    Testing_Level_2_Date = s.Testing_Level_2_Date,
                                                    Testing_Level_2_By = s.Testing_Level_2_By,
                                                    Status = s.Status,

                                                }).ToList();
                }
            }
            ModelState.Clear();
            return View(obj);
        }
        #endregion
        #region  Monthly Payout detail
        public ActionResult MonthlyPayout(PayOutModel obj)
        {
            int EmployeeId = Convert.ToInt32(UserEntity.UserID);
            obj.IsAdmin = Convert.ToInt32(UserEntity.isAdmin);
            if(obj.IsAdmin<1)
            {
                obj.EmpId = EmployeeId;
            }
            ViewBag.DDYear = new SelectList(SharedDropDown.GetYearNew().Where(x => Convert.ToInt32(x.Value) <= DateTime.Now.Year), "Value", "Text").ToList();

            if (obj.DDYear == 0)
            {
                obj.DDYear = DateTime.Now.Year;

            }
            if (obj.DDMonth == 0)
            {
                if (DateTime.Now.Month == 1)
                {
                    obj.DDMonth = 12;
                    obj.DDYear = DateTime.Now.Year;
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
                    ViewBag.DDMonth = new SelectList(SharedDropDown.GetMonth(), "Value", "Text",obj.DDMonth).ToList();
                }
                else
                {
                    ViewBag.DDMonth = new SelectList(SharedDropDown.GetMonth().Where(x => Convert.ToInt16(x.Value) <=DateTime.Now.Month), "Value", "Text", obj.DDMonth).ToList();
                }
            }
            else
            {
                ViewBag.DDMonth = new SelectList(SharedDropDown.GetMonth(), "Value", "Text", obj.DDMonth).ToList();
            }
            using (var db = new HRDataEntities())
            {

                int?[] arrId = { 1, 2 };
                ViewBag.EmpId = new SelectList(db.tbl_UserDetail.Where(x => x.IsActive == 1 && x.InJob==1 && arrId.Contains(x.UserType)).OrderBy(x => x.EmpName).ToList(), "EmpId", "EmpName", obj.EmpId);
            }
            if (!string.IsNullOrEmpty(obj.Search))
            {
                HR.DBService.Repositories.AttendanceRepository Ats = new DBService.Repositories.AttendanceRepository();
                obj.MonthlyPayOutLists = Ats.GetUserMonthlyPayOut(obj.EmpId, obj.DDMonth, obj.DDYear);
                #region  Attendance List
                DateTime? FromDate = null;
                DateTime? ToDate = null;
                DateTime firstDayLastMonth = Convert.ToDateTime(obj.DDYear.ToString() + "/" + obj.DDMonth.ToString() + "/01", culture); ///DateTime.Now.AddDays(1 - DateTime.Now.Day).AddMonths(-1);
                DateTime lastDayLastMonth = new DateTime(firstDayLastMonth.Year, firstDayLastMonth.Month, DateTime.DaysInMonth(firstDayLastMonth.Year, firstDayLastMonth.Month));
                FromDate = Convert.ToDateTime(firstDayLastMonth, culture);
                ToDate = Convert.ToDateTime(lastDayLastMonth, culture);
                using (var ctx = new HRDataEntities())
                {
                    obj.AttendanceDataPayList = (from s in ctx.GetAttendanceReportofUser(obj.EmpId, null, FromDate, ToDate).ToList()
                                                 select new AttendanceDataPay
                                                 {
                                                     Date_of_Work = s.Date_of_Work,
                                                     ID = Convert.ToInt32(s.ID),
                                                     InTime = (s.InTime == null ? "" : s.InTime.Replace("ActualPathName", PhysicalFilePath.ActualPathName).Replace("Folder_OtherDoc", PhysicalFilePath.Folder_OtherDoc)),
                                                     In_Time_Location = s.In_Time_Location,
                                                     In_Time_Updation_Date = s.In_Time_Updation_Date,
                                                     Name = s.Name,
                                                     OutTime = (s.OutTime == null ? "" : s.OutTime.Replace("ActualPathName", PhysicalFilePath.ActualPathName).Replace("Folder_OtherDoc", PhysicalFilePath.Folder_OtherDoc)),
                                                     Out_Time_Location = s.Out_Time_Location,
                                                     Out_Time_Updation_Date = s.Out_Time_Updation_Date,
                                                     Time_Spent = s.Time_Spent,

                                                 }).ToList();
                    #region Get Task List
                    var parameter = new object[] { FromDate, ToDate, 3, obj.EmpId };
                    var List = ctx.Database.SqlQuery<Sp_GetListOfTask_Result>("Sp_GetListOfTask_DateWise {0},{1},{2},{3}", parameter).ToList();
                    //var List = db.Sp_GetListOfTask(Dt, Status, EmpId).ToList();

                    obj.TaskDataPayList = (from s in List
                                        join p in ctx.tbl_PageNameMaster.ToList() on s.PageNameId equals p.PageId
                                        select new TaskDataPay
                                        {
                                            TaskId = s.WorkId,
                                            WorkDate = s.WorkDate,
                                            EmpName = s.EmpName,
                                            ModuleName = s.ModuleName,
                                            SubModuleName = s.SubModuleName,
                                            Description = s.DescriptionOfWork,// + " (Task Id-" + s.WorkId + ")",
                                            StartDate = s.DateofStart,
                                            ExpectedTime = s.ExpectedTime,
                                            LastComment = s.LatestComment,
                                            Status = (SharedDropDown.GetDailyWorkStaus().Where(x => x.Value == s.Status.ToString())).Select(x => x.Text).FirstOrDefault(),
                                            StatusId = s.Status,
                                            EmpId = s.EmpId,
                                            IsLive = s.IsLive,
                                            IsTested = s.IsTested,
                                            DateOfTesting = s.DateOfTesting,
                                            DateOfLive = s.LiveDate,
                                            ActualTimeSpent = s.ActualTimeSpent,
                                            CompletionDate = s.CompletionDate,
                                            IsItWillbeLive = s.IsItWillbeLive,
                                            LastVersion = s.VersionNo,
                                            VersionUploadOn = s.VersionUploadDate,
                                            TaskRejectDate = s.TaskRejectDate,
                                            PageNameId = s.PageNameId,
                                            PageName = s.PageName,
                                            PageFile = p.PageFile != null ? PhysicalFilePath.ActualPathName + PhysicalFilePath.Folder_DailyTaskDocument + "/" + p.PageFile : "",
                                            RevisedCompletionDate = s.RevisedCompletionDate,
                                            DocumentLists = (from q in ctx.tbl_TaskDocument.Where(x => x.WorkId == s.WorkId)
                                                             select new DocumentListPay
                                                             {
                                                                 DocId = q.DocumentId,
                                                                 DocName = PhysicalFilePath.ActualPathName + PhysicalFilePath.Folder_DailyTaskDocument + "/" + q.Document,
                                                             }).ToList(),
                                        }).ToList();
                    #endregion
                }
                #endregion




            }
            return View(obj);
        }
        public ActionResult GetMoreCommentInDailyWork(int WorkId)
        {
            HR.DBService.Repositories.CommonRepository com = new DBService.Repositories.CommonRepository();
            ViewBag.Comment = com.GetMoreCommentOfTask(WorkId);
            return PartialView("_MoreComment1");
        }
        [HttpPost]
        public ActionResult MonthlyPayout(PayOutModel obj,int? empidd)
        {
            if(obj.Approve == "Approve")
            {
                HRDataEntities db = new HRDataEntities();
                HR.DBService.Repositories.AttendanceRepository Ats = new DBService.Repositories.AttendanceRepository();
                obj.MonthlyPayOutLists = Ats.GetUserMonthlyPayOut(obj.EmpId, obj.DDMonth, obj.DDYear);
                int UId = obj.MonthlyPayOutLists[0].Id;
                var s = db.tbl_UserMonthAttendanceDeatil.Where(x=>x.Id==UId).FirstOrDefault();

                s.ApproverComments = obj.ApproverComments;
                s.UpdateBy = Convert.ToInt32(UserEntity.UserID);
                s.UpdateDate = System.DateTime.Now;
                s.IpAddress = OfficeEntity.IpAddress;
                db.Entry(s).State = EntityState.Modified;
                db.SaveChanges();
                var ss = db.tbl_UserDetail.Where(x => x.EmpId == obj.EmpId).FirstOrDefault();
                string EmpName = SharedDropDown.MyTitleName.getMyTitleName(Convert.ToInt32(ss.Title)) + " " + ss.EmpName +"(Emp Id "+ss.EmpCode+")";
                
                int rmtid = Convert.ToInt32(ss.ReportingManager);

                var rss = db.tbl_UserDetail.Where(x => x.EmpId == rmtid).FirstOrDefault();
                string rmEmpName = SharedDropDown.MyTitleName.getMyTitleName(Convert.ToInt32(rss.Title)) + " " + rss.EmpName;

                MailString.MonthPayAdmin(obj.MonthlyPayOutLists[0].PayMonthName,EmpName,rmEmpName,obj.MonthlyPayOutLists[0].PayYear,obj.ApproverComments,ss.OfficialEmailId,rss.OfficialEmailId,obj.EmpComments);
                TempData["Msg"] = "Data has been saved";
            }
            else
            {
                HRDataEntities db = new HRDataEntities();
                HR.DBService.Repositories.AttendanceRepository Ats = new DBService.Repositories.AttendanceRepository();
                obj.MonthlyPayOutLists = Ats.GetUserMonthlyPayOut(obj.EmpId, obj.DDMonth, obj.DDYear);
                tbl_UserMonthAttendanceDeatil s = new tbl_UserMonthAttendanceDeatil();

                s.EmpId = obj.MonthlyPayOutLists[0].EmpId;
                s.PayMonth = obj.MonthlyPayOutLists[0].PayMonth;
                s.PayYear = obj.MonthlyPayOutLists[0].PayYear;
                s.DayinMonth = obj.MonthlyPayOutLists[0].DayinMonth;
                s.WorkingDay =Convert.ToDecimal(obj.MonthlyPayOutLists[0].WorkingDay);
                s.ApprovedHoliday = Convert.ToInt32(obj.MonthlyPayOutLists[0].ApprovedHoliday);
                s.PayableDays = Convert.ToDecimal(obj.MonthlyPayOutLists[0].PayableDays);
                s.Leave = Convert.ToDecimal(obj.MonthlyPayOutLists[0].Leave);
                s.TimeRequired = obj.MonthlyPayOutLists[0].TimeRequired;
                s.OfficeTimeSpent = obj.MonthlyPayOutLists[0].OfficeTimeSpent;
                s.WorkTimeSpent = obj.MonthlyPayOutLists[0].WorkTimeSpent;
                s.SortExeessTime = obj.MonthlyPayOutLists[0].SortExeessTime;
                s.AdditionalTime = obj.MonthlyPayOutLists[0].AdditionalTime;
                s.EmpComments = obj.EmpComments;
                s.ApproverComments = "";
                s.CreateBy =Convert.ToInt32(UserEntity.UserID);
                s.CreateDate = System.DateTime.Now;
                s.LWP = obj.MonthlyPayOutLists[0].LWP;
                s.IpAddress = OfficeEntity.IpAddress;
                db.tbl_UserMonthAttendanceDeatil.Add(s);
                db.SaveChanges();
                var ss = db.tbl_UserDetail.Where(x => x.EmpId == obj.EmpId).FirstOrDefault();
                string EmpName = SharedDropDown.MyTitleName.getMyTitleName(Convert.ToInt32(ss.Title)) + " " + ss.EmpName + "(Emp Id " + ss.EmpCode + ")";
                int rmtid = Convert.ToInt32(ss.ReportingManager);
                var rss = db.tbl_UserDetail.Where(x => x.EmpId == rmtid).FirstOrDefault();
                string rmEmpName = SharedDropDown.MyTitleName.getMyTitleName(Convert.ToInt32(rss.Title)) + " " + rss.EmpName;
                MailString.MonthPayEmp(obj.MonthlyPayOutLists[0].PayMonthName, EmpName, rmEmpName, obj.MonthlyPayOutLists[0].PayYear, obj.EmpComments, ss.OfficialEmailId, rss.OfficialEmailId);
                TempData["Msg"] = "Data has been saved";

            }
            return Redirect(Request.UrlReferrer.AbsoluteUri);
        }
        #endregion
        #region Get List of Pending Emp for Monthly Pay out
        public ActionResult PendingEmpMonthAList(PayOutModel obj)
        {
            HRDataEntities db = new HRDataEntities();
            var parameterEMpS1 = new object[] { 0, 0 };
            obj.MonthlyPayOutLists= db.Database.SqlQuery<MonthlyPayOutList>("SP_getThelistofPendingMonthPay {0},{1}", parameterEMpS1).ToList();
            return View(obj);
        }
        #endregion
        #region AppIssueCorrectionReport
        public ActionResult AppIssueCorrectionReport(AppIssueCorrectionReport obj)
        {
            ViewBag.Status = new SelectList(SharedDropDown.GetAppStatus(), "Text", "Value").ToList();
            DateTime D = DateTime.Now;
            if (obj.SearchingDate != null)
                D = Convert.ToDateTime(obj.SearchingDate, culture);
            using (var db = new HRDataEntities())
            {
                var parameter = new object[] { D };
                var D1 = db.Database.SqlQuery<GetAppIssueCorrectionReport_Result>("Sp_GetAppIssueCorrectionReport {0}", parameter).ToList();
                obj.AppIssueCorrectionList = (from s in D1.ToList()
                                              select new AppIssueCorrectionData
                                              {
                                                  IssueId = s.Id,
                                                  IssueDescription = s.IssueDescription,
                                                  DeviceId = s.DeviceID,
                                                  MobileNo = s.PhoneNo,
                                                  AppName = s.AppName,
                                                  VersionNo = s.AppVersionNo,
                                                  PageName = s.PageName,
                                                  CreateDate = Convert.ToDateTime(s.CreateDate, culture).ToString("dd/MM/yyyy"),
                                                  Status = s.Status,
                                                  Remark = s.UpdateRemark,
                                                  UpdateBy = s.UpdateByName,
                                                  UpdateDate = Convert.ToDateTime(s.UpdateOn, culture).ToString("dd/MM/yyyy"),
                                              }).ToList();
            }
            return View(obj);
        }
        [HttpPost]
        public ActionResult AppIssueCorrectionReport(AppIssueCorrectionReport obj, string ab)
        {
            try
            {
                //string CreateBy = db.tbl_UserDetail.Where(x => x.EmpId == UserEntity.UserName).Select(x => x.EmpName).FirstOrDefault();

                if (obj.IssuId != 0)
                {
                    using (var db = new HRDataEntities())
                    {
                        var result = db.Sp_AppIssuereport(obj.IssuId, null, obj.Status, null, UserEntity.UserName, obj.UpdateRemark, "U", UserEntity.UserID, OfficeEntity.IpAddress).ToList();
                        TempData["Msg"] = "Record has been updated successfully";
                    }
                        
                }
            }
            catch (Exception)
            {
                TempData["Msg"] = CommonMessage.Catchmsg;
                return View(obj);
            }
            return Redirect(Request.UrlReferrer.AbsoluteUri);
        }

        public ActionResult GetIssueComment(int Id)
        {
            AppIssueReport obj = new AppIssueReport();
            HRDataEntities db = new HRDataEntities();
            var parameter = new object[] { Id };
            var List = db.Database.SqlQuery<GetCrashReportRemark_Result>("Sp_GetCrashReportRemark {0}", parameter).ToList();
            //var List = db.Sp_GetCrashReportRemark(Id).ToList();
            obj.IssueCommentList = (from s in List
                                    select new IssueComment
                                    {
                                        Comment = s.Comment,
                                        CommentBy = s.CommnetBy,
                                        CommentDate = s.CommnetDate
                                    }).ToList();

            return PartialView("_AppIssueComment", obj);
        }
        #endregion
        #region Adhoc Work Report
        public ActionResult AdhocWorkReport(AdhocWorkReportModal obj)
        {
            HRDataEntities db = new HRDataEntities();

            obj.TeamListCount = db.tbl_UserDetail.Where(x => x.ReportingManager == UserEntity.UserID && x.InJob == 1 && x.IsActive == 1).Count();

            if (obj.TeamListCount > 0)
            {
                if (obj.AdhocDropdown == 0)
                    obj.AdhocDropdown = 3;
                ViewBag.AdhocDropdown = new SelectList(SharedDropDown.GetAdhocDropdown(), "Value", "Text", obj.AdhocDropdown).ToList();
            }
            else
            {
                obj.AdhocDropdown = 1;
            }

            
            if(obj.DateFrom == null && obj.DateTo == null)
            {
                var parameter_2 = new object[] { DateTime.Now };
                var Data = db.Database.SqlQuery<PeriodDetailE>("Sp_GetPeriodMaster {0}", parameter_2).FirstOrDefault();
                obj.DateFrom = Convert.ToDateTime(Data.PeriodFrom).ToString("dd/MM/yyyy");
                obj.DateTo = Convert.ToDateTime(DateTime.Now).ToString("dd/MM/yyyy");
            }
            if (obj.DateFrom == null)
                obj.DateFrom = obj.DateTo;
            if (obj.DateTo == null)
                obj.DateTo = obj.DateFrom;

            if (obj.DateFrom == "dd/mm/yyyy")
                obj.DateFrom = obj.DateTo;
            if (obj.DateTo == "dd/mm/yyyy")
                obj.DateTo = obj.DateFrom;

            DateTime? DateFrom = Convert.ToDateTime(obj.DateFrom, culture);
            DateTime? DateTo = Convert.ToDateTime(obj.DateTo, culture);

            if (obj.AdhocDropdown == 1)
            {
                obj.Heading1 = "Work Report for the period " + obj.DateFrom + " to " + obj.DateTo;
            }
            else
            {
                obj.Heading1 = "Team Work Report for the period " + obj.DateFrom + " to " + obj.DateTo;
            }

            if (obj.SelectedEmpId == -1)
            {
                obj.Heading2 = "Team Work Report for the period " + obj.DateFrom + " to " + obj.DateTo;
            }
            else
            {
                obj.Heading2 = "Task Report of " + (db.tbl_UserDetail.Where(x => x.EmpId == obj.SelectedEmpId).Select(x => x.EmpName).FirstOrDefault()) + " for the period " + obj.DateFrom + " to " + obj.DateTo;
            }

            var parameter = new object[] { DateFrom, DateTo, UserEntity.UserID, obj.AdhocDropdown };
            obj.AdhocEmpList = db.Database.SqlQuery<GetAttendanceForTheMonthListResult>("Sp_GetAttendanceForMonth_Adhoc {0},{1},{2},{3}", parameter).ToList();

            if (obj.SelectedEmpId != 0)
            {
                #region Get Task List
                var parameter_1 = new object[] { UserEntity.UserID, obj.SelectedEmpId, obj.AdhocDropdown, DateFrom, DateTo };
                var List = db.Database.SqlQuery<Sp_GetListOfTask_Result>("Sp_GetListOfTask_DateWise_Completed_Adhoc {0},{1},{2},{3},{4}", parameter_1).ToList();

                obj.AdhocWorkList = (from s in List
                                     join p in db.tbl_PageNameMaster.ToList() on s.PageNameId equals p.PageId
                                     select new TaskDataPay
                                     {
                                         TaskId = s.WorkId,
                                         WorkDate = s.WorkDate,
                                         EmpName = s.EmpName,
                                         ModuleName = s.ModuleName,
                                         SubModuleName = s.SubModuleName,
                                         Description = s.DescriptionOfWork,// + " (Task Id-" + s.WorkId + ")",
                                         StartDate = s.DateofStart,
                                         ExpectedTime = s.ExpectedTime,
                                         LastComment = s.LatestComment,
                                         Status = (SharedDropDown.GetDailyWorkStaus().Where(x => x.Value == s.Status.ToString())).Select(x => x.Text).FirstOrDefault(),
                                         StatusId = s.Status,
                                         EmpId = s.EmpId,
                                         IsLive = s.IsLive,
                                         IsTested = s.IsTested,
                                         DateOfTesting = s.DateOfTesting,
                                         DateOfLive = s.LiveDate,
                                         ActualTimeSpent = s.ActualTimeSpent,
                                         CompletionDate = s.CompletionDate,
                                         ActualCompletionDate = s.ActualCompletionDate,
                                         IsItWillbeLive = s.IsItWillbeLive,
                                         LastVersion = s.VersionNo,
                                         VersionUploadOn = s.VersionUploadDate,
                                         TaskRejectDate = s.TaskRejectDate,
                                         PageNameId = s.PageNameId,
                                         PageName = s.PageName,
                                         PageFile = p.PageFile != null ? PhysicalFilePath.ActualPathName + PhysicalFilePath.Folder_DailyTaskDocument + "/" + p.PageFile : "",
                                         RevisedCompletionDate = s.RevisedCompletionDate,
                                         DocumentLists = (from q in db.tbl_TaskDocument.Where(x => x.WorkId == s.WorkId)
                                                          select new DocumentListPay
                                                          {
                                                              DocId = q.DocumentId,
                                                              DocName = PhysicalFilePath.ActualPathName + PhysicalFilePath.Folder_DailyTaskDocument + "/" + q.Document,
                                                          }).ToList(),
                                     }).ToList();
                #endregion
            }

            return View(obj);
        }
        #endregion
        #region Combined Work Report
        public ActionResult CombinedWorkReport(ReportModal obj)
        {
            using (var db = new HRDataEntities())
            {
                if (obj.Status == 0)
                    obj.Status = 3;
                ViewBag.Status = new SelectList(SharedDropDown.GetDailyWorkStaus(), "Value", "Text", obj.Status).ToList();
                ViewBag.ModuleId = new SelectList(db.tbl_ModuleMaster.OrderBy(x => x.ModuleName), "ModuleId", "ModuleName", obj.ModuleId).ToList();
                if (obj.ModuleId != 0)
                    ViewBag.SubModuleId = new SelectList(db.tbl_SubModuleMaster.Where(x => x.ModuleId == obj.ModuleId).OrderBy(x => x.SubModuleName), "SubModuleId", "SubModuleName", obj.SubModuleId).ToList();
            }
            
            if(obj.Search=="Search")
            {
                DateTime? FromDate = null;
                DateTime? ToDate = null;

                if (obj.Status==3)
                {
                    if (obj.FromDate == null && obj.ToDate == null)
                    {
                        obj.FromDate = Convert.ToDateTime(DateTime.Now).ToString("dd/MM/yyyy");
                        obj.ToDate = Convert.ToDateTime(DateTime.Now).ToString("dd/MM/yyyy");
                    }
                    if (obj.FromDate == null)
                        obj.FromDate = obj.ToDate;
                    if (obj.ToDate == null)
                        obj.ToDate = obj.FromDate;

                    if (obj.FromDate == "dd/mm/yyyy")
                        obj.FromDate = obj.ToDate;
                    if (obj.ToDate == "dd/mm/yyyy")
                        obj.ToDate = obj.FromDate;

                    FromDate = Convert.ToDateTime(obj.FromDate, culture);
                    ToDate = Convert.ToDateTime(obj.ToDate, culture);
                }
                HRDataEntities db = new HRDataEntities();
                var parameter = new object[] { obj.ModuleId, obj.SubModuleId, obj.Status, FromDate, ToDate };
                obj.CombinedTaskDataList = (from s in db.Database.SqlQuery<CombinedTaskData>("SP_GetCombinedTaskList {0},{1},{2},{3},{4}", parameter).ToList()
                                            join p in db.tbl_PageNameMaster.ToList() on s.PageNameId equals p.PageId
                                            select new CombinedTaskData
                                            {
                                                EmpId = s.EmpId,
                                                EmpName = s.EmpName,
                                                ModuleId = s.ModuleId,
                                                ModuleName = s.ModuleName,
                                                SubModuleId = s.SubModuleId,
                                                SubModuleName = s.SubModuleName,
                                                Description = s.Description,
                                                DateOfStart = s.DateOfStart,
                                                CompetionDate = s.CompetionDate,
                                                ActualCompletionDate = s.ActualCompletionDate,
                                                RevisedCompletionDate = s.RevisedCompletionDate,
                                                ExpectedTime = s.ExpectedTime,
                                                ActulaTime = s.ActulaTime,
                                                IsLive = s.IsLive,
                                                IsTesting = s.IsTesting,
                                                LatestComment = s.LatestComment,
                                                TaskId = s.TaskId,
                                                TestingDate = s.TestingDate,
                                                PageName = s.PageName,
                                                PageNameId = s.PageNameId,
                                                PageFile = p.PageFile != null ? PhysicalFilePath.ActualPathName + PhysicalFilePath.Folder_DailyTaskDocument + "/" + p.PageFile : "",
                                                DocumentLists = (from q in db.tbl_TaskDocument.Where(x => x.WorkId == s.TaskId)
                                                                 select new DocumentList_1
                                                                 {
                                                                     DocId = q.DocumentId,
                                                                     DocName = PhysicalFilePath.ActualPathName + PhysicalFilePath.Folder_DailyTaskDocument + "/" + q.Document,
                                                                 }).ToList(),
                                            }).ToList();
            }
            ModelState.Clear();
            return View(obj);
        }
        #endregion

        #region Daily Report New

        public static IList<SelectListItem> GetDailyStatus()
        {
            List<SelectListItem> _result = new List<SelectListItem>();
            _result.Add(new SelectListItem { Text = "In Progress", Value = "In Progress" });
            _result.Add(new SelectListItem { Text = "Completed", Value = "Completed" });
            _result.Add(new SelectListItem { Text = "Not Required", Value = "Not Required" });
            _result.Add(new SelectListItem { Text = "Done Other By Other", Value = "Done Other By Other" });
            return _result;
        }


        [HttpGet]
        public ActionResult TMDailyReport(int? EmpId, string Date, string btnsearch)
        {

            //ViewBag.ModuleId = CommonRepository.GetModuleDD();
            ViewBag.Module = new SelectList(CommonRepository.GetModuleDD(), "Value", "Text");
            ViewBag.Activitylist = new SelectList(CommonRepository.GetActivity(), "Value", "Text");

            if (Session["UserID"] != null)
            {
                //ViewBag.ModuleId = CommonRepository.GetModuleDD();

                TMDailyReportModel obj = new TMDailyReportModel();
                using (var db = new HRDataEntities())
                {
                    Session["SerchEmp"] = EmpId;
                    int user = Convert.ToInt32(Session["UserID"]);
                    var Role = db.tbl_RoleMapping.Where(x => x.UserId == user).FirstOrDefault();
                    if (Role != null)
                    {
                        obj.Admin = Convert.ToInt32(Role.RoleId);
                    }
                    if (EmpId == null && obj.Admin != 1)
                    {
                        obj.EmpId = Convert.ToInt32(Session["UserID"]);
                    }
                    else
                    {
                        obj.EmpId = EmpId;
                    }
                    if (obj.Admin == 1)
                    {
                        ViewBag.EmpId = new SelectList(db.tbl_UserDetail.Where(x => x.InJob == 1).OrderBy(x => x.EmpName).ToList(), "EmpId", "EmpName", obj.EmpId);
                    }
                    else
                    {
                        ViewBag.EmpId = new SelectList(db.tbl_UserDetail.Where(x => x.InJob == 1).OrderBy(x => x.EmpName).ToList(), "EmpId", "EmpName", obj.EmpId);
                    }
                    //ViewBag.EmpId = new SelectList(db.tbl_UserDetail.Where(x => x.InJob == 1).OrderBy(x => x.EmpName).ToList(), "EmpId", "EmpName", obj.EmpId);
                    //obj.Date = DateTime.Now;
                    //if (obj.Date == null)
                    //    obj.Date = Convert.ToDateTime(DateTime.Now).ToString("dd/MM/yyyy");


                    string CurrentDate = null;
                    DateTime? TodayDateFrom = null;
                    CurrentDate = Convert.ToDateTime(DateTime.Now).ToString("dd/MM/yyyy");
                    obj.CheckDate = Convert.ToDateTime(CurrentDate, culture);

                    if (Date == null)
                    {

                        CurrentDate = Convert.ToDateTime(DateTime.Now).ToString("dd/MM/yyyy");
                        obj.Date = CurrentDate;
                        obj.CheckDate2 = Convert.ToDateTime(CurrentDate, culture).ToString();
                        TodayDateFrom = Convert.ToDateTime(CurrentDate, culture);
                        obj.CheckDate = Convert.ToDateTime(CurrentDate, culture);
                    }
                    else
                    {
                        TodayDateFrom = Convert.ToDateTime(Date, culture);
                        obj.Date = Date.ToString();
                        obj.CheckDate2 = TodayDateFrom.ToString();
                        Session["Date"] = TodayDateFrom;
                        Session["Date1"] = Date;

                        Session["CurrentDate"] = obj.CheckDate;
                    }

                    if (btnsearch == "Search" || (Date != null || EmpId != null))
                    {
                        //first activity on search 
                        obj.TMDailyReports = (from a in db.SP_Get_TMDailyReport(obj.EmpId, TodayDateFrom)
                                              select new TMDailyReportModel
                                              {
                                                  ActivityId_fk = a.DailyRepChListId_Pk,
                                                  Activity = a.Activity,
                                                  Statuslist = a.Status,
                                                  Numberlist = a.Number,
                                                  TimeSpentlist = a.TimeSpent,
                                                  TeamMemberId_fk = Convert.ToInt32(a.TeamMemberId_Fk),
                                                  AnyOther = a.AnyOther,

                                              }).OrderBy(x => x.Activity).ToList();

                        if (obj.TMDailyReports.Count == 0)
                        {  //final submit list 
                            obj.TMDailyReports2 = (from a in db.SP_Get_TMDailyReport2(obj.EmpId, TodayDateFrom)
                                                   select new TMDailyReportModel
                                                   {
                                                       TMDRId_Pk = a.TMDRId_Pk,
                                                       ActivityId_fk = a.ActivityId_fk,
                                                       Activity = a.Activity,
                                                       ModuleId = a.ModuleId,
                                                       ModuleName = a.ModuleName,
                                                       PageName = a.PageName,
                                                       Statuslist = a.Status,
                                                       Numberlist = a.Number.ToString(),
                                                       TimeSpentlist = a.TimeSpent.ToString(),
                                                       TeamMemberId_fk = Convert.ToInt32(a.TeamMemberId_Fk),
                                                       Remarks = a.Remarks,
                                                       Date = a.TMDate.ToString("dd/MM/yyyy"),

                                                   }).OrderBy(x => x.Activity).ToList();
                        }
                        else
                        {//Add in list data 
                            obj.TMDailyReports2 = (from a in db.SP_Get_TMDailyReportTemp2(obj.EmpId, TodayDateFrom)
                                                   select new TMDailyReportModel
                                                   {
                                                       TMDRId_Pk = a.TMDRId_Pk,
                                                       ActivityId_fk = a.ActivityId_fk,
                                                       Activity = a.Activity,
                                                       ModuleId = a.ModuleId,
                                                       ModuleName = a.ModuleName,
                                                       PageName = a.PageName,
                                                       Statuslist = a.Status,
                                                       Numberlist = a.Number.ToString(),
                                                       TimeSpentlist = a.TimeSpent.ToString(),
                                                       TeamMemberId_fk = Convert.ToInt32(a.TeamMemberId_Fk),
                                                       Remarks = a.Remarks,
                                                       Date = a.TMDate.ToString("dd/MM/yyyy"),

                                                   }).OrderBy(x => x.Activity).ToList();
                        }

                        //for show the progress list
                        obj.TMDailyProgressReport = (from a in db.Sp_TMDailyReportInProgress(obj.EmpId)
                                                     select new TMDailyReportModel
                                                     {
                                                         TMDRId_Pk = a.TMDRId_Pk,
                                                         ActivityId_fk = a.ActivityId_fk,
                                                         Activity = a.Activity,
                                                         ModuleId = a.ModuleId,
                                                         ModuleName = a.ModuleName,
                                                         PageName = a.PageName,
                                                         Statuslist = a.Status,
                                                         Numberlist = a.Number.ToString(),
                                                         TimeSpentlist = a.TimeSpent.ToString(),
                                                         TeamMemberId_fk = Convert.ToInt32(a.TeamMemberId_Fk),
                                                         Remarks = a.Remarks,
                                                         Date = a.TMDate.ToString("dd/MM/yyyy"),

                                                     }).OrderBy(x => x.Activity).ToList();

                    }

                    ViewBag.allStatus = new SelectList(ReportController.GetDailyStatus(), "Value", "Text");


                    return View(obj);
                }
            }
            else
            {
                return RedirectToAction("Index", "Home");
            }


        }

        #region  Add list daily report



        #region
        [HttpPost]
        [ValidateAntiForgeryToken]

        public ActionResult TMDailyReport(TMDailyReportModel obj, string Action)
        {

            if (Session["UserID"] != null)
            {
                if (Action == "AddInList")
                {
                    // Existing code for "AddInList" remains unchanged
                    if (ModelState.IsValid && obj.TMDailyReports != null)
                    {
                        using (var db = new HRDataEntities())
                        {
                            foreach (var report in obj.TMDailyReports)
                            {
                                var existingReport = db.Tbl_TMDailyReportTemp.FirstOrDefault(r => r.TeamMemberId_fk == report.TeamMemberId_fk && r.ActivityId_fk == report.ActivityId_fk && r.TMDate == DateTime.Now);

                                if (existingReport != null)
                                {
                                    existingReport.Status = report.Status;
                                    existingReport.Number = Convert.ToInt32(report.Number);
                                    existingReport.Remarks = report.Remarks;
                                    existingReport.TimeSpent = Convert.ToInt32(report.TimeSpent);
                                    existingReport.UpdateBy_fk = Convert.ToInt32(Session["UserID"]);
                                }
                                else
                                {
                                    if ((report.Status != null && report.Status != "") || (report.Number != null && report.Number != "") || (report.TimeSpent != null && report.TimeSpent != "") || (report.Remarks != null && report.Remarks != ""))
                                    {
                                        DateTime? Adddate = null;
                                        if (Session["Date"] == Session["CurrentDate"])
                                        {
                                            Adddate = DateTime.Now;
                                        }
                                        else
                                        {
                                            Adddate = Convert.ToDateTime(Session["Date"]);
                                        }
                                        if (report.Status == null || report.Status == "")
                                        {
                                            report.Status = "Not Required";
                                        }
                                        if (report.Remarks == null || report.Remarks == "")
                                        {
                                            report.Remarks = "No";
                                        }

                                        var newReport = new Tbl_TMDailyReportTemp
                                        {
                                            TeamMemberId_fk = report.TeamMemberId_fk,
                                            ActivityId_fk = report.ActivityId_fk,
                                            ModuleId = (Convert.ToInt32(report.ModuleId)),
                                            PageName = report.PageName,
                                            Status = report.Status,
                                            TMDate = Convert.ToDateTime(Adddate),
                                            Number = Convert.ToInt32(report.Number),
                                            Remarks = report.Remarks,
                                            TimeSpent = Convert.ToInt32(report.TimeSpent),
                                            UpdateBy_fk = Convert.ToInt32(Session["UserID"]), // Fixed: was "UserId", assuming it's "UserID"
                                            UpdateOn = DateTime.Now,
                                            IPAddress = HttpContext.Request.UserHostAddress
                                        };
                                        db.Tbl_TMDailyReportTemp.Add(newReport);
                                        TempData["Message"] = "All data saved successfully!";
                                    }
                                }
                            }
                            db.SaveChanges();
                            // send email
                            if (Session["Date"] == Session["CurrentDate"])
                            {
                                obj.Date = DateTime.Today.ToString("dd/MM/yyyy");
                            }
                            else
                            {
                                obj.Date = Session["Date1"].ToString();
                            }
                        }
                        return RedirectToAction("TMDailyReport", "Report", new { EmpId = Session["SerchEmp"], Date = obj.Date });
                    }
                }
                //final submit 
                if (Action == "TMDailyReport")
                {
                    Session["FinalSubmit"] = Action == "TMDailyReport";

                    if (ModelState.IsValid && (obj.TMDailyReports != null || obj.TMDailyReports2 != null)) // Updated condition to include TMDailyReports2
                    {
                        using (var db = new HRDataEntities())
                        {
                            // Save obj.TMDailyReports to Tbl_TMDailyReport changes 13-2-26 obj.TMDailyReports to obj.TMDailyReports2
                            if (obj.TMDailyReports != null)
                            {
                                foreach (var report in obj.TMDailyReports)
                                {
                                    var existingReport = db.Tbl_TMDailyReport.FirstOrDefault(r => r.TeamMemberId_fk == report.TeamMemberId_fk && r.ActivityId_fk == report.ActivityId_fk && r.TMDate == DateTime.Now);

                                    if (existingReport != null)
                                    {
                                        existingReport.Status = report.Status;
                                        existingReport.Number = Convert.ToInt32(report.Number);
                                        existingReport.Remarks = report.Remarks;
                                        existingReport.TimeSpent = Convert.ToInt32(report.TimeSpent);
                                        existingReport.UpdateBy_fk = Convert.ToInt32(Session["UserID"]);
                                    }
                                    else
                                    {
                                        DateTime? Adddate = null;
                                        if (Session["Date"] == Session["CurrentDate"])
                                        {
                                            Adddate = DateTime.Now;
                                        }
                                        else
                                        {
                                            Adddate = Convert.ToDateTime(Session["Date"]);
                                        }
                                        if (report.Status == null || report.Status == "")
                                        {
                                            report.Status = "Not Required";
                                        }
                                        if (report.Remarks == null || report.Remarks == "")
                                        {
                                            report.Remarks = "No";
                                        }
                                        //case 1  13/02/2026
                                        //var activity = db.Tbl_DailyReportCheckList.Where(x => x.DailyRepChListId_Pk == report.ActivityId_fk).Select(x => x.Activity).FirstOrDefault();

                                        //if (!string.IsNullOrEmpty(report.PageName))
                                        //{
                                        //    report.PageName = activity;
                                        //}


                                        var newReport = new Tbl_TMDailyReport
                                        {
                                            TeamMemberId_fk = report.TeamMemberId_fk,
                                            ActivityId_fk = report.ActivityId_fk,
                                            //ModuleId = report.ModuleId,
                                            //PageName = report.PageName,
                                            Status = report.Status,
                                            TMDate = Convert.ToDateTime(Adddate),
                                            Number = Convert.ToInt32(report.Number),
                                            Remarks = report.Remarks,
                                            TimeSpent = Convert.ToInt32(report.TimeSpent),
                                            UpdateBy_fk = Convert.ToInt32(Session["UserID"]), // Fixed: was "UserId", assuming it's "UserID"
                                            UpdateOn = DateTime.Now,
                                            IPAddress = HttpContext.Request.UserHostAddress
                                        };




                                        var newReportt = new Tbl_TMDailyReportTemp
                                        {
                                            TeamMemberId_fk = report.TeamMemberId_fk,
                                            ActivityId_fk = report.ActivityId_fk,
                                            Status = report.Status,
                                            ModuleId = Convert.ToInt32(report.ModuleId),
                                            PageName = report.PageName,
                                            TMDate = Convert.ToDateTime(Adddate),
                                            Number = Convert.ToInt32(report.Number),
                                            Remarks = report.Remarks,
                                            TimeSpent = Convert.ToInt32(report.TimeSpent),
                                            UpdateBy_fk = Convert.ToInt32(Session["UserID"]), // Fixed: was "UserId", assuming it's "UserID"
                                            UpdateOn = DateTime.Now,
                                            IPAddress = HttpContext.Request.UserHostAddress
                                        };
                                        db.Tbl_TMDailyReport.Add(newReport);
                                        db.Tbl_TMDailyReportTemp.Add(newReportt);
                                        //db.SaveChanges();
                                        TempData["Msg"] = "All data saved successfully!";
                                    }


                                }
                                db.SaveChanges();

                            }

                            // Save obj.TMDailyReports2 to Tbl_TMDailyReport
                            if (obj.TMDailyReports2 != null)
                            {
                                foreach (var item in obj.TMDailyReports2)
                                {
                                    var existingReport = db.Tbl_TMDailyReport.FirstOrDefault(r => r.TeamMemberId_fk == item.TeamMemberId_fk && r.ActivityId_fk == item.ActivityId_fk && r.TMDate == DateTime.Now);

                                    if (existingReport != null)
                                    {
                                        existingReport.Status = item.Statuslist; // Assuming Statuslist is the status field
                                        existingReport.Number = Convert.ToInt32(item.Numberlist);
                                        existingReport.Remarks = item.Remarks;
                                        existingReport.TimeSpent = Convert.ToInt32(item.TimeSpentlist);
                                        existingReport.UpdateBy_fk = Convert.ToInt32(Session["UserID"]);
                                    }
                                    else
                                    {
                                        DateTime? Adddate = null;
                                        if (Session["Date"] == Session["CurrentDate"])
                                        {
                                            Adddate = DateTime.Now;
                                        }
                                        else
                                        {
                                            Adddate = Convert.ToDateTime(Session["Date"]);
                                        }
                                        string status = item.Statuslist;
                                        if (status == null || status == "")
                                        {
                                            status = "Not Required";
                                        }
                                        string remarks = item.Remarks;
                                        if (remarks == null || remarks == "")
                                        {
                                            remarks = "No";
                                        }


                                        //task id 
                                        tbl_DailyWorkData Inn = new tbl_DailyWorkData();
                                        var activity = db.Tbl_DailyReportCheckList.Where(x => x.DailyRepChListId_Pk == item.ActivityId_fk).Select(x => x.Activity).FirstOrDefault();

                                        var statuss = 0;
                                        if (item.Statuslist == "Not Required")
                                        {
                                            statuss = 0;
                                        }
                                        else if (item.Statuslist == "Completed")

                                        { statuss = 2; }
                                        else if (item.Statuslist == "In Progress")
                                        { statuss = 2; }
                                        else if (item.Statuslist == "Done Other By Other")
                                        {
                                            statuss = 1;
                                        }
                                        if (statuss == 2)
                                        {
                                            Inn.EmpId = item.TeamMemberId_fk;
                                            Inn.ModuleId = item.ModuleId;
                                            // In.SubModuleId = SubModuleId;
                                            Inn.SubModuleId = 0;
                                            // In.DateOfWork = System.DateTime.Now;
                                            Inn.DateOfWork = Convert.ToDateTime(Adddate, culture);
                                            Inn.DateOfStart = Convert.ToDateTime(Adddate, culture);
                                            Inn.Status = statuss;
                                            Inn.ExpectedTimeInMinute = item.TimeSpentlist;
                                            //In.Description = WorkDescription;
                                            Inn.CreateDate = DateTime.Now;
                                            Inn.CreateBy = Convert.ToInt32(Session["UserID"]);
                                            Inn.IpAddress = HttpContext.Request.UserHostAddress;
                                            Inn.PageNameId = 0;
                                            Inn.Description = $"{activity}-{item.Remarks}";

                                            if (string.IsNullOrEmpty(item.PageName)) { Inn.PagenameDec = item.Remarks; } else { Inn.PagenameDec = item.PageName; }
                                            db.tbl_DailyWorkData.Add(Inn);
                                        }
                                        db.SaveChanges();

                                        // 3. SaveChanges() ke baad, Inn.Id mein auto-generated ID mil jayegi
                                        int newId = Inn.WorkId;

                                      


                                        var newReporttt = new Tbl_TMDailyReport
                                        {
                                            TeamMemberId_fk = item.TeamMemberId_fk,
                                            ActivityId_fk = item.ActivityId_fk,
                                            Status = status,
                                            TMDate = Convert.ToDateTime(Adddate),
                                            Number = Convert.ToInt32(item.Numberlist),
                                            Remarks = remarks,
                                            TimeSpent = Convert.ToInt32(item.TimeSpentlist),
                                            UpdateBy_fk = Convert.ToInt32(Session["UserID"]),
                                            UpdateOn = DateTime.Now,
                                            IPAddress = HttpContext.Request.UserHostAddress,
                                           TaskId= newId  
                                        };
                                        db.Tbl_TMDailyReport.Add(newReporttt);
                                        db.SaveChanges();
                                        //Final save to  tbl_DailyWorkData task table 13/02/2026
                                        //tbl_DailyWorkData Inn = new tbl_DailyWorkData();
                                        //var activity = db.Tbl_DailyReportCheckList.Where(x => x.DailyRepChListId_Pk == item.ActivityId_fk).Select(x => x.Activity).FirstOrDefault();

                                        //if (string.IsNullOrEmpty(item.PageName))
                                        //{
                                        //    item.PageName = activity;
                                        //}
                                        //else { }

                                        //if (string.IsNullOrEmpty(item.PageName))
                                        //{
                                        //    var Desc = activity + "-" + item.Number + "-" + item.Remarks;
                                        //    Inn.PagenameDec = Desc;
                                        //}
                                        //else { Inn.PagenameDec = item.PageName; }
                                        //Final save to  tbl_DailyWorkData task table  13/02/2026

                                        //var statuss = 0;
                                        //if (item.Statuslist == "Not Required")
                                        //{
                                        //    statuss = 0;
                                        //}
                                        //else if (item.Statuslist == "Completed")

                                        //{ statuss = 2; }
                                        //else if (item.Statuslist == "In Progress")
                                        //{ statuss = 2; }
                                        //else if (item.Statuslist == "Done Other By Other")
                                        //{
                                        //    statuss = 1;
                                        //}
                                        //if (statuss == 2)
                                        //{
                                        //    Inn.EmpId = item.TeamMemberId_fk;
                                        //    Inn.ModuleId = item.ModuleId;
                                        //    // In.SubModuleId = SubModuleId;
                                        //    Inn.SubModuleId = 0;
                                        //    // In.DateOfWork = System.DateTime.Now;
                                        //    Inn.DateOfWork = Convert.ToDateTime(Adddate, culture);
                                        //    Inn.DateOfStart = Convert.ToDateTime(Adddate, culture);
                                        //    Inn.Status = statuss;
                                        //    Inn.ExpectedTimeInMinute = item.TimeSpentlist;
                                        //    //In.Description = WorkDescription;
                                        //    Inn.CreateDate = DateTime.Now;
                                        //    Inn.CreateBy = Convert.ToInt32(Session["UserID"]);
                                        //    Inn.IpAddress = HttpContext.Request.UserHostAddress;
                                        //    Inn.PageNameId = 0;
                                        //    Inn.Description = $"{activity}-{item.Remarks}";

                                        //    if (string.IsNullOrEmpty(item.PageName)) { Inn.PagenameDec = item.Remarks; } else { Inn.PagenameDec = item.PageName; }
                                        //    db.tbl_DailyWorkData.Add(Inn);
                                        //}
                                        // else 

                                        //if (statuss == 3)
                                        //{
                                        //    Inn.EmpId = item.TeamMemberId_fk;
                                        //    Inn.ModuleId = item.ModuleId;
                                        //    // In.SubModuleId = SubModuleId;
                                        //    Inn.SubModuleId = 0;
                                        //    // In.DateOfWork = System.DateTime.Now;
                                        //    Inn.DateOfWork = Convert.ToDateTime(Adddate, culture);
                                        //    Inn.DateOfStart = Convert.ToDateTime(Adddate, culture);
                                        //    Inn.CompletionDate = Convert.ToDateTime(Adddate, culture);
                                        //    Inn.Status = statuss;
                                        //    Inn.ExpectedTimeInMinute = item.TimeSpentlist;
                                        //    //In.Description = WorkDescription;
                                        //    Inn.CreateDate = DateTime.Now;
                                        //    Inn.CreateBy = Convert.ToInt32(Session["UserID"]);
                                        //    Inn.IpAddress = HttpContext.Request.UserHostAddress;
                                        //    Inn.PageNameId = 0;
                                        //    Inn.Description = $"{activity}-{item.Remarks}";

                                        //    if (string.IsNullOrEmpty(item.PageName)) { Inn.PagenameDec = item.Remarks; } else { Inn.PagenameDec = item.PageName; }
                                        //    db.tbl_DailyWorkData.Add(Inn);
                                        //}
                                        //db.SaveChanges();
                                    }
                                }
                                db.SaveChanges();
                            } // Save all changes at once



                            // send email
                            List<TMDailyReportModel> combinedReports = new List<TMDailyReportModel>();
                            if (obj.TMDailyReports != null)
                            {
                                foreach (var item in obj.TMDailyReports)
                                {
                                    if (item.TimeSpent != null && item.TimeSpent != "")
                                    {
                                        var combinedIItem = new TMDailyReportModel
                                        {
                                            Activity = item.Activity,
                                            Status = item.Statuslist,
                                            Number = item.Numberlist,
                                            Remarks = item.Remarks,
                                            TimeSpent = item.TimeSpentlist,
                                            TeamMemberId_fk = item.TeamMemberId_fk,
                                            ActivityId_fk = item.ActivityId_fk
                                        };
                                        combinedReports.Add(combinedIItem);
                                    }
                                }

                            }
                            if (obj.TMDailyReports2 != null)
                            {
                                foreach (var item in obj.TMDailyReports2)
                                {
                                    var combinedItem = new TMDailyReportModel
                                    {
                                        Activity = item.Activity,
                                        Status = item.Statuslist,
                                        Number = item.Numberlist,
                                        Remarks = item.Remarks,
                                        TimeSpent = item.TimeSpentlist,
                                        TeamMemberId_fk = item.TeamMemberId_fk,
                                        ActivityId_fk = item.ActivityId_fk
                                    };
                                    combinedReports.Add(combinedItem);
                                }
                            }
                            try
                            {
                                int userId = Convert.ToInt32(Session["UserID"]);
                                string emailBody = BuildReportTable(combinedReports);
                                var user = db.tbl_UserDetail.Where(u => u.EmpId == userId).FirstOrDefault();
                                var adminEmail = db.tbl_UserDetail.Where(u => u.EmpId == userId).Select(u => u.OfficialEmailId).FirstOrDefault();
                                if (adminEmail == null || adminEmail == "")
                                {
                                    adminEmail = db.tbl_UserDetail.Where(u => u.EmpId == userId).Select(u => u.PersonalEmailId).FirstOrDefault();
                                }
                                if (Session["Date"] == Session["CurrentDate"])
                                {
                                    obj.Date = DateTime.Today.ToString("dd/MM/yyyy");
                                }
                                else
                                {
                                    obj.Date = Session["Date1"].ToString();
                                }
                                var mailingUtility = new MailingUtility();
                                //mailingUtility.Send(new List<string> { adminEmail },
                                //    new List<string> { "support@calibrewebsol.com" },
                                //    "Daily Report:" + " " + obj.Date + " - " + user?.EmpName + " " + "(" + user?.EmpCode + ")",
                                //    emailBody, true, 0);
                                //TempData["Message"] += " Email sent successfully!";
                            }
                            catch (Exception ex)
                            {
                                TempData["Message"] += " Data saved, but email failed: " + ex.Message;
                            }

                            if (Session["Date"] == Session["CurrentDate"])
                            {
                                obj.Date = DateTime.Today.ToString("dd/MM/yyyy");
                            }
                            else
                            {
                                obj.Date = Session["Date1"].ToString();
                            }
                        }
                        return RedirectToAction("TMDailyReport", "Report", new { EmpId = Session["SerchEmp"], Date = obj.Date });
                    }
                }

                return RedirectToAction("TMDailyReport", "Report", new { EmpId = Session["SerchEmp"], Date = obj.Date });
            }
            else
            {
                return RedirectToAction("Index", "Home");
            }
        }
        #endregion

        // By Vandana
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult TMDailyReportProgress(TMDailyReportModel obj)
        {
            if (Session["UserID"] == null)
                return RedirectToAction("Index", "Home");

            try
            {
                using (var db = new HRDataEntities())
                {
                    if (obj.TMDailyProgressReport != null && obj.TMDailyProgressReport.Any())
                    {
                        foreach (var item in obj.TMDailyProgressReport)
                        {
                            var existingRecord = db.Tbl_TMDailyReport
                                .FirstOrDefault(x => x.TMDRId_Pk == item.TMDRId_Pk);

                            if (existingRecord != null)
                            {
                                // ===== HISTORY INSERT =====
                                Tbl_TMDailyReport_History history = new Tbl_TMDailyReport_History
                                {
                                    TMDRId_fk = existingRecord.TMDRId_Pk,
                                    TeamMemberId_fk = existingRecord.TeamMemberId_fk,
                                    ActivityId_fk = existingRecord.ActivityId_fk,
                                    Status = existingRecord.Status,
                                    TMDate = existingRecord.TMDate,
                                    Number = existingRecord.Number,
                                    TimeSpent = existingRecord.TimeSpent,
                                    Remarks = existingRecord.Remarks,
                                    UpdateBy_fk = existingRecord.UpdateBy_fk,
                                    UpdateOn = existingRecord.UpdateOn,
                                    IPAddress = existingRecord.IPAddress,
                                    HIPAddress = HttpContext.Request.UserHostAddress,
                                    HUpdateBy_fk = Convert.ToInt32(Session["UserId"]),
                                    HUpdateOn = DateTime.Now
                                };

                                db.Tbl_TMDailyReport_History.Add(history);

                                // ===== ONLY STATUS UPDATE =====
                                existingRecord.Status = item.Statuslist;

                                existingRecord.UpdateBy_fk =
                                    Convert.ToInt32(Session["UserId"]);

                                existingRecord.UpdateOn = DateTime.Now;

                                existingRecord.IPAddress =
                                    HttpContext.Request.UserHostAddress;
                            }
                        }

                        if (Session["Date"] == Session["CurrentDate"])
                        {
                            obj.Date = DateTime.Today.ToString("dd/MM/yyyy");
                        }
                        else
                        {
                            obj.Date = Session["Date1"].ToString();
                        }
                        db.SaveChanges();
                    }
                }

                TempData["Msg"] = "Status Updated Successfully";

                return RedirectToAction("TMDailyReport", "Report", new { EmpId = Session["SerchEmp"], Date = obj.Date });
            }
            catch (Exception ex)
            {
                TempData["Msg"] = "Error : " + ex.Message;
                return View(obj);
            }
        }


        #region   Add Time sms

        private string BuildReportTable(List<TMDailyReportModel> reports)
        {
            using (var db = new HRDataEntities())
            {
                string Date = null;
                string table = "<html><body>";
                if (Session["Date"] == Session["CurrentDate"])
                {
                    Date = DateTime.Today.ToString("dd/MM/yyyy");
                }
                else
                {
                    Date = Session["Date1"].ToString();
                }
                string titname = null;
                int userId = Convert.ToInt32(Session["UserID"]);
                var user = db.tbl_UserDetail.Where(u => u.EmpId == userId).FirstOrDefault();
                if (user.Title == 1)
                {
                    titname = "Mr";
                }
                else if (user.Title == 2)
                {
                    titname = "Ms";
                }
                else if (user.Title == 3)
                {
                    titname = "Mrs";
                }
                else
                {
                    titname = "";
                }
                table += "<p>Please find the below of work done by " + titname + " " + user?.EmpName + " for " + Date + "</p>";

                table += "<table border='1' style='border-collapse: collapse; width: 100%;'>";
                table += "<tr><th style='width: 5%;'>S. No.</th><th style='width: 20%;'>Activity</th><th style='width: 8%;'>Status</th><th style='width: 5%;'>Number</th><th style='width: 40%;'>Remarks</th><th style='width: 8%;'>Time Spent (Minutes)</th></tr>";

                int sno = 1;
                foreach (var report in reports)
                {
                    table += "<tr>";
                    table += "<td style='text-align: center;'>" + sno++ + "</td>";
                    if ((report.Status != null && report.Status != "") || (report.Number != null && report.Number != "") || (report.TimeSpent != null && report.TimeSpent != "") || (report.Remarks != null && report.Remarks != ""))
                    {
                        if (report.Status == null || report.Status == "")
                        {
                            report.Status = "Not Required";
                        }
                        if (report.Remarks == null || report.Remarks == "")
                        {

                            report.Remarks = "No";
                        }

                        table += "<td>" + report.Activity + "</td>";
                        table += "<td style='text-align: center;'>" + report.Status + "</td>";
                        table += "<td style='text-align: center;'>" + report.Number + "</td>";
                        table += "<td>" + report.Remarks + "</td>";
                        table += "<td style='text-align: center;'>" + report.TimeSpent + "</td>";

                    }
                    else
                    {
                        table += "<td>" + report.Activity + "</td>";
                        table += "<td style='text-align: center;'>Not Required</td>";
                        table += "<td style='text-align: center;'>No</td>";
                        table += "<td style='text-align: center;'>No</td>";
                        table += "<td style='text-align: center;'>No</td>";
                    }

                    table += "</tr>";
                }

                table += "</table>";
                table += "<p style='text-align: justify;font-style: italic;font-size: smaller;'>This is a system generated email and does not require a signature. Information contained and transmitted by this email is proprietary and is intended for use only by the individual or entity to which it is addressed, and may contain information that is privileged, confidential or exempt from disclosure under applicable law. If you are not the intended recipient, an agent of the intended recipient or a person responsible for delivering the information to the named recipient, you are notified that any use, distribution, transmission, printing, copying or dissemination of this information in any way or in any manner is strictly prohibited.</p>";
                table += "<h4 style='text-decoration: underline;font-style: italic;font-size: smaller;'>PLEASE DON'T PRINT THIS MAIL UNTIL NECESSARY, SAVE PAPER - SAVE TREES</h4>";
                table += "</body></html>";
                return table;
            }
        }




        #endregion

        #endregion

        #region   Edit Daily Report
        [HttpPost]
        public ActionResult TMDailyReportEdit(TMDailyReportModel obj)
        {
            if (Session["UserID"] == null)
                return RedirectToAction("Index", "Home");

            try
            {
                using (var db = new HRDataEntities())
                {
                    var ObjDist = db.Tbl_TMDailyReportTemp
                                    .FirstOrDefault(x => x.TMDRId_Pk == obj.TMDRId_Pk);

                    if (ObjDist == null)
                        return RedirectToAction("TMDailyReport", "Report");

                    Tbl_TMDailyReport_History ObjDistH = new Tbl_TMDailyReport_History
                    {
                        TMDRId_fk = ObjDist.TMDRId_Pk,
                        TeamMemberId_fk = ObjDist.TeamMemberId_fk,
                        ActivityId_fk = ObjDist.ActivityId_fk,
                        Status = ObjDist.Status,
                        TMDate = ObjDist.TMDate,
                        Number = ObjDist.Number,
                        TimeSpent = ObjDist.TimeSpent,
                        Remarks = ObjDist.Remarks,
                        UpdateBy_fk = ObjDist.UpdateBy_fk,
                        UpdateOn = ObjDist.UpdateOn,
                        IPAddress = ObjDist.IPAddress,
                        HIPAddress = HttpContext.Request.UserHostAddress,
                        HUpdateBy_fk = Convert.ToInt32(Session["UserId"]),
                        HUpdateOn = DateTime.Now
                    };
                    db.Tbl_TMDailyReport_History.Add(ObjDistH);

                    // UPDATE MAIN TABLE
                    ObjDist.TeamMemberId_fk = obj.TeamMemberId_fk;
                    ObjDist.ActivityId_fk = obj.ActivityId_fk;
                    ObjDist.ModuleId = obj.ModuleId;              // 
                    ObjDist.PageName = obj.PageName;              // 
                    ObjDist.Status = obj.Status;
                    ObjDist.Number = Convert.ToInt32(obj.Number);
                    ObjDist.TimeSpent = Convert.ToInt32(obj.TimeSpent);
                    ObjDist.Remarks = obj.Remarks;
                    ObjDist.UpdateBy_fk = Convert.ToInt32(Session["UserId"]);
                    ObjDist.UpdateOn = DateTime.Now;
                    ObjDist.IPAddress = HttpContext.Request.UserHostAddress;

                    db.SaveChanges();
                }


                obj.Date = DateTime.Today.ToString("dd/MM/yyyy");

                TempData["Msg"] = CommonMessage.Update;

                return RedirectToAction(
                    "TMDailyReport",
                    "Report",
                    new { EmpId = Session["SerchEmp"], Date = obj.Date }
                );
            }
            catch (Exception ex)
            {
                TempData["Msg"] = "Error : " + ex.Message;
                return View(obj);
            }
        }



        #endregion

        #region AddMore
        [HttpPost]
        public ActionResult AddMoreReport(TMDailyReportModel report)
        {
            if (Session["UserID"] == null)
                return RedirectToAction("Index", "Home");

            using (var db = new HRDataEntities())
            {
                var newReportt = new Tbl_TMDailyReportTemp
                {
                    TeamMemberId_fk = Convert.ToInt32(Session["UserID"]),
                    ActivityId_fk = report.ActivityId_fk,
                    Status = report.Status,
                    ModuleId = report.ModuleId,
                    PageName = report.PageName,
                    TMDate = DateTime.Now,
                    Number = Convert.ToInt32(report.Number),
                    Remarks = report.Remarks,
                    TimeSpent = Convert.ToInt32(report.TimeSpent),
                    UpdateBy_fk = Convert.ToInt32(Session["UserID"]),
                    UpdateOn = DateTime.Now,
                    IPAddress = HttpContext.Request.UserHostAddress
                };

                db.Tbl_TMDailyReportTemp.Add(newReportt);
                db.SaveChanges();
            }
            if (Session["Date"] == Session["CurrentDate"])
            {
                report.Date = DateTime.Today.ToString("dd/MM/yyyy");
            }
            else
            {
                report.Date = Session["Date1"].ToString();
            }

            TempData["Msg"] = "Record added successfully";

            return RedirectToAction("TMDailyReport", "Report", new { EmpId = Session["SerchEmp"], Date = report.Date });
        }
        #endregion
    }

    #endregion



}
