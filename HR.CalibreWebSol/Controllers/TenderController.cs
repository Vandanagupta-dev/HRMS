using Antlr.Runtime.Misc;
using HR.CalibreWebSol.Models;
using HR.DataBase;
using HR.DBService;
using HR.DBService.Repositories;
using HR.SharedService;
using HRModel;
using HRModel.Admin;
using HRModel.Home;
using HRModel.ProfileInfo;
using System;
using System.Collections.Generic;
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

    //[SessionTimeout]
    public class TenderController : ApplicationController<UserDetail_Entity, Role>
    {
        // GET: Attendance
        IFormatProvider culture = new CultureInfo("en-GB", true);
        HRDataEntities db = new HRDataEntities();

        public string Status { get; private set; }
        #region Potential Tender - Created Page by Dinesh

        public ActionResult PotentialTender(int? UserId, string TenderId, int? TenderType, int? StateId)
        {
            if (Session["UserID"] == null)
                return RedirectToAction("Index", "Home");

            using (var db = new HRDataEntities())
            {
                int loginUserId = Convert.ToInt32(Session["UserID"]);
                var user = db.tbl_UserDetail.FirstOrDefault(x => x.EmpId == loginUserId);
                if (user != null)
                    Session["UserName"] = user.EmpName;
                var model = new HRModel.Tbl_PotentialTenderReview();

                //for Dropdown

                ViewBag.EmpId = new SelectList(
                    db.tbl_UserDetail
                      .Where(x => x.InJob == 1)
                      .OrderBy(x => x.EmpName)
                      .ToList(),
                    "EmpId", "EmpName", UserId);

                ViewBag.States = new SelectList(
                    db.Tbl_Master_State
                      .Where(s => s.IsActive)
                      .OrderBy(s => s.StateName)
                      .ToList(),
                    "StateId_Pk", "StateName", StateId);

                ViewBag.TenderStatus = new SelectList(
                    SharedDropDown.GetDropDownBankStatus(),
                    "Value", "Text", TenderType);

                ViewBag.TenderList = db.Tbl_PotentialTenderReview
                    .Select(x => x.TenderId)
                    .Distinct()
                    .OrderBy(x => x)
                    .Select(x => new SelectListItem
                    {
                        Text = x,
                        Value = x,
                        Selected = (x == TenderId)
                    }).ToList();

                // for search

                var list = db.Database.SqlQuery<PotentialTenderSearchModel>(
                    "EXEC sp_SearchPotentialTender @UserId,@TenderId,@TenderType,@StateId",

                    new SqlParameter("@UserId", (object)UserId ?? DBNull.Value),
                    new SqlParameter("@TenderId", string.IsNullOrEmpty(TenderId) ? (object)DBNull.Value : TenderId),
                    new SqlParameter("@TenderType", (object)TenderType ?? DBNull.Value),
                    new SqlParameter("@StateId", (object)StateId ?? DBNull.Value)

                ).ToList();

                model.PotentialTenderList = list.Select(x => new PotentialTenderListViewModel
                {
                    TenderReviewPId_PK = x.TenderReviewPId_PK,
                    ReviewDate = x.ReviewDate,
                    Name = x.EmpName,
                    StateName = x.StateName,
                    Portal = x.Portal,
                    TenderId = x.TenderId,
                    PublishingDate = x.PublishingDate,
                    PreBidDate = x.PreBidDate,
                    ClosingDateTime = x.ClosingDateTime,
                    OpeningDateTime = x.OpeningDateTime
                }).ToList();

                return View(model);
            }
        }

        [HttpPost]
        public ActionResult PotentialTender(HRModel.Tbl_PotentialTenderReview obj)
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values
                             .SelectMany(v => v.Errors)
                             .Select(e => e.ErrorMessage)
                             .ToList();

                TempData["Msg"] = "ModelState Invalid: " + string.Join(", ", errors);
                return RedirectToAction("PotentialTender");
            }

            using (var db = new HRDataEntities())
            {
                var status = db.Tbl_Master_TenderStatus
                               .Where(s => s.IsActive)
                               .Select(s => s.TenderReviewStatusId_Pk)
                               .FirstOrDefault();

                var entity = new DataBase.Tbl_PotentialTenderReview
                {
                    ReviewDate = obj.ReviewDate,
                    PublishingDate = obj.PublishingDate.Value,
                    PreBidDate = obj.PrebidDate,
                    ClosingDateTime = obj.ClosingDate.Value,
                    OpeningDateTime = obj.OpeningDate.Value,

                    UserId_fk = Convert.ToInt32(Session["UserID"]),
                    StateId_fk = Convert.ToInt32(obj.State),
                    Portal = obj.Portal,
                    TenderId = obj.TenderId,

                    UpdateBy_fk = Convert.ToInt32(Session["UserID"]),
                    UpdateOn = DateTime.Now,
                    IPAddress = Request.UserHostAddress,
                    ReviewUserId_fk = Convert.ToInt32(Session["UserID"]),
                    StatusId_fk = status > 0 ? (int?)status : null,
                    IsDoc = "No"
                };

                db.Tbl_PotentialTenderReview.Add(entity);
                db.SaveChanges();
            }

            TempData["Msg"] = "Data Saved Successfully";
            return RedirectToAction("PotentialTender");
        }
     
        [HttpGet]
        public JsonResult CheckTenderIdExists(string tenderId)
       {
            using (var db = new HRDataEntities())
            {
                bool exists = db.Tbl_PotentialTenderReview
                                .Any(x => x.TenderId == tenderId);

                return Json(new { exists = exists }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpGet]
        public JsonResult GetPortalsByState(int stateId)
        {
            using (var db = new HRDataEntities())
            {
                var portals = db.Tbl_Master_TenderPortal
                    .Where(p => p.StateId_fk == stateId && p.IsActive == true)
                    .Select(p => new
                    {
                        p.TenderPortalId_PK,
                        p.Portal
                    })
                    .ToList();

                return Json(portals, JsonRequestBehavior.AllowGet);
            }
        }
        #endregion

        #region Review Potential Tender Page

        public ActionResult Review_Potential_Tender( int? TenderReviewPId_PK, int? ReviewStatusId_fk, int? TenderType)
        {
            if (Session["UserID"] == null)
                return RedirectToAction("Index", "Home");
            int userID = Convert.ToInt32(Session["UserID"]);
            if (userID > 0)
            {
                var daat = db.tbl_UserDetail.FirstOrDefault(x => x.EmpId == userID);
                if (daat != null)
                    Session["UserName"] = daat.EmpName;
            }

            var today = DateTime.Now.Date;

            //  BASE QUERY
            var tenderQuery =
                from t in db.Tbl_PotentialTenderReview
                join s in db.Tbl_Master_State on t.StateId_fk equals s.StateId_Pk into sj
                from s in sj.DefaultIfEmpty()
                join st in db.Tbl_Master_TenderStatus on t.StatusId_fk equals st.TenderReviewStatusId_Pk into stj
                from st in stj.DefaultIfEmpty()
                join u in db.tbl_UserDetail on t.ReviewUserId_fk equals u.EmpId into uj
                from u in uj.DefaultIfEmpty()
                select new PotentialTenderViewModel
                {
                    TenderReviewPId_PK = t.TenderReviewPId_PK,
                    ReviewDate = t.ReviewDate,
                    PublishingDate = t.PublishingDate,
                    PreBidDate = t.PreBidDate,
                    OpeningDate = t.OpeningDateTime,
                    TenderId = t.TenderId,
                    StateName = s != null ? s.StateName : "",
                    Portal = t.Portal,
                    ClosingDateTime = t.ClosingDateTime,
                    StatusId_fk = t.StatusId_fk,
                    StatusName = st != null ? st.Status : "",
                    ReviewUserId_fk = t.ReviewUserId_fk,
                    ReviewerName = u != null
                        ? ((string.IsNullOrEmpty(u.EmpCode) ? "" : u.EmpCode + " - ") + u.EmpName)
                        : ""
                };

            //  Tender filter
            if (TenderReviewPId_PK.HasValue)
                tenderQuery = tenderQuery.Where(x => x.TenderReviewPId_PK == TenderReviewPId_PK.Value);

            // Review Status filter (DB)
            if (ReviewStatusId_fk.HasValue)
                tenderQuery = tenderQuery.Where(x => x.StatusId_fk == ReviewStatusId_fk.Value);
            // Active / Close filter
            if (TenderType.HasValue)
            {
                if (TenderType.Value == 1) // Active
                {
                    tenderQuery = tenderQuery.Where(x =>
                        x.ClosingDateTime >= today &&
                        x.StatusId_fk != 2 &&
                        x.StatusId_fk != 8
                    );
                }
                else if (TenderType.Value == 0) // Close
                {
                    tenderQuery = tenderQuery.Where(x =>
                        x.ClosingDateTime < today ||
                        x.StatusId_fk == 2 ||
                        x.StatusId_fk == 8
                    );
                }
            }
            else if (!ReviewStatusId_fk.HasValue)   // ✅ FIX HERE
            {
                // Default → Active ONLY when no review status selected
                tenderQuery = tenderQuery.Where(x =>
                    x.ClosingDateTime >= today &&
                    x.StatusId_fk != 2 &&
                    x.StatusId_fk != 8
                );
            }

            //// Active / Close filter
            //if (TenderType.HasValue)
            //{
            //    if (TenderType.Value == 1) // Active
            //    {
            //        tenderQuery = tenderQuery.Where(x =>
            //            x.ClosingDateTime >= today &&
            //            x.StatusId_fk != 2 &&
            //            x.StatusId_fk != 8
            //        );
            //    }
            //    else if (TenderType.Value == 0) // Close
            //    {
            //        tenderQuery = tenderQuery.Where(x =>
            //            x.ClosingDateTime < today ||
            //            x.StatusId_fk == 2 ||
            //            x.StatusId_fk == 8
            //        );
            //    }
            //}
            //else
            //{
            //    // Default → Active
            //    tenderQuery = tenderQuery.Where(x =>
            //        x.ClosingDateTime >= today &&
            //        x.StatusId_fk != 2 &&
            //        x.StatusId_fk != 8
            //    );
            //}

            //  Dropdowns for Status list
            ViewBag.StatusList = new SelectList(
                db.Tbl_Master_TenderStatus.Where(x => x.IsActive),
                "TenderReviewStatusId_Pk",
                "Status",
                ReviewStatusId_fk
            );
            //  Dropdowns for Tender list
            ViewBag.TenderStatus = new SelectList(
                SharedDropDown.GetDropDownBankStatus(),
                "Value",
                "Text",
                TenderType
            );

            ViewBag.UserList = new SelectList(
                db.tbl_UserDetail.Where(u => u.InJob == 1)
                .Select(u => new
                {
                    EmpId = u.EmpId,
                    EmpName = string.IsNullOrEmpty(u.EmpCode)
                                ? u.EmpName
                                : u.EmpCode + " - " + u.EmpName
                }),
                "EmpId",
                "EmpName"
            );

            var model = new ReviewPotentialTenderPageViewModel
            {
                TenderList = tenderQuery.OrderByDescending(x => x.ClosingDateTime).ToList(),
                UserId_fk = userID
            };

            return View(model);
        }


        [HttpPost]
        public ActionResult Review_Potential_Tender( int TenderReviewPId_PK,  int? ReviewUserId_fk, int StatusId_fk)
        {
            if (Session["UserID"] == null)
                return RedirectToAction("Index", "Home");

            var tender = db.Tbl_PotentialTenderReview
                           .FirstOrDefault(x => x.TenderReviewPId_PK == TenderReviewPId_PK);

            if (tender != null)
            {
                tender.ReviewUserId_fk = ReviewUserId_fk;
                tender.StatusId_fk = StatusId_fk;
                tender.UpdateOn = DateTime.Now;
                tender.UpdateBy_fk = Convert.ToInt32(Session["UserID"]);
                tender.IPAddress = Request.UserHostAddress;

                db.SaveChanges();
                TempData["Msg"] = "Tender updated successfully";
            }

            return RedirectToAction("Review_Potential_Tender");
        }


        #endregion

        #region Tender review Page
        public ActionResult Tender_Review()
        {
            if (Session["UserID"] == null)
            {
                return RedirectToAction("Index", "Home");
            }

            int userID = Convert.ToInt32(Session["UserID"]);
            if (userID > 0)
            {
                var daat = db.tbl_UserDetail.Where(x => x.EmpId == userID).FirstOrDefault();
                if (daat != null)
                {
                    Session["UserNAme"] = daat.EmpName;
                }
            }
            //Dropdown
            ViewBag.StateList = db.Tbl_Master_State.Where(s => s.IsActive).ToList();

            ViewBag.PortalList = db.Tbl_Master_TenderPortal
                              .Where(p => p.IsActive == true)
                              .Select(p => new { p.TenderPortalId_PK, p.Portal })
                              .ToList();

     
            var tableData = (from tr in db.Tbl_TenderReview
                             join u in db.tbl_UserDetail on tr.UserId_fk equals u.EmpId
                             join s in db.Tbl_Master_State on tr.StateId_fk equals s.StateId_Pk
                             orderby tr.ReviewDate descending
                             select new TenderReviewViewModel
                             {
                                 ReviewDate = tr.ReviewDate,
                                 UserName = u.EmpName,
                                 StateName = s.StateName,
                                 Portal = tr.Portal,
                                 TenderIdFrom = tr.TenderId_From,
                                 TenderIdTo = tr.TenderId_To
                             }).ToList();

            var model = new TenderPageViewModel
            {
                TenderList = tableData
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Tender_Review(TenderPageViewModel model)
        {
            if (Session["UserID"] == null)
            {
                return RedirectToAction("Index", "Home");
            }
            if (model.ReviewDate > DateTime.Today)
                ModelState.AddModelError("ReviewDate", "Future date not allowed.");


            if (ModelState.IsValid)
            {
                var entity = new Tbl_TenderReview
                {
                    ReviewDate = (DateTime)model.ReviewDate,
                    UserId_fk = Convert.ToInt32(Session["UserID"]),
                    StateId_fk = model.StateId_fk,
                    Portal = model.Portal,
                    TenderId_From = model.TenderId_From,
                    TenderId_To = model.TenderId_To,
                    UpdateBy_fk = Convert.ToInt32(Session["UserID"]),
                    UpdateOn = DateTime.Now,
                    IPAddress = Request.UserHostAddress
                };

                db.Tbl_TenderReview.Add(entity);
                db.SaveChanges();
                TempData["Message"] = "Tender Review added successfully!";
                return RedirectToAction("Tender_Review");
            }

            return RedirectToAction("Tender_Review", "Tender");
        }
        #endregion

        #region Tender File Upload
        [HttpGet]

        public ActionResult UploadTenderDocs(int? TenderType,int? UserId)
        {
            if (Session["UserID"] == null)
            {
                return RedirectToAction("Index", "Home");
            }

            LoadTenderDropdown();

            ViewBag.StatusList = new SelectList( db.Tbl_Master_TenderStatus.ToList(), "TenderReviewStatusId_Pk",  "Status"  );
            ViewBag.TenderStatus = new SelectList( SharedDropDown.GetDropDownBankStatus(), "Value", "Text", TenderType);

            ViewBag.EmpId = new SelectList(db.tbl_UserDetail.Where(x => x.InJob == 1).OrderBy(x => x.EmpName).ToList(), "EmpId", "EmpName", UserId);

            ViewBag.TenderUploadStatus = new SelectList(SharedDropDown.GetDropDownUploadStatus(),  "Value", "Text");

            var model =
                (from t in db.Tbl_PotentialTenderReview
                 join s in db.Tbl_Master_State on t.StateId_fk equals s.StateId_Pk into stJoin
                 from s in stJoin.DefaultIfEmpty()

                     //  Get Count of documents
                 let docCount = db.Tbl_PotentialTenderReviewDocs
                        .Count(d => d.TenderReviewPId_FK == t.TenderReviewPId_PK)

                 select new PotentialTenderDocModel
                 {
                     TenderReviewPId_PK = t.TenderReviewPId_PK,

                     TenderId = t.TenderId,
                     Portal = t.Portal,
                     StateName = s != null ? s.StateName : "",

                     PublishingDate = t.PublishingDate,
                     PreBidDate = t.PreBidDate,
                     OpeningDate = t.OpeningDateTime,
                     ClosingDateTime = t.ClosingDateTime,

                     //  Instead of DocumentName → show count
                     DocumentCount = docCount,
                     Status = t.StatusId_fk == 1 ? "Active" : "InActive",
                     DocStatus = docCount > 0 ? "Upload" : "Not Upload"
                 }).ToList();

            return View(model);
        }
        [HttpPost]
        public JsonResult SearchTenderDocsAdvance(int? UserId, string TenderId, int? TenderType, string DocStatus)
        {
            try
            {
                var list = db.Database.SqlQuery<PotentialTenderDocModel>(
                    "EXEC sp_SearchTenderUploadDocs @UserId,@TenderId,@TenderType,@DocStatus",
                    new SqlParameter("@UserId", (object)UserId ?? DBNull.Value),
                    new SqlParameter("@TenderId", string.IsNullOrEmpty(TenderId) ? (object)DBNull.Value : TenderId),
                    new SqlParameter("@TenderType", (object)TenderType ?? DBNull.Value),
                    new SqlParameter("@DocStatus", string.IsNullOrEmpty(DocStatus) ? (object)DBNull.Value : DocStatus)
                ).ToList();

                return Json(list, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { error = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }


        [HttpPost]
        public ActionResult UploadTenderDocsMultiple(IEnumerable<HttpPostedFileBase> DocumentFiles, int TenderReviewPId_FK)
        {
            try
            {
                if (DocumentFiles == null || !DocumentFiles.Any())
                    return Json(new { success = false, message = "Please select at least one file!" });

                var tender = db.Tbl_PotentialTenderReview
                               .FirstOrDefault(x => x.TenderReviewPId_PK == TenderReviewPId_FK);

                if (tender == null)
                    return Json(new { success = false, message = "Invalid Tender!" });

                string[] allowedExt = { ".pdf", ".jpg", ".jpeg", ".png", ".zip", ".rar" };

                string folder = Server.MapPath("~/TenderDocs/");
                if (!Directory.Exists(folder))
                    Directory.CreateDirectory(folder);

                foreach (var file in DocumentFiles)
                {
                    if (file != null && file.ContentLength > 0)
                    {
                        string ext = Path.GetExtension(file.FileName).ToLower();
                        if (!allowedExt.Contains(ext))
                            return Json(new { success = false, message = "Invalid file type!" });

                        // ONLY Actual File Name (exact same name user uploaded)
                        string actualFileName = Path.GetFileName(file.FileName);

                        string fullPath = Path.Combine(folder, actualFileName);

                        // If same file name already exists → delete or overwrite
                        if (System.IO.File.Exists(fullPath))
                            System.IO.File.Delete(fullPath);

                        // Save file with original name
                        file.SaveAs(fullPath);

                        //  Save ONLY actual file name in DB
                        db.Tbl_PotentialTenderReviewDocs.Add(new Tbl_PotentialTenderReviewDocs
                        {
                            TenderReviewPId_FK = tender.TenderReviewPId_PK,
                            DocumentName = actualFileName,
                            UpdateOn = DateTime.Now,
                            UpdateBy_fk = Convert.ToInt32(Session["UserID"] ?? 0),
                            IPAddress = Request.UserHostAddress
                        });
                    }
                }

                tender.IsDoc = "Yes";
                tender.UpdateOn = DateTime.Now;
                db.SaveChanges();

                return Json(new { success = true, message = "Documents uploaded successfully!" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpPost]
        public ActionResult UpdateTenderDoc(PotentialTenderDocModel model)
        {
            try
            {
                var doc = db.Tbl_PotentialTenderReviewDocs
                            .FirstOrDefault(x => x.TenderReviewPDocId_PK == model.TenderReviewDocId_PK);

                if (doc == null)
                    return Json(new { success = false, message = "Document not found!" });

                // If new file uploaded
                if (model.DocumentFile != null && model.DocumentFile.ContentLength > 0)
                {
                    string folderPath = Server.MapPath("~/TenderDocs/");
                    if (!Directory.Exists(folderPath))
                        Directory.CreateDirectory(folderPath);

                    string ext = Path.GetExtension(model.DocumentFile.FileName);
                    string fileName = "Tender_" + DateTime.Now.Ticks + ext;
                    string safeName = Path.GetFileName(fileName);
                    string fullPath = Path.Combine(folderPath, safeName);

                    model.DocumentFile.SaveAs(fullPath);
                    doc.DocumentName = safeName;
                }

                doc.UpdateOn = DateTime.Now;
                doc.UpdateBy_fk = Convert.ToInt32(Session["UserID"] ?? 0);

                db.SaveChanges();

                return Json(new { success = true, message = "Document updated successfully!" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }
     

        // Helper method to check if a date is valid (not min value and reasonable)
        private bool IsValidDate(DateTime date)
        {
            return date != DateTime.MinValue && date.Year > 1900;
        }

        [HttpGet]
        public ActionResult GetTenderDocById(int id)
        {
            var doc = (from d in db.Tbl_PotentialTenderReviewDocs
                       join t in db.Tbl_PotentialTenderReview
                       on d.TenderReviewPId_FK equals t.TenderReviewPId_PK
                       where d.TenderReviewPDocId_PK == id
                       select new PotentialTenderDocModel
                       {
                           TenderReviewDocId_PK = d.TenderReviewPDocId_PK,
                           TenderId = t.TenderId,
                           DocumentName = d.DocumentName,
                           //Status = d.Status,
                           //DocStatus = d.DocStatus
                       }).FirstOrDefault();

            if (doc == null)
                return Json(new { success = false, message = "Document not found!" }, JsonRequestBehavior.AllowGet);

            return Json(new { success = true, data = doc }, JsonRequestBehavior.AllowGet);
        }

        public ActionResult ViewTenderDoc(string fileName)
        {
            if (string.IsNullOrEmpty(fileName))
                return HttpNotFound();

            string path = Server.MapPath("~/TenderDocs/" + fileName);

            if (!System.IO.File.Exists(path))
                return HttpNotFound();

            string mimeType = MimeMapping.GetMimeMapping(path);

            Response.AppendHeader("Content-Disposition", "inline; filename=" + fileName);
            return File(path, mimeType);
        }
        public ActionResult PreviewTenderDoc(string fileName)
        {
            if (string.IsNullOrEmpty(fileName))
                return HttpNotFound();

            string path = Server.MapPath("~/TenderDocs/" + fileName);

            if (!System.IO.File.Exists(path))
                return HttpNotFound();

            Response.AppendHeader("Content-Disposition", "inline; filename=" + fileName);
            return File(path, "application/pdf");
        }



        private void LoadTenderDropdown()
        {
            ViewBag.TenderList = db.Tbl_PotentialTenderReview
                .OrderByDescending(x => x.TenderReviewPId_PK)
                .Select(x => new SelectListItem
                {
                    Value = x.TenderId,
                    Text = x.TenderId
                }).ToList();
        }
        [HttpGet]
        public ActionResult GetAllDocsByTender(int tenderId)
        {
            var docs = db.Tbl_PotentialTenderReviewDocs
                         .Where(x => x.TenderReviewPId_FK == tenderId)
                         .Select(x => new {
                             x.DocumentName
                         }).ToList();

            return Json(new { success = true, list = docs }, JsonRequestBehavior.AllowGet);
        }

        #endregion
    }

}

