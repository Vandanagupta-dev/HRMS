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
using static System.Web.Razor.Parser.SyntaxConstants;

namespace HR.CalibreWebSol.Controllers
{

    [SessionTimeout]
    public class InvestmentController : ApplicationController<UserDetail_Entity, Role>
    {
        // GET: Attendance
        IFormatProvider culture = new CultureInfo("en-GB", true);
        HRDataEntities db = new HRDataEntities();
        // GET: Leave
        #region Asset Management Company Master Table

        public ActionResult AssetManagementComapany(string search = "")
        {
            if (Session["UserID"] == null)
                return RedirectToAction("Index", "Home");

            var model = new AssetMgmtCompanyViewModel();

            using (var db = new HRDataEntities())
            {
                model.CompanyList = db.Database
                    .SqlQuery<AssetMgmtCompanyViewModel>(
                        "EXEC SP_GetAssetManagementCompany @Search",
                        new SqlParameter("@Search", string.IsNullOrEmpty(search) ? (object)DBNull.Value : search)
                    ).ToList();
            }

            return View(model);
        }

        [HttpPost]
        public ActionResult AssetManagementComapany(AssetMgmtCompanyViewModel model)
        {
            if (Session["UserID"] == null)
                return RedirectToAction("Index", "Home");

            if (!ModelState.IsValid)
                return RedirectToAction("AssetManagementComapany");

            using (var db = new HRDataEntities())
            {
                db.Database.ExecuteSqlCommand(
       "EXEC SP_SaveAssetManagementCompany @Id,@Name,@Address,@Email1,@Email2,@Phone,@Mobile,@Comment,@User,@IP",

       new SqlParameter("@Id", model.AssetMgmtCompId_Pk ?? 0),
       new SqlParameter("@Name", model.AssetMgmtCompName),
       new SqlParameter("@Address", model.AssetMgmtCompAdd),

       new SqlParameter("@Email1",
           string.IsNullOrWhiteSpace(model.AssetMgmtCompEmailId1) ? (object)DBNull.Value : model.AssetMgmtCompEmailId1),

       new SqlParameter("@Email2",
           string.IsNullOrWhiteSpace(model.AssetMgmtCompEmailId2) ? (object)DBNull.Value : model.AssetMgmtCompEmailId2),

       new SqlParameter("@Phone",
           string.IsNullOrWhiteSpace(model.AssetMgmtCompContact) ? (object)DBNull.Value : model.AssetMgmtCompContact),

       new SqlParameter("@Mobile",
           string.IsNullOrWhiteSpace(model.AssetMgmtCompContactMobile) ? (object)DBNull.Value : model.AssetMgmtCompContactMobile),

       new SqlParameter("@Comment",
           string.IsNullOrWhiteSpace(model.Comment) ? (object)DBNull.Value : model.Comment),

       new SqlParameter("@User", Convert.ToInt32(Session["UserID"])),
       new SqlParameter("@IP", HttpContext.Request.UserHostAddress)
   );
            }

            TempData["Msg"] = "Data saved successfully";
            return RedirectToAction("AssetManagementComapany");
        }

        #endregion

        #region Company Issued Security List
        public ActionResult CompanySecurityList(string searchTerm = "", string securityType = "", string trendingSymbol = "")
        {
            if (Session["UserID"] == null)
                return RedirectToAction("Index", "Home");

            var data = db.Tbl_Invest_CompSecurityData
                .Where(x =>
                    (string.IsNullOrEmpty(searchTerm) ||
                     x.CompanyName.Contains(searchTerm) ||
                     x.TradingSymbol_BSE.Contains(searchTerm) ||
                     x.TradingSymbol_NSE.Contains(searchTerm) ||
                     x.TradingSymbol_FO.Contains(searchTerm)) &&
                    (string.IsNullOrEmpty(securityType) || x.SecurityType.Contains(securityType)) &&

                    (string.IsNullOrEmpty(trendingSymbol) ||
                    x.TradingSymbol_BSE.Contains(trendingSymbol) ||
                    x.TradingSymbol_NSE.Contains(trendingSymbol) ||
                    x.TradingSymbol_FO.Contains(trendingSymbol)))
                    .OrderBy(x => x.CompanyName)
                    .Select(x => new CompSecurityDataViewModel
                    {
                        CompSecData_Pk = x.CompSecData_Pk,
                        CompanyName = x.CompanyName,
                        TradingSymbol_BSE = x.TradingSymbol_BSE,
                        TradingSymbol_NSE = x.TradingSymbol_NSE,
                        TradingSymbol_FO = x.TradingSymbol_FO,
                        SecurityType = x.SecurityType,
                        Script_Code = x.Script_Code,
                        ISIN = x.ISIN,
                        UpdateBy = x.UpdateBy,
                        UpdateOn = x.UpdateOn,
                        IPAddress = x.IPAddress
                    }).ToList();

            var model = new CompSecurityDataViewModel
            {
                CompanyList = data
            };

            ViewBag.SecurityTypeList = db.Tbl_Invest_SecurityType
            .Select(x => new SelectListItem
            {
                Text = x.SecurityTypeFull,
                Value = x.SecurityTypeFull,
                Selected = (x.SecurityTypeFull == securityType)
            })
            .ToList();

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CompanySecurityList(CompSecurityDataViewModel model)
        {
            if (Session["UserID"] == null)
                return RedirectToAction("Index", "Home");

            if (!ModelState.IsValid)
                return View(model);

            int userId = Convert.ToInt32(Session["UserID"]);
            string ip = Request.UserHostAddress;

            // Maintain History before Update
            if (model.CompSecData_Pk > 0)
            {
                var oldRecord = db.Tbl_Invest_CompSecurityData.Find(model.CompSecData_Pk);
                if (oldRecord != null)
                {
                    db.Tbl_Invest_CompSecurityData_History.Add(new Tbl_Invest_CompSecurityData_History
                    {
                        CompSecData_Fk = oldRecord.CompSecData_Pk,
                        CompanyName = oldRecord.CompanyName,
                        TradingSymbol_BSE = oldRecord.TradingSymbol_BSE,
                        TradingSymbol_NSE = oldRecord.TradingSymbol_NSE,
                        TradingSymbol_FO = oldRecord.TradingSymbol_FO,
                        SecurityType = oldRecord.SecurityType,
                        Script_Code = oldRecord.Script_Code,
                        ISIN = oldRecord.ISIN,
                        UpdateBy = oldRecord.UpdateBy,
                        UpdateOn = oldRecord.UpdateOn,
                        IPAddress = oldRecord.IPAddress
                    });
                }

            }

            // Insert or Update

            Tbl_Invest_CompSecurityData entity;
            if (model.CompSecData_Pk == 0)
            {
                entity = new Tbl_Invest_CompSecurityData();
                db.Tbl_Invest_CompSecurityData.Add(entity);

            }
            else
            {
                entity = db.Tbl_Invest_CompSecurityData.Find(model.CompSecData_Pk);
            }

            entity.CompanyName = model.CompanyName;
            entity.TradingSymbol_BSE = model.TradingSymbol_BSE ?? "";
            entity.TradingSymbol_NSE = model.TradingSymbol_NSE ?? "";
            entity.TradingSymbol_FO = model.TradingSymbol_FO ?? "";
            entity.SecurityType = model.SecurityType ?? "";
            entity.Script_Code = model.Script_Code ?? "";
            entity.ISIN = model.ISIN ?? "";
            entity.UpdateBy = userId;
            entity.UpdateOn = DateTime.Now;
            entity.IPAddress = ip;

            db.SaveChanges();


            TempData["Msg"] = model.CompSecData_Pk == 0 ?
                CommonMessage.Save : CommonMessage.Update;
            //TempData["Msg"] = CommonMessage.Save;
            return RedirectToAction("CompanySecurityList");
        }
        #endregion

        #region Investment Transaction Data
        public ActionResult InvestTransactionData(int? editId = null)
        {
            var spData = db.sp_GetInvestTransactions().ToList();

            var data = spData.Select(x => new InvestTransactionViewModel
            {
                TransactionId_Pk = x.TransactionId_Pk,
                AssetMgmtCompId_fk = x.AssetMgmtCompId_fk,
                AcctClientId_fk = x.AcctClientId_fk,
                Company = x.CompanyName,
                CompanyName = x.Company ?? "N/A",
                SecurityType = x.SecurityType ?? "",
                Exchange = x.Exchange ?? "",
                TradeDate = x.TradeDate,
                TradeType = x.TradeType ?? "",
                ExpiryDate = x.ExpiryDate,
                StrikePrice = x.StrikePrice,
                OptionType = x.OptionType ?? "",
                TradeQty = x.TradeQty,
                Price = x.Price,
                TotalValue = x.TotalValue,
                OrderNo = x.OrderNo ?? "",
                TradeTime = x.TradeTime,
                TradeNo = x.TradeNo ?? "",
                Brokerage = x.Brokerage,
                TransactionCharges = x.TransactionCharges,
                GST = x.GST,
                StampDuty = x.StampDuty,
                IPFTCharges = x.IPFTCharges,
                STT = x.STT,
                SebiCharges = x.SebiCharges,
                UpdateBy = x.UpdateBy ?? "",
                UpdateOn = x.UpdateOn,
                IPAddress = x.IPAddress ?? "",
                AssetMgmtCompName = x.AssetMgmtCompany ?? "",
                AccountClientName = x.AccountClient ?? ""
            }).ToList();

            // If editing, pre-populate the form with the record to edit
            InvestTransactionViewModel model;
            if (editId.HasValue)
            {
                var editRecord = data.FirstOrDefault(x => x.TransactionId_Pk == editId.Value);
                model = editRecord ?? new InvestTransactionViewModel { TransactionList = data };
            }
            else
            {
                model = new InvestTransactionViewModel { TransactionList = data };
            }

            // Dropdown lists
            ViewBag.CompanyList = db.Tbl_Invest_CompSecurityData
                .OrderBy(x => x.CompanyName)
                .Select(x => new { x.CompSecData_Pk, x.CompanyName }).ToList();

            ViewBag.AssetMgmtCompList = db.Tbl_Invest_AssetMgmtComp
                .OrderBy(x => x.AssetMgmtCompName)
                .Select(x => new { x.AssetMgmtCompId_Pk, x.AssetMgmtCompName }).ToList();

            ViewBag.AccClintId = db.Tbl_Invest_Account_ClientId
                .OrderBy(x => x.Account_ClientId)
                .Select(x => new { x.AcctClientId_Pk, x.Account_ClientId }).ToList();

            return View(model);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult InvestTransactionData(InvestTransactionViewModel model)
        {
            if (!ModelState.IsValid)
            {
                PopulateDropdowns();
                TempData["Error"] = "Please correct the highlighted errors and try again.";
                return View(model);
            }

            try
            {
                string user = Session["UserID"]?.ToString() ?? "System";
                string ip = Request.UserHostAddress;

                Tbl_Invest_Transaction entity;

                if (model.TransactionId_Pk == 0)
                {
                    // ===== CREATE =====
                    entity = new Tbl_Invest_Transaction
                    {
                        TradeDate = model.TradeDate ?? DateTime.Today
                    };

                    db.Tbl_Invest_Transaction.Add(entity);
                }
                else
                {
                    // ===== UPDATE =====
                    entity = db.Tbl_Invest_Transaction.Find(model.TransactionId_Pk);
                    if (entity == null)
                    {
                        TempData["Error"] = "Transaction record not found. Please refresh and try again.";
                        return RedirectToAction("InvestTransactionData");
                    }
                }

                // ===== MAPPING =====
                entity.AssetMgmtCompId_fk = model.AssetMgmtCompId_fk;
                entity.AcctClientId_fk = model.AcctClientId_fk;
                entity.CompanyName = model.Company;
                entity.SecurityType = model.SecurityType;
                entity.Exchange = model.Exchange;
                entity.TradeDate = model.TradeDate;
                entity.TradeType = model.TradeType;
                entity.ExpiryDate = model.ExpiryDate;
                entity.StrikePrice = model.StrikePrice;
                entity.OptionType = string.IsNullOrWhiteSpace(model.OptionType) ? null : model.OptionType;
                entity.TradeQty = model.TradeQty;
                entity.Price = model.Price;
                entity.TotalValue = model.TotalValue;
                entity.OrderNo = model.OrderNo;
                entity.TradeTime = model.TradeTime;
                entity.TradeNo = model.TradeNo;
                entity.Brokerage = model.Brokerage;
                entity.TransactionCharges = model.TransactionCharges;
                entity.GST = model.GST;
                entity.StampDuty = model.StampDuty;
                entity.IPFTCharges = model.IPFTCharges;
                entity.STT = model.STT;
                entity.SebiCharges = model.SebiCharges;
                entity.UpdateBy = user;
                entity.UpdateOn = DateTime.Now;
                entity.IPAddress = ip;

                db.SaveChanges();

                TempData["Msg"] = model.TransactionId_Pk == 0
                    ? "Transaction saved successfully."
                    : "Transaction updated successfully.";
            }
            catch (System.Data.Entity.Validation.DbEntityValidationException ex)
            {
                // ===== ENTITY VALIDATION ERROR =====
                var errorMsg = string.Join("; ",
                    ex.EntityValidationErrors
                      .SelectMany(e => e.ValidationErrors)
                      .Select(e => e.PropertyName + ": " + e.ErrorMessage));

                TempData["Error"] = "Validation failed: " + errorMsg;

                System.Diagnostics.Debug.WriteLine("ENTITY VALIDATION ERROR: " + errorMsg);
            }
            catch (Exception ex)
            {
                // ===== GENERAL ERROR =====
                TempData["Error"] = "Something went wrong while saving the transaction. Please try again.";

                // Full log for developer
                System.Diagnostics.Debug.WriteLine("EXCEPTION MESSAGE: " + ex.Message);
                System.Diagnostics.Debug.WriteLine("STACK TRACE: " + ex.StackTrace);
                if (ex.InnerException != null)
                    System.Diagnostics.Debug.WriteLine("INNER EXCEPTION: " + ex.InnerException.Message);
            }

            return RedirectToAction("InvestTransactionData");
        }

        private void PopulateDropdowns()
        {
            ViewBag.CompanyList = db.Tbl_Invest_CompSecurityData
                .OrderBy(x => x.CompanyName)
                .Select(x => new { x.CompSecData_Pk, x.CompanyName }).ToList();

            ViewBag.AssetMgmtCompList = db.Tbl_Invest_AssetMgmtComp
                .OrderBy(x => x.AssetMgmtCompName)
                .Select(x => new { x.AssetMgmtCompId_Pk, x.AssetMgmtCompName }).ToList();

            ViewBag.AccClintId = db.Tbl_Invest_Account_ClientId
                .OrderBy(x => x.Account_ClientId)
                .Select(x => new { x.AcctClientId_Pk, x.Account_ClientId }).ToList();
        }
        #endregion

        #region Client Account Details
        public ActionResult ClientAccountDetail(
        string Account_ClientId,
        string FolioNo_AccountCode,
        int? AssetMgmtCompId
    )
        {
            ClientAccountDetailModel model = new ClientAccountDetailModel();

            using (var db = new HRDataEntities())
            {
                var compList = db.Tbl_Invest_AssetManagementCompany
                .Select(x => new
                {
                    x.AssetMgmtCompId_Pk,
                    x.CompanyName
                })
                .ToList();
                ViewBag.CompanyList = new SelectList(compList, "AssetMgmtCompId_Pk", "CompanyName");

                ViewBag.SubCompanyList = db.Tbl_Invest_AssetMgmtSubComp.ToList();

                var accountList = db.Database.SqlQuery<ClientAccountDetailModel>(
         "EXEC sp_GetClientAccountDetails @Account_ClientId, @FolioNo_AccountCode, @AssetMgmtCompId",
         new SqlParameter("@Account_ClientId", (object)Account_ClientId ?? DBNull.Value),
         new SqlParameter("@FolioNo_AccountCode", (object)FolioNo_AccountCode ?? DBNull.Value),
         new SqlParameter("@AssetMgmtCompId", (object)AssetMgmtCompId ?? DBNull.Value)
     ).ToList();

                model.AccountList = accountList;
                model.AssetMgmtCompId = AssetMgmtCompId;
                model.Account_ClientId = Account_ClientId;
                model.FolioNo_AccountCode = FolioNo_AccountCode;
            }
            return View(model);
        }

        [HttpPost]
        public ActionResult ClientAccountDetail(ClientAccountDetailModel obj)
        {
            using (var db = new HRDataEntities())
            {
                var exist = db.Tbl_Invest_Account_ClientId
                    .FirstOrDefault(x => x.AcctClientId_Pk == obj.AcctClientId_Pk);

                if (exist == null)
                {
                    // INSERT
                    Tbl_Invest_Account_ClientId invest = new Tbl_Invest_Account_ClientId
                    {
                        AssetMgmtCompId_fk = obj.AssetMgmtCompId,
                        AssetMgmtSubCompid_fk = obj.AssetMgmtSubCompid_fk,
                        Account_ClientId = obj.Account_ClientId,
                        AccountHolder = obj.AccountHolder,
                        FolioNo_AccountCode = obj.FolioNo_AccountCode,
                        Comment = obj.Comment,
                        UpdateBy = UserEntity.UserID,
                        UpdateOn = DateTime.Now,
                        IPAddress = Request.UserHostAddress
                    };

                    db.Tbl_Invest_Account_ClientId.Add(invest);
                    db.SaveChanges();

                    // **Insert history**
                    Tbl_Invest_Account_ClientId_History history = new Tbl_Invest_Account_ClientId_History
                    {
                        AcctClientId_Pk = invest.AcctClientId_Pk,
                        AssetMgmtCompId_fk = invest.AssetMgmtCompId_fk,
                        AssetMgmtSubCompid_fk = invest.AssetMgmtSubCompid_fk,
                        Account_ClientId = invest.Account_ClientId,
                        FolioNo_AccountCode = invest.FolioNo_AccountCode,
                        AccountHolder = invest.AccountHolder,
                        Comment = invest.Comment,
                        ActionType = "Add",
                        UpdateBy = UserEntity.UserID,
                        UpdateOn = DateTime.Now,
                        IPAddress = Request.UserHostAddress
                    };

                    db.Tbl_Invest_Account_ClientId_History.Add(history);
                    db.SaveChanges();

                    TempData["Msg"] = CommonMessage.Save;
                }
                else
                {
                    // UPDATE
                    exist.AssetMgmtCompId_fk = obj.AssetMgmtCompId;
                    exist.Account_ClientId = obj.Account_ClientId;
                    exist.FolioNo_AccountCode = obj.FolioNo_AccountCode;
                    exist.AssetMgmtSubCompid_fk = obj.AssetMgmtSubCompid_fk;
                    exist.Comment = obj.Comment;
                    exist.AccountHolder = obj.AccountHolder;
                    exist.UpdateBy = UserEntity.UserID;
                    exist.UpdateOn = DateTime.Now;
                    exist.IPAddress = Request.UserHostAddress;

                    db.SaveChanges();

                    // **Insert history**
                    Tbl_Invest_Account_ClientId_History history = new Tbl_Invest_Account_ClientId_History
                    {
                        AcctClientId_Pk = exist.AcctClientId_Pk,
                        AssetMgmtCompId_fk = exist.AssetMgmtCompId_fk,
                        AssetMgmtSubCompid_fk = exist.AssetMgmtSubCompid_fk,
                        Account_ClientId = exist.Account_ClientId,
                        FolioNo_AccountCode = exist.FolioNo_AccountCode,
                        AccountHolder = exist.AccountHolder,
                        Comment = exist.Comment,
                        ActionType = "Update",
                        UpdateBy = UserEntity.UserID,
                        UpdateOn = DateTime.Now,
                        IPAddress = Request.UserHostAddress
                    };

                    db.Tbl_Invest_Account_ClientId_History.Add(history);
                    db.SaveChanges();

                    TempData["Msg"] = CommonMessage.Update;
                }
            }

            return RedirectToAction("ClientAccountDetail", "Investment");
        }


        public JsonResult EditAccountDetail(int? id)
        {
            using (var db = new HRDataEntities())
            {
                var account = db.Tbl_Invest_Account_ClientId
                    .Where(x => x.AcctClientId_Pk == id)
                    .Select(x => new
                    {
                        x.AcctClientId_Pk,
                        x.AssetMgmtCompId_fk,
                        x.Account_ClientId,
                        x.FolioNo_AccountCode,
                        x.AccountHolder,
                        x.Comment,
                        x.AssetMgmtSubCompid_fk
                    })
                    .FirstOrDefault();

                if (account == null)
                {
                    return Json(new { success = false, message = "Record not found!" },
                                JsonRequestBehavior.AllowGet);
                }

                var compName = db.Tbl_Invest_AssetMgmtComp
                    .Where(m => m.AssetMgmtCompId_Pk == account.AssetMgmtCompId_fk)
                    .Select(m => m.AssetMgmtCompName)
                    .FirstOrDefault();

                return Json(new
                {
                    success = true,
                    data = new
                    {
                        account.AcctClientId_Pk,
                        account.Account_ClientId,
                        account.FolioNo_AccountCode,
                        account.AssetMgmtCompId_fk,
                        account.AssetMgmtSubCompid_fk,
                        account.AccountHolder,
                        account.Comment,
                        CompanyName = compName ?? ""
                    }
                }, JsonRequestBehavior.AllowGet);
            }
        }

        #endregion

        #region Invest Security type

        // GET
        public ActionResult InvestSecurityType(string SecurityType)
        {
            using (var db = new HRDataEntities())
            {
                var list = db.Tbl_Invest_SecurityType.AsQueryable();

                if (!string.IsNullOrWhiteSpace(SecurityType))
                {
                    SecurityType = SecurityType.Trim().ToLower();

                    list = list.Where(x =>
                        (x.SecurityTypeFull ?? "").ToLower().Contains(SecurityType) ||
                        (x.SecurityTypeShort ?? "").ToLower().Contains(SecurityType)
                    );
                }

                ViewBag.SecurityType = SecurityType;

                var model = list
                    .OrderByDescending(x => x.UpdatedOn)
                    .Select(x => new InvestSecurityTypeModel
                    {
                        InvestSecurityTypeId_Pk = x.InvestSecurityTypeId_Pk,
                        SecurityTypeFull = x.SecurityTypeFull,
                        SecurityTypeShort = x.SecurityTypeShort,
                        Description = x.Description
                    })
                    .ToList();

                return View(model);
            }
        }



        // POST (ADD / UPDATE)
        [HttpPost]
        public ActionResult InvestSecurityType(InvestSecurityTypeModel obj)
        {
            using (var db = new HRDataEntities())
            {
                var exist = db.Tbl_Invest_SecurityType
                    .FirstOrDefault(x => x.InvestSecurityTypeId_Pk == obj.InvestSecurityTypeId_Pk);

                if (exist == null)
                {
                    db.Tbl_Invest_SecurityType.Add(new Tbl_Invest_SecurityType
                    {
                        SecurityTypeFull = obj.SecurityTypeFull,
                        SecurityTypeShort = obj.SecurityTypeShort,
                        Description = obj.Description,
                        UpdatedBy = UserEntity.UserID,
                        UpdatedOn = DateTime.Now,
                        IpAddress = Request.UserHostAddress
                    });

                    TempData["Msg"] = CommonMessage.Save;
                }
                else
                {
                    exist.SecurityTypeFull = obj.SecurityTypeFull;
                    exist.SecurityTypeShort = obj.SecurityTypeShort;
                    exist.Description = obj.Description;
                    exist.UpdatedBy = UserEntity.UserID;
                    exist.UpdatedOn = DateTime.Now;
                    exist.IpAddress = Request.UserHostAddress;

                    TempData["Msg"] = CommonMessage.Update;
                }

                db.SaveChanges();
            }

            return RedirectToAction("InvestSecurityType");
        }

        // EDIT (AJAX)
        public JsonResult EditInvestSecurityType(int? id)
        {
            using (var db = new HRDataEntities())
            {
                var data = db.Tbl_Invest_SecurityType
                    .Where(x => x.InvestSecurityTypeId_Pk == id)
                    .Select(x => new
                    {
                        x.InvestSecurityTypeId_Pk,
                        x.SecurityTypeFull,
                        x.SecurityTypeShort,
                        x.Description
                    })
                    .FirstOrDefault();

                if (data == null)
                {
                    return Json(new { success = false, message = "Record not found!" },
                        JsonRequestBehavior.AllowGet);
                }

                return Json(new { success = true, data },
                    JsonRequestBehavior.AllowGet);
            }
        }

        #endregion

        #region Investment Type

        // GET
        public ActionResult InvestmentType(string InvestmentType)
        {
            using (var db = new HRDataEntities())
            {
                var list = db.Tbl_Invest_InvestType.AsQueryable();

                if (!string.IsNullOrWhiteSpace(InvestmentType))
                {
                    InvestmentType = InvestmentType.Trim().ToLower();

                    list = list.Where(x =>
                        (x.InvestType ?? "").ToLower().Contains(InvestmentType)
                    );
                }

                ViewBag.SecurityType = InvestmentType;

                var model = list
                    .OrderByDescending(x => x.UpdateOn)
                    .Select(x => new InvestmentTypeModel
                    {
                        InvestTypeId_Pk = x.InvestTypeId_Pk,
                        InvestmentType = x.InvestType,
                        Description = x.Description
                    })
                    .ToList();

                return View(model);
            }
        }



        // POST (ADD / UPDATE)
        [HttpPost]
        public ActionResult InvestmentType(InvestmentTypeModel obj)
        {
            using (var db = new HRDataEntities())
            {
                var exist = db.Tbl_Invest_InvestType
                    .FirstOrDefault(x => x.InvestTypeId_Pk == obj.InvestTypeId_Pk);

                if (exist == null)
                {
                    db.Tbl_Invest_InvestType.Add(new Tbl_Invest_InvestType
                    {
                        InvestType = obj.InvestmentType,
                        Description = obj.Description,
                        UpdateBy = UserEntity.UserID,
                        UpdateOn = DateTime.Now,
                        IpAddress = Request.UserHostAddress
                    });

                    TempData["Msg"] = CommonMessage.Save;
                }
                else
                {
                    exist.InvestType = obj.InvestmentType;

                    exist.Description = obj.Description;
                    exist.UpdateBy = UserEntity.UserID;
                    exist.UpdateOn = DateTime.Now;
                    exist.IpAddress = Request.UserHostAddress;

                    TempData["Msg"] = CommonMessage.Update;
                }

                db.SaveChanges();
            }

            return RedirectToAction("InvestmentType");
        }

        // EDIT (AJAX)
        public JsonResult EditInvestmentType(int? id)
        {
            using (var db = new HRDataEntities())
            {
                var data = db.Tbl_Invest_InvestType
                    .Where(x => x.InvestTypeId_Pk == id)
                    .Select(x => new
                    {
                        x.InvestTypeId_Pk,
                        InvestmentType = x.InvestType, 
                        x.Description
                    })
                    .FirstOrDefault();

                if (data == null)
                {
                    return Json(new { success = false, message = "Record not found!" },
                        JsonRequestBehavior.AllowGet);
                }

                return Json(new { success = true, data },
                    JsonRequestBehavior.AllowGet);
            }
        }
        #endregion

        #region Asset Management Sub Company

        public ActionResult AssetMgmtSubCompany(int? id)
		{
			var model = new AssetMgmtSubCompVM
			{
				Contacts = new List<AssetMgmtSubCompContactVM>(),
				ContactHistory = new List<AssetMgmtSubCompContactHistoryVM>()
			};

			using (var db = new HRDataEntities())
			{
				if (id > 0)
				{
					var comp = db.Tbl_Invest_AssetMgmtSubComp.FirstOrDefault(x => x.AssetMgmtSubCompid_Pk == id);
					if (comp != null)
					{
						model.AssetMgmtSubCompid_Pk = comp.AssetMgmtSubCompid_Pk;
						model.CompName = comp.CompName;
						model.CompAdd = comp.CompAdd;
						model.CompEmailId = comp.CompEmailId;

						model.Contacts = db.Tbl_Invest_AssetMgmtSubCompContact
							.Where(x => x.AssetMgmtSubCompid_fk == id && x.IsActive)
							.Select(x => new AssetMgmtSubCompContactVM
							{
								AssetMgmtSubCompContactid_Pk = x.AssetMgmtSubCompContactid_Pk,
								ContactPerson = x.ContactPerson,
								ContactDesignation = x.ContactDesignation,
								ContactMobile = x.ContactMobile
							}).ToList();

						model.ContactHistory = db.Tbl_Invest_AssetMgmtSubCompContact_History
							.Where(x => x.AssetMgmtSubCompid_fk == id)
							.OrderByDescending(x => x.UpdateOn)
							.Select(x => new AssetMgmtSubCompContactHistoryVM
							{
								CompName = x.CompName,
								CompAdd = x.CompAdd,
								CompEmailId = x.CompEmailId,
								ContactPerson = x.ContactPerson,
								ContactDesignation = x.ContactDesignation,
								ContactMobile = x.ContactMobile,
								ActionType = x.ActionType,
								UpdateOn = x.UpdateOn
							}).ToList();
					}
				}

				// List all companies
				model.SubCompanyList = db.Tbl_Invest_AssetMgmtSubComp
					.Select(c => new AssetMgmtSubCompVM
					{
						AssetMgmtSubCompid_Pk = c.AssetMgmtSubCompid_Pk,
						CompName = c.CompName,
						CompAdd = c.CompAdd,
						CompEmailId = c.CompEmailId
					}).ToList();
			}

			return View(model);
		}

		[HttpPost]
		public ActionResult AssetMgmtSubCompany(AssetMgmtSubCompVM model)
		{
			if (!ModelState.IsValid) return View(model);

			using (var db = new HRDataEntities())
			{
				var comp = model.AssetMgmtSubCompid_Pk > 0
					? db.Tbl_Invest_AssetMgmtSubComp.First(x => x.AssetMgmtSubCompid_Pk == model.AssetMgmtSubCompid_Pk)
					: new Tbl_Invest_AssetMgmtSubComp();

				comp.CompName = model.CompName;
				comp.CompAdd = model.CompAdd;
				comp.CompEmailId = model.CompEmailId;
				comp.UpdateBy = UserEntity.UserID;
				comp.UpdateOn = DateTime.Now;
				comp.IPAddress = Request.UserHostAddress;

				if (model.AssetMgmtSubCompid_Pk == 0) db.Tbl_Invest_AssetMgmtSubComp.Add(comp);
				db.SaveChanges();

				SaveContacts(db, comp, model.Contacts);
				db.SaveChanges();
			}

			TempData["Msg"] = "Saved Successfully";
			return RedirectToAction("AssetMgmtSubCompany");
		}

		[HttpPost]
		public ActionResult RemoveContact(int id)
		{
			using (var db = new HRDataEntities())
			{
				var contact = db.Tbl_Invest_AssetMgmtSubCompContact.FirstOrDefault(x => x.AssetMgmtSubCompContactid_Pk == id);
				if (contact == null) return Json(false);

				var comp = db.Tbl_Invest_AssetMgmtSubComp.First(x => x.AssetMgmtSubCompid_Pk == contact.AssetMgmtSubCompid_fk);

				db.Tbl_Invest_AssetMgmtSubCompContact_History.Add(new Tbl_Invest_AssetMgmtSubCompContact_History
				{
					AssetMgmtSubCompContactid_Pk = contact.AssetMgmtSubCompContactid_Pk,
					AssetMgmtSubCompid_fk = contact.AssetMgmtSubCompid_fk,
					CompName = comp.CompName,
					CompAdd = comp.CompAdd,
					CompEmailId = comp.CompEmailId,
					ContactPerson = contact.ContactPerson,
					ContactDesignation = contact.ContactDesignation,
					ContactMobile = contact.ContactMobile,
					ActionType = "REMOVED",
					UpdateBy = UserEntity.UserID,
					IPAddress = Request.UserHostAddress
				});

				contact.IsActive = false;
				contact.UpdateBy = UserEntity.UserID;
				contact.UpdateOn = DateTime.Now;
				contact.IPAddress = Request.UserHostAddress;

				db.SaveChanges();
			}

			return Json(true);
		}

		// Helper
		private void SaveContacts(HRDataEntities db, Tbl_Invest_AssetMgmtSubComp comp, List<AssetMgmtSubCompContactVM> contacts)
		{
			if (contacts == null) return;

			foreach (var c in contacts)
			{
				if (c.AssetMgmtSubCompContactid_Pk > 0)
				{
					var dbContact = db.Tbl_Invest_AssetMgmtSubCompContact.FirstOrDefault(x => x.AssetMgmtSubCompContactid_Pk == c.AssetMgmtSubCompContactid_Pk);
					if (dbContact == null) continue;

					AddHistory(db, comp, dbContact, "UPDATED");

					dbContact.ContactPerson = c.ContactPerson;
					dbContact.ContactDesignation = c.ContactDesignation;
					dbContact.ContactMobile = c.ContactMobile;
					dbContact.UpdateBy = UserEntity.UserID;
					dbContact.UpdateOn = DateTime.Now;
					dbContact.IPAddress = Request.UserHostAddress;
				}
				else
				{
					var newContact = new Tbl_Invest_AssetMgmtSubCompContact
					{
						AssetMgmtSubCompid_fk = comp.AssetMgmtSubCompid_Pk,
						ContactPerson = c.ContactPerson,
						ContactDesignation = c.ContactDesignation,
						ContactMobile = c.ContactMobile,
						IsActive = true,
						UpdateBy = UserEntity.UserID,
						UpdateOn = DateTime.Now,
						IPAddress = Request.UserHostAddress
					};

					db.Tbl_Invest_AssetMgmtSubCompContact.Add(newContact);
					db.SaveChanges();

					AddHistory(db, comp, newContact, "ADDED");
				}
			}
		}

		private void AddHistory(HRDataEntities db, Tbl_Invest_AssetMgmtSubComp comp, Tbl_Invest_AssetMgmtSubCompContact contact, string action)
		{
			db.Tbl_Invest_AssetMgmtSubCompContact_History.Add(new Tbl_Invest_AssetMgmtSubCompContact_History
			{
				AssetMgmtSubCompContactid_Pk = contact.AssetMgmtSubCompContactid_Pk,
				AssetMgmtSubCompid_fk = comp.AssetMgmtSubCompid_Pk,
				CompName = comp.CompName,
				CompAdd = comp.CompAdd,
				CompEmailId = comp.CompEmailId,
				ContactPerson = contact.ContactPerson,
				ContactDesignation = contact.ContactDesignation,
				ContactMobile = contact.ContactMobile,
				ActionType = action,
				UpdateBy = UserEntity.UserID,
				IPAddress = Request.UserHostAddress
			});
		}

		#endregion



	}

}

