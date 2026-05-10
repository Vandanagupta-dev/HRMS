using Antlr.Runtime.Misc;
using HR.CalibreWebSol.Models;
using HR.DataBase;
using HR.DBService;
using HR.DBService.Repositories;
using HR.SharedService;
using HRModel;
//using HRModel.JDReport;
using HRModel.JDReport;
using HRModel.JDReportVM;
using HRModel.ProfileInfo;
using System;
using System.Collections.Generic;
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
    public class JDReportController : ApplicationController<UserDetail_Entity, Role>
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
        // GET: hello
        public ActionResult Index()
        {
            return View();
        }

        #region Job Description

        public ActionResult JobDescription()
        {
            JobDescriptionModel obj = new JobDescriptionModel();

            if (Session["UserID"] != null)
            {
                using (var db = new HRDataEntities())
                {


                    obj.JobDescriptionLists = (from a in db.SP_Get_JobDescription(null)
                                               select new JobDescriptionModel
                                               {
                                                   JobDescId_Pk = a.JobDescId_Pk,
                                                   JDHeading = a.JDHeading,
                                                   JDDetailed = a.JDDetailed,

                                               }).OrderBy(x => x.JDHeading).ToList();


                    return View(obj);
                }
            }
            else
            {
                return RedirectToAction("Index", "Home");
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult JobDescription(JobDescriptionModel obj)
        {
            if (Session["UserID"] != null)
            {
                if (ModelState.IsValid)
                {
                    try
                    {
                        string user = Session["UserID"].ToString();
                        if (obj.JobDescId_Pk == 0)
                        {
                            using (var db = new HRDataEntities())
                            {


                                var Data = db.SP_InsertUpdate_JobDescription(0, obj.JDHeading, obj.JDDetailed, Convert.ToInt32(user), HttpContext.Request.UserHostAddress, "I");
                                TempData["Msg"] = CommonMessage.Update;
                                return RedirectToAction("JobDescription", "JDReport");

                            }
                        }
                        else
                        {
                            using (var db = new HRDataEntities())
                            {

                                var OldData = db.Tbl_JobDescription.Where(x => x.JobDescId_Pk == obj.JobDescId_Pk).FirstOrDefault();
                                if (OldData != null)
                                {



                                    var Data = db.SP_InsertUpdate_JobDescription(obj.JobDescId_Pk, obj.JDHeading, obj.JDDetailed, Convert.ToInt32(user), HttpContext.Request.UserHostAddress, "U");
                                    TempData["Msg"] = CommonMessage.Update;
                                    return RedirectToAction("JobDescription", "JDReport");

                                }
                                else
                                {
                                    TempData["Msg"] = "No Update";
                                }

                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        return View("Error", ex);
                    }
                }
                else
                {
                    //return RedirectToAction("Index", "Home");
                }
                return RedirectToAction("JobDescription", "JDReport");
            }
            else
            {
                return RedirectToAction("Index", "Home");
            }
        }





        #endregion

        #region Job Description team 


        [HttpGet]
        public JsonResult GetEmpIdList(string status)
        {
            List<object> result = new List<object>();
            if (status == "1") // Active
            {
                result = db.tbl_UserDetail
                    .Where(x => x.InJob == 1)
                    .OrderBy(x => x.EmpName)
                    .Select(x => new { Value = x.EmpId.ToString(), Text = x.EmpName })
                    .ToList<object>();
            }
            else if (status == "2") // In-Active
            {
                result = db.tbl_UserDetail
                    .Where(x => x.InJob == 0)
                    .OrderBy(x => x.EmpName)
                    .Select(x => new { Value = x.EmpId.ToString(), Text = x.EmpName })
                    .ToList<object>();
            }
            return Json(result, JsonRequestBehavior.AllowGet);
        }


        public static IList<SelectListItem> GetAllJD()
        {
            List<SelectListItem> _result = new List<SelectListItem>();
            using (var ctx = new HRDataEntities())
            {
                var objlist = ctx.Tbl_JobDescription.OrderBy(x => x.JDHeading).ToList();
                foreach (var obj in objlist.OrderBy(x => x.JDHeading).ToList())
                {
                    _result.Add(new SelectListItem { Text = obj.JDHeading + "-" + obj.JDDetailed, Value = obj.JobDescId_Pk.ToString() });
                }
            }
            return _result;
        }
        public ActionResult JDTMMapping(int? EmpStatus, int? EmpId, int? JDDetailed)
        {
            JDTMMappingModel obj = new JDTMMappingModel();

            if (Session["UserID"] != null)
            {
                using (var db = new HRDataEntities())
                {
                    if (EmpStatus == null || EmpStatus == 0)
                    {
                        obj.EmpStatus = 1;
                    }
                    else
                    {
                        obj.EmpStatus = Convert.ToInt32(EmpStatus);
                    }
                    if (obj.EmpStatus == 0)
                    {
                        obj.EmpStatus = 1;
                    }
                    obj.EmpId = EmpId;
                    if (EmpStatus == null || EmpStatus == 1)
                    {
                        ViewBag.EmpId = new SelectList(db.tbl_UserDetail.Where(x => x.InJob == 1).OrderBy(x => x.EmpName).ToList(), "EmpId", "EmpName", obj.EmpId);
                    }
                    else
                    {
                        ViewBag.EmpId = new SelectList(db.tbl_UserDetail.Where(x => x.InJob == 0).OrderBy(x => x.EmpName).ToList(), "EmpId", "EmpName", obj.EmpId);
                    }
                    ViewBag.EmpStatus = new SelectList(SharedDropDown.GetUserStatus(), "Value", "Text", obj.EmpStatus).ToList();

                    if (obj.EmpId == null)
                    {
                        obj.EmpId = 0;
                    }
                    obj.JDTMMappingLists = (from a in db.SP_Get_JDTMMapping(null, JDDetailed, EmpId, EmpStatus)
                                            select new JDTMMappingModel
                                            {
                                                JDTMMappingId_Pk = a.JDTMMappingId_Pk,
                                                TeamMemberId_Fk = a.TeamMemberId_Fk,
                                                JobDescId_fk = a.JobDescId_fk,
                                                JDDetailed = a.JDDetailed,
                                                JDHeading = a.JDHeading,
                                                EmpName = a.EmpName,


                                            }).OrderBy(x => x.EmpName).ToList();

                    ViewBag.EmpId_2 = new SelectList(db.tbl_UserDetail.Where(x => x.InJob == 1).OrderBy(x => x.EmpName).ToList(), "EmpId", "EmpName");
                    ViewBag.allJD = new SelectList(JDReportController.GetAllJD(), "Value", "Text", obj.JDDetailed);

                    return View(obj);
                }
            }
            else
            {
                return RedirectToAction("Index", "Home");
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult JDTMMapping(JDTMMappingModel obj)
        {
            if (Session["UserID"] != null)
            {
                if (ModelState.IsValid)
                {
                    try
                    {
                        string user = Session["UserID"].ToString();
                        if (obj.JDTMMappingId_Pk == 0)
                        {
                            using (var db = new HRDataEntities())
                            {
                                var Data = db.SP_InsertUpdate_JDTMMapping(0, obj.TeamMemberId_Fk, obj.JobDescId_fk, Convert.ToInt32(user), HttpContext.Request.UserHostAddress, "I");
                                TempData["Msg"] = CommonMessage.Update;
                                return RedirectToAction("JDTMMapping", "JDReport");

                            }
                        }
                        else
                        {
                            using (var db = new HRDataEntities())
                            {

                                var OldData = db.Tbl_JDTMMapping.Where(x => x.JDTMMappingId_Pk == obj.JDTMMappingId_Pk).FirstOrDefault();
                                if (OldData != null)
                                {



                                    var Data = db.SP_InsertUpdate_JDTMMapping(0, obj.TeamMemberId_Fk, obj.JobDescId_fk, Convert.ToInt32(user), HttpContext.Request.UserHostAddress, "U");
                                    TempData["Msg"] = CommonMessage.Update;
                                    return RedirectToAction("JDTMMapping", "JDReport");

                                }
                                else
                                {
                                    TempData["Msg"] = "No Update";
                                }

                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        return View("Error", ex);
                    }
                }
                else
                {
                    //return RedirectToAction("Index", "Home");
                }
                return RedirectToAction("JDTMMapping", "JDReport");
            }
            else
            {
                return RedirectToAction("Index", "Home");
            }
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteJD(int JDTMMappingId_Pk)
        {
            try
            {
                // Check if the user is authenticated and has a valid UserId
                if (Session["UserID"] != null)
                {
                    using (var db = new HRDataEntities())
                    {
                        // Check if the record exists
                        var record = db.Tbl_JDTMMapping.FirstOrDefault(x => x.JDTMMappingId_Pk == JDTMMappingId_Pk);

                        if (record != null)
                        {
                            var result = db.SP_InsertUpdate_JDTMMapping(
                                JDTMMappingId_Pk,
                                0,
                                0,
                                0,
                                "aaa",
                                "D" // Operation type "D" for delete
                            );

                            // Check the result of the stored procedure call
                            if (result != null)
                            {
                                TempData["Msg"] = CommonMessage.Delete;
                            }
                            else
                            {
                                TempData["Msg"] = "Delete operation failed.";
                            }
                        }
                        else
                        {
                            TempData["Msg"] = "Record not found.";
                        }
                    }

                    // Redirect to the FOBInput2 action with the given FOBId
                    return RedirectToAction("JDTMMapping", "JDReport");
                }
                else
                {
                    // Handle session timeout
                    return RedirectToAction("Index", "Home");
                }
            }
            catch (Exception ex)
            {
                // Handle exceptions and display an error view
                ViewBag.ErrorMessage = ex.Message;
                return View("Error");
            }
        }
        #endregion

        

        #region vandana 


      

        // Main page: Show dropdown + table + edit form
        public ActionResult DailyReportCheckList(int? jobDescId, int? editId)
        {
            var model = new DailyReportPageViewModel();

            // Dropdown: Heading - Description
            model.JobDescList = db.Tbl_JobDescription
                .Select(x => new JobDescModel
                {
                    JobDescId_Pk = x.JobDescId_Pk,
                    JDHeading = x.JDHeading + " - " + x.JDDetailed
                }).ToList();

            model.SelectedJobDescId = jobDescId;

            // Table data
            model.CheckList = db.Tbl_DailyReportCheckList
                .Where(x => !jobDescId.HasValue || x.JobDescId_fk == jobDescId)
                .OrderBy(x => x.DailyRepChListId_Pk)
                .Select(x => new DailyReportCheckViewModel
                {
                    DailyRepChListId_Pk = x.DailyRepChListId_Pk,
                    JobDescId_fk = x.JobDescId_fk,
                    JobDescHeading = db.Tbl_JobDescription
                        .Where(j => j.JobDescId_Pk == x.JobDescId_fk)
                        .Select(j => j.JDHeading + " - " + j.JDDetailed)
                        .FirstOrDefault(),
                    Activity = x.Activity,
                    Status = x.Status,
                    Number = x.Number,
                    AnyOther = x.AnyOther,
                    TimeSpent = x.TimeSpent,
                    IsActive = x.IsActive
                }).ToList();

            // If Edit clicked
            if (editId.HasValue)
            {
                var rec = db.Tbl_DailyReportCheckList.FirstOrDefault(x => x.DailyRepChListId_Pk == editId.Value);
                if (rec != null)
                    ViewBag.EditItem = new DailyReportCheckViewModel
                    {
                        DailyRepChListId_Pk = rec.DailyRepChListId_Pk,
                        JobDescId_fk = rec.JobDescId_fk,
                        Activity = rec.Activity,
                        Status = rec.Status,
                        Number = rec.Number,
                        AnyOther = rec.AnyOther,
                        TimeSpent = rec.TimeSpent
                    };
            }

            return View(model);
        }

        // Save or update
        [HttpPost]
        public ActionResult SaveDailyReport(DailyReportCheckViewModel item)
        {
            if (item.DailyRepChListId_Pk > 0)
            {
                var entity = db.Tbl_DailyReportCheckList
                    .FirstOrDefault(x => x.DailyRepChListId_Pk == item.DailyRepChListId_Pk);

                if (entity != null)
                {
                    entity.Activity = item.Activity;
                    entity.Status = item.Status;
                    entity.Number = item.Number;
                    entity.AnyOther = item.AnyOther;
                    entity.TimeSpent = item.TimeSpent;
                    entity.UpdateBy = Session["UserID"]?.ToString();
                    entity.UpdateOn = DateTime.Now;
                    entity.IPAddress = Request.UserHostAddress;
                }


            }
            else
            {
                // Insert
                var newRec = new Tbl_DailyReportCheckList
                {
                    JobDescId_fk = item.JobDescId_fk,
                    Activity = item.Activity,
                    Status = item.Status,
                    Number = item.Number,
                    AnyOther = item.AnyOther,
                    TimeSpent = item.TimeSpent,
                    IsActive = true,
                    UpdateBy = Session["UserID"]?.ToString(),
                    UpdateOn = DateTime.Now,
                    IPAddress = Request.UserHostAddress
                };
                db.Tbl_DailyReportCheckList.Add(newRec);
            }

            db.SaveChanges();
            TempData["Msg"] = "Record saved successfully!";
            return RedirectToAction("DailyReportCheckList", new { jobDescId = item.JobDescId_fk });
        }
        #endregion

    }
}