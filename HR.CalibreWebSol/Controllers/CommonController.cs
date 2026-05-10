using HR.DataBase;
using HR.DBService.Repositories;
using HR.SharedService;
using HRModel;
using HRModel.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using HR.CalibreWebSol.Models;
using System.Globalization;
using System.Data.Entity;
using HRModel.Home;
using System.Web.Routing;
using HR.DBService;
using System.Text;
using System.Data;
using System.Net;
using RestSharp;
using Newtonsoft.Json;
using System.Collections;
using HRModel.Admin;
using System.IO;

namespace HR.CalibreWebSol.Controllers
{
    [SessionTimeout]
    public class CommonController : ApplicationController<UserDetail_Entity, Role>
    {
        IFormatProvider culture = new CultureInfo("en-GB", true);
        CommonRepository CommonRepository = new CommonRepository();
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
        #region DeleteTask
        public ActionResult DeleteTask(TaskModel obj, int? TaskId)
        {
            if (!PageNotAccess())
            {
                return RedirectToAction("PageNotFound", "Common");
            }
            obj.StatusId = obj.StatusId == 0 ? 1 : obj.StatusId;

            obj = CommonRepository.GetTaskForDelete(Convert.ToInt32(UserEntity.UserID), obj.TaskId);

            return View(obj);
        }

        public JsonResult DeleteTaskId(int Id)
        {

            try
            {
                HRDataEntities db = new HRDataEntities();
                var parameter = new object[] { Id };
                var List = db.Database.SqlQuery<int>("SP_DeleteTask {0}", parameter).FirstOrDefault();
                TempData["Msg"] = "Task Deleted Successfully";
            }
            catch
            {
                // Exception ex;
                TempData["Msg"] = CommonMessage.Catchmsg;
            }
            var re = "ok";
            return Json(re, JsonRequestBehavior.AllowGet);
        }
        #endregion
        #region AppIssue
        public ActionResult AppIssueReport(AppIssueReport obj, string search)
        {
            HRDataEntities db = new HRDataEntities();

            if (search == null)
                obj.Status = obj.Status == null ? "Pending" : obj.Status;
            var parameter = new object[] { obj.Id, obj.AppName, obj.Status, null, null, null, "S", UserEntity.UserID, OfficeEntity.IpAddress };
            var result = db.Database.SqlQuery<AppIssuereport_Result>("Sp_AppIssuereport {0},{1},{2},{3},{4},{5},{6},{7},{8}", parameter).ToList();
            //var result = db.Sp_AppIssuereport(obj.Id, obj.AppName, obj.Status, null, null, null, "S", UserEntity.UserID, OfficeEntity.IpAddress).ToList();
            obj.AppIssueReportList = (from s in result
                                      select new AppIssueReport
                                      {
                                          Id = s.Id,
                                          IssueDescription = s.IssueDescription,
                                          DeviceID = s.DeviceID,
                                          CreateDate = s.CreateDate,
                                          PhoneNo = s.PhoneNo,
                                          AppName = s.AppName,
                                          Status = s.Status,
                                          UpdateRemark = s.UpdateRemark,
                                          UpdateBy = s.UpdateBy,
                                          UpdateDate = s.UpdateDate,
                                          AppVersionNo = s.AppVersionNo,
                                          PageName = s.PageName
                                      }).ToList();

            if (obj.AppIssueReportList.Count == 0 && search != null)
            {
                TempData["Msg"] = "No Data Found";
            }
            ModelState.Clear();
            return View(obj);
        }
        [HttpPost]
        public ActionResult AppIssueReport(AppIssueReport obj)
        {
            try
            {
                HRDataEntities db = new HRDataEntities();
                obj.CreateBy = db.tbl_UserDetail.Where(x => x.EmpId == UserEntity.UserID).Select(x => x.EmpName).FirstOrDefault();

                if (obj.Id != 0)
                {
                    var parameter = new object[] { obj.Id, null, obj.Status, null, obj.CreateBy, obj.UpdateRemark, "U", UserEntity.UserID, OfficeEntity.IpAddress };
                    var result = db.Database.SqlQuery<AppIssuereport_Result>("Sp_AppIssuereport {0},{1},{2},{3},{4},{5},{6},{7},{8}", parameter).ToList();
                    //var result = db.Sp_AppIssuereport(obj.Id, null, obj.Status, null, obj.CreateBy, obj.UpdateRemark, "U", UserEntity.UserID, OfficeEntity.IpAddress).ToList();
                    TempData["Msg"] = "Record has been updated successfully";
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
        #region document upload by Admin
        public ActionResult DocumentApproval(DocumentModel obj)
        {

            using (var db = new HRDataEntities())
            {
                ViewBag.DocumentId = new SelectList(db.tbl_DocumentType.OrderBy(x => x.DocumentType), "Id", "DocumentType").ToList();
                int?[] EArray = { 1, 2, 3 };
                ViewBag.EmpIdId = new SelectList(db.tbl_UserDetail.Where(x => x.IsActive == 1 && EArray.Contains(x.UserType)).OrderBy(x => x.EmpName), "EmpId", "EmpName").ToList();

                ViewBag.QualificationTypeId = new SelectList(db.Database.SqlQuery<Qualification_E>("GetQualificationMaster").ToList(), "QId", "Qualification").ToList();
                ViewBag.OtherTypeId = new SelectList(db.tbl_OtherDetailType.Where(x => x.Id != 0), "Id", "TypeName").ToList();
                ViewBag.AddressTypeId = new SelectList(SharedDropDown.GetAddressType().ToList(), "Value", "Text").ToList();
            }
            obj.DocumentfileLists = CommonRepository.GetDocumentAPPList(obj.DocumentId, obj.SubDocumentId);
            return View(obj);
        }
        public JsonResult StatusChangeDocument(int Id)
        {
            HR.DBService.Repositories.CommonRepository AdminR = new DBService.Repositories.CommonRepository();
            int I = AdminR.ApprovedDocumentData(Id, Convert.ToInt32(UserEntity.UserID), OfficeEntity.IpAddress);
            var re = "ok";
            return Json(re, JsonRequestBehavior.AllowGet);
        }
        #endregion
        #region document upload by Admin
        public ActionResult Documentupload(DocumentModel obj)
        {
            if (!PageNotAccess())
            {
                return RedirectToAction("PageNotFound", "Common");
            }
            using (var db = new HRDataEntities())
            {
                int?[] EArray = { 1, 2, 3 };
                ViewBag.EmpIdId = new SelectList(db.tbl_UserDetail.Where(x => x.IsActive == 1 && EArray.Contains(x.UserType)).OrderBy(x => x.EmpName), "EmpId", "EmpName").ToList();
                ViewBag.SearchEmpId = new SelectList(db.tbl_UserDetail.Where(x => x.IsActive == 1 && EArray.Contains(x.UserType)).OrderBy(x => x.EmpName), "EmpId", "EmpName", obj.SearchEmpId).ToList();
                ViewBag.DocumentId = new SelectList(db.tbl_DocumentType.OrderBy(x => x.DocumentType), "Id", "DocumentType").ToList();

                ViewBag.QualificationTypeId = new SelectList(db.Database.SqlQuery<Qualification_E>("GetQualificationMaster").ToList(), "QId", "Qualification").ToList();
                ViewBag.OtherTypeId = new SelectList(db.tbl_OtherDetailType.Where(x => x.Id != 0), "Id", "TypeName").ToList();
                ViewBag.AddressTypeId = new SelectList(SharedDropDown.GetAddressType().ToList(), "Value", "Text").ToList();
            }
            obj.isAdmin = UserEntity.isAdmin;
            obj.CreateEmpId = UserEntity.UserID;
            obj.DocumentfileLists = CommonRepository.GetDocumentPDList(0).Where(x =>
            (obj.SearchEmpId == 0 || x.EmpId == obj.SearchEmpId)
            &&
            (obj.SearchCompany == null || obj.SearchCompany == "" || (x.ClientDetail == null ? "" : x.ClientDetail).ToLower().Contains(obj.SearchCompany.ToLower()))
            ).ToList();
            return View(obj);
        }
        public JsonResult GetSubDocument(int DocumentId)
        {
            List<SelectListItem> SubModuleList = new List<SelectListItem>();
            using (var ctx = new HRDataEntities())
            {
                SubModuleList = new SelectList(ctx.tbl_SubDocumentType.Where(x => x.DocumentId == DocumentId).OrderBy(x => x.Id), "Id", "SubDocumentType").ToList();
            }

            return Json(SubModuleList, JsonRequestBehavior.AllowGet);
        }
        public ActionResult DeleteUploadDocumentData(int DocumentId, string UpdateDocumentType)
        {
            HRDataEntities dbb = new HRDataEntities();
            if (UpdateDocumentType == "Upload" || UpdateDocumentType == "UpdateDraft")
            {
                var removedata = dbb.tbl_DocumentDetail.Where(x => x.Id == DocumentId).FirstOrDefault();
                string sourceFile = PhysicalFilePath.PathName + PhysicalFilePath.Folder_PD + "/" + removedata.DocumentFile;
                string destinationFile = PhysicalFilePath.PathName + PhysicalFilePath.Folder_Delete + "/" + removedata.DocumentFile;
                if (System.IO.File.Exists(sourceFile))
                {
                    System.IO.File.Move(sourceFile, destinationFile);
                }

                string sourceFile_OneDrive = PhysicalFilePath.OneDrive_HR + PhysicalFilePath.Folder_PD + "/" + removedata.DocumentFile;
                string destinationFile_OneDrive = PhysicalFilePath.OneDrive_HR + PhysicalFilePath.Folder_Delete + "/" + removedata.DocumentFile;
                if (sourceFile != destinationFile_OneDrive)
                {
                    if (System.IO.File.Exists(sourceFile_OneDrive))
                    {
                        System.IO.File.Move(sourceFile_OneDrive, destinationFile_OneDrive);
                    }
                }

                tbl_DocumentDetailHistory h = new tbl_DocumentDetailHistory();
                h.Id = removedata.Id;
                h.EmpId = removedata.EmpId;
                h.DocumentDate = removedata.DocumentDate;
                h.DocumentFile = removedata.DocumentFile;
                h.ApprovedBy = removedata.ApprovedBy;
                h.ApprovedDate = removedata.ApprovedDate;
                h.CreateBy = removedata.CreateBy;
                h.CreateDate = removedata.CreateDate;
                h.DocumentId = removedata.DocumentId;
                h.DocumentFor = removedata.DocumentFor;
                h.SubDocumentId = removedata.SubDocumentId;
                h.IpAddress = removedata.IpAddress;
                h.UpdateBy = removedata.UpdateBy;
                h.UpdateOn = removedata.UpdateOn;
                h.HCreateBy = UserEntity.UserID;
                h.HCreateDate = System.DateTime.Now;
                h.HIpAddress = OfficeEntity.IpAddress;
                dbb.tbl_DocumentDetailHistory.Add(h);

                var result = dbb.tbl_DocumentDetail.Remove(removedata);
                dbb.SaveChanges();
            }
            if (UpdateDocumentType == "Address")
            {
                var removedata = dbb.tbl_UserAddressDetail.Where(x => x.Id == DocumentId).FirstOrDefault();
                string sourceFile = PhysicalFilePath.PathName + PhysicalFilePath.Folder_PD + "/" + removedata.RefDocument;
                string destinationFile = PhysicalFilePath.PathName + PhysicalFilePath.Folder_Delete + "/" + removedata.RefDocument;
                if (System.IO.File.Exists(sourceFile))
                {
                    System.IO.File.Move(sourceFile, destinationFile);
                }

                string sourceFile_OneDrive = PhysicalFilePath.OneDrive_HR + PhysicalFilePath.Folder_PD + "/" + removedata.RefDocument;
                string destinationFile_OneDrive = PhysicalFilePath.OneDrive_HR + PhysicalFilePath.Folder_Delete + "/" + removedata.RefDocument;
                if (sourceFile != destinationFile_OneDrive)
                {
                    if (System.IO.File.Exists(sourceFile_OneDrive))
                    {
                        System.IO.File.Move(sourceFile_OneDrive, destinationFile_OneDrive);
                    }
                }

                tbl_UserAddressDetailHistory h = new tbl_UserAddressDetailHistory();
                h.Id = removedata.Id;
                h.EmpId = removedata.EmpId;
                h.EmpId = removedata.EmpId;
                h.AddressType = removedata.AddressType;
                h.Address = removedata.Address;
                h.RefDocument = removedata.RefDocument;
                h.ApprovedBy = removedata.ApprovedBy;
                h.ApproveDate = removedata.ApproveDate;
                h.CreateBy = removedata.CreateBy;
                h.CreateDate = removedata.CreateDate;
                h.UpdateBy = removedata.UpdateBy;
                h.UpdateOn = removedata.UpdateOn;
                h.IpAddress = OfficeEntity.IpAddress;
                dbb.tbl_UserAddressDetailHistory.Add(h);

                var result = dbb.tbl_UserAddressDetail.Remove(removedata);
                dbb.SaveChanges();
            }
            if (UpdateDocumentType == "Bank")
            {
                var removedata = dbb.tbl_UserBankDetail.Where(x => x.Id == DocumentId).FirstOrDefault();
                string sourceFile = PhysicalFilePath.PathName + PhysicalFilePath.Folder_PD + "/" + removedata.RefDocument;
                string destinationFile = PhysicalFilePath.PathName + PhysicalFilePath.Folder_Delete + "/" + removedata.RefDocument;
                if (System.IO.File.Exists(sourceFile))
                {
                    System.IO.File.Move(sourceFile, destinationFile);
                }

                string sourceFile_OneDrive = PhysicalFilePath.OneDrive_HR + PhysicalFilePath.Folder_PD + "/" + removedata.RefDocument;
                string destinationFile_OneDrive = PhysicalFilePath.OneDrive_HR + PhysicalFilePath.Folder_Delete + "/" + removedata.RefDocument;
                if (sourceFile != destinationFile_OneDrive)
                {
                    if (System.IO.File.Exists(sourceFile_OneDrive))
                    {
                        System.IO.File.Move(sourceFile_OneDrive, destinationFile_OneDrive);
                    }
                }

                tbl_UserBankDetailHistory h = new tbl_UserBankDetailHistory();
                h.EmpId = removedata.EmpId;
                h.BankName = removedata.BankName;
                h.BankAddress = removedata.BankAddress;
                h.AccountNo = removedata.AccountNo;
                h.IFSCCode = removedata.IFSCCode;
                h.RefDocument = removedata.RefDocument;
                h.ApprovedBy = removedata.ApprovedBy;
                h.ApproveDate = removedata.ApproveDate;
                h.CreateBy = removedata.CreateBy;
                h.CreateDate = removedata.CreateDate;
                h.UpdateBy = removedata.UpdateBy;
                h.UpdateOn = removedata.UpdateOn;
                h.IpAddress = removedata.IpAddress;
                dbb.tbl_UserBankDetailHistory.Add(h);

                var result = dbb.tbl_UserBankDetail.Remove(removedata);
                dbb.SaveChanges();
            }
            if (UpdateDocumentType == "Other")
            {
                var removedata = dbb.tbl_UserOtherDetail.Where(x => x.Id == DocumentId).FirstOrDefault();
                string sourceFile = PhysicalFilePath.PathName + PhysicalFilePath.Folder_PD + "/" + removedata.RefDocument;
                string destinationFile = PhysicalFilePath.PathName + PhysicalFilePath.Folder_Delete + "/" + removedata.RefDocument;
                if (System.IO.File.Exists(sourceFile))
                {
                    System.IO.File.Move(sourceFile, destinationFile);
                }

                string sourceFile_OneDrive = PhysicalFilePath.OneDrive_HR + PhysicalFilePath.Folder_PD + "/" + removedata.RefDocument;
                string destinationFile_OneDrive = PhysicalFilePath.OneDrive_HR + PhysicalFilePath.Folder_Delete + "/" + removedata.RefDocument;
                if (sourceFile != destinationFile_OneDrive)
                {
                    if (System.IO.File.Exists(sourceFile_OneDrive))
                    {
                        System.IO.File.Move(sourceFile_OneDrive, destinationFile_OneDrive);
                    }
                }

                tbl_UserOtherDetailHistory h = new tbl_UserOtherDetailHistory();
                h.Id = removedata.Id;
                h.EmpId = removedata.EmpId;
                h.DetailTypeId = removedata.DetailTypeId;
                h.DetailType = removedata.DetailType;
                h.ContactName = removedata.ContactName;
                h.RefDocument = removedata.RefDocument;
                h.ApprovedBy = removedata.ApprovedBy;
                h.ApproveDate = removedata.ApproveDate;
                h.CreateBy = removedata.CreateBy;
                h.CreateDate = removedata.CreateDate;
                h.UpdateBy = removedata.UpdateBy;
                h.UpdateOn = removedata.UpdateOn;
                h.IpAddress = removedata.IpAddress;
                dbb.tbl_UserOtherDetailHistory.Add(h);

                var result = dbb.tbl_UserOtherDetail.Remove(removedata);
                dbb.SaveChanges();
            }
            if (UpdateDocumentType == "Education")
            {
                var removedata = dbb.tbl_EducationDetail.Where(x => x.EDId == DocumentId).FirstOrDefault();
                string sourceFile = PhysicalFilePath.PathName + PhysicalFilePath.Folder_PD + "/" + removedata.Document;
                string destinationFile = PhysicalFilePath.PathName + PhysicalFilePath.Folder_Delete + "/" + removedata.Document;
                if (System.IO.File.Exists(sourceFile))
                {
                    System.IO.File.Move(sourceFile, destinationFile);
                }

                string sourceFile_OneDrive = PhysicalFilePath.OneDrive_HR + PhysicalFilePath.Folder_PD + "/" + removedata.Document;
                string destinationFile_OneDrive = PhysicalFilePath.OneDrive_HR + PhysicalFilePath.Folder_Delete + "/" + removedata.Document;
                if (sourceFile != destinationFile_OneDrive)
                {
                    if (System.IO.File.Exists(sourceFile_OneDrive))
                    {
                        System.IO.File.Move(sourceFile_OneDrive, destinationFile_OneDrive);
                    }
                }

                tbl_EducationDetailHistory h = new tbl_EducationDetailHistory();
                h.EDId = removedata.EDId;
                h.EducationType = removedata.EducationType;
                h.Qualification = removedata.Qualification;
                h.Stream = removedata.Stream;
                h.Marks = removedata.Marks;
                h.PassingYear = removedata.PassingYear;
                h.Document = removedata.Document;
                h.InstituteName = removedata.InstituteName;
                h.EmpId = removedata.EmpId;
                h.FullMarks = removedata.FullMarks;
                h.CreateBy = removedata.CreateBy;
                h.CreateDate = removedata.CreateDate;
                h.UpdateBy = removedata.UpdateBy;
                h.UpdateOn = removedata.UpdateOn;
                h.IpAddress = removedata.IpAddress;
                dbb.tbl_EducationDetailHistory.Add(h);

                var result = dbb.tbl_EducationDetail.Remove(removedata);
                dbb.SaveChanges();
            }

            TempData["Msg"] = "Record deleted successfully";
            return Redirect(Request.UrlReferrer.AbsoluteUri);
        }
        public JsonResult GetUploadDocumentData(int DocumentId, string UpdateDocumentType)
        {
            DocumentModel obj = new DocumentModel();
            if (DocumentId != 0)
            {
                HRDataEntities dbb = new HRDataEntities();
                if (UpdateDocumentType == "Upload" || UpdateDocumentType == "UpdateDraft")
                {
                    obj = (from u in dbb.tbl_DocumentDetail.Where(x => x.Id == DocumentId).ToList()
                           select new DocumentModel
                           {
                               ClientId = u.CompanyId,
                               ClientDetail = u.CompanyId == 0 ? "" : u.CompanyId == null ? "" : CommonRepository.GetClientDetails("").ToList().Where(x => x.ClientId == u.CompanyId).Select(x => x.ClientDetail).FirstOrDefault(),
                               DocumentId = u.DocumentId,
                               SubDocumentId = u.SubDocumentId,
                               SubSubDocumentId = u.SubSubDocumentId,
                               DocumentFor = u.DocumentFor,
                               EmpIdId = u.EmpId
                           }).FirstOrDefault();
                }
                if (UpdateDocumentType == "Address")
                {
                    obj = (from u in dbb.tbl_UserAddressDetail.Where(x => x.Id == DocumentId).ToList()
                           select new DocumentModel
                           {
                               ClientId = 1,
                               ClientDetail = CommonRepository.GetClientDetails("").ToList().Where(x => x.ClientId == 1).Select(x => x.ClientDetail).FirstOrDefault(),
                               DocumentId = 5,
                               SubDocumentId = 8,
                               SubSubDocumentId = 1,
                               DocumentFor = u.Address,
                               AddressTypeId = u.AddressType,
                               EmpIdId = u.EmpId
                           }).FirstOrDefault();
                }
                if (UpdateDocumentType == "Bank")
                {
                    obj = (from u in dbb.tbl_UserBankDetail.Where(x => x.Id == DocumentId).ToList()
                           select new DocumentModel
                           {
                               ClientId = 1,
                               ClientDetail = CommonRepository.GetClientDetails("").ToList().Where(x => x.ClientId == 1).Select(x => x.ClientDetail).FirstOrDefault(),
                               DocumentId = 5,
                               SubDocumentId = 8,
                               SubSubDocumentId = 2,
                               DocumentFor = u.BankName,
                               EmpIdId = u.EmpId
                           }).FirstOrDefault();
                }
                if (UpdateDocumentType == "Other")
                {
                    obj = (from u in dbb.tbl_UserOtherDetail.Where(x => x.Id == DocumentId).ToList()
                           select new DocumentModel
                           {
                               ClientId = 1,
                               ClientDetail = CommonRepository.GetClientDetails("").ToList().Where(x => x.ClientId == 1).Select(x => x.ClientDetail).FirstOrDefault(),
                               DocumentId = 5,
                               SubDocumentId = 8,
                               SubSubDocumentId = 3,
                               DocumentFor = u.DetailType,
                               EmpIdId = u.EmpId,
                               OtherTypeId = Convert.ToInt32(u.DetailTypeId)
                           }).FirstOrDefault();
                }
                if (UpdateDocumentType == "Education")
                {
                    obj = (from u in dbb.tbl_EducationDetail.Where(x => x.EDId == DocumentId).ToList()
                           select new DocumentModel
                           {
                               ClientId = 1,
                               ClientDetail = CommonRepository.GetClientDetails("").ToList().Where(x => x.ClientId == 1).Select(x => x.ClientDetail).FirstOrDefault(),
                               DocumentId = 5,
                               SubDocumentId = 8,
                               SubSubDocumentId = 4,
                               DocumentFor = u.Stream,
                               EmpIdId = u.EmpId,
                               QualificationTypeId = Convert.ToInt32(u.Qualification)
                           }).FirstOrDefault();
                }
            }
            return Json(obj, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public ActionResult Documentupload(DocumentModel obj, HttpPostedFileBase DocumentFile, HttpPostedFileBase DocumentFile1)
        {
            int CreateBy = Convert.ToInt32(UserEntity.UserID);
            string Ip = OfficeEntity.IpAddress;
            string result = "";
            if (DocumentFile != null)
            {
                if (DocumentFile.ContentLength > 0)
                {
                    string[] allowedfileextensions = new string[] { ".jpg", ".png", ".jpeg", ".JPG", ".PNG", ".JPEG", ".bmp", ".BMP", ".pdf" };
                    if (!allowedfileextensions.Contains(DocumentFile.FileName.Substring(DocumentFile.FileName.LastIndexOf('.'))))
                    {
                        TempData["Msg"] = "Selected File Type Not Supported";
                        return Redirect(Request.UrlReferrer.AbsoluteUri);
                    }
                    else
                    {
                        string fileName = UploadFile.UploadAnyDocument(DocumentFile, PhysicalFilePath.PathName, PhysicalFilePath.Folder_PD, "PD_");
                        if (fileName != null)
                        {
                            obj.DocumentFile = fileName;
                        }
                        else
                        {
                            TempData["Msg"] = "Error In File Upload";
                            return Redirect(Request.UrlReferrer.AbsoluteUri);
                        }
                    }
                }
            }
            if (DocumentFile1 != null)
            {
                if (DocumentFile1.ContentLength > 0)
                {
                    string[] allowedfileextensions = new string[] { ".jpg", ".png", ".jpeg", ".JPG", ".PNG", ".JPEG", ".bmp", ".BMP", ".pdf" };
                    if (!allowedfileextensions.Contains(DocumentFile1.FileName.Substring(DocumentFile1.FileName.LastIndexOf('.'))))
                    {
                        TempData["Msg"] = "Selected File Type Not Supported";
                        return Redirect(Request.UrlReferrer.AbsoluteUri);
                    }
                    else
                    {
                        string fileName = UploadFile.UploadAnyDocument(DocumentFile1, PhysicalFilePath.PathName, PhysicalFilePath.Folder_PD, "PD_");
                        if (fileName != null)
                        {
                            obj.DocumentFile = fileName;
                        }
                        else
                        {
                            TempData["Msg"] = "Error In File Upload";
                            return Redirect(Request.UrlReferrer.AbsoluteUri);
                        }
                    }
                }
            }

            if (obj.UpdateId > 0)
            {
                obj.CompanyId = Convert.ToInt32(obj.ClientId);
                result = CommonRepository.InsertDocumentPD(obj, Convert.ToInt32(UserEntity.UserID), OfficeEntity.IpAddress);
                TempData["Msg"] = result;
            }
            else
            {
                obj.CompanyId = Convert.ToInt32(obj.ClientId);
                result = CommonRepository.InsertDocumentPD(obj, Convert.ToInt32(UserEntity.UserID), OfficeEntity.IpAddress);
                TempData["Msg"] = result;
            }


            return Redirect(Request.UrlReferrer.AbsoluteUri);
        }
        #endregion
        #region document upload by User
        public ActionResult UploadDocument(DocumentModel obj)
        {
            if (!PageNotAccess())
            {
                return RedirectToAction("PageNotFound", "Common");
            }
            using (var db = new HRDataEntities())
            {
                ViewBag.DocumentId = new SelectList(db.tbl_DocumentType.OrderBy(x => x.DocumentType), "Id", "DocumentType").ToList();
            }

            obj.DocumentfileLists = CommonRepository.GetDocumentPDList(Convert.ToInt32(UserEntity.UserID));
            return View(obj);
        }

        [HttpPost]
        public ActionResult UploadDocument(DocumentModel obj, HttpPostedFileBase DocumentFile)
        {
            int CreateBy = Convert.ToInt32(UserEntity.UserID);
            string Ip = OfficeEntity.IpAddress;
            string result = "";
            if (DocumentFile != null)
            {
                if (DocumentFile.ContentLength > 0)
                {
                    string[] allowedfileextensions = new string[] { ".jpg", ".png", ".jpeg", ".JPG", ".PNG", ".JPEG", ".bmp", ".BMP", ".pdf" };
                    if (!allowedfileextensions.Contains(DocumentFile.FileName.Substring(DocumentFile.FileName.LastIndexOf('.'))))
                    {
                        TempData["Msg"] = "Selected File Type Not Supported";
                        return RedirectToAction("UploadDocument", "Common");
                    }
                    else
                    {
                        string fileName = UploadFile.UploadAnyDocument(DocumentFile, PhysicalFilePath.PathName, PhysicalFilePath.Folder_PD, "PD_");
                        if (fileName != null)
                        {
                            obj.DocumentFile = fileName;
                            obj.DocumentFirstType = 1;
                            obj.EmpIdId = Convert.ToInt32(UserEntity.UserID);
                            obj.CompanyId = Convert.ToInt32(UserEntity.CompanyId);
                            obj.IsDraft = 0;
                            obj.UpdateId = 0;
                            result = CommonRepository.InsertDocumentPD(obj, Convert.ToInt32(UserEntity.UserID), OfficeEntity.IpAddress);
                            TempData["Msg"] = result;
                        }
                        else
                        {
                            TempData["Msg"] = "Error In File Upload";
                            return RedirectToAction("UploadDocument", "Common");
                        }
                    }
                }
            }
            else
            {

                TempData["Msg2"] = "Please Enter File Name.";
            }


            return Redirect(Request.UrlReferrer.AbsoluteUri);
        }
        #endregion
        #region Task Pagename

        [HttpGet]
        public ActionResult TaskDropDownMaster(TaskDropDownMasterModel obj)
        {
            if (!PageNotAccess())
            {
                return RedirectToAction("PageNotFound", "Common");
            }
            ViewBag.PageStatusId = new SelectList(SharedDropDown.GetDropDownStatus().OrderBy(x => x.Text), "Value", "Text", 1).ToList();
            ViewBag.ModuleId = CommonRepository.GetModuleDD();
            ViewBag.SubModuleId = CommonRepository.GetSubModuleDD(Convert.ToInt32(obj.ModuleId) != 0 ? Convert.ToInt32(obj.ModuleId) : 0);
            ViewBag.ModuleNameS = new SelectList(CommonRepository.GetModuleDD().OrderBy(x => x.Text), "Text", "Text").ToList();
            ViewBag.SubModuleNameS = new SelectList(CommonRepository.GetSubModuleDD(Convert.ToInt32(obj.ModuleId) != 0 ? Convert.ToInt32(obj.ModuleId) : 0).OrderBy(x => x.Text), "Text", "Text").ToList();

            if (obj.Search != null)
            {
                obj = CommonRepository.GetDropDownMasterList(obj.ModuleId, obj.SubModuleId);
                obj.Search = "Search";
            }

            return View(obj);
        }
        public ActionResult PageNamePendency(TaskDropDownMasterModel obj)
        {
            ViewBag.PageNamePendencyId = new SelectList(SharedDropDown.GetPageNameStatus().OrderBy(x => x.Text), "Value", "Text").ToList();
            ViewBag.PageStatusId = new SelectList(SharedDropDown.GetDropDownStatus().OrderBy(x => x.Text), "Value", "Text", 1).ToList();
            ViewBag.ModuleId = CommonRepository.GetModuleDD();
            ViewBag.SubModuleId = CommonRepository.GetSubModuleDD(Convert.ToInt32(obj.ModuleId) != 0 ? Convert.ToInt32(obj.ModuleId) : 0);
            ViewBag.ModuleNameS = new SelectList(CommonRepository.GetModuleDD().OrderBy(x => x.Text), "Text", "Text").ToList();
            ViewBag.SubModuleNameS = new SelectList(CommonRepository.GetSubModuleDD(Convert.ToInt32(obj.ModuleId) != 0 ? Convert.ToInt32(obj.ModuleId) : 0).OrderBy(x => x.Text), "Text", "Text").ToList();

            HRDataEntities db = new HRDataEntities();

            obj.TaskDropDownPageList = (from s in db.Database.SqlQuery<TaskDropDownPage>("Sp_GetPageNamePendanceList").ToList()
                                        select new TaskDropDownPage
                                        {
                                            ModuleId = s.ModuleId,
                                            ModuleName = s.ModuleName,
                                            ModuleStatus = s.ModuleStatus,
                                            SubModuleId = s.SubModuleId,
                                            SubModuleName = s.SubModuleName,
                                            SubModuleStatus = s.SubModuleStatus,
                                            PageNameId = s.PageNameId,
                                            PageName = s.PageName,
                                            PageNameStatus = s.PageNameStatus,
                                            PageNameStatus_N = s.PageNameStatus_N,
                                            NoOfDropDown = s.NoOfDropDown,
                                            NoOfTextbox = s.NoOfTextbox,
                                            NoOfFileUpload = s.NoOfFileUpload,
                                            NoOfRadioButton = s.NoOfRadioButton,
                                            NoOfCheckBox = s.NoOfCheckBox,
                                            OtherNote = s.OtherNote,
                                            NoOfActionButton = s.NoOfActionButton,
                                            Flag = s.Flag,
                                            Flag_Name = s.Flag_Name,
                                            PopupName = s.PopupName,
                                            PageFileName = s.PageFileName == null ? null : PhysicalFilePath.ActualPathName + PhysicalFilePath.Folder_DailyTaskDocument + "/" + s.PageFileName,
                                            EmpName = s.EmpName,

                                        }).ToList();

            return View(obj);
        }
        [HttpPost]
        [ActionName("TaskDropDownMaster")]
        public ActionResult TaskDropDownMasterPost(TaskDropDownMasterModel obj, HttpPostedFileBase PageFile)
        {
            int CreateBy = Convert.ToInt32(UserEntity.UserID);
            string Ip = OfficeEntity.IpAddress;
            string result = "";
            obj.PageStatusId = 1;

            if (CreateBy == 1)
            {
                obj.Flag = 1;
            }
            else
            {
                obj.Flag = 0;
            }

            if (PageFile != null)
            {
                if (PageFile.ContentLength > 0)
                {
                    string[] allowedfileextensions = new string[] { ".jpg", ".png", ".jpeg", ".JPG", ".PNG", ".JPEG", ".bmp", ".BMP", ".pdf" };
                    if (!allowedfileextensions.Contains(PageFile.FileName.Substring(PageFile.FileName.LastIndexOf('.'))))
                    {
                        TempData["Msg"] = "Selected File Type Not Supported";
                        return RedirectToAction("TaskDropDownMaster", "Common");
                    }
                    else
                    {
                        string fileName = UploadFile.UploadAnyDocument(PageFile, PhysicalFilePath.PathName, PhysicalFilePath.Folder_DailyTaskDocument, "Page_");
                        if (fileName != null)
                        {
                            obj.PageFile = fileName;
                            result = CommonRepository.CreateDropDownMaster(obj.ModuleId, obj.SubModuleId, obj.AddPageName, obj.NoOfDD, obj.NoOfTextbox, obj.NoOfFileUpload, obj.NoofRadioButton, obj.NoofCheckBox, obj.ActionBtn, obj.OtherNote, Convert.ToInt32(obj.PageStatusId), CreateBy, Ip, obj.NoOfPopUp, obj.PageFile, obj.Flag);
                            TempData["Msg"] = result;
                        }
                        else
                        {
                            TempData["Msg"] = "Error In File Upload";
                            return RedirectToAction("TaskDropDownMaster", "Common");
                        }
                    }
                }
            }
            else
            {
                result = CommonRepository.CreateDropDownMaster(obj.ModuleId, obj.SubModuleId, obj.AddPageName, obj.NoOfDD, obj.NoOfTextbox, obj.NoOfFileUpload, obj.NoofRadioButton, obj.NoofCheckBox, obj.ActionBtn, obj.OtherNote, Convert.ToInt32(obj.PageStatusId), CreateBy, Ip, obj.NoOfPopUp, obj.PageFile, obj.Flag);
                if (result == "Page Name Save Successfully")
                {
                    if (UserEntity.UserID != 1)
                    {
                        HRDataEntities db = new HRDataEntities();
                        int PageId = db.tbl_PageNameMaster.Max(x => x.PageId);
                        obj.TaskDropDownPageList = (from s in db.Database.SqlQuery<TaskDropDownPage>("Sp_GetPageNamePendanceListNew " + PageId).ToList()
                                                    select new TaskDropDownPage
                                                    {
                                                        ModuleId = s.ModuleId,
                                                        ModuleName = s.ModuleName,
                                                        ModuleStatus = s.ModuleStatus,
                                                        SubModuleId = s.SubModuleId,
                                                        SubModuleName = s.SubModuleName,
                                                        SubModuleStatus = s.SubModuleStatus,
                                                        PageNameId = s.PageNameId,
                                                        PageName = s.PageName,
                                                        PageNameStatus = s.PageNameStatus,
                                                        PageNameStatus_N = s.PageNameStatus_N,
                                                        NoOfDropDown = s.NoOfDropDown,
                                                        NoOfTextbox = s.NoOfTextbox,
                                                        NoOfFileUpload = s.NoOfFileUpload,
                                                        NoOfRadioButton = s.NoOfRadioButton,
                                                        NoOfCheckBox = s.NoOfCheckBox,
                                                        OtherNote = s.OtherNote,
                                                        NoOfActionButton = s.NoOfActionButton,
                                                        Flag = s.Flag,
                                                        Flag_Name = s.Flag_Name,
                                                        PopupName = s.PopupName,
                                                        PageFileName = s.PageFileName == null ? null : PhysicalFilePath.ActualPathName + PhysicalFilePath.Folder_DailyTaskDocument + "/" + s.PageFileName,
                                                        EmpName = s.EmpName,
                                                    }).ToList();

                        var data = obj.TaskDropDownPageList.FirstOrDefault();
                        string AdminMailId = db.tbl_UserDetail.Where(x => x.EmpId == 1).Select(x => x.OfficialEmailId).FirstOrDefault();
                        string EmpMailId = db.tbl_UserDetail.Where(x => x.EmpId == UserEntity.UserID).Select(x => x.OfficialEmailId).FirstOrDefault();
                        MailString.PageNameFormat_Employee(data, AdminMailId, EmpMailId);
                    }
                }

                TempData["Msg"] = result;
            }

            return Redirect(Request.UrlReferrer.AbsoluteUri);
        }

        public ActionResult UpdatePageNameStatus(TaskDropDownMasterModel obj)
        {
            string result = CommonRepository.UpdatePageStatus(Convert.ToInt32(obj.PageStatusId), Convert.ToInt32(obj.PageNameId));
            TempData["Msg"] = result;
            return Redirect(Request.UrlReferrer.AbsoluteUri);
        }
        public ActionResult UpdatePageNamePendancy(TaskDropDownMasterModel obj, string Reason)
        {
            HRDataEntities db = new HRDataEntities();
            obj.TaskDropDownPageList = (from s in db.Database.SqlQuery<TaskDropDownPage>("Sp_GetPageNamePendanceListNew " + obj.PageNameId).ToList()
                                        select new TaskDropDownPage
                                        {
                                            ModuleId = s.ModuleId,
                                            ModuleName = s.ModuleName,
                                            ModuleStatus = s.ModuleStatus,
                                            SubModuleId = s.SubModuleId,
                                            SubModuleName = s.SubModuleName,
                                            SubModuleStatus = s.SubModuleStatus,
                                            PageNameId = s.PageNameId,
                                            PageName = s.PageName,
                                            PageNameStatus = s.PageNameStatus,
                                            PageNameStatus_N = s.PageNameStatus_N,
                                            NoOfDropDown = s.NoOfDropDown,
                                            NoOfTextbox = s.NoOfTextbox,
                                            NoOfFileUpload = s.NoOfFileUpload,
                                            NoOfRadioButton = s.NoOfRadioButton,
                                            NoOfCheckBox = s.NoOfCheckBox,
                                            OtherNote = s.OtherNote,
                                            NoOfActionButton = s.NoOfActionButton,
                                            Flag = s.Flag,
                                            Flag_Name = s.Flag_Name,
                                            PopupName = s.PopupName,
                                            PageFileName = s.PageFileName == null ? null : PhysicalFilePath.ActualPathName + PhysicalFilePath.Folder_DailyTaskDocument + "/" + s.PageFileName,
                                            EmpName = s.EmpName,
                                            CreateBy = s.CreateBy
                                        }).ToList();

            var data = obj.TaskDropDownPageList.FirstOrDefault();
            int CreateBy = data.CreateBy;
            string AdminMailId = db.tbl_UserDetail.Where(x => x.EmpId == UserEntity.UserID).Select(x => x.OfficialEmailId).FirstOrDefault();
            string EmpMailId = db.tbl_UserDetail.Where(x => x.EmpId == CreateBy).Select(x => x.OfficialEmailId).FirstOrDefault();


            string result = CommonRepository.UpdatePagePendancy(Convert.ToInt32(obj.PageNamePendencyId), Convert.ToInt32(obj.PageNameId));

            MailString.PageNameFormat_Admin(data, AdminMailId, EmpMailId, (obj.PageNamePendencyId == 1 ? "Approve" : "Reject"), Reason);

            TempData["Msg"] = result;
            return Redirect(Request.UrlReferrer.AbsoluteUri);
        }
        public ActionResult UpdatePageName(TaskDropDownMasterModel obj, HttpPostedFileBase PageFile1)
        {
            int CreateBy = Convert.ToInt32(UserEntity.UserID);
            string Ip = OfficeEntity.IpAddress;
            if (PageFile1 != null)
            {
                if (PageFile1.ContentLength > 0)
                {
                    string[] allowedfileextensions = new string[] { ".jpg", ".png", ".jpeg", ".JPG", ".PNG", ".JPEG", ".bmp", ".BMP", ".pdf" };
                    if (!allowedfileextensions.Contains(PageFile1.FileName.Substring(PageFile1.FileName.LastIndexOf('.'))))
                    {
                        TempData["Msg"] = "Selected File Type Not Supported";
                        return RedirectToAction("TaskDropDownMaster", "Common");
                    }
                    else
                    {
                        string fileName = UploadFile.UploadAnyDocument(PageFile1, PhysicalFilePath.PathName, PhysicalFilePath.Folder_DailyTaskDocument, "Page_");
                        if (fileName != null)
                        {
                            obj.PageFile = fileName;
                            string result = CommonRepository.UpdateDropDownMaster(Convert.ToInt32(obj.PageNameId), obj.ModuleId, obj.SubModuleId, obj.AddPageName, obj.NoOfDD, obj.NoOfTextbox, obj.NoOfFileUpload, obj.NoofRadioButton, obj.NoofCheckBox, obj.ActionBtn, obj.OtherNote, Convert.ToInt32(obj.PageStatusId), CreateBy, Ip, obj.NoOfPopUp, obj.PageFile);
                            TempData["Msg"] = result;
                        }
                        else
                        {
                            TempData["Msg"] = "Error In File Upload";
                            return RedirectToAction("TaskDropDownMaster", "Common");
                        }
                    }
                }
            }
            else
            {
                string result = CommonRepository.UpdateDropDownMaster(Convert.ToInt32(obj.PageNameId), obj.ModuleId, obj.SubModuleId, obj.AddPageName, obj.NoOfDD, obj.NoOfTextbox, obj.NoOfFileUpload, obj.NoofRadioButton, obj.NoofCheckBox, obj.ActionBtn, obj.OtherNote, Convert.ToInt32(obj.PageStatusId), CreateBy, Ip, obj.NoOfPopUp, obj.PageFile);
                TempData["Msg"] = result;
            }

            return Redirect(Request.UrlReferrer.AbsoluteUri);
        }
        public JsonResult AddModule(string ModuleName)
        {
            List<SelectListItem> D1 = new List<SelectListItem>();
            int CreateBy = Convert.ToInt32(UserEntity.UserID);
            string Ip = OfficeEntity.IpAddress;
            string result = CommonRepository.AddModule(ModuleName, CreateBy, Ip);
            if (result == "Module Addedd Successfully")
                D1 = CommonRepository.GetModuleDD();
            else
                D1 = null;
            return Json(D1, JsonRequestBehavior.AllowGet);
        }
        public ActionResult UpdateModule(TaskDropDownMasterModel obj)
        {
            int CreateBy = Convert.ToInt32(UserEntity.UserID);
            string result = CommonRepository.UpdateModule(Convert.ToInt32(obj.ModuleId), obj.ModuleName, CreateBy);
            TempData["Msg"] = result;
            return Redirect(Request.UrlReferrer.AbsoluteUri);
        }
        public JsonResult AddSubModule(int ModuleId, string SubModule)
        {

            List<SelectListItem> D1 = new List<SelectListItem>();
            int CreateBy = Convert.ToInt32(UserEntity.UserID);
            string Ip = OfficeEntity.IpAddress;
            string result = CommonRepository.AddSubModule(ModuleId, SubModule, CreateBy, Ip);
            if (result == "Sub Module Added Successfully")
                D1 = CommonRepository.GetSubModuleDD(ModuleId);
            else
                D1 = null;
            return Json(D1, JsonRequestBehavior.AllowGet);
        }
        public ActionResult UpdateSubModule(TaskDropDownMasterModel obj)
        {
            int CreateBy = Convert.ToInt32(UserEntity.UserID);
            string result = CommonRepository.UpdateSubModule(Convert.ToInt32(obj.SubModuleId), Convert.ToInt32(obj.ModuleId), obj.SubModuleName, CreateBy);
            TempData["Msg"] = result;
            return Redirect(Request.UrlReferrer.AbsoluteUri);
        }
        public JsonResult GetSubModule(int ModuleId)
        {
            List<SelectListItem> SubModuleList = new List<SelectListItem>();
            SubModuleList = CommonRepository.GetSubModuleDD(ModuleId);
            return Json(SubModuleList, JsonRequestBehavior.AllowGet);
        }
        public JsonResult GetPageName(int SubModuleId)
        {
            List<SelectListItem> PageNameList = new List<SelectListItem>();
            PageNameList = CommonRepository.GetPageName(SubModuleId);
            return Json(PageNameList, JsonRequestBehavior.AllowGet);
        }
        #endregion
        #region Task
        #region task 1 by abhishek

        public ActionResult TaskMasterTemp(TaskModel obj)
        {
            //if (!PageNotAccess())
            //{
            //    return RedirectToAction("PageNotFound", "Common");
            //}
            int IsPendingOutTime = obj.IsPendingOutTime;
            obj.StatusId = obj.StatusId == 0 ? 1 : obj.StatusId;
            ViewBag.StatusId = new SelectList(SharedDropDown.GetDailyWorkStaus(), "Value", "Text", obj.Status).ToList();
            ViewBag.DeveloperId = CommonRepository.GetActiveEmployee(UserEntity.UserID);
            ViewBag.ModuleId = CommonRepository.GetModuleDD();
            ViewBag.SubModuleId = CommonRepository.GetSubModuleDD(0);
            ViewBag.PageNameId = CommonRepository.GetPageName(0);
            ViewBag.IsItWillLive = new SelectList(SharedDropDown.GetIsSelected(), "Value", "Text", 2).ToList();
            ViewBag.IsInTesting = new SelectList(SharedDropDown.GetIsSelected(), "Value", "Text", 1).ToList();
            obj = CommonRepository.GetTaskListWithDateTemp(obj.SearchDate, obj.SearchDate1, obj.StatusId, UserEntity.UserID);
            obj.IsPendingOutTime = IsPendingOutTime;
            return View(obj);
        }

        #endregion

        public ActionResult TaskMaster(TaskModel obj)
        {
            if (!PageNotAccess())
            {
                return RedirectToAction("PageNotFound", "Common");
            }
            int IsPendingOutTime = obj.IsPendingOutTime;
            obj.StatusId = obj.StatusId == 0 ? 1 : obj.StatusId;
            ViewBag.StatusId = new SelectList(SharedDropDown.GetDailyWorkStaus(), "Value", "Text", obj.Status).ToList();
            ViewBag.DeveloperId = CommonRepository.GetActiveEmployee(UserEntity.UserID);
            ViewBag.ModuleId = CommonRepository.GetModuleDD();
            ViewBag.SubModuleId = CommonRepository.GetSubModuleDD(0);
            ViewBag.PageNameId = CommonRepository.GetPageName(0);
            ViewBag.IsItWillLive = new SelectList(SharedDropDown.GetIsSelected(), "Value", "Text", 2).ToList();
            ViewBag.IsInTesting = new SelectList(SharedDropDown.GetIsSelected(), "Value", "Text", 1).ToList();
            obj = CommonRepository.GetTaskListWithDate(obj.SearchDate, obj.SearchDate1, obj.StatusId, UserEntity.UserID);
            obj.IsPendingOutTime = IsPendingOutTime;
            return View(obj);
        }
        [HttpPost]
        [ActionName("TaskMaster")]
        [ValidateInput(false)]
        
        public ActionResult TaskMasterPost(TaskModel obj, int? DeveloperId)
        {
            int CreateBy = Convert.ToInt32(UserEntity.UserID);
            string Ip = OfficeEntity.IpAddress;
            string result = "";
            if (obj.PageNameDes != null)
            {
                if (obj.DeveloperId != 0)
                {
                    result = CommonRepository.InsertTaskTemp(obj.PageNameId, obj.DeveloperId, obj.ModuleId, obj.SubModuleId, obj.ExpectedTime, obj.Description, Ip, CreateBy, obj.PageNameDes, obj.Date);
                }
                else
                {
                    result = CommonRepository.CreateUnAssignTask(obj.ModuleId, obj.SubModuleId, obj.PageNameId, obj.ExpectedTime, obj.Description, UserEntity.UserID, OfficeEntity.IpAddress);
                }
            }
            else if (obj.PageNameId != 0)
            {
                if (obj.DeveloperId != 0)
                {
                    result = CommonRepository.InsertTask(obj.PageNameId, obj.DeveloperId, obj.ModuleId, obj.SubModuleId, obj.ExpectedTime, obj.Description, Ip, CreateBy);
                }
                else
                {
                    result = CommonRepository.CreateUnAssignTask(obj.ModuleId, obj.SubModuleId, obj.PageNameId, obj.ExpectedTime, obj.Description, UserEntity.UserID, OfficeEntity.IpAddress);
                }


            }

            TempData["Msg"] = result;
            return Redirect(Request.UrlReferrer.AbsoluteUri);
        }
        [HttpPost]
        public ActionResult TaskMasterPostForUpdate(TaskModel obj)
        {
            int CreateBy = Convert.ToInt32(UserEntity.UserID);
            string Ip = OfficeEntity.IpAddress;
            if (obj.PageNameDes != null)
            {
                string result = CommonRepository.UpdateTaskTemp(obj.TaskId, obj.PageNameId, obj.DeveloperId, obj.ModuleId, obj.SubModuleId, obj.ExpectedTime, obj.Description, Ip, CreateBy, obj.PageNameDes);
                TempData["Msg"] = result;
            }
            else if (obj.PageNameId != 0)
            {
                string result = CommonRepository.UpdateTask(obj.TaskId, obj.PageNameId, obj.DeveloperId, obj.ModuleId, obj.SubModuleId, obj.ExpectedTime, obj.Description, Ip, CreateBy);
                TempData["Msg"] = result;
            }

            return Redirect(Request.UrlReferrer.AbsoluteUri);
        }
        public JsonResult GetTaskDetail(int TaskId)
        {
            HRDataEntities db = new HRDataEntities();
            var TaskData = db.tbl_DailyWorkData.Where(x => x.WorkId == TaskId).FirstOrDefault();
            return Json(TaskData, JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ActionResult ActionOnTask(TaskModel obj, HttpPostedFileBase[] TaskDocument)
        {
            var fileNameToSave = "";
            if (TaskDocument != null)
            {
                foreach (HttpPostedFileBase file in TaskDocument)
                {
                    if (file != null)
                    {
                        fileNameToSave = UploadFile.UploadAnyDocument(file, PhysicalFilePath.PathName, PhysicalFilePath.Folder_DailyTaskDocument, "DailyTaskDocument_");
                    }

                }
            }
            string Ip = OfficeEntity.IpAddress;
            CommonRepository.UpdateTaskStatus(obj.TaskId, obj.StatusId, fileNameToSave, obj.TaskComment, obj.ActualTimeSpent, obj.IsItWillLive, obj.IsInTesting, UserEntity.UserID, Ip, UserEntity.isSubAdmin);
            if (obj.StatusId == 3 && obj.IsInTesting == 2)
            {
                //TestingMailFire
                #region SendNotification
                if (UserEntity.isSubAdmin == 1 && UserEntity.isAdmin != 1)
                {
                    using (var db = new HRDataEntities())
                    {
                        var EmpDetail = db.tbl_UserDetail.Where(x => x.EmpId == 1).FirstOrDefault();
                        if (EmpDetail.TokenId != null)
                        {
                            var taskdetail = db.tbl_DailyWorkData.Where(x => x.WorkId == obj.TaskId).FirstOrDefault();
                            string Message = "Task ID: " + obj.TaskId + " - " + taskdetail.Description;

                            PushAndroidNotication objp = new PushAndroidNotication();

                            objp.GetPushNotficationHR_Task(EmpDetail.TokenId, Message, "L2 Testing", "L2Testing", obj.TaskId.ToString());
                        }
                    }
                }
                #endregion
            }
            return Redirect(Request.UrlReferrer.AbsoluteUri);
        }
        public ActionResult GetMoreCommentInDailyWork(int WorkId)
        {
            ViewBag.Comment = CommonRepository.GetMoreCommentOfTask(WorkId);
            return PartialView("_MoreComment");
        }
        public ActionResult GetForUpdateActualTimeSpent(int WorkId)
        {
            HRDataEntities db = new HRDataEntities();
            var parameter = new object[] { WorkId };
            string ActualTimeSpent_ShowHide = db.Database.SqlQuery<string>("Sp_ValidateTestingTask {0}", parameter).FirstOrDefault();
            return Json(new { ActualTimeSpent_ShowHide = ActualTimeSpent_ShowHide }, JsonRequestBehavior.AllowGet);
        }
        public JsonResult GetPageNameStatus(int PageNameId)
        {
            HRDataEntities db = new HRDataEntities();
            var PageNameStatus = db.tbl_PageNameMaster.Where(x => x.PageId == PageNameId).Select(x => x.IsActive).FirstOrDefault();
            return Json(PageNameStatus, JsonRequestBehavior.AllowGet);
        }
        public ActionResult PendingForUploadTesting(TaskModel obj)
        {
            //if (!PageNotAccess())
            //{
            //    return RedirectToAction("PageNotFound", "Common");
            //}
            int EmpId = Convert.ToInt32(UserEntity.UserID);
            ViewBag.IsLive = new SelectList(SharedDropDown.GetIsSelected(), "Value", "Text", 1).ToList();
            int IsPendingOutTime = obj.IsPendingOutTime;
            obj = CommonRepository.GetPendingForUploadTesting(EmpId);
            obj.IsPendingOutTime = IsPendingOutTime;
            return View(obj);
        }
        [HttpPost]
        public ActionResult PendingForUploadTesting(TaskModel obj, HttpPostedFileBase[] TaskDocument)
        {
            string fileNameToSave = "";
            if (TaskDocument != null)
            {
                foreach (HttpPostedFileBase file in TaskDocument)
                {
                    if (file != null)
                    {
                        fileNameToSave = UploadFile.UploadAnyDocument(file, PhysicalFilePath.PathName, PhysicalFilePath.Folder_DailyTaskDocument, "DailyTaskDocument_");
                    }
                }
            }
            int CreateBy = Convert.ToInt32(UserEntity.UserID);
            string Ip = OfficeEntity.IpAddress;
            string result = CommonRepository.UpdatePendingForUploadTesting(obj.TaskId, 0, obj.IsLive, fileNameToSave, obj.VersionNo, obj.TaskComment, CreateBy, Ip, UserEntity.isSubAdmin);
            //TestingMailFire
            #region SendNotification
            if (UserEntity.isSubAdmin == 1 && UserEntity.isAdmin != 1)
            {
                using (var db = new HRDataEntities())
                {
                    var EmpDetail = db.tbl_UserDetail.Where(x => x.EmpId == 1).FirstOrDefault();
                    if (EmpDetail.TokenId != null)
                    {
                        var taskdetail = db.tbl_DailyWorkData.Where(x => x.WorkId == obj.TaskId).FirstOrDefault();
                        string Message = "Task ID: " + obj.TaskId + " - " + taskdetail.Description;

                        PushAndroidNotication objp = new PushAndroidNotication();
                        objp.GetPushNotficationHR_Task(EmpDetail.TokenId, Message, "L2 Testing", "L2Testing", obj.TaskId.ToString());
                    }
                }
            }
            #endregion
            TempData["Msg"] = result;
            return Redirect(Request.UrlReferrer.AbsoluteUri);
        }
        #region Send for Testing by Admin
        public ActionResult PendingForUploadTestingByAdmin(TaskModel obj)
        {
            if (!PageNotAccess())
            {
                return RedirectToAction("PageNotFound", "Common");
            }
            obj.TaskStatusCountList = CommonRepository.GetTaskStatusCountList();
            ViewBag.Status = new SelectList(SharedDropDown.GetStatusNew(), "Value", "Text", obj.Status).ToList();

            ViewBag.DeveloperId = CommonRepository.GetAllEmployee(UserEntity.UserID);

            ViewBag.ModuleId = CommonRepository.GetModuleDD();
            ViewBag.SubModuleId = CommonRepository.GetSubModuleDD(0);
            ViewBag.PageNameId = CommonRepository.GetPageName(0);

            if (obj.EmpId != 0)
            {
                obj.TaskDataList = CommonRepository.GetPendingForUploadTestingByAdmin(obj.EmpId, obj.Status);
            }
            return View(obj);
        }
        [HttpPost]
        public ActionResult PendingForUploadTestingByAdmin(TaskModel obj, string btnname)
        {
            string fileNameToSave = "";
            int CreateBy = Convert.ToInt32(UserEntity.UserID);
            string Ip = OfficeEntity.IpAddress;
            string result = CommonRepository.UpdatePendingForUploadTestingA(obj.TaskId, 3, obj.IsLive, fileNameToSave, obj.VersionNo, obj.TaskComment, CreateBy, Ip, btnname);

            TempData["Msg"] = result;
            return Redirect(Request.UrlReferrer.AbsoluteUri);
        }
        #endregion
        public ActionResult PendingForSentLive(TaskModel obj)
        {
            //if (!PageNotAccess())
            //{
            //    return RedirectToAction("PageNotFound", "Common");
            //}
            ViewBag.ModuleId = CommonRepository.GetModuleDD();
            int IsPendingOutTime = obj.IsPendingOutTime;
            int EmpId = Convert.ToInt32(UserEntity.UserID);
            int ModuleId = Convert.ToInt32(obj.ModuleId);
            obj = CommonRepository.GetTaskForProposedForLive(obj.ModuleId);
            obj.IsPendingOutTime = IsPendingOutTime;
            obj.ModuleId = ModuleId;
            return View(obj);
        }
        [HttpPost]
        public ActionResult PendingForSentLive(TaskModel obj, HttpPostedFileBase[] TaskDocument)
        {
            string fileNameToSave = "";
            if (TaskDocument != null)
            {
                foreach (HttpPostedFileBase file in TaskDocument)
                {
                    if (file != null)
                        fileNameToSave = UploadFile.UploadAnyDocument(file, PhysicalFilePath.PathName, PhysicalFilePath.Folder_DailyTaskDocument, "DailyTaskDocument_");
                }
            }
            int CreateBy = Convert.ToInt32(UserEntity.UserID);
            string Ip = OfficeEntity.IpAddress;
            string result = CommonRepository.UpdatePendingForProposedForLive(obj.TaskId, fileNameToSave, obj.VersionNo, obj.TaskComment, CreateBy, Ip);
            TempData["Msg"] = result;
            return Redirect(Request.UrlReferrer.AbsoluteUri);
        }
        [HttpPost]
        public ActionResult PendingForLiveAcceptPost_Employee(TaskModel obj, HttpPostedFileBase[] TaskDocument)
        {
            string fileNameToSave = "";
            if (TaskDocument != null)
            {
                foreach (HttpPostedFileBase file in TaskDocument)
                {
                    if (file != null)
                        fileNameToSave = UploadFile.UploadAnyDocument(file, PhysicalFilePath.PathName, PhysicalFilePath.Folder_DailyTaskDocument, "DailyTaskDocument_");
                }
            }
            int CreateBy = Convert.ToInt32(UserEntity.UserID);
            string Ip = OfficeEntity.IpAddress;
            string result = "";
            string EmpName = "";
            HRDataEntities db = new HRDataEntities();

            List<tbl_UserDetail> tbl_UserDetail = new List<DataBase.tbl_UserDetail>();
            foreach (var item in obj.TaskDataList)
            {
                if (item.SelectRow == true)
                {
                    result = CommonRepository.UpdatePendingForProposedForLive_Employee(item.TaskId, fileNameToSave, obj.VersionNoTotal, obj.TaskComment, CreateBy, Ip);
                    var EmpN = db.tbl_UserDetail.Where(x => x.EmpId == item.EmpId).FirstOrDefault();
                    var exists = tbl_UserDetail.Where(x => x.EmpId == item.EmpId).FirstOrDefault();
                    if (exists == null)
                    {
                        tbl_UserDetail.Add(EmpN);
                    }
                }
            }
            TempData["Msg"] = result;

            foreach (var item in tbl_UserDetail)
            {
                if (string.IsNullOrEmpty(EmpName))
                    EmpName += item.EmpName;
                else
                    EmpName += ", " + item.EmpName;
            }

            #region Mail and Notification send 

            var MN = db.tbl_ModuleMaster.Where(x => x.ModuleId == obj.ModuleId).FirstOrDefault();

            var EmpAdmin = db.tbl_UserDetail.Where(x => x.EmpId == 1).FirstOrDefault();
            var AdminMailId = db.tbl_UserDetail.Where(x => x.EmpId == 1).Select(x => x.OfficialEmailId).FirstOrDefault();

            MailString.UpdatePendingForProposedForLiveByEmp(AdminMailId, obj.VersionNoTotal, MN.ModuleName, EmpName, EmpAdmin.EmpName);


            var AdminDetail = db.tbl_UserDetail.Where(x => x.EmpId == 1).FirstOrDefault();
            if (AdminDetail.TokenId != null)
            {
                string Message = "A code of " + MN.ModuleName + " having version number " + obj.VersionNoTotal + " is sent for live by " + EmpName + ".";
                PushAndroidNotication objp = new PushAndroidNotication();
                objp.GetPushNotficationHR(AdminDetail.TokenId, Message, "Submission for Live", "SubmissionforLive ");
            }
            #endregion

            return Redirect(Request.UrlReferrer.AbsoluteUri);
        }
        public JsonResult CheckVersionNo(string OldVersionNo, string NewVersionNo)
        {
            string MessageType = ""; string Message = "";
            if (string.IsNullOrEmpty(OldVersionNo))
            {

            }
            return Json(new { MessageType = MessageType, Message = Message }, JsonRequestBehavior.AllowGet);
        }
        public ActionResult PendingForLiveAccept()
        {
            TaskPendingForAcceptanceModel obj = new TaskPendingForAcceptanceModel();
            obj = CommonRepository.TaskPendingForLiveAcceptance();
            ViewBag.TaskDetail = CommonRepository.GetTaskInDetail("", 0, 0);
            return View(obj);
        }
        [HttpPost]
        public ActionResult PendingForLiveAccept(string VersionNo, string btn, int EmpId, int ModuleId, string RejectReason)
        {
            string result = CommonRepository.UpdateForLiveAcceptance(ModuleId, VersionNo, btn, UserEntity.UserID, OfficeEntity.IpAddress);
            return Redirect(Request.UrlReferrer.AbsoluteUri);
        }
        [HttpPost]
        public ActionResult PendingForLiveAcceptPost(TaskPendingForAcceptanceModel obj, string btn)
        {
            string result = "";
            foreach (var item in obj.RepositoryDataList)
            {
                if (item.SelectRow == true)
                {
                    result = CommonRepository.UpdateForLiveAcceptance(item.ModuleId, item.VersionNo, btn, UserEntity.UserID, OfficeEntity.IpAddress);
                }
            }
            TempData["Msg"] = result;
            return Redirect(Request.UrlReferrer.AbsoluteUri);
        }
        [HttpPost]
        public ActionResult RejectTask(int TaskId, string Comment)
        {
            string MsgType = "Success";
            try
            {
                int IsItWillLive = 2;
                string Ip = OfficeEntity.IpAddress;
                string btnSent = "Reject";
                CommonRepository.SubmitTestingReview(TaskId, Comment, btnSent, UserEntity.UserID, Ip, 2, null, IsItWillLive);
            }
            catch
            {
                MsgType = "Error";
            }
            return Json(new { MsgType = MsgType, Url = Request.UrlReferrer.AbsoluteUri }, JsonRequestBehavior.AllowGet);
        }
        public ActionResult GeTaskInDetail(string VersionNo, int ModuleId)
        {
            var SplitData = VersionNo.Split('/');
            VersionNo = SplitData[0];
            int EmpId = Convert.ToInt32(SplitData[1]);
            var VersionNo1 = VersionNo.Contains(".") ? VersionNo : VersionNo + ".0";
            ViewBag.TaskDetail = CommonRepository.GetTaskInDetail(VersionNo1, ModuleId, EmpId);
            return PartialView("_TaskInDetail");
        }
        public ActionResult GeTaskInDetailRepository(string VersionNo, int ModuleId)
        {
            var SplitData = VersionNo.Split('/');
            VersionNo = SplitData[0];
            int EmpId = Convert.ToInt32(SplitData[1]);
            var VersionNo1 = VersionNo.Contains(".") ? VersionNo : VersionNo + ".0";
            ViewBag.TaskDetail = CommonRepository.GetTaskInDetail(VersionNo1, ModuleId, EmpId);
            return PartialView("_TaskInDetailRepository");
        }
        public ActionResult PendingForRepository(int SearchType)
        {
            TaskRepositoryModel obj = new TaskRepositoryModel();
            obj = CommonRepository.TaskPendingForRepository(UserEntity.UserID, SearchType);
            return View(obj);
        }
        [HttpPost]
        public ActionResult PendingForRepository(TaskRepositoryModel obj)
        {
            string result = CommonRepository.PostTaskPendingForRepository(obj.RepositoryDate, obj.VersionNo, obj.ModuleId, UserEntity.UserID, OfficeEntity.IpAddress);
            TempData["Msg"] = result;
            return Redirect(Request.UrlReferrer.AbsoluteUri);
        }
        public ActionResult PendingForRepositoryAccept()
        {
            VersionPendingForRepositoryModel obj = new VersionPendingForRepositoryModel();
            HRDataEntities db = new HRDataEntities();
            ViewBag.Action = new SelectList(SharedDropDown.GetRepositoryStatus(), "Value", "Text").ToList();
            var VersionData = db.SP_GetPendingForRepositoryView(0).ToList();
            obj.VersionPendingForRepositoryList = (from s in VersionData
                                                   select new VersionPendingForRepositoryData
                                                   {
                                                       EmpId = s.EmpId,
                                                       EmpName = s.EmpName,
                                                       ModuleId = s.ModuleId,
                                                       ModuleName = s.ModuleName,
                                                       Version = s.VersionName,
                                                       LiveDate = s.LiveDate,
                                                   }).ToList();
            return View(obj);
        }
        [HttpPost]
        public ActionResult PendingForRepositoryAccept(VersionPendingForRepositoryModel obj)
        {
            string result = CommonRepository.PostRepositoryAccept(obj.Version, obj.Action, obj.EMpId, obj.ModuleId, UserEntity.UserID, obj.RejectReason, OfficeEntity.IpAddress);
            TempData["Msg"] = result;
            return Redirect(Request.UrlReferrer.AbsoluteUri);
        }
        [HttpPost]
        public ActionResult PendingForRepositoryAcceptPost(VersionPendingForRepositoryModel obj)
        {
            string result = "";
            foreach (var item in obj.VersionPendingForRepositoryList)
            {
                if (item.SelectRow == true)
                {
                    result = CommonRepository.PostRepositoryAccept(item.Version, obj.Action, item.EmpId, item.ModuleId, UserEntity.UserID, obj.RejectReason, OfficeEntity.IpAddress);
                }
            }
            TempData["Msg"] = result;
            return Redirect(Request.UrlReferrer.AbsoluteUri);
        }
        public ActionResult L1Testing(ReviewTaskModel obj)
        {
            var EmpList = CommonRepository.GetL1TestingTaskList(UserEntity.UserID, 0).ReviewTaskDataList.Select(x => x.EmpId).ToList();
            ViewBag.EmpId = CommonRepository.GetActiveEmployee(obj.EmpId).Where(x => EmpList.Contains(Convert.ToInt32(x.Value)));
            obj = CommonRepository.GetL1TestingTaskList(UserEntity.UserID, obj.EmpId);
            ViewBag.Comment = CommonRepository.GetMoreCommentOfTask(0);

            ViewBag.DeveloperId = CommonRepository.GetActiveEmployee(UserEntity.UserID);
            ViewBag.ModuleId = CommonRepository.GetModuleDD();
            ViewBag.SubModuleId = CommonRepository.GetSubModuleDD(0);
            ViewBag.PageNameId = CommonRepository.GetPageName(0);

            obj.EmpId_Admin = ViewBag.EmpId_Admin = Convert.ToInt32(UserEntity.UserID);

            return View(obj);
        }
        [HttpPost]
        [ValidateInput(false)]
        public ActionResult L1Testing(int TaskId, string Comment, string btnSent, string ActualTimeSpent, HttpPostedFileBase[] TaskDocument, int? IsItWillLive)
        {
            string fileNameToSave = "";
            if (TaskDocument != null)
            {
                foreach (HttpPostedFileBase file in TaskDocument)
                {
                    if (file != null)
                    {
                        fileNameToSave = UploadFile.UploadAnyDocument(file, PhysicalFilePath.PathName, PhysicalFilePath.Folder_DailyTaskDocument, "DailyTaskDocument_");
                        using (var db = new HRDataEntities())
                        {
                            if (!string.IsNullOrEmpty(fileNameToSave))
                            {
                                tbl_TaskDocument objTaskDoc = new tbl_TaskDocument();
                                objTaskDoc.WorkId = TaskId;
                                objTaskDoc.Document = fileNameToSave;
                                objTaskDoc.CreateBy = Convert.ToInt32(UserEntity.UserID);
                                objTaskDoc.CreateDate = DateTime.Now;
                                objTaskDoc.IpAddress = OfficeEntity.IpAddress;
                                db.tbl_TaskDocument.Add(objTaskDoc);
                                db.SaveChanges();
                            }
                        }
                    }
                }
            }

            string Ip = OfficeEntity.IpAddress;
            CommonRepository.SubmitTestingReview(TaskId, Comment, btnSent, UserEntity.UserID, Ip, 1, ActualTimeSpent, IsItWillLive);

            if (btnSent != "Reject")
            {
                if (btnSent != "NotLive")
                {
                    #region SendNotification
                    using (var db = new HRDataEntities())
                    {
                        var EmpDetail = db.tbl_UserDetail.Where(x => x.EmpId == 1).FirstOrDefault();
                        if (EmpDetail.TokenId != null)
                        {
                            var taskdetail = db.tbl_DailyWorkData.Where(x => x.WorkId == TaskId).FirstOrDefault();
                            string Message = "Task ID: " + TaskId + " - " + taskdetail.Description;

                            PushAndroidNotication objp = new PushAndroidNotication();

                            objp.GetPushNotficationHR_Task(EmpDetail.TokenId, Message, "L2 Testing", "L2Testing", TaskId.ToString());
                        }
                    }
                    #endregion
                }
            }
            return Redirect(Request.UrlReferrer.AbsoluteUri);
        }
        public ActionResult L2Testing(ReviewTaskModel obj)
        {
            var EmpList = CommonRepository.GetL2TestingTaskList(0).ReviewTaskDataList.Select(x => x.EmpId).ToList();

            ViewBag.EmpId = CommonRepository.GetActiveEmployee(obj.EmpId).Where(x => EmpList.Contains(Convert.ToInt32(x.Value)));
            ViewBag.IsItWillLive = new SelectList(SharedDropDown.GetIsSelected(), "Value", "Text", 2).ToList();
            obj = CommonRepository.GetL2TestingTaskList(obj.EmpId);
            ViewBag.Comment = CommonRepository.GetMoreCommentOfTask(0);
            return View(obj);
        }
        [HttpPost]
        [ValidateInput(false)]
        public ActionResult L2Testing(int TaskId, string Comment, string btnSent, int? IsItWillLive)
        {
            if (IsItWillLive == null)
                IsItWillLive = 2;
            string Ip = OfficeEntity.IpAddress;
            CommonRepository.SubmitTestingReview(TaskId, Comment, btnSent, UserEntity.UserID, Ip, 2, null, IsItWillLive);
            return Redirect(Request.UrlReferrer.AbsoluteUri);
        }
        #endregion
        #region UnAssignTask
        public ActionResult UnAssignTask(UnAssignTaskModel obj)
        {
            ViewBag.ModuleId = CommonRepository.GetModuleDD();
            ViewBag.SubModuleId = CommonRepository.GetSubModuleDD(0);
            ViewBag.EmpId = CommonRepository.GetActiveEmployee(0);
            ViewBag.PageNameId = CommonRepository.GetPageName(0);
            obj = CommonRepository.GetListUnAssignTask(obj.ModuleId);
            return View(obj);
        }
        [HttpPost]
        public ActionResult UnAssignTask(UnAssignTaskModel obj, string ab)
        {
            string result = "";
            if (obj.EmpId != 0 && obj.EmpId != null)
            {
                int EmpId = Convert.ToInt32(obj.EmpId);
                int CreateBy = Convert.ToInt32(UserEntity.UserID);
                result = CommonRepository.InsertTask(obj.PageNameId, EmpId, obj.ModuleId, obj.SubModuleId, obj.ExpectedTime, obj.TaskDescription, OfficeEntity.IpAddress, CreateBy);
            }
            else
            {
                //result = CommonRepository.CreateUnAssignTask(obj.ModuleId, obj.SubModuleId, obj.TaskDescription, UserEntity.UserID, OfficeEntity.IpAddress);
            }
            TempData["Msg"] = result;
            return Redirect(Request.UrlReferrer.AbsoluteUri);
        }
        [HttpPost]
        public ActionResult UpdateUnAssignTask(UnAssignTaskModel obj)
        {

            string result = CommonRepository.UpdateUnAssignTask(obj.UnAssignTaskId, obj.ModuleId, obj.SubModuleId, obj.TaskDescription, UserEntity.UserID, OfficeEntity.IpAddress);
            TempData["Msg"] = result;
            return Redirect(Request.UrlReferrer.AbsoluteUri);
        }
        #endregion
      
        #region ApplyLeave
        public ActionResult ApplyLeave()
        {
            if (!PageNotAccess())
            {
                return RedirectToAction("PageNotFound", "Common");
            }
            ViewBag.LeaveFor = new SelectList(SharedDropDown.GetLeaveFor(), "Value", "Text").ToList();
            ViewBag.LeaveType = new SelectList(SharedDropDown.GetLeaveType(), "Value", "Text").ToList();
            LeaveModel objLeave = new LeaveModel();
            objLeave = CommonRepository.GetLeave(UserEntity.UserID);

            return View(objLeave);
        }
        [HttpPost]
        public ActionResult ApplyLeave(LeaveModel objLeave)
        {
            HRDataEntities db = new HRDataEntities();
            if (objLeave.LeaveType == 6)
            {
                if (objLeave.LeaveFor == 1)
                {
                    string DateDay = Convert.ToDateTime(objLeave.LeaveFrom, culture).ToString("dd");
                    var arrayList = new ArrayList();

                    DateTime LeaveDate = Convert.ToDateTime(objLeave.LeaveFrom, culture);
                    //DateTime secondSaturday =
                    //Enumerable.Range(8, 7)
                    //          .Select(item => new DateTime(LeaveDate.Year, LeaveDate.Month, item))
                    //          .Where(date => date.DayOfWeek == DayOfWeek.Saturday)
                    //          .Single();
                    //string ss2 = secondSaturday.ToString("dd");

                    string CurrentDate = Convert.ToDateTime(objLeave.LeaveFrom, culture).ToString("dd-MM-yyyy");
                    DateTime _dateFrom = new DateTime();
                    DateTime _dateTo = new DateTime();
                    int Day = Convert.ToDateTime(CurrentDate, culture).Day;
                    if (Day == 1 || Day == 2 || Day == 3 || Day == 4 || Day == 5 || Day == 6 || Day == 7 || Day == 8 || Day == 9 || Day == 10 || Day == 11
                         || Day == 12 || Day == 13 || Day == 14 || Day == 15 || Day == 16 || Day == 17 || Day == 18 || Day == 19 || Day == 20
                          || Day == 21 || Day == 22 || Day == 23 || Day == 24 || Day == 25)
                        CurrentDate = Convert.ToDateTime(CurrentDate, culture).AddMonths(-1).Date.ToString("dd-MM-yyyy");

                    _dateFrom = new DateTime(Convert.ToDateTime(CurrentDate, culture).Year, Convert.ToDateTime(CurrentDate, culture).Month, 25);

                    string DateTo = Convert.ToDateTime(CurrentDate, culture).AddMonths(1).Date.ToString("dd-MM-yyyy");
                    _dateTo = new DateTime(Convert.ToDateTime(DateTo, culture).Year, Convert.ToDateTime(DateTo, culture).Month, 26);

                    TimeSpan DateDiff = _dateTo.Subtract(_dateFrom);

                    for (int i = 0; i <= DateDiff.Days; i++)
                    {
                        if (_dateFrom.Date.AddDays(i).DayOfWeek == DayOfWeek.Saturday)
                        {
                            arrayList.Add(_dateFrom.Date.AddDays(i).ToString("dd"));
                        }
                    }
                    //if (arrayList.Contains(ss2))
                    //{
                    //    arrayList.Remove(ss2);
                    //}
                    if (arrayList.Contains(DateDay) || arrayList.Contains(DateDay) || arrayList.Contains(DateDay) || arrayList.Contains(DateDay))
                    {
                        var parameter = new object[] { UserEntity.UserID, Convert.ToDateTime(objLeave.LeaveFrom, culture) };
                        if (db.Database.SqlQuery<EmpIdLists>("CheckSaturdayLeave {0},{1}", parameter).ToList().Count > 0)
                        {
                            TempData["Msg"] = "You have already apply Saturday leave of " + CultureInfo.CurrentCulture.DateTimeFormat.GetMonthName(Convert.ToDateTime(objLeave.LeaveFrom, culture).Month) + " month.";
                        }
                        else
                        {
                            var result = CommonRepository.CreateLeave(UserEntity.UserID, objLeave.LeaveFor, objLeave.LeaveType, objLeave.LeaveFrom, objLeave.LeaveTo, objLeave.LeaveRemerk, UserEntity.UserID, OfficeEntity.IpAddress);
                            TempData["Msg"] = result;
                        }
                    }
                    //else if (ss2 == DateDay)
                    //{
                    //    TempData["Msg"] = "Second Saturday have Company Holiday.";
                    //}
                    else
                    {
                        TempData["Msg"] = "Choose anothoter leave type because in this type you can apply only Saturday leave.";
                    }
                }
                else
                {
                    TempData["Msg"] = "For Saturday leave select Full Day in leave for drop down.";
                }


            }
            else
            {
                //int DateDay = Convert.ToDateTime(objLeave.LeaveFrom, culture).Day;
                //DateTime LeaveDate = Convert.ToDateTime(objLeave.LeaveFrom, culture);
                //DateTime secondFriday =
                //Enumerable.Range(8, 7)
                //          .Select(item => new DateTime(LeaveDate.Year, LeaveDate.Month, item))
                //          .Where(date => date.DayOfWeek == DayOfWeek.Saturday)
                //          .Single();
                //string ss2 = secondFriday.ToString("dd");
                //if (Convert.ToInt32(ss2) == DateDay)
                //{
                //    TempData["Msg"] = "Second Saturday have Company Holiday.";
                //}
                //else
                //{
                var result = CommonRepository.CreateLeave(UserEntity.UserID, objLeave.LeaveFor, objLeave.LeaveType, objLeave.LeaveFrom, objLeave.LeaveTo, objLeave.LeaveRemerk, UserEntity.UserID, OfficeEntity.IpAddress);
                TempData["Msg"] = result;
                //}

            }


            return Redirect(Request.UrlReferrer.AbsoluteUri);
        }

        public JsonResult LeaveCount(string dateFrom, string dateTo)
        {
            HRDataEntities db = new HRDataEntities();
            IFormatProvider culture = new CultureInfo("en-GB", true);
            var strCurrentTime = DateTime.Now.TimeOfDay.ToString();
            DateTime dtr = Convert.ToDateTime(dateFrom + " " + strCurrentTime, culture);
            DateTime dt = Convert.ToDateTime(dateTo + " " + strCurrentTime, culture);
            TimeSpan sp = dt - dtr;
            int nd = Convert.ToInt32(sp.TotalDays + 1);
            int it = nd;
            var SundayCount = 0;
            var DayCount = 0;
            var HoliDayCount = 0;
            for (var i = 0; i < it; i++)
            {

                var testDate = dtr.AddDays(i);
                db.tbl_HolidayMaster.Where(x => DbFunctions.TruncateTime(x.HolidayDate) == DbFunctions.TruncateTime(testDate)).Count();
                if (testDate.DayOfWeek.ToString() == "Sunday")
                {
                    SundayCount++;
                }
                else if (db.tbl_HolidayMaster.Where(x => DbFunctions.TruncateTime(x.HolidayDate) == DbFunctions.TruncateTime(testDate) && x.HolidayType == 1).Count() != 0)
                {
                    HoliDayCount++;
                }
                else
                {
                    DayCount++;
                }

            }
            var Finalcount = DayCount;
            return Json(new { Finalcount = Finalcount, SundayCount = SundayCount, HoliDayCount = HoliDayCount }, JsonRequestBehavior.AllowGet);
        }
        public ActionResult LeaveWithDraw(int LeaveIdUpdate, string WithDrawResaon)
        {
            string result = CommonRepository.LeaveWithDraw(LeaveIdUpdate, WithDrawResaon, UserEntity.UserID);
            TempData["Msg"] = result;
            return Redirect(Request.UrlReferrer.AbsoluteUri);
        }
        #endregion
        #region PickTask
        public ActionResult PickTask(PickTaskModel obj)
        {
            obj = CommonRepository.GetPickTaskList(obj.ModuleId);
            ViewBag.ModuleId = CommonRepository.GetModuleDD();
            ViewBag.SubModuleId = CommonRepository.GetSubModuleDD(0);
            ViewBag.PageNameId = CommonRepository.GetPageName(0);
            return View(obj);
        }
        [HttpPost]
        public ActionResult PickTask(PickTaskModel obj, string ab)
        {
            string result = CommonRepository.InsertPickTask(obj.UnAssignTaskId, UserEntity.UserID, obj.ModuleId, obj.SubModuleId, obj.PageNameId, obj.Description, obj.ExpectedTime, UserEntity.UserID, OfficeEntity.IpAddress);
            TempData["Msg"] = result;
            return Redirect(Request.UrlReferrer.AbsoluteUri);
        }
        #endregion
        #region TaskReportForAdmin
        public ActionResult TaskReportForAdmin(TaskReportForAdminModel obj)
        {
            obj.SearchType = obj.SearchType;

            var EmpList = CommonRepository.TaskReportForAdmin(0, obj.SearchType).TaskReportForAdminList.Select(x => x.EmpId).ToList();

            ViewBag.EmpId = CommonRepository.GetActiveEmployee(obj.EmpId).Where(x => EmpList.Contains(Convert.ToInt32(x.Value)));

            obj = CommonRepository.TaskReportForAdmin(obj.EmpId, obj.SearchType);
            return View(obj);

        }
        public ActionResult GetMoreCommentInDailyWorkAdmin(int WorkId)
        {
            ViewBag.Comment = CommonRepository.GetMoreCommentOfTask(WorkId);
            return PartialView("_MoreComment");
        }
        #endregion
        #region SentAttendanceReport
        public ActionResult SentAttendanceReport(MonthEndAttendanceReportModel obj)
        {
            ViewBag.StatusByEmp = new SelectList(SharedDropDown.GetStatusForAttendance(), "Value", "Text").ToList();
            obj = CommonRepository.GetListAttendanceReport(UserEntity.UserID);
            return View(obj);
        }
        [HttpPost]
        public ActionResult SentAttendanceReport(MonthEndAttendanceReportModel obj, string ab)
        {
            string result = CommonRepository.PostAttendanceReport(obj, UserEntity.UserID, OfficeEntity.IpAddress);
            TempData["Msg"] = result;
            return Redirect(Request.UrlReferrer.AbsoluteUri);
        }
        public ActionResult MonthEndAttendanceReportRM(MonthEndAttendanceReportModel obj)
        {
            HRDataEntities db = new HRDataEntities();
            obj.Month = obj.Month == 0 ? System.DateTime.Now.AddMonths(-1).Month : obj.Month;
            obj.Year = obj.Year == 0 ? System.DateTime.Now.AddMonths(-1).Year : obj.Year;
            var TeamList = db.tbl_UserDetail.Where(x => x.ReportingManager == UserEntity.UserID).Select(x => x.EmpId).ToList();
            var Emplist = db.tbl_MonthEndAttendanceReportStaus.Where(x => x.Year == obj.Year && x.Month == obj.Month && (x.StatusByRM == "Pending Forword" || x.StatusByRM == "Sent Back") && TeamList.Contains((int)x.EmpId)).Select(x => x.EmpId).ToList();
            ViewBag.EmpId = new SelectList(db.tbl_UserDetail.Where(x => Emplist.Contains((int)x.EmpId)), "EmpId", "EmpName", obj.EmpId).ToList();
            obj = CommonRepository.GetMonthEndAttendanceReportRM(obj, UserEntity.UserID);
            return View(obj);
        }
        [HttpPost]
        public ActionResult MonthEndAttendanceReportRM(string ab)
        {
            return View();
        }
        public ActionResult MonthEndAttendanceReportAdmin()
        {
            return View();
        }
        [HttpPost]
        public ActionResult MonthEndAttendanceReportAdmin(string ab)
        {
            return View();
        }
        public JsonResult GetDesignation(int DeptId)
        {
            HRDataEntities db = new HRDataEntities();
            var DesigList = db.tbl_DesignationMaster.Where(x => x.DepartmentId == DeptId).ToList();
            return Json(DesigList, JsonRequestBehavior.AllowGet);
        }
        #endregion
        #region ApproveLeave
        public ActionResult ApproveLeave(ModelLanding obj)
        {
            var Count = obj.LeaveLists.Count();
            for (int i = 0; i < Count; i++)
            {
                if (obj.LeaveLists[i].Action != 1)
                {
                    HRDataEntities db = new HRDataEntities();
                    int L_Id = Convert.ToInt32(obj.LeaveLists[i].LeaveId);
                    var update = db.tbl_LeaveMaster.Where(x => x.LeaveId == L_Id).FirstOrDefault();
                    string LeaveFor = SharedDropDown.GetLeaveFor().Where(x => x.Value == update.LeaveFor.ToString()).Select(x => x.Text).FirstOrDefault();
                    var EmpDetail = db.tbl_UserDetail.Where(x => x.EmpId == update.EmpId).FirstOrDefault();
                    string EmpName = SharedDropDown.MyTitleName.getMyTitleName(Convert.ToInt32(EmpDetail.Title)) + " " + EmpDetail.EmpName;
                    string LeaveDate = RandomCreation.GetDateInFormat(update.LeaveDate);
                    string LeaveToDate = "";
                    string EmpMailId = EmpDetail.OfficialEmailId;
                    string RepotManagerMailId = db.tbl_UserDetail.Where(x => x.EmpId == EmpDetail.ReportingManager).Select(x => x.OfficialEmailId).FirstOrDefault();
                    if (obj.LeaveLists[i].Action == 2)
                    {
                        update.Status = 2;
                        update.ApproveRejectBy = UserEntity.UserID;
                        update.AproveRejectOn = DateTime.Now;

                    }
                    else
                    {
                        update.Status = 4;
                        update.ApproveRejectBy = UserEntity.UserID;
                        update.AproveRejectOn = DateTime.Now;
                    }
                    db.Entry(update).State = EntityState.Modified;
                    db.SaveChanges();
                    TempData["Msg"] = "Leave Action Updated Successfully";
                    if (obj.LeaveLists[i].Action == 2)
                    {
                        MailString.ApproveLeaveMail(1, EmpName, LeaveFor, LeaveDate, LeaveToDate, EmpMailId, RepotManagerMailId, Session["WelcomeName"].ToString());
                    }
                    else
                    {
                        MailString.LeaveRejetMail(1, EmpName, LeaveFor, LeaveDate, LeaveToDate, EmpMailId, RepotManagerMailId, Session["WelcomeName"].ToString());
                    }

                    #region SendNotification
                    if (EmpDetail.TokenId != null)
                    {
                        string Message, msg;
                        msg = obj.LeaveLists[i].Action == 2 ? "approved" : "rejected";
                        Message = "Leave request for " + Convert.ToDateTime(update.LeaveDate).ToString("dd-MM-yyyy") + " (" + LeaveFor + ")" + " is " + msg;

                        PushAndroidNotication objp = new PushAndroidNotication();

                        objp.GetPushNotficationHR(EmpDetail.TokenId, Message, "Leave Action", "Leave");
                    }
                    #endregion

                }
            }
            return RedirectToAction("Landing", "Home");
        }
        #endregion
     
        #region Sales Book
        public ActionResult SalesBook(SalesBookModel obj)
        {
            //if (!PageNotAccess())
            //{
            //    return RedirectToAction("PageNotFound", "Common");
            //}            
            if (obj.SearchFinYear == 0)
                if (DateTime.Now.Month == 1 || DateTime.Now.Month == 2 || DateTime.Now.Month == 3)
                    obj.SearchFinYear = DateTime.Now.Year - 1;
                else
                    obj.SearchFinYear = DateTime.Now.Year;
            if (obj.SearchMonth == null)
                obj.SearchMonth = DateTime.Now.Month;
            ViewBag.SearchReportType = new SelectList(SharedDropDown.GetSalesBookReportType().ToList(), "Value", "Text", obj.SearchReportType);
            ViewBag.SearchFinYear = new SelectList(SharedDropDown.GetGSTRYear().ToList(), "Value", "Text", obj.SearchFinYear);
            ViewBag.SearchMonth = new SelectList(SharedDropDown.GetFinancialMonthWithZero().ToList(), "Value", "Text", obj.SearchMonth);
            ViewBag.SateOfSupplyId = new SelectList(CommonRepository.GetSateOfSupply().ToList(), "SateOfSupplyId", "SateOfSupply", obj.SateOfSupplyId);
            ViewBag.QuantityTypeId = new SelectList(CommonRepository.GetQuantityType().ToList(), "QuantityTypeId", "QuantityType", obj.QuantityTypeId);
            ViewBag.SearchHSN_Code = new SelectList(CommonRepository.GetHSNCode(obj.SearchFinYear, obj.SearchMonth).ToList(), "HSN_Code", "HSN_Code", obj.SearchHSN_Code);
            obj.CurrentDate = DateTime.Now.ToString("dd/MM/yyyy");
            if (obj.btnsearch == "Search")
            {
                obj = CommonRepository.GetSalesBookDetails(obj);
            }

            return View(obj);
        }
        public ActionResult SalesBook_New(SalesBookModel obj)
        {
            //if (!PageNotAccess())
            //{
            //    return RedirectToAction("PageNotFound", "Common");
            //}            
            if (obj.SearchFinYear == 0)
                if (DateTime.Now.Month == 1 || DateTime.Now.Month == 2 || DateTime.Now.Month == 3)
                    obj.SearchFinYear = DateTime.Now.Year - 1;
                else
                    obj.SearchFinYear = DateTime.Now.Year;
            if (obj.SearchMonth == null)
                obj.SearchMonth = DateTime.Now.Month;
            ViewBag.SearchReportType = new SelectList(SharedDropDown.GetSalesBookReportType().ToList(), "Value", "Text", obj.SearchReportType);
            ViewBag.SearchFinYear = new SelectList(SharedDropDown.GetGSTRYear().ToList(), "Value", "Text", obj.SearchFinYear);
            ViewBag.SearchMonth = new SelectList(SharedDropDown.GetFinancialMonthWithZero().ToList(), "Value", "Text", obj.SearchMonth);
            ViewBag.SateOfSupplyId = new SelectList(CommonRepository.GetSateOfSupply().ToList(), "SateOfSupplyId", "SateOfSupply", obj.SateOfSupplyId);
            ViewBag.QuantityTypeId = new SelectList(CommonRepository.GetQuantityType().ToList(), "QuantityTypeId", "QuantityType", obj.QuantityTypeId);
            ViewBag.SearchHSN_Code = new SelectList(CommonRepository.GetHSNCode(obj.SearchFinYear, obj.SearchMonth).ToList(), "HSN_Code", "HSN_Code", obj.SearchHSN_Code);
            obj.CurrentDate = DateTime.Now.ToString("dd/MM/yyyy");
            if (obj.btnsearch == "Search")
            {
                obj = CommonRepository.GetSalesBookDetails(obj);
            }

            return View(obj);
        }
        public ActionResult SalesBook_Data(SalesBookModel obj)
        {
            //obj.SearchFinYear, obj.SearchMonth, obj.SearchClientDetail, obj.SearchHSN_Code
            obj = CommonRepository.GetSalesBookDetails(obj);
            return PartialView("_SalesBookData", obj);
        }
        public JsonResult GetHSN_Code(int FinYear, int Month)
        {
            List<SelectListItem> SubModuleList = new List<SelectListItem>();
            var DList = (from s in CommonRepository.GetHSNCode(FinYear, Month).ToList()
                         select new SelectListItem
                         {
                             Value = s.HSN_Code,
                             Text = s.HSN_Code,
                         }).ToList();
            return Json(DList, JsonRequestBehavior.AllowGet);
        }
        public JsonResult GetBillNo(string Date, int ClientId)
        {
            HRDataEntities dbm = new HRDataEntities();
            DateTime SelectedDate = Convert.ToDateTime(Date, culture);
            string BillNo = "";
            if (SelectedDate.Month == 1 || SelectedDate.Month == 2 || SelectedDate.Month == 3)
            {
                BillNo = (SelectedDate.Year - 1).ToString() + "-" + (SelectedDate.Year).ToString().Substring(2, 2);
            }
            else
            {
                BillNo = (SelectedDate.Year).ToString() + "-" + (SelectedDate.Year + 1).ToString().Substring(2, 2);
            }
            BillNo += "/" + ((SelectedDate.Month).ToString().Length == 1 ? "0" + (SelectedDate.Month).ToString() : (SelectedDate.Month).ToString());
            var ClientDetail = dbm.tbl_CompanyDetail.Where(x => x.Id == ClientId).FirstOrDefault();
            if (string.IsNullOrEmpty(ClientDetail.GSTNo))
            {
                BillNo += "/" + "RI/";
            }
            else
            {
                BillNo += "/" + "TI/";
            }

            return Json(BillNo, JsonRequestBehavior.AllowGet);
        }
        public JsonResult GetBillNo_New(string Date, string ReportingBillNo)
        {
            HRDataEntities dbm = new HRDataEntities();
            DateTime SelectedDate = Convert.ToDateTime(Date, culture);
            string BillNo = "";
            if (SelectedDate.Month == 1 || SelectedDate.Month == 2 || SelectedDate.Month == 3)
            {
                BillNo = (SelectedDate.Year - 1).ToString() + "-" + (SelectedDate.Year).ToString().Substring(2, 2);
            }
            else
            {
                BillNo = (SelectedDate.Year).ToString() + "-" + (SelectedDate.Year + 1).ToString().Substring(2, 2);
            }
            BillNo += "/" + ((SelectedDate.Month).ToString().Length == 1 ? "0" + (SelectedDate.Month).ToString() : (SelectedDate.Month).ToString());

            BillNo += "/" + "##/" + ReportingBillNo;

            return Json(BillNo, JsonRequestBehavior.AllowGet);
        }
        public JsonResult GetOrderNo(int CliendID)
        {
            List<SalesBookModel> listOrder = new List<SalesBookModel>();
            try
            {
                listOrder = CommonRepository.BindOrderOn(CliendID);

            }
            catch (Exception ex)
            {
                string ex_message = ex.Message;
            }
            return Json(listOrder, JsonRequestBehavior.AllowGet);
        }
        public JsonResult GetQuantityBind(int OrderID)
        {
            HRDataEntities dbmm = new HRDataEntities();
            var ss = dbmm.tbl_OrderBook.Where(m => m.OrderBookId == OrderID).FirstOrDefault();
            return Json(ss, JsonRequestBehavior.AllowGet);
        }
        public ActionResult GetSalesBookForUpdate(int SaleBookId)
        {
            SalesBookModel obj = new SalesBookModel();
            if (SaleBookId != 0)
            {
                obj = CommonRepository.GetSalesBookForUpdate(SaleBookId);
            }
            ViewBag.ClientId = new SelectList(CommonRepository.GetClientDetails("").ToList(), "ClientId", "ClientDetail", obj.ClientId);
            ViewBag.SateOfSupplyId = new SelectList(CommonRepository.GetSateOfSupply().ToList(), "SateOfSupplyId", "SateOfSupply", obj.SateOfSupplyId);
            ViewBag.QuantityTypeId = new SelectList(CommonRepository.GetQuantityType().ToList(), "QuantityTypeId", "QuantityType", obj.QuantityTypeId);
            return PartialView("_UpdateSalesBook", obj);
        }
        [HttpPost]
        public ActionResult UpdateSalesBook(SalesBookModel obj)
        {
            int CreateBy = Convert.ToInt32(UserEntity.UserID);
            string IPAddress = OfficeEntity.IpAddress;
            bool BillNoExists = CommonRepository.ExistsBillNo(obj.BillNo, obj.SaleBookId);
            if (Convert.ToInt32(obj.ClientId) != 0)
            {
                if (BillNoExists == false)
                {
                    if (obj.SalesDate_Txt != null && obj.SalesDate_Txt != "dd/mm/yyyy")
                        obj.SalesDate = Convert.ToDateTime(obj.SalesDate_Txt, culture);

                    if (obj.SalesDate.Value.Date <= DateTime.Now.Date)
                    {
                        if (obj.BillNo != null)
                        {
                            if (obj.btnsearch == "SubmitClose")
                            {
                                TempData["Msg"] = CommonRepository.UpdateSalesBook(obj, CreateBy, IPAddress);
                            }
                            else
                            {
                                string result = CommonRepository.UpdateSalesBook(obj, CreateBy, IPAddress);
                            }
                            return Json(new { MsgType = "Success", URL = Request.UrlReferrer.AbsoluteUri, BtnType = obj.btnsearch }, JsonRequestBehavior.AllowGet);
                        }
                        else
                        {
                            return Json(new { MsgType = "BillNoError" }, JsonRequestBehavior.AllowGet);
                        }
                    }
                    else
                    {
                        return Json(new { MsgType = "Future_SalesDate" }, JsonRequestBehavior.AllowGet);
                    }
                }
                else
                {
                    return Json(new { MsgType = "BillNoExists" }, JsonRequestBehavior.AllowGet);
                }
            }
            else
            {
                return Json(new { MsgType = "ClientZero" }, JsonRequestBehavior.AllowGet);
            }
        }
        public JsonResult AutoCompleteClient(string term)
      {
            var DataList1 = CommonRepository.GetClientDetails(term).ToList();
            var DataList = (from u in DataList1
                            select new
                            {
                                id = u.ClientId,
                                value = u.ClientDetail,
                                StId = u.SateOfSupplyId,
                                OrderList = CommonRepository.BindOrderOn(u.ClientId)
                            }).Distinct();
            return Json(DataList.OrderBy(x => x.value).ToList(), JsonRequestBehavior.AllowGet);
        }
        public JsonResult billnoAutomatically()
        {
            HRDataEntities db = new HRDataEntities();
            var list = db.tbl_SaleBook.OrderByDescending(x => x.ConsolidateBillNo).FirstOrDefault();
            //var listt = db.tbl_SaleBook.OrderByDescending(x => x.SaleBookId).FirstOrDefault();
 
                int consdaet = Convert.ToInt32(list.ConsolidateBillNo + 1);
           
             
                //int consdaet = Convert.ToInt32(list.ConsolidateBillNo + 1);

                //int yearbillno = Convert.ToInt32(listt.ForTheYearBillNo + 1);

            DateTime today = DateTime.Today;
            int year = today.Month >= 4 ? today.Year : today.Year - 1;
            DateTime finYearStart = new DateTime(year, 4, 1);
            DateTime finYearEnd = new DateTime(year + 1, 3, 31);

            var maxYearBillNo = db.tbl_SaleBook.Where(x => x.SalesDate >= finYearStart && x.SalesDate <= finYearEnd).Max(x => (int?)x.ForTheYearBillNo);

            int yearbillno = (maxYearBillNo.HasValue) ? maxYearBillNo.Value + 1 : 1;



            return Json(new { consdaet = consdaet, yearbillno = yearbillno }, JsonRequestBehavior.AllowGet);
        }
        #endregion

        #region Monthly Report

        public ActionResult GenerateMonthlyReportOld(MonthlyReportModel obj)
        {
            HRDataEntities db = new HRDataEntities();
            obj.Admin = Convert.ToInt32(UserEntity.UserID);
            int EmpId = obj.EmpId;
            if (obj.EmpId == 0)
                obj.EmpId = Convert.ToInt32(UserEntity.UserID);

            // MonthlyReportmodelnew obj1 = new MonthlyReportmodelnew();
            string MonthYear = obj.MonthYear;

            ViewBag.ApprovalStatus = new SelectList(SharedDropDown.GetMonthlyReportStatus(), "Value", "Text", obj.ApprovalStatus).ToList();

            if (obj.MonthYear != null)
            {
                int EmpId_New = obj.EmpId;
                DateTime? PeriodTo = db.Database.SqlQuery<MonthlYearList>("select * from Tbl_PeriodMaster").ToList().Where(x => x.MonthYear == obj.MonthYear).Select(x => x.PeriodTo).FirstOrDefault();
                var parameter = new object[] { PeriodTo, obj.EmpId, UserEntity.UserID };

                obj = db.Database.SqlQuery<MonthlyReportModel>("Sp_GetAttendanceForMonthReport {0},{1},{2}", parameter).FirstOrDefault();

                if (PeriodTo.Value.Date >= Convert.ToDateTime("25-06-2020", culture).Date)
                {
                    obj.NewSystem = 1;

                }
                if (obj.ID != 0)
                {
                    var parameter_21 = new object[] { obj.ID, EmpId_New };
                    obj.ReviewList = db.Database.SqlQuery<ReviewList_E>("Sp_GetMonthlyReportReview {0},{1}", parameter_21).ToList();
                }
            }
            obj.Admin = Convert.ToInt32(UserEntity.UserID);

            obj.MonthYear = MonthYear;
            obj.EmpId = EmpId;
            if (obj.EmpId == 0)
                obj.EmpId = Convert.ToInt32(UserEntity.UserID);


            ViewBag.EmpId = new SelectList(db.tbl_UserDetail.Where(x => x.IsActive == 1 && x.InJob == 1).OrderBy(x => x.EmpName), "EmpId", "EmpName", obj.EmpId).ToList();

            var parameter_1 = new object[] { obj.EmpId };
            ViewBag.MonthYear = new SelectList(db.Database.SqlQuery<MonthlYearList>("Sp_GetPeriodData {0}", parameter_1), "MonthYear", "MonthYearText", obj.MonthYear).ToList();

            return View(obj);
        }



        public ActionResult GenerateMonthlyReport(MonthlyReportModel obj)
        {
            HRDataEntities db = new HRDataEntities();
            obj.Admin = Convert.ToInt32(UserEntity.UserID);
            int EmpId = obj.EmpId;
            if (obj.EmpId == 0)
                obj.EmpId = Convert.ToInt32(UserEntity.UserID);

            //  MonthlyReportmodelnew obj1= new MonthlyReportmodelnew();    
            string MonthYear = obj.MonthYear;

            ViewBag.ApprovalStatus = new SelectList(SharedDropDown.GetMonthlyReportStatus(), "Value", "Text", obj.ApprovalStatus).ToList();

            if (obj.MonthYear != null)
            {
                int EmpId_New = obj.EmpId;
                DateTime? PeriodTo = db.Database.SqlQuery<MonthlYearList>("select * from Tbl_PeriodMaster").ToList().Where(x => x.MonthYear == obj.MonthYear).Select(x => x.PeriodTo).FirstOrDefault();
                var parameter = new object[] { PeriodTo, obj.EmpId, UserEntity.UserID };

                obj = db.Database.SqlQuery<MonthlyReportModel>("Sp_GetAttendanceForMonthReportNew {0},{1},{2}", parameter).FirstOrDefault();


                if (PeriodTo.Value.Date >= Convert.ToDateTime("25-06-2020", culture).Date)
                {
                    obj.NewSystem = 1;

                }
                if (obj.ID != 0)
                {
                    var parameter_21 = new object[] { obj.ID, EmpId_New };
                    obj.ReviewList = db.Database.SqlQuery<ReviewList_E>("Sp_GetMonthlyReportReview {0},{1}", parameter_21).ToList();
                }
                if (obj.NewSystem == 1)
                {
                    #region Get Task List
                    var parameter_2 = new object[] { PeriodTo, EmpId_New, UserEntity.UserID };
                    var List = db.Database.SqlQuery<Sp_GetListOfTask_Result>("Sp_GetListOfTask_DateWise_CompletedForMonthlyReport {0},{1},{2}", parameter_2).ToList();
                    obj.TaskDataPayList = (from s in List
                                           join p in db.tbl_PageNameMaster on s.PageNameId equals p.PageId into pj
                                           from p in pj.DefaultIfEmpty()
                                               //join p in db.tbl_PageNameMaster.ToList() on s.PageNameId equals p.PageId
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
                                               PageNameDes = s.PageNameDec,
                                               PageFile = s.PageNameId == 0
                                                     ? (s.PageName != null ? PhysicalFilePath.ActualPathName + PhysicalFilePath.Folder_DailyTaskDocument + "/" + s.PageName : "")
                                                     : (p != null && p.PageFile != null ? PhysicalFilePath.ActualPathName + PhysicalFilePath.Folder_DailyTaskDocument + "/" + p.PageFile : ""),

                                               //PageFile = p.PageFile != null ? PhysicalFilePath.ActualPathName + PhysicalFilePath.Folder_DailyTaskDocument + "/" + p.PageFile : "",
                                               IsMonthlyReportTask = s.IsMonthlyReportTask,
                                               RevisedCompletionDate = s.RevisedCompletionDate,
                                               DocumentLists = (from q in db.tbl_TaskDocument.Where(x => x.WorkId == s.WorkId)
                                                                select new DocumentListPay
                                                                {
                                                                    DocId = q.DocumentId,
                                                                    DocName = PhysicalFilePath.ActualPathName + PhysicalFilePath.Folder_DailyTaskDocument + "/" + q.Document,
                                                                }).ToList(),
                                           }).ToList();
                    #endregion

                    #region Attendance Report
                    DateTime? FromDate = null;
                    DateTime? ToDate = null;

                    FromDate = Convert.ToDateTime(obj.PeriodFrom, culture);
                    ToDate = Convert.ToDateTime(obj.PeriodTo, culture);
                    obj.AttendanceDataPayList = (from s in db.GetAttendanceReportofUser_MonthlyReport(EmpId_New, null, FromDate, ToDate).ToList()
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
                                                     ActualTime_Spent = s.ActualTime_Spent,
                                                     Status2 = s.Status2,
                                                     ShiftTiming = s.ShiftTiming,
                                                     ShortTime = s.ShortTime,
                                                     AddtionalTime = s.AddtionalTime
                                                 }).ToList();
                    #endregion

                    #region  Daily Report list
                    var parameter_3 = new object[] { EmpId_New, FromDate, ToDate };
                    var Listt = db.Database.SqlQuery<TMDailyReportModellist>("SP_Get_MonthlyDailyReport {0},{1},{2}", parameter_3).ToList();
                    obj.TMDailyReports22 = (from a in Listt
                                            select new TMDailyReportModellist
                                            {
                                                Activity = a.Activity,
                                                Statuslist = a.Status,
                                                Numberlist = a.Number.ToString(),
                                                TimeSpentlist = a.TimeSpent.ToString(),
                                                Remarks = a.Remarks,
                                                Date = a.Date,

                                            }).ToList();

                    #endregion

                }
            }
            obj.Admin = Convert.ToInt32(UserEntity.UserID);

            obj.MonthYear = MonthYear;
            obj.EmpId = EmpId;
            if (obj.EmpId == 0)
                obj.EmpId = Convert.ToInt32(UserEntity.UserID);


            ViewBag.EmpId = new SelectList(db.tbl_UserDetail.Where(x => x.IsActive == 1 && x.InJob == 1).OrderBy(x => x.EmpName), "EmpId", "EmpName", obj.EmpId).ToList();

            var parameter_1 = new object[] { obj.EmpId };
            ViewBag.MonthYear = new SelectList(db.Database.SqlQuery<MonthlYearList>("Sp_GetPeriodData {0}", parameter_1), "MonthYear", "MonthYearText", obj.MonthYear).ToList();

            return View(obj);
        }



        [HttpPost]
        public ActionResult GenerateMonthlyReportNew(MonthlyReportModel obj, string btnSubmit)
        {
            int CreateBy = Convert.ToInt32(UserEntity.UserID);
            string IPAddress = OfficeEntity.IpAddress;

            DateTime PeriodFrom = Convert.ToDateTime(obj.PeriodFrom, culture);
            DateTime PeriodTo = Convert.ToDateTime(obj.PeriodTo, culture);

            HRDataEntities db = new HRDataEntities();
            string Status = "";
            if (btnSubmit == "AdminApprove")
            {
                Status = "Approve";
                btnSubmit = "Admin";
            }
            var parameter = new object[] {
     obj.EmpId,
     PeriodFrom,
     PeriodTo,
     obj.TotalDaysInMonth,
     obj.SundayHoliday,
     //obj.PresentDay,
     obj.WorkingDayNew,
     obj.Leave,
    //obj.LeaveNew,
     obj.NotUpdated,
     //obj.TotalTimeRequired,
     obj.TotalTimereqiredNew,
     obj.TotalTimePresense,
     //obj.TimePresense,
     obj.YetToUpdate,
     obj.ShortTimeNew,
    // obj.AdditionalTime,
     //obj.AdditionalLeave,
     obj.ShortAttendancedays,
     obj.NoOfTask,
     obj.TimeEstimated,
     obj.ActualTimeSpent,
     obj.Performance,
     obj.SignificantAchievement,
     obj.PerformanceMeasure1_Goal,
     obj.PerformanceMeasure2_Goal,
     obj.PerformanceMeasure3_Goal,
     obj.Comments_Goal,
     obj.PerformanceMeasure1_AgainstGoal,
     obj.PerformanceMeasure2_AgainstGoal,
     obj.PerformanceMeasure3_AgainstGoal,
     obj.Comments_AgainstGoal,
     obj.PerformanceMeasure1_Manager,
     obj.PerformanceMeasure2_Manager,
     obj.PerformanceMeasure3_Manager,
     obj.Comments_Manager,
     obj.DeveloperCommentnew,
    // obj.DeveloperComments,
    // obj.ManagerComments,
     obj.ManagerCommentsNew,
     obj.OverAllRatting,
     obj.OpeningBalance,
     obj.ExtraLeave,
     //obj.LeaveTaken,
     obj.DuringLeavenew,
     obj.AdditionalDay,
     obj.LeaveEarn,
     obj.LWP,
     obj.ClosingBalance,
     obj.Salary,
     obj.Reimbursement,
     obj.Deduction,
     obj.LWPAmount,
     obj.PF,
     obj.ESIC,
     obj.TDS,
     obj.NetPayable,
     obj.SalaryComment,
     obj.Pre_Performance,
     obj.HoliDayPresentDay,
     Status,
     obj.Sunday,
     obj.Company_Holiday,
     obj.Holiday_Allowed,
     obj.PresentDayForTask,
     obj.PresentDayForTask_Time,
     CreateBy,
     IPAddress,
     CreateBy,
       obj.SSAllowed.ToString() ,
       obj.ASSAllowed.ToString() ,
       obj.SundayAllowed ,
        obj.AdditionalLeaveAllowed.ToString(),
        obj.PayabledayNew,
          obj.CompanyHolidayAllowed.ToString(),
          obj.Holiday_Allowed.ToString(),//MontlyHolidayallowed bteye
      };
            var result = db.Database.SqlQuery<MonthlyReportModel>("Sp_GetUpdateAttendanceForMonthReportNew {0},{1},{2},{3},{4},{5},{6},{7},{8},{9},{10},{11},{12},{13},{14},{15},{16},{17},{18},{19},{20},{21},{22},{23},{24},{25},{26},{27},{28},{29},{30},{31},{32},{33},{34},{35},{36},{37},{38},{39},{40},{41},{42},{43},{44},{45},{46},{47},{48},{49},{50},{51},{52},{53},{54},{55},{56},{57},{58},{59},{60},{61},{62},{63},{64},{65},{66}", parameter).FirstOrDefault();

            TempData["Msg"] = "Update Successfully";

            if (btnSubmit == "Admin")
            {
                var parameter111 = new object[] { PeriodTo, obj.EmpId, UserEntity.UserID };
                var data = db.Database.SqlQuery<MonthlyReportModel>("Sp_GetAttendanceForMonthReportNew {0},{1},{2}", parameter111).FirstOrDefault();
                string RepotManagerMailId = db.tbl_UserDetail.Where(x => x.EmpId == UserEntity.UserID).Select(x => x.OfficialEmailId).FirstOrDefault();
                string MailId = db.tbl_UserDetail.Where(x => x.EmpId == obj.EmpId).Select(x => x.OfficialEmailId).FirstOrDefault();
                MailString.MailMonthlyReportFormat_ByAdmin(data, RepotManagerMailId, MailId, Status, obj.NewSystem);
            }
            if (btnSubmit == "Employee")
            {
                var parameter111 = new object[] { PeriodTo, obj.EmpId, UserEntity.UserID };
                var data = db.Database.SqlQuery<MonthlyReportModel>("Sp_GetAttendanceForMonthReportNew {0},{1},{2}", parameter111).FirstOrDefault();
                string RepotManagerMailId = db.tbl_UserDetail.Where(x => x.EmpId == 1).Select(x => x.OfficialEmailId).FirstOrDefault();
                string MailId = db.tbl_UserDetail.Where(x => x.EmpId == obj.EmpId).Select(x => x.OfficialEmailId).FirstOrDefault();
                 MailString.MailMonthlyReportFormat_ByEmployee(data, RepotManagerMailId, MailId, obj.MonthYear, obj.EmpId, Request.Url.Scheme, Request.Url.Authority, obj.NewSystem);
            }

            return Redirect(Request.UrlReferrer.AbsoluteUri);
        }


        [HttpPost]
        public ActionResult GenerateMonthlyReport(MonthlyReportModel obj, string btnSubmit)
        {
            int CreateBy = Convert.ToInt32(UserEntity.UserID);
            string IPAddress = OfficeEntity.IpAddress;

            DateTime PeriodFrom = Convert.ToDateTime(obj.PeriodFrom, culture);
            DateTime PeriodTo = Convert.ToDateTime(obj.PeriodTo, culture);

            HRDataEntities db = new HRDataEntities();
            string Status = "";
            if (btnSubmit == "AdminApprove")
            {
                Status = "Approve";
                btnSubmit = "Admin";
            }
            var parameter = new object[] {
     obj.EmpId,
     PeriodFrom,
     PeriodTo,
     obj.TotalDaysInMonth,
     obj.SundayHoliday,
     obj.PresentDay,
     obj.Leave,
     obj.NotUpdated,
     obj.TotalTimeRequired,
     obj.TimePresense,
     obj.YetToUpdate,
     obj.AdditionalTime,
     obj.AdditionalLeave,
     obj.NoOfTask,
     obj.TimeEstimated,
     obj.ActualTimeSpent,
     obj.Performance,
     obj.SignificantAchievement,
     obj.PerformanceMeasure1_Goal,
     obj.PerformanceMeasure2_Goal,
     obj.PerformanceMeasure3_Goal,
     obj.Comments_Goal,
     obj.PerformanceMeasure1_AgainstGoal,
     obj.PerformanceMeasure2_AgainstGoal,
     obj.PerformanceMeasure3_AgainstGoal,
     obj.Comments_AgainstGoal,
     obj.PerformanceMeasure1_Manager,
     obj.PerformanceMeasure2_Manager,
     obj.PerformanceMeasure3_Manager,
     obj.Comments_Manager,
     obj.DeveloperComments,
     obj.ManagerComments,
     obj.OverAllRatting,
     obj.OpeningBalance,
     obj.ExtraLeave,
     obj.LeaveTaken,
     obj.AdditionalDay,
     obj.LeaveEarn,
     obj.LWP,
     obj.ClosingBalance,
     obj.Salary,
     obj.Reimbursement,
     obj.Deduction,
     obj.LWPAmount,
     obj.PF,
     obj.ESIC,
     obj.TDS,
     obj.NetPayable,
     obj.SalaryComment,
     obj.Pre_Performance,
     obj.HoliDayPresentDay,
     Status,
     obj.Sunday,
     obj.Company_Holiday,
     obj.Holiday_Allowed,
     obj.PresentDayForTask,
     obj.PresentDayForTask_Time,
     CreateBy,
     IPAddress,
     CreateBy };
            var result = db.Database.SqlQuery<MonthlyReportModel>("Sp_GetUpdateAttendanceForMonthReport {0},{1},{2},{3},{4},{5},{6},{7},{8},{9},{10},{11},{12},{13},{14},{15},{16},{17},{18},{19},{20},{21},{22},{23},{24},{25},{26},{27},{28},{29},{30},{31},{32},{33},{34},{35},{36},{37},{38},{39},{40},{41},{42},{43},{44},{45},{46},{47},{48},{49},{50},{51},{52},{53},{54},{55},{56},{57},{58},{59}", parameter).FirstOrDefault();

            TempData["Msg"] = "Update Successfully";

            if (btnSubmit == "Admin")
            {
                var parameter111 = new object[] { PeriodTo, obj.EmpId, UserEntity.UserID };
                var data = db.Database.SqlQuery<MonthlyReportModel>("Sp_GetAttendanceForMonthReport {0},{1},{2}", parameter111).FirstOrDefault();
                string RepotManagerMailId = db.tbl_UserDetail.Where(x => x.EmpId == UserEntity.UserID).Select(x => x.OfficialEmailId).FirstOrDefault();
                string MailId = db.tbl_UserDetail.Where(x => x.EmpId == obj.EmpId).Select(x => x.OfficialEmailId).FirstOrDefault();
                MailString.MailMonthlyReportFormat_ByAdmin(data, RepotManagerMailId, MailId, Status, obj.NewSystem);
            }
            if (btnSubmit == "Employee")
            {
                var parameter111 = new object[] { PeriodTo, obj.EmpId, UserEntity.UserID };
                var data = db.Database.SqlQuery<MonthlyReportModel>("Sp_GetAttendanceForMonthReport {0},{1},{2}", parameter111).FirstOrDefault();
                string RepotManagerMailId = db.tbl_UserDetail.Where(x => x.EmpId == 1).Select(x => x.OfficialEmailId).FirstOrDefault();
                string MailId = db.tbl_UserDetail.Where(x => x.EmpId == obj.EmpId).Select(x => x.OfficialEmailId).FirstOrDefault();
                MailString.MailMonthlyReportFormat_ByEmployee(data, RepotManagerMailId, MailId, obj.MonthYear, obj.EmpId, Request.Url.Scheme, Request.Url.Authority, obj.NewSystem);
            }

            return Redirect(Request.UrlReferrer.AbsoluteUri);
        }



        [HttpPost]
        public ActionResult UpdateMonthlyReportTask(MonthlyReportModel obj)
        {
            HRDataEntities db = new HRDataEntities();
            DateTime PeriodTo = Convert.ToDateTime(obj.PeriodTo, culture);
            #region Update Month Task
            if (obj.TaskDataPayList != null)
            {
                for (int i = 0; i < obj.TaskDataPayList.Count; i++)
                {
                    bool IsSelected = obj.TaskDataPayList[i].IsSelected;
                    int TaskId = obj.TaskDataPayList[i].TaskId;
                    if (IsSelected == true)
                    {
                        var data_1 = db.tbl_MonthlyReportTask.Where(x => x.TaskId == TaskId).FirstOrDefault();
                        data_1.ReportYear = PeriodTo.Year;
                        data_1.ReportMonthNo = PeriodTo.Month;
                        db.SaveChanges();
                    }
                    else
                    {
                        var data_2 = db.tbl_MonthlyReportTask.Where(x => x.TaskId == TaskId).FirstOrDefault();
                        if (data_2 != null)
                        {
                            data_2.ReportYear = null;
                            data_2.ReportMonthNo = null;
                            db.SaveChanges();
                        }
                    }
                }
            }
            #endregion
            return Redirect(Request.UrlReferrer.AbsoluteUri);

        }
        public JsonResult GetMonthlyReportEmpList(string MonthYear, int ApprovalStatus)
        {
            List<SelectListItem> EmpList = new List<SelectListItem>();
            using (var ctx = new HRDataEntities())
            {
                var parameter_1 = new object[] { MonthYear, ApprovalStatus };
                EmpList = new SelectList(ctx.Database.SqlQuery<MonthlyReportModel>("Sp_GetMonthlyReportEmpList {0},{1}", parameter_1), "EmpId", "EmpName").ToList();
            }

            return Json(EmpList, JsonRequestBehavior.AllowGet);
        }
        public JsonResult GetMonthlyReportMonthList(int ApprovalStatus)
        {
            List<SelectListItem> MonthYearList = new List<SelectListItem>();
            using (var ctx = new HRDataEntities())
            {
                var parameter_1 = new object[] { ApprovalStatus };
                MonthYearList = new SelectList(ctx.Database.SqlQuery<MonthlYearList>("Sp_GetPeriodData_Admin {0}", parameter_1), "MonthYear", "MonthYear").ToList();
            }

            return Json(MonthYearList, JsonRequestBehavior.AllowGet);
        }
        public ActionResult GetMonthlyReportAttendance(int EmpId, string PeriodFrom, string PeriodTo)
        {
            MonthlyReportModel obj = new MonthlyReportModel();
            using (var ctx = new HRDataEntities())
            {
                DateTime? FromDate = null;
                DateTime? ToDate = null;

                FromDate = Convert.ToDateTime(PeriodFrom, culture);
                ToDate = Convert.ToDateTime(PeriodTo, culture);
                obj.AttendanceDataPayList = (from s in ctx.GetAttendanceReportofUser_MonthlyReport(EmpId, null, FromDate, ToDate).ToList()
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
                                                 ActualTime_Spent = s.ActualTime_Spent,
                                                 Status2 = s.Status2,
                                                 ShiftTiming = s.ShiftTiming,
                                                 ShortTime = s.ShortTime,
                                                 AddtionalTime = s.AddtionalTime
                                             }).ToList();
            }
            return PartialView("_MonthlyReportAttendance", obj);
        }
        public ActionResult GetMonthlyReportWorkList(int EmpId, string PeriodFrom, string PeriodTo)
        {
            PayOutModel obj = new PayOutModel();
            using (var ctx = new HRDataEntities())
            {
                DateTime? FromDate = null;
                DateTime? ToDate = null;

                FromDate = Convert.ToDateTime(PeriodFrom, culture);
                ToDate = Convert.ToDateTime(PeriodTo, culture);

                #region Get Task List
                var parameter = new object[] { FromDate, ToDate, EmpId };
                var List = ctx.Database.SqlQuery<Sp_GetListOfTask_Result>("Sp_GetListOfTask_DateWise_Completed {0},{1},{2}", parameter).ToList();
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
                                           ActualCompletionDate = s.ActualCompletionDate,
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
            return PartialView("_MonthlyReportWorkList", obj);
        }
        public ActionResult GetMonthlyReportHistory(int ID)
        {
            MonthlyReportModel objData = new MonthlyReportModel();
            using (var ctx = new HRDataEntities())
            {
                var parameter = new object[] { ID };
                objData.MonthlyReportHistory = ctx.Database.SqlQuery<MonthlyReportModel>("Sp_GetAttendanceForMonthReportHistory {0}", parameter).ToList();
            }
            return PartialView("_MonthlyReportHistory", objData);
        }
        #endregion

        #region Ticket
        public ActionResult TicketMaster(TicketModel obj)
        {
            //if (!PageNotAccess())
            //{
            //    return RedirectToAction("PageNotFound", "Common");
            //}
            ViewBag.Status = new SelectList(SharedDropDown.GetTicketStaus(), "Value", "Text", obj.Status).ToList();
            ViewBag.AssignId = CommonRepository.GetActiveEmployeeWithSupport(-1);
            ViewBag.CommunicationModeId = CommonRepository.GetCommunicationMode();
            ViewBag.ProjectId = CommonRepository.GetTicketProject(0);
            ViewBag.RequestFromId = CommonRepository.GetTicketProject(0);

            obj = CommonRepository.GetTicketListWithUser(obj.Status, UserEntity.UserID, obj.TicketId);

            return View(obj);
        }
        [HttpPost]
        public ActionResult TicketMaster(TicketModel obj, string btnSubmit, HttpPostedFileBase[] Attachment1)
        {
            var fileNameToSave = "";
            List<string> lst_Attachment = new List<string>();
            if (Attachment1 != null)
            {
                foreach (HttpPostedFileBase file in Attachment1)
                {
                    if (file != null)
                    {
                        fileNameToSave = UploadFile.UploadAnyDocument(file, PhysicalFilePath.PathName, PhysicalFilePath.Folder_Ticket, "Ticket_");
                        lst_Attachment.Add(fileNameToSave);
                    }
                }
            }
            if (lst_Attachment.Count != 0)
            {
                var Attachments = new StringBuilder();
                foreach (string strTo in lst_Attachment)
                {
                    Attachments.Append(strTo + ",");
                }
                var Attachments_S = "";
                if (Attachments.ToString() != "")
                {
                    Attachments_S = Attachments.ToString().Substring(0, Attachments.Length - 1);
                }
                fileNameToSave = Attachments_S;
            }
            obj.Attachment = fileNameToSave;
            int CreateBy = Convert.ToInt32(UserEntity.UserID);
            string Ip = OfficeEntity.IpAddress;
            UpdateStatusE objresult = new UpdateStatusE();
            objresult = CommonRepository.InsertTicket(obj, Ip, CreateBy, "I", Request.Url.Scheme, Request.Url.Authority);
            TempData["Msg"] = objresult.Message;
            return Redirect(Request.UrlReferrer.AbsoluteUri);
        }
        public ActionResult CheckValidationTicketMaster(TicketModel obj)
        {
            int CreateBy = Convert.ToInt32(UserEntity.UserID);
            string Ip = OfficeEntity.IpAddress;
            UpdateStatusE objresult = new UpdateStatusE();
            objresult = CommonRepository.InsertTicket(obj, Ip, CreateBy, "C", Request.Url.Scheme, Request.Url.Authority);

            return Json(new { MsgType = objresult.MsgType, Message = objresult.Message }, JsonRequestBehavior.AllowGet);
        }
        public ActionResult GetCurrentCommunicationTime()
        {
            TicketModel obj = new TicketModel();
            obj.CommunicationTime = Convert.ToDateTime(DateTime.Now).ToString("dd/MM/yyyy HH:mm");

            return Json(new { CommunicationTime = obj.CommunicationTime }, JsonRequestBehavior.AllowGet);
        }
        public ActionResult CheckValidationTicketReopenMaster(TicketModel obj)
        {
            int CreateBy = Convert.ToInt32(UserEntity.UserID);
            string Ip = OfficeEntity.IpAddress;
            UpdateStatusE objresult = new UpdateStatusE();
            objresult = CommonRepository.ReOpenTicket(obj, Ip, CreateBy, "C");

            return Json(new { MsgType = objresult.MsgType, Message = objresult.Message }, JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ActionResult TicketMasterReopen(TicketModel obj, string btnSubmit)
        {
            var fileNameToSave = "";
            obj.Attachment = fileNameToSave;
            int CreateBy = Convert.ToInt32(UserEntity.UserID);
            string Ip = OfficeEntity.IpAddress;
            UpdateStatusE objresult = new UpdateStatusE();
            objresult = CommonRepository.ReOpenTicket(obj, Ip, CreateBy, "R");
            TempData["Msg"] = objresult.Message;
            return Redirect(Request.UrlReferrer.AbsoluteUri);
        }
        public ActionResult GetTicketReply(int TicketId)
        {
            TicketModel obj = new TicketModel();
            obj.TicketReplyEList = CommonRepository.GetTicketReplyDetails(TicketId);
            return PartialView("_TicketReply", obj);
        }
        [HttpPost]
        public ActionResult TicketMasterReAssign(TicketModel obj, string btnSubmit)
        {
            var fileNameToSave = "";
            obj.Attachment = fileNameToSave;
            int CreateBy = Convert.ToInt32(UserEntity.UserID);
            string Ip = OfficeEntity.IpAddress;
            UpdateStatusE objresult = new UpdateStatusE();
            objresult = CommonRepository.ReAssignTicket(obj.TicketId, obj.AssignId, Ip, CreateBy, Request.Url.Scheme, Request.Url.Authority);
            TempData["Msg"] = objresult.Message;
            return Redirect(Request.UrlReferrer.AbsoluteUri);
        }
        public ActionResult GetTeamListForReAssign(string AssignId)
        {
            var resultData = CommonRepository.GetActiveEmployeeWithSupport(0).Where(x => x.Value != AssignId).ToList();

            return Json(new { DataList = resultData }, JsonRequestBehavior.AllowGet);
        }
        #region Ticket Reply
        public ActionResult TicketReply(TicketModel obj)
        {
            //if (!PageNotAccess())
            //{
            //    return RedirectToAction("PageNotFound", "Common");
            //}
            ViewBag.SearchAssignId = CommonRepository.GetActiveEmployeeWithSupport(obj.SearchAssignId);
            ViewBag.Status = new SelectList(SharedDropDown.GetTicketStaus(), "Value", "Text").ToList();
            ViewBag.SearchStatus = new SelectList(SharedDropDown.GetTicketStaus().Where(x => x.Value != "Close"), "Value", "Text", obj.SearchStatus).ToList();
            ViewBag.ProjectId = CommonRepository.GetTicketProject(obj.ProjectId);
            obj = CommonRepository.GetTicketListForPendency(obj.ProjectId, obj.SearchStatus, UserEntity.UserID, obj.AllPendency, obj.SearchAssignId, obj.TicketId);

            return View(obj);
        }
        [HttpPost]
        public ActionResult TicketReply(TicketModel obj, string btnSubmit, HttpPostedFileBase[] Attachment1)
        {
            var fileNameToSave = "";
            List<string> lst_Attachment = new List<string>();
            if (Attachment1 != null)
            {
                foreach (HttpPostedFileBase file in Attachment1)
                {
                    if (file != null)
                    {
                        fileNameToSave = UploadFile.UploadAnyDocument(file, PhysicalFilePath.PathName, PhysicalFilePath.Folder_Ticket, "Ticket_");
                        lst_Attachment.Add(fileNameToSave);
                    }
                }
            }
            if (lst_Attachment.Count != 0)
            {
                var Attachments = new StringBuilder();
                foreach (string strTo in lst_Attachment)
                {
                    Attachments.Append(strTo + ",");
                }
                var Attachments_S = "";
                if (Attachments.ToString() != "")
                {
                    Attachments_S = Attachments.ToString().Substring(0, Attachments.Length - 1);
                }
                fileNameToSave = Attachments_S;
            }
            obj.Attachment = fileNameToSave;
            int CreateBy = Convert.ToInt32(UserEntity.UserID);
            string Ip = OfficeEntity.IpAddress;
            UpdateStatusE objresult = new UpdateStatusE();
            objresult = CommonRepository.InsertTicketReply(obj, Ip, CreateBy);
            if (obj.SendEmail == "Yes")
            {
                //Send Email
                string encryptedUrl = "";
                if (obj.Status == "Close")
                {
                    using (var ddb = new HRDataEntities())
                    {
                        var exists = ddb.tbl_TicketDetail.Where(x => x.TicketId == obj.TicketId && x.RequestFromId == 5).FirstOrDefault();
                        if (exists != null)
                        {
                            string Url = "/Common/TicketMaster?Status=" + obj.Status + "&TicketId=" + obj.TicketId + "&ByMailUrl=Yes";
                            encryptedUrl = Request.Url.Scheme + "://" + Request.Url.Authority + QueryStringModule.Encrypt(Url);
                        }
                    }
                }

                #region Mail Formatting
                HRDataEntities db = new HRDataEntities();
                var objdata = db.tbl_TicketDetail.Where(x => x.TicketId == obj.TicketId).FirstOrDefault();
                string Subject = "";
                if (string.IsNullOrEmpty(objdata.Subject))
                    Subject = "Id: " + objdata.TicketNumber + " - " + objdata.Status;
                else
                    Subject = "Id: " + objdata.TicketNumber + " - " + objdata.Subject + " - " + objdata.Status;
                string Strtable = "";
                Strtable += "<table>";
                Strtable += "<tr><td>Dear Sir/Madam,</td></tr>";
                Strtable += "<tr><td style='padding:5px;'></td></tr>";
                Strtable += "<tr><td>Greetings from Support Team.</td></tr>";
                Strtable += "<tr><td style='padding:5px;'></td></tr>";
                Strtable += "<tr><td><i>" + obj.Description + "</i></td></tr>";
                if (!string.IsNullOrEmpty(obj.Attachment))
                {
                    List<string> AttachmentList = new List<string>();
                    if (!string.IsNullOrEmpty(obj.Attachment))
                    {
                        string[] S_Attachment = obj.Attachment.Split(',');
                        foreach (string Attachment in S_Attachment)
                        {
                            AttachmentList.Add(Attachment);
                        }
                    }
                    if (AttachmentList.Count == 1)
                    {
                        Strtable += "<tr><td style='padding:5px;'></td></tr>";
                        string AttachmentPath = PhysicalFilePath.ActualPathName + PhysicalFilePath.Folder_Ticket + "\\" + AttachmentList[0];
                        Strtable += "<tr><td><a href=" + AttachmentPath + " style='color:blue;' target='_blank' download='download'>Click here to download attachment</a></td></tr>";
                    }
                    else
                    {
                        Strtable += "<tr><td style='padding:5px;'></td></tr>";

                        Strtable += "<tr><td>Click here to download attachment";
                        for (int x = 0; x <= AttachmentList.Count - 1; x++)
                        {
                            string AttachmentPath = PhysicalFilePath.ActualPathName + PhysicalFilePath.Folder_Ticket + "\\" + AttachmentList[x];
                            Strtable += "<a href=" + AttachmentPath + " style='color:blue;' target='_blank' download='download'>File " + (x + 1) + "</a><br/>";
                        }
                        Strtable += "</td></tr>";
                    }
                }
                if (!string.IsNullOrEmpty(encryptedUrl))
                {
                    Strtable += "<tr><td style='padding:5px;'></td></tr>";
                    Strtable += "<tr><td><a href=" + encryptedUrl + " style='color:blue;' target='_blank'>Click here to re open</a></td></tr>";
                }

                Strtable += "<tr><td style='padding:5px;'></td></tr>";
                Strtable += "</table>";

                Strtable += "<table border='0' cellspacing='0' cellpadding='0' style='border-collapse:collapse'>";
                Strtable += "<tbody>";
                Strtable += "<tr>";
                Strtable += "<td valign='top' style='border:solid white 1.0pt;border-bottom:solid white 3.0pt;background:#4472C4;padding:3.6pt 7.2pt 3.6pt 7.2pt;width:10%;'>";
                Strtable += "<p align='center' style='text-align:center'><span style='color:white;'>Date </span></p>";
                Strtable += "</td>";
                Strtable += "<td valign='top' style='border-top:solid white 1.0pt;border-left:none;border-bottom:solid white 3.0pt;border-right:solid white 1.0pt;background:#4472C4;padding:3.6pt 7.2pt 3.6pt 7.2pt;width:30%;'>";
                Strtable += "<p align='center' style='text-align:center'><span style='color:white;'>By</span></p>";
                Strtable += "</td>";
                Strtable += "<td valign='top' style='border-top:solid white 1.0pt;border-left:none;border-bottom:solid white 3.0pt;border-right:solid white 1.0pt;background:#4472C4;padding:3.6pt 7.2pt 3.6pt 7.2pt;width:50%;'>";
                Strtable += "<p align='center' style='text-align:center'><span style='color:white;'>Description</span></p>";
                Strtable += "</td>";
                Strtable += "<td valign='top' style='border-top:solid white 1.0pt;border-left:none;border-bottom:solid white 3.0pt;border-right:solid white 1.0pt;background:#4472C4;padding:3.6pt 7.2pt 3.6pt 7.2pt;width:10%;'>";
                Strtable += "<p align='center' style='text-align:center'><span style='color:white;'>Attachment</span></p>";
                Strtable += "</td>";
                Strtable += "</tr>";

                //var objdata_1 = (from s in db.tbl_TicketDetail.Where(x => x.TicketId == obj.TicketId).ToList()
                //                 select new TicketDetailList
                //                 {
                //                     UserName = s.UserName,
                //                     CommunicationTime = s.CreateDate,
                //                     Description = s.Description,
                //                     Attachment = s.Attachment
                //                 }).ToList();
                //string UserName = objdata_1.Select(x => x.UserName).FirstOrDefault();
                //objdata_1.AddRange((from s in db.tbl_TicketReOpenHistory.Where(x => x.TicketId == obj.TicketId).ToList()
                //                    select new TicketDetailList
                //                    {
                //                        UserName = UserName,
                //                        CommunicationTime = s.CreateDate,
                //                        Description = s.Description,
                //                        Attachment = s.Attachment
                //                    }).ToList());
                //var objdata_2 = objdata_1.OrderByDescending(x => x.CommunicationTime);

                var parameter = new object[] { obj.TicketId };
                var objdata_2 = (from s in db.Database.SqlQuery<TicketReplyE>("Sp_GetTicketReplyDetails {0}", parameter).ToList()
                                 select new TicketReplyE
                                 {
                                     TrackId = s.TrackId,
                                     ReplyBy = s.ReplyBy,
                                     ReplyOn = s.ReplyOn,
                                     Description = s.Description,
                                     Attachment = s.Attachment,
                                     SendEmail = s.SendEmail
                                 }).ToList();

                foreach (var item in objdata_2.Where(x => x.TrackId != 1))
                {
                    Strtable += "<tr>";
                    Strtable += "<td valign='top' style='border:solid white 1.0pt;border-top:none;background:#CFD5EA;padding:3.6pt 7.2pt 3.6pt 7.2pt;'>";
                    //Strtable += "<p><span> " + Convert.ToDateTime(item.CommunicationTime).ToString("dd/MM/yyyy hh:mm tt") + " </span></p>";
                    Strtable += "<p><span> " + item.ReplyOn + " </span></p>";
                    Strtable += "</td>";
                    Strtable += "<td valign='top' style='border-top:none;border-left:none;border-bottom:solid white 1.0pt;border-right:solid white 1.0pt;background:#CFD5EA;padding:3.6pt 7.2pt 3.6pt 7.2pt;'>";
                    //Strtable += "<p><span>" + item.UserName + "</span></p>";
                    Strtable += "<p><span>" + item.ReplyBy + "</span></p>";
                    Strtable += "</td>";
                    Strtable += "<td valign='top' style='border-top:none;border-left:none;border-bottom:solid white 1.0pt;border-right:solid white 1.0pt;background:#CFD5EA;padding:3.6pt 7.2pt 3.6pt 7.2pt;'>";
                    Strtable += "<p>" + item.Description + "</p>";
                    Strtable += "</td>";
                    Strtable += "<td valign='top' style='border-top:none;border-left:none;border-bottom:solid white 1.0pt;border-right:solid white 1.0pt;background:#CFD5EA;padding:3.6pt 7.2pt 3.6pt 7.2pt;'>";
                    Strtable += "<p>";

                    if (!string.IsNullOrEmpty(item.Attachment))
                    {
                        List<string> AttachmentList = new List<string>();
                        if (!string.IsNullOrEmpty(item.Attachment))
                        {
                            string[] S_Attachment = item.Attachment.Split(',');
                            foreach (string Attachment in S_Attachment)
                            {
                                AttachmentList.Add(Attachment);
                            }
                        }
                        if (AttachmentList.Count == 1)
                        {
                            string AttachmentPath = PhysicalFilePath.ActualPathName + PhysicalFilePath.Folder_Ticket + "\\" + AttachmentList[0];
                            Strtable += "<a href=" + AttachmentPath + " style='color:blue;' target='_blank' download='download'>download</a>";
                        }
                        else
                        {
                            for (int x = 0; x <= AttachmentList.Count - 1; x++)
                            {
                                string AttachmentPath = PhysicalFilePath.ActualPathName + PhysicalFilePath.Folder_Ticket + "\\" + AttachmentList[x];
                                Strtable += "<a href=" + AttachmentPath + " style='color:blue;' target='_blank' download='download'>download " + (x + 1) + "</a>&nbsp;";
                            }
                        }
                    }

                    Strtable += "</p>";
                    Strtable += "</td>";
                    Strtable += "</tr>";
                }
                Strtable += "</tbody>";
                Strtable += "</table>";

                Strtable += "<table>";
                Strtable += "<tr><td style='padding:5px;'></td></tr>";
                Strtable += "<tr><td>Regards,</td></tr>";
                Strtable += "<tr><td>Support Team</td></tr>";
                Strtable += "<tr><td style='padding:5px;'></td></tr>";
                Strtable += "<tr><td><i>This is a system generated email.</i></td></tr>";
                Strtable += "</table>";
                var MainSender = new MailingUtility();
                List<string> strcc = new List<string>();
                List<string> lstto = new List<string>();
                if (!string.IsNullOrEmpty(obj.EmailID))
                {
                    string[] S_MailId = obj.EmailID.Split(',');
                    foreach (string MailId in S_MailId)
                    {
                        lstto.Add(MailId);
                    }
                }

                MainSender.Send(lstto, strcc, Subject, Strtable, true, objdata.RequestFromId);
                var result = CommonRepository.InsertTicketReplyMail(objdata.TicketId, objdata.Subject, Strtable, obj.EmailID, Ip, CreateBy);
                #endregion
            }
            TempData["Msg"] = objresult.Message;
            return Redirect(Request.UrlReferrer.AbsoluteUri);
        }
        #endregion
        #region Ticket History
        public ActionResult TicketHistory(TicketModel obj)
        {
            //if (!PageNotAccess())
            //{
            //    return RedirectToAction("PageNotFound", "Common");
            //}
            ViewBag.SearchAssignId = CommonRepository.GetActiveEmployeeWithSupport(obj.SearchAssignId);
            ViewBag.Status = new SelectList(SharedDropDown.GetTicketStaus(), "Value", "Text").ToList();
            ViewBag.SearchStatus = new SelectList(SharedDropDown.GetTicketStaus(), "Value", "Text", obj.SearchStatus).ToList();
            ViewBag.ProjectId = CommonRepository.GetTicketProject(obj.ProjectId);
            if (UserEntity.isAdmin == 1)
                obj.AllPendency = 1;
            obj = CommonRepository.GetTicketListForAll(obj.BtnSearch, obj.ProjectId, obj.SearchStatus, UserEntity.UserID, obj.AllPendency, obj.SearchAssignId);

            return View(obj);
        }
        #endregion
        #endregion
        #region Page Uploading
        public ActionResult PageForUploading(PageForUploadModel obj)
        {
            //if (!PageNotAccess())
            //{
            //    return RedirectToAction("PageNotFound", "Common");
            //}
            ViewBag.Status = new SelectList(SharedDropDown.GetPageUploadStaus(), "Value", "Text", obj.Status).ToList();
            ViewBag.ModuleId = CommonRepository.GetModuleDD();

            obj = CommonRepository.GetPageForUploadingListWithUser(obj.Status, UserEntity.UserID);

            return View(obj);
        }
        [HttpPost]
        public ActionResult PageForUploading(PageForUploadModel obj, string btnSubmit, HttpPostedFileBase[] Attachment1)
        {
            var fileNameToSave = "";
            if (Attachment1 != null)
            {
                foreach (HttpPostedFileBase file in Attachment1)
                {
                    if (file != null)
                    {
                        fileNameToSave = UploadFile.UploadAnyDocument(file, PhysicalFilePath.PathName, PhysicalFilePath.Folder_OtherDoc, "PUpload_");
                    }
                }
            }
            obj.FileName = fileNameToSave;
            int CreateBy = Convert.ToInt32(UserEntity.UserID);
            string Ip = OfficeEntity.IpAddress;
            UpdateStatusE objresult = new UpdateStatusE();
            objresult = CommonRepository.InsertPageForUploading(obj, Ip, CreateBy);
            TempData["Msg"] = objresult.Message;
            return Redirect(Request.UrlReferrer.AbsoluteUri);
        }
        #region PageForUploading Reply
        public ActionResult PageForUploadingReply(PageForUploadModel obj)
        {
            //if (!PageNotAccess())
            //{
            //    return RedirectToAction("PageNotFound", "Common");
            //}
            ViewBag.Status = new SelectList(SharedDropDown.GetPageUploadStaus().Where(x => x.Value != "Pending"), "Value", "Text", obj.Status).ToList();
            obj = CommonRepository.GetPageForUploadingListForPendency(UserEntity.UserID);

            return View(obj);
        }
        [HttpPost]
        public ActionResult PageForUploadingReply(PageForUploadModel obj, string btnSubmit)
        {
            int CreateBy = Convert.ToInt32(UserEntity.UserID);
            string Ip = OfficeEntity.IpAddress;
            UpdateStatusE objresult = new UpdateStatusE();
            objresult = CommonRepository.InsertPageForUploadingReply(obj, Ip, CreateBy);
            TempData["Msg"] = objresult.Message;
            return Redirect(Request.UrlReferrer.AbsoluteUri);
        }
        public ActionResult GetPageForUploadingList(string TaskId, int ModuleId)
        {
            PayOutModel obj = new PayOutModel();
            using (var ctx = new HRDataEntities())
            {

                #region Get Task List
                var parameter = new object[] { TaskId, ModuleId };
                var List = ctx.Database.SqlQuery<Sp_GetListOfTask_Result>("Sp_GetCompletedListOfTask_ForUploading {0},{1}", parameter).ToList();
                if (string.IsNullOrEmpty(TaskId))
                    obj.UpdateId = 1;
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
                                           ActualCompletionDate = s.ActualCompletionDate,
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
            return PartialView("_PageForUploadingWorkList", obj);
        }
        public ActionResult UpdatePageForUploadingForView(int ID)
        {
            int CreateBy = Convert.ToInt32(UserEntity.UserID);
            string Ip = OfficeEntity.IpAddress;
            UpdateStatusE objresult = new UpdateStatusE();
            objresult = CommonRepository.UpdatePageForUploadingForView(ID, Ip, CreateBy);
            TempData["Msg"] = objresult.Message;
            return Redirect(Request.UrlReferrer.AbsoluteUri);
        }
        #endregion
        #endregion
        #region HistoryLeave
        public ActionResult HistoryLeave(HistoryLeave objLeave)
        {
            ViewBag.LeaveFor = new SelectList(SharedDropDown.GetLeaveFor(), "Value", "Text").ToList();
            ViewBag.LeaveType = new SelectList(SharedDropDown.GetLeaveType(), "Value", "Text").ToList();

            if (objLeave.SearchDate == null)
                objLeave.SearchDate = DateTime.Now.ToString("dd/MM-yyyy");
            if (objLeave.SearchDate1 == null)
                objLeave.SearchDate1 = DateTime.Now.ToString("dd/MM-yyyy");

            HRDataEntities db = new HRDataEntities();

            var parameters = new object[] { UserEntity.UserID, Convert.ToDateTime(objLeave.SearchDate, culture), Convert.ToDateTime(objLeave.SearchDate1, culture) };
            objLeave.HistoryLeaveDataList = db.Database.SqlQuery<HistoryLeaveData>("Sp_GetLeaveHistory {0},{1},{2}", parameters).ToList();


            Session["Back"] = Request.Url.AbsoluteUri;

            return View(objLeave);
        }

        #endregion
        #region Communication Pendency
        public ActionResult CommunicationPendency(ModelLanding obj)
        {
            HRDataEntities db = new HRDataEntities();
            var parameterS1 = new object[] { UserEntity.UserID };
            obj.GetPendingTicketCountList = db.Database.SqlQuery<GetPendingTicketCountList_Result>("Sp_GetListOfTicket_ForPendencyCount {0}", parameterS1).ToList();
            if (UserEntity.isAdmin == 1)
            {
                obj.GetPendingTicketCountList_Admin = db.Database.SqlQuery<GetPendingTicketCountList_Result>("Sp_GetListOfTicket_ForPendencyCountAdmin {0}", parameterS1).ToList();
            }

            return View(obj);
        }

        #endregion
        #region Work Report Master
        public ActionResult WorkReport(WorkRewportModel obj)
        {
            if (obj.SearchDataFrom == null)
            {
                obj.SearchDataFrom = DateTime.Now.ToString("dd/MM/yyyy");
            }
            if (obj.SearchDateTo == null)
            {
                obj.SearchDateTo = DateTime.Now.ToString("dd/MM/yyyy");
            }
            ViewBag.ModuleId = CommonRepository.GetModuleDD();
            ViewBag.SubModuleId = CommonRepository.GetSubModuleDD(Convert.ToInt32(obj.ModuleId) != 0 ? Convert.ToInt32(obj.ModuleId) : 0);
            ViewBag.PageNameId = CommonRepository.GetPageName(Convert.ToInt32(obj.SubModuleId) != 0 ? Convert.ToInt32(obj.SubModuleId) : 0);
            DateTime? FromDate_Date = Convert.ToDateTime(obj.SearchDataFrom, culture);
            DateTime? TODate_Date = Convert.ToDateTime(obj.SearchDateTo, culture);
            using (var db = new HRDataEntities())
            {
                ViewBag.isAdmin = UserEntity.isAdmin;
                int? EmpId = 0;
                if (UserEntity.isAdmin != 1)
                    EmpId = UserEntity.UserID;
                ViewBag.EmpId1 = Convert.ToInt32(EmpId);
                ViewBag.EmpId = new SelectList((from s in db.Sp_WorkEmpBindDropdown(0, null, null).ToList()
                                                select new SelectListItem
                                                {
                                                    Value = s.EmpId.ToString(),
                                                    Text = s.EmpName
                                                }).ToList(), "Value", "Text", EmpId).ToList();
            }
            if (obj.BtnSearch == "Search")
            {
                obj.WorkReportOfUserLIst = CommonRepository.Getworkrepotlist(obj.ModuleId, obj.SubModuleId, obj.PageNameId, obj.SearchDataFrom, obj.SearchDateTo, obj.EmpId).ToList();
            }
            return View(obj);
        }
        public ActionResult GetReportWorkListTeamMeber(int MduleId, int SubMduleId, int PaNameId, string Datefrom, string Dateto)
        {
            WorkRewportModel obj = new WorkRewportModel();
            obj.WorkReportLIstOfEmp = CommonRepository.GetWorkTaskList(MduleId, SubMduleId, PaNameId, Datefrom, Dateto).ToList();
            return PartialView("WorkReportListEmp", obj);
        }
        public JsonResult GetWorkEmpBindDropdown(string Dtefrom, string Dteto)
        {
            HRDataEntities dbm = new HRDataEntities();
            DateTime? FromDate_Date = Convert.ToDateTime(Dtefrom, culture);
            DateTime? TODate_Date = Convert.ToDateTime(Dteto, culture);
            var emplist = dbm.Sp_WorkEmpBindDropdown(0, FromDate_Date, TODate_Date).ToList();
            return Json(emplist, JsonRequestBehavior.AllowGet);
        }
        #endregion
        #region Create Auto Task
        [HttpPost]
        public ActionResult CreateAutoTask()
        {
            int EmpId = Convert.ToInt32(UserEntity.UserID);
            int? PWD_Task = 0; int? CPWD_Task = 0;
            try
            {
                using (var db = new HRDataEntities())
                {
                    int UserIdOther = Convert.ToInt32(db.tbl_OtherWebsiteEmpId.Where(x => x.EmpId == EmpId && x.WebiteType == "PWD").Select(x => x.UserId).FirstOrDefault());
                    if (UserIdOther != 0)
                    {
                        PWDService.ServiceSoapClient ObjPWD = new PWDService.ServiceSoapClient("ServiceSoap");
                        string TaskDate = DateTime.Now.ToString("yyyy-MM-dd");
                        DataSet ds = ObjPWD.GetUpdateDetail(UserIdOther, TaskDate, "PWDSewaApp", "PWDSewa!$1@7V3*App", "GetLoginDetail");
                        string PWDTask = ds.Tables[0].Rows[0]["TaskDetail"].ToString();
                        PWD_Task = db.SP_TempInsertTaskAutometically(EmpId, "PWD", DateTime.Now, PWDTask).Select(x => x.TaskCount).FirstOrDefault();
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
                    int UserId_1 = Convert.ToInt32(db.tbl_OtherWebsiteEmpId.Where(x => x.EmpId == EmpId && x.WebiteType == "CPWD").Select(x => x.UserId).FirstOrDefault());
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
                        CPWD_Task = db.SP_TempInsertTaskAutometically(EmpId, "CPWD", DateTime.Now, CPWDTask).Select(x => x.TaskCount).FirstOrDefault();
                    }
                }
            }
            catch
            {

            }
            if ((PWD_Task + CPWD_Task) != 0)
                TempData["Msg"] = "Auto Task created successfully";
            else
                TempData["Msg"] = "No any Auto Task find.";
            return Redirect(Request.UrlReferrer.AbsoluteUri);
        }
        public ActionResult GetCheckAutoTask()
        {
            int EmpId = Convert.ToInt32(UserEntity.UserID);
            var db = new HRDataEntities();
            var parameter = new object[] { EmpId, DateTime.Now };
            var Exists = db.Database.SqlQuery<int>("SP_CheckAutoTask {0},{1}", parameter).FirstOrDefault();

            return Json(Exists, JsonRequestBehavior.AllowGet);
        }
        #endregion

        #region Submission of Work
        [HttpPost]
        public ActionResult SubmissionOfWork(SubmissionOfWorkModel obj, HttpPostedFileBase[] WorkFiles)
        {
            if (ModelState.IsValid)
            {
                using (var db = new HRDataEntities())
                {
                    int CreateBy = Convert.ToInt32(UserEntity.UserID);
                    string Ip = OfficeEntity.IpAddress;

                    List<string> uploadedFileNames = new List<string>();
                    if (WorkFiles != null && WorkFiles.Length > 0)
                    {
                        foreach (var workFile in WorkFiles)
                        {
                            if (workFile != null && workFile.ContentLength > 0)
                            {
                                string fileName = UploadFile.UploadAnyDocument(workFile, PhysicalFilePath.PathName, PhysicalFilePath.Folder_Worksubmission, "WorkSubmission_");
                                uploadedFileNames.Add(fileName);
                            }
                        }
                    }

                    var newEntry = new Tbl_TeamWorkDetails
                    {
                        ProjectId_fk = obj.ProjectId_fk,
                        AssignUserId_fk = obj.AssignUserId_fk,
                        TaskId = obj.TaskId,
                        LinkURL = obj.LinkURL,
                        WorkDesc = obj.WorkDesc,
                        WorkStatus = 3,
                        CreateDate = DateTime.Now,
                        CreateBy_Fk = CreateBy,
                        IPAddress = Ip,
                        Document = string.Join(",", uploadedFileNames)  // Store multiple file names as comma-separated string


                    };

                    //if (WorkFile != null && WorkFile.ContentLength > 0)
                    //{
                    //    string fileName = UploadFile.UploadAnyDocument(WorkFile, PhysicalFilePath.PathName, PhysicalFilePath.Folder_Worksubmission, "WorkSubmission_");
                    //    newEntry.Document = fileName;
                    //}

                    db.Tbl_TeamWorkDetails.Add(newEntry);
                    db.SaveChanges();

                    int generatedId = newEntry.TeamWorkId_Pk;

                    Session["generatedId"] = generatedId;
                    try
                    {
                        int userId = Convert.ToInt32(Session["UserID"]);

                        string emailBody = BuildSubmissionone(obj);
                        var user = db.tbl_UserDetail.Where(u => u.EmpId == userId).FirstOrDefault();
                        var adminEmail = db.tbl_UserDetail.Where(u => u.EmpId == userId).Select(u => u.OfficialEmailId).FirstOrDefault();
                        if (adminEmail == null || adminEmail == "")
                        {
                            adminEmail = db.tbl_UserDetail.Where(u => u.EmpId == userId).Select(u => u.PersonalEmailId).FirstOrDefault();
                        }
                        var AssignEmail = db.tbl_UserDetail.Where(u => u.EmpId == obj.AssignUserId_fk).Select(u => u.OfficialEmailId).FirstOrDefault();
                        if (AssignEmail == null || AssignEmail == "")
                        {
                            AssignEmail = db.tbl_UserDetail.Where(u => u.EmpId == obj.AssignUserId_fk).Select(u => u.PersonalEmailId).FirstOrDefault();
                        }

                        var mailingUtility = new MailingUtility();
                        mailingUtility.SendworkSubmission(new List<string> { AssignEmail },
                            // support@calibrewebsol.com
                            new List<string> { adminEmail },
                             // new List<string> { },
                             "Document sent by " + user?.EmpName + " Ref Id : " + Session["generatedId"],
                            emailBody, true, 0);

                        TempData["Message"] += " Email sent successfully!";
                    }
                    catch (Exception ex)
                    {

                        TempData["Message"] += " Data saved, but email failed: " + ex.Message;
                    }
                    TempData["Msg"] = "Data saved successfully!";
                    return RedirectToAction("SubmissionOfWork");
                }
            }

            using (var db = new HRDataEntities())
            {
                // ViewBag.ProjectId = new SelectList(db.Tbl_ProjectMaster.OrderBy(x => x.ProjectName).ToList(), "ProjectId", "ProjectName", obj.ProjectId_fk);

                ViewBag.ProjectId = new SelectList(db.tbl_ModuleMaster.OrderBy(x => x.ModuleName).ToList(), "ModuleId", "ModuleName", obj.ProjectId_fk);

                ViewBag.UserId = new SelectList(db.tbl_UserDetail.Where(x => x.InJob == 1).OrderBy(x => x.EmpName).ToList(), "EmpId", "EmpName", obj.AssignUserId_fk);
            }

            return View(obj);
        }


        private string BuildSubmissionone(SubmissionOfWorkModel model)
        {
            using (var db = new HRDataEntities())
            {
                string titname = null;
                string Assigntitname = null;

                int userId = Convert.ToInt32(Session["UserID"]);
                var user = db.tbl_UserDetail.Where(u => u.EmpId == userId).FirstOrDefault();
                var AssignUser = db.tbl_UserDetail.Where(u => u.EmpId == model.AssignUserId_fk).FirstOrDefault();
                var Projectname = db.tbl_ModuleMaster.Where(u => u.ModuleId == model.ProjectId_fk).FirstOrDefault();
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


                if (AssignUser.Title == 1)
                {
                    Assigntitname = "Mr";
                }
                else if (AssignUser.Title == 2)
                {
                    Assigntitname = "Ms";
                }
                else if (AssignUser.Title == 3)
                {
                    Assigntitname = "Mrs";
                }
                else
                {
                    Assigntitname = "";
                }

                string table = "<html><body>";
                table += "<p style='font-size: 18px;'>Dear " + Assigntitname + " " + AssignUser?.EmpName + "," + "</p>";
                table += "<p style='font-size: 18px;'>" + titname + " " + user?.EmpName + " has sent the document." + "<br/>" + "Ref Id: " + Session["generatedId"] + "<br/>" + " Description: " + model.WorkDesc + "</p>";
                table += "<p style='font-size: 18px;'>Regards," + "<br/>" + "M/s Calibre Websol Pvt Ltd.</p>";
                // table += "<p>M/s Calibre Websole Pvt Ltd.</p>";
                table += "</body></html>";
                return table;
            }
        }

        [HttpGet]
        public ActionResult SubmissionOfWork()
        {
            using (var db = new HRDataEntities())
            {

                // ViewBag.ProjectId = new SelectList(db.Tbl_ProjectMaster.OrderBy(x => x.ProjectName).ToList(), "ProjectId", "ProjectName");

                //ViewBag.ProjectId = new SelectList(db.tbl_PageNameMaster.OrderBy(x => x.PageName).ToList(), "PageId", "PageName");
                ViewBag.ProjectId = new SelectList(db.tbl_ModuleMaster.OrderBy(x => x.ModuleName).ToList(), "ModuleId", "ModuleName");
                ViewBag.UserId = new SelectList(db.tbl_UserDetail.Where(x => x.InJob == 1).OrderBy(x => x.EmpName).ToList(), "EmpId", "EmpName");
            }

            return View();
        }
        #endregion

        #region Pending Team Work

        public ActionResult PendingForActionTeamWork(TeamWorkModel model, int? saveIndex)
        {
            if (model.TeamWorkList != null && saveIndex.HasValue && saveIndex.Value > 0 && saveIndex.Value <= model.TeamWorkList.Count)
            {
                // Adjust saveIndex to 0-based
                // int index = saveIndex.Value-1;
                // var updatedItem = model.TeamWorkList[index];


                foreach (var updatedItem in model.TeamWorkList)
                {
                    using (var db = new HRDataEntities())
                    {
                        int EmpId = Convert.ToInt32(Session["UserID"]);

                        var record = db.Tbl_TeamWorkDetails.FirstOrDefault(x => x.TeamWorkId_Pk == updatedItem.TeamWorkId_Pk);
                        if (EmpId == updatedItem.AssignUserId_fk || updatedItem.AssignUserId_fk == null)
                        {
                            if (updatedItem.WorkStatus != 3)
                            {
                                if (record != null)
                                {
                                    Tbl_TeamWorkHistory tblHistory = new Tbl_TeamWorkHistory();
                                    tblHistory.TeamWorkId_fk = record.TeamWorkId_Pk;
                                    tblHistory.ProjectId_fk = record.ProjectId_fk;
                                    tblHistory.AssignUserId_fk = record.AssignUserId_fk;
                                    tblHistory.TaskId = record.TaskId;
                                    tblHistory.LinkURL = record.LinkURL;
                                    tblHistory.WorkDesc = record.WorkDesc;
                                    tblHistory.Document = record.Document;
                                    tblHistory.WorkStatus = record.WorkStatus;
                                    tblHistory.Reply = record.Reply;
                                    tblHistory.CreateBy_Fk = record.CreateBy_Fk;
                                    tblHistory.UpdateBy_Fk = Convert.ToInt32(UserEntity.UserID);
                                    tblHistory.CreateDate = record.CreateDate;
                                    tblHistory.UpdateDate = DateTime.Now;
                                    tblHistory.IPAddress = OfficeEntity.IpAddress;

                                    db.Tbl_TeamWorkHistory.Add(tblHistory);
                                    record.WorkStatus = updatedItem.WorkStatus;
                                    record.Reply = updatedItem.Reply;
                                    record.UpdateDate = DateTime.Now;
                                    record.UpdateBy_Fk = UserEntity.UserID;
                                    db.SaveChanges();
                                    TempData["Msg"] = "Data Update successfully!";
                                }

                            }
                            else if (updatedItem.WorkStatus == 3 && updatedItem.Reply != null)
                            {

                                if (record != null)
                                {
                                    Tbl_TeamWorkHistory tblHistory = new Tbl_TeamWorkHistory();
                                    tblHistory.TeamWorkId_fk = record.TeamWorkId_Pk;
                                    tblHistory.ProjectId_fk = record.ProjectId_fk;
                                    tblHistory.AssignUserId_fk = record.AssignUserId_fk;
                                    tblHistory.TaskId = record.TaskId;
                                    tblHistory.LinkURL = record.LinkURL;
                                    tblHistory.WorkDesc = record.WorkDesc;
                                    tblHistory.Document = record.Document;
                                    tblHistory.WorkStatus = record.WorkStatus;
                                    tblHistory.Reply = record.Reply;
                                    tblHistory.CreateBy_Fk = record.CreateBy_Fk;
                                    tblHistory.UpdateBy_Fk = Convert.ToInt32(UserEntity.UserID);
                                    tblHistory.CreateDate = record.CreateDate;
                                    tblHistory.UpdateDate = DateTime.Now;
                                    tblHistory.IPAddress = OfficeEntity.IpAddress;

                                    db.Tbl_TeamWorkHistory.Add(tblHistory);
                                    record.WorkStatus = updatedItem.WorkStatus;
                                    record.Reply = updatedItem.Reply;
                                    record.UpdateDate = DateTime.Now;
                                    record.UpdateBy_Fk = UserEntity.UserID;
                                    db.SaveChanges();
                                    TempData["Msg"] = "Data Update successfully!";
                                }
                            }

                        }
                        else
                        {
                            if (record != null)
                            {
                                Tbl_TeamWorkHistory tblHistory = new Tbl_TeamWorkHistory();
                                tblHistory.TeamWorkId_fk = record.TeamWorkId_Pk;
                                tblHistory.ProjectId_fk = record.ProjectId_fk;
                                tblHistory.AssignUserId_fk = record.AssignUserId_fk;
                                tblHistory.TaskId = record.TaskId;
                                tblHistory.LinkURL = record.LinkURL;
                                tblHistory.WorkDesc = record.WorkDesc;
                                tblHistory.Document = record.Document;
                                tblHistory.WorkStatus = record.WorkStatus;
                                tblHistory.Reply = record.Reply;
                                tblHistory.CreateBy_Fk = record.CreateBy_Fk;
                                tblHistory.UpdateBy_Fk = Convert.ToInt32(UserEntity.UserID);
                                tblHistory.CreateDate = record.CreateDate;
                                tblHistory.UpdateDate = DateTime.Now;
                                tblHistory.IPAddress = OfficeEntity.IpAddress;

                                db.Tbl_TeamWorkHistory.Add(tblHistory);
                                record.WorkStatus = updatedItem.WorkStatus;
                                record.Reply = updatedItem.Reply;
                                record.UpdateDate = DateTime.Now;
                                record.UpdateBy_Fk = UserEntity.UserID;
                                record.AssignUserId_fk = updatedItem.AssignUserId_fk;
                                record.CreateBy_Fk = EmpId;
                                db.SaveChanges();
                                TempData["Msg"] = "Data Update successfully!";
                            }
                        }

                        model.Reply = updatedItem.Reply;
                        model.CreateBy_Fk = Convert.ToInt32(record.CreateBy_Fk);
                        model.CreateDateEmail = updatedItem.CreateDate;
                        model.WorkDesc = updatedItem.WorkDesc;
                        model.TeamWorkId_Pk = updatedItem.TeamWorkId_Pk;

                        ViewBag.ProjectId = new SelectList(db.tbl_ModuleMaster.OrderBy(x => x.ModuleName).ToList(), "ModuleId", "ModuleName");
                        ViewBag.UserId = new SelectList(db.tbl_UserDetail.Where(x => x.InJob == 1).OrderBy(x => x.EmpName), "EmpId", "EmpName");

                        var workStatusList = db.Tbl_WorkStatus.Select(x => new { x.WorkStatusId_Pk, x.WorkStatus }).ToList();
                        ViewBag.WorkStatusList = workStatusList.Select(x => new SelectListItem
                        {
                            Value = x.WorkStatusId_Pk.ToString(),
                            Text = x.WorkStatus
                        }).ToList();

                        try
                        {
                            if (updatedItem.WorkStatus == 4)
                            {
                                int userId = Convert.ToInt32(Session["UserID"]);
                                string emailBody = BuildpendingforActon(model);
                                var user = db.tbl_UserDetail.Where(u => u.EmpId == userId).FirstOrDefault();
                                var adminEmail = db.tbl_UserDetail.Where(u => u.EmpId == userId).Select(u => u.OfficialEmailId).FirstOrDefault();
                                if (adminEmail == null || adminEmail == "")
                                {
                                    adminEmail = db.tbl_UserDetail.Where(u => u.EmpId == userId).Select(u => u.PersonalEmailId).FirstOrDefault();
                                }
                                var AssignEmail = db.tbl_UserDetail.Where(u => u.EmpId == record.CreateBy_Fk).Select(u => u.OfficialEmailId).FirstOrDefault();
                                if (AssignEmail == null || AssignEmail == "")
                                {
                                    AssignEmail = db.tbl_UserDetail.Where(u => u.EmpId == record.CreateBy_Fk).Select(u => u.PersonalEmailId).FirstOrDefault();
                                }

                                var mailingUtility = new MailingUtility();
                                TempData["Message"] += " Email sent successfully!";
                            }
                        }
                        catch (Exception ex)
                        {
                            TempData["Message"] += " Data saved, but email failed: " + ex.Message;
                        }
                    }

                }
            }
            return Redirect(Request.UrlReferrer.AbsoluteUri);
        }

        public static IList<SelectListItem> GetAllActiveUser()
        {
            using (var ctx = new HRDataEntities())
            {
                return ctx.tbl_UserDetail.Where(z => z.InJob == 1).OrderBy(x => x.EmpName).Select(x => new SelectListItem
                {
                    Text = x.EmpName,
                    Value = x.EmpId.ToString(),
                }).ToList();
            }
        }


        [HttpGet]
        public ActionResult PendingForActionTeamWork(int? EmpId, string Action)
        {
            var model = new TeamWorkModel();

            using (var db = new HRDataEntities())
            {
                if (EmpId == null)
                {
                    EmpId = Convert.ToInt32(Session["UserID"]);
                }

                int user = Convert.ToInt32(Session["UserID"]);
                var Role = db.tbl_RoleMapping.Where(x => x.UserId == user).FirstOrDefault();
                if (Role != null)
                {
                    model.Admin = Convert.ToInt32(Role.RoleId);
                }

                var parameter = new object[] { EmpId };
                var result = db.Database.SqlQuery<TeamWorkModelData>("Sp_Get_TeamWorkList {0}", parameter).ToList();
                ModelLanding modelLanding = new ModelLanding();

                modelLanding.TeamWorkList = result;
                ViewBag.TeamWorkList = result.Count;
                //ViewBag.UserId = new SelectList(db.tbl_UserDetail.Where(x => x.InJob == 1).OrderBy(x => x.EmpName), "EmpId", "EmpName").ToList();
                // ViewBag.UserId = new SelectList(db.tbl_UserDetail.Where(x => x.InJob == 1).OrderBy(x => x.EmpName).ToList(), "EmpId", "EmpName",model.AssignUserId_fk);
                ViewBag.UserId = new SelectList(CommonController.GetAllActiveUser(), "Value", "Text");
                var workStatusList = db.Tbl_WorkStatus.Select(x => new { x.WorkStatusId_Pk, x.WorkStatus }).ToList();

                foreach (var item in result)
                {
                    if (!item.WorkStatus.HasValue || !workStatusList.Any(ws => ws.WorkStatusId_Pk == item.WorkStatus.Value))
                    {
                        item.WorkStatus = workStatusList.FirstOrDefault()?.WorkStatusId_Pk ?? 0;
                    }

                    item.WorkStatusSelectList = workStatusList.Select(ws => new SelectWorkListItem
                    {
                        Value = ws.WorkStatusId_Pk.ToString(),
                        Text = ws.WorkStatus,
                        Selected = (ws.WorkStatusId_Pk == item.WorkStatus)
                    }).ToList();
                }

                model.TeamWorkList = result;
            }

            return View(model);
        }

        private string BuildpendingforActon(TeamWorkModel model)
        {
            using (var db = new HRDataEntities())
            {
                string titname = null;
                string Assigntitname = null;

                int userId = Convert.ToInt32(Session["UserID"]);
                var user = db.tbl_UserDetail.Where(u => u.EmpId == userId).FirstOrDefault();
                var AssignUser = db.tbl_UserDetail.Where(u => u.EmpId == model.CreateBy_Fk).FirstOrDefault();
                var Projectname = db.tbl_ModuleMaster.Where(u => u.ModuleId == model.ProjectId_fk).FirstOrDefault();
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


                if (AssignUser.Title == 1)
                {
                    Assigntitname = "Mr";
                }
                else if (AssignUser.Title == 2)
                {
                    Assigntitname = "Ms";
                }
                else if (AssignUser.Title == 3)
                {
                    Assigntitname = "Mrs";
                }
                else
                {
                    Assigntitname = "";
                }

                string table = "<html><body>";
                table += "<p style='font-size: 18px;'>Dear " + Assigntitname + " " + AssignUser?.EmpName + "," + "</p>";
                table += "<p style='font-size: 18px;'>" + " The document submitted by you is rejected by " + titname + " " + user?.EmpName + "." + "<br/>" + " Ref Id: " + model.TeamWorkId_Pk + "<br/>" + "Date: " + model.CreateDateEmail + "<br/>" + "Description: " + model.WorkDesc + "<br/>" + "Rejection Reason: " + model.Reply + "</p>";
                // table += "<p>"  + " The document submitted by you  is rejected by " + titname + " " + user?.EmpName + "." + "<br/>" + " Ref Id: " + model.TaskId + "<br/>" + "Date: " + model.CreateDateEmail + "<br/>" + "Description: " + model.WorkDesc + "<br/>" + "Rejection Reason: " + model.Reply + "</p>";
                table += "<p style='font-size: 18px;'>Regards, " + "<br/>" + "M/s Calibre Websol Pvt Ltd.</p>";
                // table += "<p>M/s Calibre Websole Pvt Ltd.</p>";
                table += "</body></html>";
                return table;
            }
        }


        public ActionResult DownloadFile(string fileName)
        {

            string fullPath = Path.Combine(PhysicalFilePath.PathName, PhysicalFilePath.Folder_Worksubmission, fileName);


            if (System.IO.File.Exists(fullPath))
            {

                return File(fullPath, "application/octet-stream", fileName);
            }
            else
            {

                return HttpNotFound("File not found.");
            }
        }




        #endregion

        #region Dashboard Team Work

        [HttpGet]
        public ActionResult TeamWork(int? StatusId, int? Adminstatus)
        {
            var model = new TeamWorkModel();

            using (var db = new HRDataEntities())
            {
                //ViewBag.ProjectId = new SelectList(db.Tbl_ProjectMaster.OrderBy(x => x.ProjectName).ToList(), "ProjectId", "ProjectName");

                ViewBag.UserId = new SelectList(db.tbl_UserDetail.Where(x => x.InJob == 1).OrderBy(x => x.EmpName).ToList(), "EmpId", "EmpName");

                // var result = db.Database.SqlQuery<TeamWorkModelData>("Sp_GetTeamWorkList").ToList();
                //var result = db.Database.SqlQuery<TeamWorkModelDataaa>("Sp_Get_DashboardTeamWorkList").ToList();
                //model.TeamWorkList2 = result;
                var workStatusList = db.Tbl_WorkStatus.Select(x => new { x.WorkStatusId_Pk, x.WorkStatus }).ToList();

                int user = Convert.ToInt32(Session["UserID"]);
                var Role = db.tbl_RoleMapping.Where(x => x.UserId == user).FirstOrDefault();
                if (Role != null)
                {
                    model.Admin = Convert.ToInt32(Role.RoleId);
                }

                if (Session["UserID"] != null)
                {
                    int UserId = Convert.ToInt32(Session["UserID"]);
                    var parameter = new object[] { UserId };
                    var dd = db.SP_DashboardTeamWorkCount(UserId).ToList();
                    var StatusCount = db.Database.SqlQuery<TeamWorkModelDataCount>("SP_DashboardTeamWorkCount {0}", parameter).ToList();

                    model.TeamWorkCountList = (from S in StatusCount
                                               select new TeamWorkModelDataCount
                                               {
                                                   PendingCount = S.PendingCount,
                                                   UploadCount = S.UploadCount,
                                                   RejectCount = S.RejectCount,
                                                   NotUploadCount = S.NotUploadCount,
                                               }).ToList();

                    if (model.TeamWorkCountList.Any())
                    {
                        ViewBag.PendingCount = model.TeamWorkCountList.First().PendingCount;
                        ViewBag.UploadCount = model.TeamWorkCountList.First().UploadCount;
                        ViewBag.RejectCount = model.TeamWorkCountList.First().RejectCount;
                        ViewBag.NotUploadCount = model.TeamWorkCountList.First().NotUploadCount;
                    }
                }
                int? CheckUserId = Convert.ToInt32(Session["UserID"]);
                if (CheckUserId != null && (StatusId != null))
                {
                    var parameter = new object[] { CheckUserId, StatusId };
                    var ddd = db.Sp_Get_DashboardTeamWorkListByUser(CheckUserId, StatusId).ToList();
                    var resultt = db.Database.SqlQuery<TeamWorkModelData>("Sp_Get_DashboardTeamWorkListByUser {0},{1}", parameter).ToList();
                    model.TeamWorkList = resultt;
                }

                if (model.Admin == 1)
                {
                    int UserId = Convert.ToInt32(Session["UserID"]);
                    var parameter = new object[] { UserId };
                    var dd = db.SP_DashboardTeamWorkAdminCount(UserId).ToList();
                    var StatusCount = db.Database.SqlQuery<TeamWorkModelDataCount>("SP_DashboardTeamWorkAdminCount {0}", parameter).ToList();

                    model.TeamWorkCountAdminList = (from S in StatusCount
                                                    select new TeamWorkModelDataCount
                                                    {
                                                        PendingCount = S.PendingCount,
                                                        UploadCount = S.UploadCount,
                                                        RejectCount = S.RejectCount,
                                                        NotUploadCount = S.NotUploadCount,
                                                    }).ToList();



                    if (model.TeamWorkCountAdminList.Any())
                    {
                        ViewBag.PendingCountt = model.TeamWorkCountAdminList.First().PendingCount;
                        ViewBag.UploadCountt = model.TeamWorkCountAdminList.First().UploadCount;
                        ViewBag.RejectCountt = model.TeamWorkCountAdminList.First().RejectCount;
                        ViewBag.NotUploadCountt = model.TeamWorkCountAdminList.First().NotUploadCount;
                    }

                }
                if (Adminstatus != null)
                {
                    var parameter = new object[] { Adminstatus };
                    var ddd = db.Sp_Get_DashboardTeamWorkListByAdmin(Adminstatus).ToList();
                    var resultt = db.Database.SqlQuery<TeamWorkModelData>("Sp_Get_DashboardTeamWorkListByAdmin {0}", parameter).ToList();
                    model.TeamWorkList = resultt;
                }

                //    if (CheckUserId != null && (StatusId != null))
                //{
                //    var parameter = new object[] { CheckUserId, StatusId };
                //    var resultt = db.Database.SqlQuery<TeamWorkModelData>("Sp_Get_DashboardTeamWorkList2 {0},{1}", parameter).ToList();
                //    model.TeamWorkList = resultt;
                //}

            }

            return View(model);
        }

        #endregion

        #region Dashbord Count list

        [HttpGet]
        public ActionResult TeamWorkNotDoneCount()
        {
            var model = new TeamWorkModel();

            using (var db = new HRDataEntities())
            {
                int? CheckUserId = Convert.ToInt32(Session["UserID"]);

                var parameter = new object[] { CheckUserId, 2 };
                var ddd = db.Sp_Get_DashboardTeamWorkListByUser(CheckUserId, 2).ToList();
                var resultt = db.Database.SqlQuery<TeamWorkModelData>("Sp_Get_DashboardTeamWorkListByUser {0},{1}", parameter).ToList();
                model.TeamWorkList = resultt;

                return View(model);
            }

        }
        #endregion

        #region Ledger Group
        HRDataEntities db = new HRDataEntities();
        // Page Load + List
        public ActionResult LedgerGroup()
        {

            var list = db.sp_Get_LedgerGroup_List()
                         .Select(x => new LegerGroupVM
                         {
                             LedgerGroupId_Pk = x.LedgerGroupId_Pk,
                             LedgerGroupName = x.LedgerGroupName
                         }).ToList();

            ViewBag.LedgerGroupList = list;
            return View(new LegerGroupVM());
        }
        //  Save / Update
        [HttpPost]
        public ActionResult LedgerGroup(LegerGroupVM model)
        {
            int updateBy = Session["UserID"] != null
                ? Convert.ToInt32(Session["UserID"])
                : 0;

            string ip = Request.UserHostAddress ?? "";

            db.sp_AddUpdate_LedgerGroup(
                model.LedgerGroupId_Pk,
                model.LedgerGroupName,
                updateBy,
                ip
            );

            return RedirectToAction("LedgerGroup");
        }
        // Edit
        public ActionResult EditLedgerGroup(int id)
        {
            var data = db.sp_Get_LedgerGroup_ById(id).FirstOrDefault();

            LegerGroupVM model = new LegerGroupVM
            {
                LedgerGroupId_Pk = data.LedgerGroupId_Pk,
                LedgerGroupName = data.LedgerGroupName
            };

            return Json(model, JsonRequestBehavior.AllowGet);
        }
        #endregion

        #region Expenses Head 
        public ActionResult ExpensesHead()
        {
            // Ledger List (JOIN ke sath)
            var ledgers = db.sp_Get_LedgerList().ToList();
            var groups = db.sp_Get_LedgerGroup_List().ToList();

            var ledgerList = (
                from l in ledgers
                join g in groups
                    on l.LedgerGroupId_Fk equals g.LedgerGroupId_Pk
                select new ExpensesHeadVM
                {
                    LedgerId_Pk = l.LedgerId_Pk,
                    LedgerGroupId_Fk = l.LedgerGroupId_Fk,
                    LedgerGroupName = g.LedgerGroupName,
                    LedgerName = l.LedgerName
                }
            ).ToList();

            ViewBag.LedgerList = ledgerList;


            // Dropdown
            ViewBag.LedgerGroupDDL = new SelectList(
                db.sp_Get_LedgerGroup_List(),
                "LedgerGroupId_Pk",
                "LedgerGroupName"
            );

            return View(new ExpensesHeadVM());
        }


        [HttpPost]
        public ActionResult ExpensesHead(ExpensesHeadVM model)
        {
            int updateBy = Session["UserID"] != null
                ? Convert.ToInt32(Session["UserID"])
                : 0;

            string ip = Request.UserHostAddress ?? "";

            db.sp_AddUpdate_Ledger(
                model.LedgerId_Pk,
                model.LedgerGroupId_Fk,
                model.LedgerName,
                updateBy,
                ip
            );

            return RedirectToAction("ExpensesHead");
        }

        // Edit
        public ActionResult EditLedger(int id)
        {
            var data = db.sp_Get_LedgerList_ById(id).FirstOrDefault();

            ExpensesHeadVM model = new ExpensesHeadVM
            {
                LedgerId_Pk = data.LedgerId_Pk,
                LedgerGroupId_Fk = data.LedgerGroupId_Fk,
                LedgerName = data.LedgerName
            };

            return Json(model, JsonRequestBehavior.AllowGet);
        }
        #endregion
    }
}