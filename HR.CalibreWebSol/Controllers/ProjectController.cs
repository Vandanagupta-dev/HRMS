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
using HRModel.Admin;
using HR.DBService.Repositories;
using HR.CalibreWebSol.Models;
using System.Data;
using System.IO;
using Excel;
using HRModel.Project;
using System.Text;

namespace HR.CalibreWebSol.Controllers
{
    [SessionTimeout]
    public class ProjectController : ApplicationController<UserDetail_Entity, Role>
    {
        // GET: Admin
        IFormatProvider culture = new CultureInfo("en-GB", true);
        ProjectRepository ProjectRepository = new ProjectRepository();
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
        #region ProjectMaster
        public ActionResult ProjectDetailMaster(ProjectModel obj)
        {
            //if (!PageNotAccess())
            //{
            //    return RedirectToAction("PageNotFound", "Common");
            //}
            obj.AdminUserId = UserEntity.isAdmin;
            obj.SearchEmpId = Convert.ToInt32(UserEntity.UserID);
            obj = ProjectRepository.GetProject(obj);
            return View(obj);
        }
        [HttpPost]
        [ValidateInput(false)]
        public ActionResult ProjectDetailMaster(ProjectModel model, HttpPostedFileBase fileDocument)
        {
            try
            {
                var parameters = new object[] { model.ProjectId, model.ClientId, model.ProjectName, model.ProjectDescription, UserEntity.UserID, OfficeEntity.IpAddress };
                var result = (from s in db.Database.SqlQuery<SP_InsertUpdate_ProjectMaster_Result>("SP_InsertUpdate_ProjectMaster {0},{1},{2},{3},{4},{5}", parameters).ToList()
                                          select new SP_InsertUpdate_ProjectMaster_Result
                                          {
                                              ProjectId = s.ProjectId,
                                              ProjectName = s.ProjectName,                                              
                                          }).FirstOrDefault();
                int ProjectId = result.ProjectId;
                int EmpId = 0;
                for (int i = 0; i <= model.ActiveEmployeeList.Count - 1; i++)
                {
                    if (model.ActiveEmployeeList[i].CheckEmpId == true)
                    {
                        EmpId = model.ActiveEmployeeList[i].EmpId;
                        var parameters1 = new object[] { ProjectId, EmpId, UserEntity.UserID, OfficeEntity.IpAddress };
                        var result1 = (from s in db.Database.SqlQuery<SP_Assign_Project_Result>("SP_Assign_Project {0},{1},{2},{3}", parameters1).ToList()
                                      select new SP_Assign_Project_Result
                                      {
                                          ProjectId = s.ProjectId,
                                          Description = s.Description,
                                      }).FirstOrDefault();
                    }
                }
                TempData["Msg"] = "New Project addeded successfully.";
                return Redirect(Request.UrlReferrer.AbsoluteUri);
            }
            catch (Exception ex)
            {
                string error = ex.Message;
                return View(model);
            }
        }
        public ActionResult ProjectChangeStatus(int ProjectId, string ProjectStatus)
        {
            var parameters = new object[] { ProjectId, ProjectStatus, UserEntity.UserID, OfficeEntity.IpAddress };
            var result1 = db.Database.SqlQuery<SP_InsertUpdate_ProjectMaster_Result>("exec SP_ChangeStatus_ProjectMaster {0},{1},{2},{3}", parameters).FirstOrDefault();

            TempData["Msg"] = "Project " + (ProjectStatus == "Open" ? "Close" : "Open") + " Successfully";

            return Redirect(Request.UrlReferrer.AbsoluteUri);
        }
        public ActionResult ClosedPopupAndReload()
        {            
            return Redirect(Request.UrlReferrer.AbsoluteUri);
        }
        bool IsValidEmail(string email)
        {
            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
                return addr.Address == email;
            }
            catch
            {
                return false;
            }
        }
        [HttpPost]
        [ValidateInput(false)]
        public ActionResult UpdateProjectComments(ProjectModel model)
        {
            try
            {
                List<string> ToMailId = new List<string>();
                List<string> ToCC = new List<string>();
                List<string> FilePathList = new List<string>();
                string SendTo = "";
                if (model.CommentsType == "Send")
                {                    
                    SendTo = model.SendTo;
                    if (!string.IsNullOrEmpty(SendTo))
                    {
                        string[] S_MailId = SendTo.Split(',');
                        foreach (string MailId in S_MailId)
                        {
                            ToMailId.Add(MailId);
                        }
                        foreach (string strTo in ToMailId)
                        {
                            if (!IsValidEmail(strTo))
                            {
                                return Json(new { MsgType = "EmailError", Message = "Please check email format" }, JsonRequestBehavior.AllowGet);
                            }
                        }
                    }
                }
                else
                {
                    SendTo = "";
                }

                string Attachment = "";
                var sbAttachments = new StringBuilder();
                for (int i = 0; i < Request.Files.Count; i++)
                {
                    HttpPostedFileBase hpf = Request.Files[i] as HttpPostedFileBase;
                    if(hpf.ContentLength>0)
                    {
                        string Time = DateTime.Now.ToString("yyyyMMddHHmmssffff" + i);
                        string extension = Path.GetExtension(hpf.FileName).ToLower();
                        string fileName1 = "Project_" + Time + extension;

                        string fileName_1 = UploadFile.UploadAnyDocumentWithFileName(hpf, PhysicalFilePath.PathName, PhysicalFilePath.Folder_Project, fileName1);

                        string FilePath = PhysicalFilePath.ActualPathName + PhysicalFilePath.Folder_Project + @"\" + fileName1;
                        FilePathList.Add(FilePath);
                        sbAttachments.Append(fileName1 + ",");
                    }
                }
                if (sbAttachments.Length != 0)
                {
                    Attachment = sbAttachments.ToString().Substring(0, sbAttachments.Length - 1);
                }

                var parameters = new object[] { model.ProjectId, model.Subject, model.Matters, Attachment, SendTo, model.CommentsType, UserEntity.UserID, UserEntity.UserID, OfficeEntity.IpAddress };
                var result = (from s in db.Database.SqlQuery<SP_Insert_ProjectComments_Result>("SP_Insert_ProjectComments {0},{1},{2},{3},{4},{5},{6},{7},{8}", parameters).ToList()
                              select new SP_Insert_ProjectComments_Result
                              {
                                  ProjectId = s.ProjectId,
                                  ProjectName = s.ProjectName,
                              }).FirstOrDefault();
                if (model.CommentsType == "Received")
                {
                    string Msg = "Update successfully.";
                    TempData["Msg"] = Msg;
                    return Json(new { MsgType = "Success", URL = Request.UrlReferrer.AbsoluteUri, Message = Msg }, JsonRequestBehavior.AllowGet);
                }
                else if (model.CommentsType == "Send")
                {
                    var MainSender = new MailingUtility();

                    MainSender.SendWithAttachment(ToMailId, ToCC, model.Subject, model.Matters, FilePathList, null);
                    string Msg = "Update & Send successfully.";
                    TempData["Msg"] = Msg;
                    return Json(new { MsgType = "Success", URL = Request.UrlReferrer.AbsoluteUri, Message = Msg }, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    string Msg = "Update successfully.";
                    TempData["Msg"] = Msg;
                    return Json(new { MsgType = "Success", URL = Request.UrlReferrer.AbsoluteUri, Message = Msg }, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                return Json(new { MsgType = "AppError", Message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }
        public ActionResult GetProjectDetailsForUpdate(int ProjectId)
        {
            ProjectModel obj = new ProjectModel();
            var parameters = new object[] { ProjectId };
            obj.ProjectDetailForUpdateList = (from s in db.Database.SqlQuery<ProjectEList1>("SP_Get_ProjectDetail {0}", parameters).ToList()
                                              select new ProjectEList1
                                              {
                                                  ProjectName = s.ProjectName,
                                                  ClientName = s.ClientName,
                                                  ProjectDescription = s.ProjectDescription,
                                                  AssignEmpName = s.AssignEmpName
                                              }).ToList();
            obj.ProjectCommentsDetailList = (from s in db.Database.SqlQuery<ProjectEList2>("SP_Get_ProjectCommentsDetail {0}", parameters).ToList()
                                             select new ProjectEList2
                                             {
                                                 Subject=s.Subject,
                                                 Matters = s.Matters,
                                                 Attachment = s.Attachment,
                                                 SendTo = s.SendTo,
                                                 CommentsType = s.CommentsType,
                                                 CommentBy = s.CommentBy,
                                                 CommentOn = s.CommentOn
                                             }).ToList();
            return PartialView("_UpdateProjectComments", obj);
        }
        #endregion
    }
}