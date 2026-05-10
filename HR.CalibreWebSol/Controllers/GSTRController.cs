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
using HRModel.GSTR;

namespace HR.CalibreWebSol.Controllers
{
    [SessionTimeout]
    public class GSTRController : ApplicationController<UserDetail_Entity, Role>
    {
        // GET: Admin
        IFormatProvider culture = new CultureInfo("en-GB", true);
        GSTRRepository GSTRRepository = new GSTRRepository();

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
        #region GSTRTypeMaster
        public ActionResult GSTRTypeMaster(GSTRTypeModel obj)
        {
            if (!PageNotAccess())
            {
                return RedirectToAction("PageNotFound", "Common");
            }
            obj = GSTRRepository.GetGSTRType(obj.GSTRTypeS);
            return View(obj);
        }
        [HttpPost]
        public ActionResult GSTRTypeMaster(GSTRTypeModel obj, string ab)
        {
            string result = GSTRRepository.CreateGSTRType(obj.GSTRType, UserEntity.UserID, OfficeEntity.IpAddress);
            TempData["Msg"] = result;
            return Redirect(Request.UrlReferrer.AbsoluteUri);
        }
        public ActionResult UpdateGSTRType(GSTRTypeModel obj)
        {
            string result = GSTRRepository.UpdateGSTRType(obj.GSTRTypeId, obj.GSTRType, UserEntity.UserID, OfficeEntity.IpAddress);
            TempData["Msg"] = result;
            return Redirect(Request.UrlReferrer.AbsoluteUri);
        }
        public JsonResult EditGSTRType(int GSTRTypeId)
        {
            var result = GSTRRepository.GetGSTRTypeById(GSTRTypeId);
            return Json(result, JsonRequestBehavior.AllowGet);
        }
        #endregion

        #region GSTR2 B2B Upload
        public ActionResult GSTRB2BUpload(GSTRUploadModel obj)
        {
            if (!PageNotAccess())
            {
                return RedirectToAction("PageNotFound", "Common");
            }
            if (obj.SearchMonth == 0)
                obj.SearchMonth = ((DateTime.Now.Month - 1) == 0 ? 12 : (DateTime.Now.Month - 1));
            if (obj.SearchFinYear == 0)
                obj.SearchFinYear = ((DateTime.Now.Month - 1) == 0 ? (DateTime.Now.Year - 1) : DateTime.Now.Year);

            if (obj.SearchGSTRTypeId == 0)
                obj.SearchGSTRTypeId = 1;
            ViewBag.SearchFinYear = new SelectList(SharedDropDown.GetGSTRYear().ToList(), "Value", "Text", obj.SearchFinYear);
            ViewBag.SearchMonth = new SelectList(SharedDropDown.GetFinancialMonth().ToList(), "Value", "Text", obj.SearchMonth);
            ViewBag.SearchGSTRTypeId = new SelectList(GSTRRepository.GetGSTRTypeMaster(), "GSTRTypeId", "GSTRType", obj.SearchGSTRTypeId);
            return View(obj);
        }
        [HttpPost]
        public ActionResult GSTRB2BUpload(GSTRUploadModel obj, string ab)
        {
            List<GSTRExcelEList> result_1 = new List<GSTRExcelEList>();
            result_1 = ((List<GSTRExcelEList>)Session["GSTRList"]).ToList();

            int CreateBy = Convert.ToInt32(UserEntity.UserID);
            string IPAddress = OfficeEntity.IpAddress;

            TempData["Msg"] = GSTRRepository.UploadGSTRDataB2B(obj, result_1, CreateBy, IPAddress);
            string CurrentURL = Request.UrlReferrer.AbsoluteUri;
            return Redirect(CurrentURL);
        }
        public ActionResult ReadExcelDocument_B2B(int FinYear, int Month)
        {
            try
            {
                string ErrorMsg = "";
                if (Month == 1 || Month == 2 || Month == 3)
                {
                    DateTime UploadDate = Convert.ToDateTime("01-" + Convert.ToString(Month) + "-" + Convert.ToString(FinYear + 1), culture);
                    DateTime CurrentDate = Convert.ToDateTime("01-" + Convert.ToString(DateTime.Now.Month) + "-" + Convert.ToString(DateTime.Now.Year), culture);
                    if (UploadDate > CurrentDate)
                        ErrorMsg = "Date not Allowed";
                }
                else
                {
                    DateTime UploadDate = Convert.ToDateTime("01-" + Convert.ToString(Month) + "-" + Convert.ToString(FinYear), culture);
                    DateTime CurrentDate = Convert.ToDateTime("01-" + Convert.ToString(DateTime.Now.Month) + "-" + Convert.ToString(DateTime.Now.Year), culture);
                    if (UploadDate > CurrentDate)
                        ErrorMsg = "Date not Allowed";
                }

                if (ErrorMsg == "")
                {
                    foreach (string files in Request.Files)
                    {
                        var file = Request.Files[0];
                        if (file.ContentLength > 0)
                        {
                            HttpPostedFileBase upload = Request.Files[files] as HttpPostedFileBase;
                            DataTable dt = new DataTable();
                            Stream stream = upload.InputStream;
                            string filefullpath = Path.GetFullPath(upload.FileName);
                            IExcelDataReader reader = null;
                            if (upload.FileName.EndsWith(".xls"))
                            {
                                reader = ExcelReaderFactory.CreateBinaryReader(stream);
                                reader.IsFirstRowAsColumnNames = true;
                                reader.Read();
                                DataSet result = reader.AsDataSet();
                                reader.Close();
                                dt = result.Tables[0];
                            }
                            else if (upload.FileName.EndsWith(".xlsx"))
                            {

                                reader = ExcelReaderFactory.CreateOpenXmlReader(stream);
                                reader.IsFirstRowAsColumnNames = true;

                                DataSet result = reader.AsDataSet();
                                reader.Close();
                                dt = result.Tables[0];
                            }
                            dt.Columns.Add("Invoice_Date_Str");
                            foreach (DataRow dr in dt.Rows)
                            {
                                dr["Invoice_Date_Str"] = string.Format("{0:dd/MM/yyyy}", dr[4]);
                            }
                            List<GSTRExcelEList> objbgstrList = new List<GSTRExcelEList>();
                            GSTRExcelEList objbgstr;
                            for (int x = 0; x <= dt.Rows.Count - 1; x++)
                            {
                                string GSTINofSupplier = dt.Rows[x][0].ToString().Trim();  // GSTIN of supplier 
                                if (GSTINofSupplier != "")
                                {
                                    string Trade_Legal_name_of_the_Supplier = dt.Rows[x][1].ToString().Trim();  // Trade/ Legal name of the Supplier    
                                    string Invoice_details_Invoice_number = dt.Rows[x][2].ToString().Trim();  // Invoice number  

                                    if (!Invoice_details_Invoice_number.ToLower().Contains("total"))
                                    {
                                        objbgstr = new GSTRExcelEList();

                                        objbgstr.GSTINofSupplier = GSTINofSupplier;
                                        objbgstr.Trade_Legal_name_of_the_Supplier = Trade_Legal_name_of_the_Supplier;
                                        objbgstr.Invoice_details_Invoice_number = Invoice_details_Invoice_number;
                                        objbgstr.Invoice_details_Invoice_type = dt.Rows[x][3].ToString().Trim();  // Invoice type    
                                        objbgstr.Invoice_details_Invoice_Date = Convert.ToDateTime(dt.Rows[x][4].ToString().Trim(), culture);  // Invoice Date
                                        objbgstr.Invoice_details_Invoice_Date_Str = dt.Rows[x][4].ToString().Trim();  // Invoice Date    
                                        objbgstr.Invoice_details_Invoice_Value = Convert.ToDecimal(dt.Rows[x][5].ToString().Trim());  // Invoice Value (â‚¹)	
                                        objbgstr.Place_of_supply = dt.Rows[x][6].ToString().Trim();  // Place of supply 
                                        objbgstr.Supply_Attract_Reverse_Charge = dt.Rows[x][7].ToString().Trim();  // Supply Attract Reverse Charge 
                                        objbgstr.Rate_Per = Convert.ToDecimal(dt.Rows[x][8].ToString().Trim());  // Rate (%)    
                                        objbgstr.Taxable_Value = Convert.ToDecimal(dt.Rows[x][9].ToString().Trim());  // Taxable Value(â‚¹)   
                                        objbgstr.Tax_Amount_Integrated_Tax = Convert.ToDecimal(dt.Rows[x][10].ToString().Trim());  // Integrated Tax(â‚¹) 
                                        objbgstr.Tax_Amount_Central_Tax = Convert.ToDecimal(dt.Rows[x][11].ToString().Trim());  // Central Tax(â‚¹) 
                                        objbgstr.Tax_Amount_State_UT_tax = Convert.ToDecimal(dt.Rows[x][12].ToString().Trim());  // State / UT tax(â‚¹)    
                                        objbgstr.Tax_Amount_Cess = Convert.ToDecimal(dt.Rows[x][13].ToString().Trim());  // Cess(â‚¹)   
                                        objbgstr.Counter_Party_Return_status = dt.Rows[x][14].ToString().Trim();  // Counter Party Return status

                                        objbgstr.ExistsInvoice_number = 0;

                                        objbgstrList.Add(objbgstr);
                                    }
                                }
                            }

                            var GSTRDataList = GSTRRepository.GetGSTRB2BDetails(FinYear);
                            for (int a = 0; a <= objbgstrList.Count - 1; a++)
                            {
                                string GSTINofSupplier = objbgstrList[a].GSTINofSupplier;
                                string Invoice_details_Invoice_number = objbgstrList[a].Invoice_details_Invoice_number;
                                var exists = GSTRDataList.Where(x => x.GSTINofSupplier == GSTINofSupplier && x.Invoice_details_Invoice_number == Invoice_details_Invoice_number).FirstOrDefault();
                                objbgstrList[a].ExistsInvoice_number = exists == null ? 0 : 1;
                            }
                            var DataList_1 = objbgstrList.Where(x => x.ExistsInvoice_number == 0);
                            Session["GSTRList"] = DataList_1.ToList();
                            var DataListNotExists = objbgstrList.Where(x => x.ExistsInvoice_number == 1);

                            return Json(new { SuccessMessage = "Success Load", ErrorMessage = "Success", DataList = DataList_1, DataList1 = DataListNotExists }, JsonRequestBehavior.AllowGet);
                        }
                    }
                }
                else
                {
                    return Json(new { SuccessMessage = "Error1", ErrorMessage = ErrorMsg }, JsonRequestBehavior.AllowGet);
                }
                return Json(new { SuccessMessage = "Error", ErrorMessage = "Error" }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { SuccessMessage = ex.Message, ErrorMessage = "Error" }, JsonRequestBehavior.AllowGet);
            }
        }
        #endregion
        #region GSTR2 B2B Report
        public ActionResult GSTRB2BReport(GSTRUploadModel obj)
        {
            if (!PageNotAccess())
            {
                return RedirectToAction("PageNotFound", "Common");
            }
            if (obj.SearchMonth == 0)
                obj.SearchMonth = ((DateTime.Now.Month - 1) == 0 ? 12 : (DateTime.Now.Month - 1));
            if (obj.SearchFinYear == 0)
                obj.SearchFinYear = ((DateTime.Now.Month - 1) == 0 ? (DateTime.Now.Year - 1) : DateTime.Now.Year);
            if (obj.SearchGSTRTypeId == 0)
                obj.SearchGSTRTypeId = 1;
            ViewBag.SearchFinYear = new SelectList(SharedDropDown.GetGSTRYear().ToList(), "Value", "Text", obj.SearchFinYear);
            ViewBag.SearchMonth = new SelectList(SharedDropDown.GetFinancialMonth().ToList(), "Value", "Text", obj.SearchMonth);
            ViewBag.SearchGSTRTypeId = new SelectList(GSTRRepository.GetGSTRTypeMaster(), "GSTRTypeId", "GSTRType", obj.SearchGSTRTypeId);
            if (obj.btnsearch == "Search")
            {
                obj = GSTRRepository.GetGSTR2B2BReportDetails(obj);
            }
            return View(obj);
        }
        #endregion
        #region GSTR2 B2B Update Claim
        public ActionResult GSTRB2BUpdateClaim(GSTRUploadModel obj)
        {
            if (!PageNotAccess())
            {
                return RedirectToAction("PageNotFound", "Common");
            }
            if (obj.SearchMonth == 0)
                obj.SearchMonth = ((DateTime.Now.Month - 1) == 0 ? 12 : (DateTime.Now.Month - 1));
            if (obj.SearchFinYear == 0)
                obj.SearchFinYear = ((DateTime.Now.Month - 1) == 0 ? (DateTime.Now.Year - 1) : DateTime.Now.Year);
            if (obj.SearchGSTRTypeId == 0)
                obj.SearchGSTRTypeId = 1;
            ViewBag.SearchFinYear = new SelectList(SharedDropDown.GetGSTRYear().ToList(), "Value", "Text", obj.SearchFinYear);
            ViewBag.SearchMonth = new SelectList(SharedDropDown.GetFinancialMonth().ToList(), "Value", "Text", obj.SearchMonth);
            ViewBag.SearchGSTRTypeId = new SelectList(GSTRRepository.GetGSTRTypeMaster(), "GSTRTypeId", "GSTRType", obj.SearchGSTRTypeId);
            if (obj.btnsearch == "Search")
            {
                obj = GSTRRepository.GetGSTR2B2BReportDetails(obj);
            }
            return View(obj);
        }
        public ActionResult GetGSTR2B2BDetailforUpdateClaim(GSTRUploadModel obj)
        {
            obj = GSTRRepository.GetGSTRB2BForUpdate(obj);
            return PartialView("_GSTRB2BClaim", obj);
        }
        [HttpPost]
        public ActionResult GSTRB2BUpdateClaimPost(GSTRUploadModel obj)
        {
            int CreateBy = Convert.ToInt32(UserEntity.UserID);
            string IPAddress = OfficeEntity.IpAddress;
            TempData["Msg"] = GSTRRepository.UpdateGSTR2B2BData(obj, obj.GSTRDetailsListForUpdate, CreateBy, IPAddress);
            
            string CurrentURL = Request.UrlReferrer.AbsoluteUri;
            return Redirect(CurrentURL);
        }
        #endregion
        #region GSTR2 B2B Pending Claim
        public ActionResult GSTRB2BPendingClaim(GSTRUploadModel obj)
        {
            if (!PageNotAccess())
            {
                return RedirectToAction("PageNotFound", "Common");
            }
            obj.SearchGSTRTypeId = 1;
            obj.SearchOrdering = 1;
            obj.SearchView = 2;
            obj = GSTRRepository.GetGSTR2B2BReportDetails_Pending(obj);
            return View(obj);
        }
        public ActionResult GetGSTR2B2BDetailforPendingClaim(GSTRUploadModel obj)
        {
            obj = GSTRRepository.GetGSTRB2BForPendingUpdate(obj);
            return PartialView("_GSTRB2BClaim", obj);
        }
        #endregion
        #region GSTR2 B2BA Upload
        public ActionResult GSTRB2BAUpload(GSTRUploadModel obj)
        {
            if (!PageNotAccess())
            {
                return RedirectToAction("PageNotFound", "Common");
            }
            if (obj.SearchMonth == 0)
                obj.SearchMonth = ((DateTime.Now.Month - 1) == 0 ? 12 : (DateTime.Now.Month - 1));
            if (obj.SearchFinYear == 0)
                obj.SearchFinYear = ((DateTime.Now.Month - 1) == 0 ? (DateTime.Now.Year - 1) : DateTime.Now.Year);
            if (obj.SearchGSTRTypeId == 0)
                obj.SearchGSTRTypeId = 2;
            ViewBag.SearchFinYear = new SelectList(SharedDropDown.GetGSTRYear().ToList(), "Value", "Text", obj.SearchFinYear);
            ViewBag.SearchMonth = new SelectList(SharedDropDown.GetFinancialMonth().ToList(), "Value", "Text", obj.SearchMonth);
            ViewBag.SearchGSTRTypeId = new SelectList(GSTRRepository.GetGSTRTypeMaster(), "GSTRTypeId", "GSTRType", obj.SearchGSTRTypeId);
            return View(obj);
        }
        [HttpPost]
        public ActionResult GSTRB2BAUpload(GSTRUploadModel obj, string ab)
        {
            List<GSTRExcelEList> result_1 = new List<GSTRExcelEList>();
            result_1 = ((List<GSTRExcelEList>)Session["GSTRB2BAList"]).ToList();

            int CreateBy = Convert.ToInt32(UserEntity.UserID);
            string IPAddress = OfficeEntity.IpAddress;

            TempData["Msg"] = GSTRRepository.UploadGSTRDataB2BA(obj, result_1, CreateBy, IPAddress);
            string CurrentURL = Request.UrlReferrer.AbsoluteUri;
            return Redirect(CurrentURL);
        }
        public ActionResult ReadExcelDocument_B2BA(int FinYear, int Month)
        {
            try
            {
                foreach (string files in Request.Files)
                {
                    var file = Request.Files[0];
                    if (file.ContentLength > 0)
                    {
                        HttpPostedFileBase upload = Request.Files[files] as HttpPostedFileBase;
                        DataTable dt = new DataTable();
                        Stream stream = upload.InputStream;
                        string filefullpath = Path.GetFullPath(upload.FileName);
                        IExcelDataReader reader = null;
                        if (upload.FileName.EndsWith(".xls"))
                        {
                            reader = ExcelReaderFactory.CreateBinaryReader(stream);
                            reader.IsFirstRowAsColumnNames = true;
                            reader.Read();
                            DataSet result = reader.AsDataSet();
                            reader.Close();
                            dt = result.Tables[0];
                        }
                        else if (upload.FileName.EndsWith(".xlsx"))
                        {

                            reader = ExcelReaderFactory.CreateOpenXmlReader(stream);
                            reader.IsFirstRowAsColumnNames = true;

                            DataSet result = reader.AsDataSet();
                            reader.Close();
                            dt = result.Tables[0];
                        }
                        dt.Columns.Add("Invoice_Date_Str");
                        dt.Columns.Add("OR_Invoice_Date_Str");
                        foreach (DataRow dr in dt.Rows)
                        {
                            dr["OR_Invoice_Date_Str"] = string.Format("{0:dd/MM/yyyy}", dr[1]);
                            dr["Invoice_Date_Str"] = string.Format("{0:dd/MM/yyyy}", dr[6]);
                        }
                        List<GSTRExcelEList> objbgstrList = new List<GSTRExcelEList>();
                        GSTRExcelEList objbgstr;
                        for (int x = 0; x <= dt.Rows.Count - 1; x++)
                        {
                            string GSTINofSupplier = dt.Rows[x][2].ToString().Trim();  // GSTIN of supplier 
                            if (GSTINofSupplier != "")
                            {
                                string Trade_Legal_name_of_the_Supplier = dt.Rows[x][3].ToString().Trim();  // Trade/ Legal name of the Supplier    
                                string Invoice_details_Invoice_number = dt.Rows[x][4].ToString().Trim();  // Invoice number  

                                if (!Invoice_details_Invoice_number.ToLower().Contains("total"))
                                {
                                    objbgstr = new GSTRExcelEList();

                                    objbgstr.Invoice_details_OR_Invoice_number = dt.Rows[x][0].ToString().Trim();
                                    objbgstr.Invoice_details_OR_Invoice_Date = Convert.ToDateTime(dt.Rows[x][17].ToString().Trim(), culture);  // Invoice Date
                                    objbgstr.Invoice_details_OR_Invoice_Date_Str = dt.Rows[x][17].ToString().Trim();  // Invoice Date    

                                    objbgstr.GSTINofSupplier = GSTINofSupplier;
                                    objbgstr.Trade_Legal_name_of_the_Supplier = Trade_Legal_name_of_the_Supplier;
                                    objbgstr.Invoice_details_Invoice_number = Invoice_details_Invoice_number;
                                    objbgstr.Invoice_details_Invoice_type = dt.Rows[x][5].ToString().Trim();  // Invoice type    
                                    objbgstr.Invoice_details_Invoice_Date = Convert.ToDateTime(dt.Rows[x][18].ToString().Trim(), culture);  // Invoice Date
                                    objbgstr.Invoice_details_Invoice_Date_Str = dt.Rows[x][18].ToString().Trim();  // Invoice Date    
                                    objbgstr.Invoice_details_Invoice_Value = Convert.ToDecimal(dt.Rows[x][7].ToString().Trim());  // Invoice Value (₹)	
                                    objbgstr.Place_of_supply = dt.Rows[x][8].ToString().Trim();  // Place of supply 
                                    objbgstr.Supply_Attract_Reverse_Charge = dt.Rows[x][9].ToString().Trim();  // Supply Attract Reverse Charge 
                                    objbgstr.Rate_Per = Convert.ToDecimal(dt.Rows[x][10].ToString().Trim());  // Rate (%)    
                                    objbgstr.Taxable_Value = Convert.ToDecimal(dt.Rows[x][11].ToString().Trim());  // Taxable Value(₹)   
                                    objbgstr.Tax_Amount_Integrated_Tax = Convert.ToDecimal(dt.Rows[x][12].ToString().Trim());  // Integrated Tax(₹) 
                                    objbgstr.Tax_Amount_Central_Tax = Convert.ToDecimal(dt.Rows[x][13].ToString().Trim());  // Central Tax(₹) 
                                    objbgstr.Tax_Amount_State_UT_tax = Convert.ToDecimal(dt.Rows[x][14].ToString().Trim());  // State / UT tax(₹)    
                                    objbgstr.Tax_Amount_Cess = Convert.ToDecimal(dt.Rows[x][15].ToString().Trim());  // Cess(₹)   
                                    objbgstr.Counter_Party_Return_status = dt.Rows[x][16].ToString().Trim();  // Counter Party Return status

                                    objbgstr.ExistsInvoice_number = 0;

                                    objbgstrList.Add(objbgstr);
                                }
                            }
                        }

                        var GSTRDataList = GSTRRepository.GetGSTRB2BADetails();
                        for (int a = 0; a <= objbgstrList.Count - 1; a++)
                        {
                            string GSTINofSupplier = objbgstrList[a].GSTINofSupplier;
                            string Invoice_details_Invoice_number = objbgstrList[a].Invoice_details_Invoice_number;
                            var exists = GSTRDataList.Where(x => x.GSTINofSupplier == GSTINofSupplier && x.Invoice_details_Invoice_number == Invoice_details_Invoice_number).FirstOrDefault();
                            objbgstrList[a].ExistsInvoice_number = exists == null ? 0 : 1;
                        }
                        var DataList_1 = objbgstrList.Where(x => x.ExistsInvoice_number == 0);
                        Session["GSTRB2BAList"] = DataList_1.ToList();
                        var DataListNotExists = objbgstrList.Where(x => x.ExistsInvoice_number == 1);

                        return Json(new { SuccessMessage = "Success Load", ErrorMessage = "Success", DataList = DataList_1, DataList1 = DataListNotExists }, JsonRequestBehavior.AllowGet);
                    }
                }
                return Json(new { SuccessMessage = "Error", ErrorMessage = "Error" }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { SuccessMessage = ex.Message, ErrorMessage = "Error" }, JsonRequestBehavior.AllowGet);
            }
        }
        #endregion
        #region GSTR2 B2BA Report
        public ActionResult GSTRB2BAReport(GSTRUploadModel obj)
        {
            if (!PageNotAccess())
            {
                return RedirectToAction("PageNotFound", "Common");
            }
            if (obj.SearchMonth == 0)
                obj.SearchMonth = ((DateTime.Now.Month - 1) == 0 ? 12 : (DateTime.Now.Month - 1));
            if (obj.SearchFinYear == 0)
                obj.SearchFinYear = ((DateTime.Now.Month - 1) == 0 ? (DateTime.Now.Year - 1) : DateTime.Now.Year);
            if (obj.SearchGSTRTypeId == 0)
                obj.SearchGSTRTypeId = 2;
            ViewBag.SearchFinYear = new SelectList(SharedDropDown.GetGSTRYear().ToList(), "Value", "Text", obj.SearchFinYear);
            ViewBag.SearchMonth = new SelectList(SharedDropDown.GetFinancialMonth().ToList(), "Value", "Text", obj.SearchMonth);
            ViewBag.SearchGSTRTypeId = new SelectList(GSTRRepository.GetGSTRTypeMaster(), "GSTRTypeId", "GSTRType", obj.SearchGSTRTypeId);
            if (obj.btnsearch == "Search")
            {
                obj = GSTRRepository.GetGSTR2B2BAReportDetails(obj);
            }
            return View(obj);
        }
        #endregion
        #region GSTR2 B2BA Update Claim
        public ActionResult GSTRB2BAUpdateClaim(GSTRUploadModel obj)
        {
            if (!PageNotAccess())
            {
                return RedirectToAction("PageNotFound", "Common");
            }
            if (obj.SearchMonth == 0)
                obj.SearchMonth = ((DateTime.Now.Month - 1) == 0 ? 12 : (DateTime.Now.Month - 1));
            if (obj.SearchFinYear == 0)
                obj.SearchFinYear = ((DateTime.Now.Month - 1) == 0 ? (DateTime.Now.Year - 1) : DateTime.Now.Year);
            if (obj.SearchGSTRTypeId == 0)
                obj.SearchGSTRTypeId = 2;
            ViewBag.SearchFinYear = new SelectList(SharedDropDown.GetGSTRYear().ToList(), "Value", "Text", obj.SearchFinYear);
            ViewBag.SearchMonth = new SelectList(SharedDropDown.GetFinancialMonth().ToList(), "Value", "Text", obj.SearchMonth);
            ViewBag.SearchGSTRTypeId = new SelectList(GSTRRepository.GetGSTRTypeMaster(), "GSTRTypeId", "GSTRType", obj.SearchGSTRTypeId);
            if (obj.btnsearch == "Search")
            {
                obj = GSTRRepository.GetGSTR2B2BAReportDetails(obj);
            }
            return View(obj);
        }
        public ActionResult GetGSTR2B2BADetailforUpdateClaim(GSTRUploadModel obj)
        {
            obj = GSTRRepository.GetGSTRB2BAForUpdate(obj);
            return PartialView("_GSTRB2BAClaim", obj);
        }
        [HttpPost]
        public ActionResult GSTRB2BAUpdateClaimPost(GSTRUploadModel obj)
        {
            int CreateBy = Convert.ToInt32(UserEntity.UserID);
            string IPAddress = OfficeEntity.IpAddress;
            TempData["Msg"] = GSTRRepository.UpdateGSTR2B2BAData(obj, obj.GSTRDetailsListForUpdate, CreateBy, IPAddress);

            string CurrentURL = Request.UrlReferrer.AbsoluteUri;
            return Redirect(CurrentURL);
        }
        #endregion
        #region GSTR2 B2BA Pending Claim
        public ActionResult GSTRB2BAPendingClaim(GSTRUploadModel obj)
        {
            if (!PageNotAccess())
            {
                return RedirectToAction("PageNotFound", "Common");
            }
            obj.SearchGSTRTypeId = 2;
            obj.SearchOrdering = 1;
            obj.SearchView = 2;
            obj = GSTRRepository.GetGSTR2B2BAReportDetails_Pending(obj);
            return View(obj);
        }
        public ActionResult GetGSTR2B2BADetailforPendingClaim(GSTRUploadModel obj)
        {
            obj = GSTRRepository.GetGSTRB2BAForPendingUpdate(obj);
            return PartialView("_GSTRB2BAClaim", obj);
        }
        #endregion
        #region GSTR2 CDNR Upload
        public ActionResult GSTRCDNRUpload(GSTRUploadModel obj)
        {
            if (!PageNotAccess())
            {
                return RedirectToAction("PageNotFound", "Common");
            }
            if (obj.SearchMonth == 0)
                obj.SearchMonth = ((DateTime.Now.Month - 1) == 0 ? 12 : (DateTime.Now.Month - 1));
            if (obj.SearchFinYear == 0)
                obj.SearchFinYear = ((DateTime.Now.Month - 1) == 0 ? (DateTime.Now.Year - 1) : DateTime.Now.Year);
            if (obj.SearchGSTRTypeId == 0)
                obj.SearchGSTRTypeId = 3;
            ViewBag.SearchFinYear = new SelectList(SharedDropDown.GetGSTRYear().ToList(), "Value", "Text", obj.SearchFinYear);
            ViewBag.SearchMonth = new SelectList(SharedDropDown.GetFinancialMonth().ToList(), "Value", "Text", obj.SearchMonth);
            ViewBag.SearchGSTRTypeId = new SelectList(GSTRRepository.GetGSTRTypeMaster(), "GSTRTypeId", "GSTRType", obj.SearchGSTRTypeId);
            return View(obj);
        }
        [HttpPost]
        public ActionResult GSTRCDNRUpload(GSTRUploadModel obj, string ab)
        {
            List<GSTRExcelEList> result_1 = new List<GSTRExcelEList>();
            result_1 = ((List<GSTRExcelEList>)Session["GSTRCDNRList"]).ToList();

            int CreateBy = Convert.ToInt32(UserEntity.UserID);
            string IPAddress = OfficeEntity.IpAddress;

            TempData["Msg"] = GSTRRepository.UploadGSTRDataCDNR(obj, result_1, CreateBy, IPAddress);
            string CurrentURL = Request.UrlReferrer.AbsoluteUri;
            return Redirect(CurrentURL);
        }
        public ActionResult ReadExcelDocument_CDNR(int FinYear, int Month)
        {
            try
            {
                foreach (string files in Request.Files)
                {
                    var file = Request.Files[0];
                    if (file.ContentLength > 0)
                    {
                        HttpPostedFileBase upload = Request.Files[files] as HttpPostedFileBase;
                        DataTable dt = new DataTable();
                        Stream stream = upload.InputStream;
                        string filefullpath = Path.GetFullPath(upload.FileName);
                        IExcelDataReader reader = null;
                        if (upload.FileName.EndsWith(".xls"))
                        {
                            reader = ExcelReaderFactory.CreateBinaryReader(stream);
                            reader.IsFirstRowAsColumnNames = true;
                            reader.Read();
                            DataSet result = reader.AsDataSet();
                            reader.Close();
                            dt = result.Tables[0];
                        }
                        else if (upload.FileName.EndsWith(".xlsx"))
                        {

                            reader = ExcelReaderFactory.CreateOpenXmlReader(stream);
                            reader.IsFirstRowAsColumnNames = true;

                            DataSet result = reader.AsDataSet();
                            reader.Close();
                            dt = result.Tables[0];
                        }
                        dt.Columns.Add("Note_Date_Str");
                        foreach (DataRow dr in dt.Rows)
                        {
                            dr["Note_Date_Str"] = string.Format("{0:dd/MM/yyyy}", dr[4]);
                        }
                        List<GSTRExcelEList> objbgstrList = new List<GSTRExcelEList>();
                        GSTRExcelEList objbgstr;
                        for (int x = 0; x <= dt.Rows.Count - 1; x++)
                        {
                            string GSTINofSupplier = dt.Rows[x][0].ToString().Trim();  // GSTIN of supplier 
                            if (GSTINofSupplier != "")
                            {
                                string Trade_Legal_name_of_the_Supplier = dt.Rows[x][1].ToString().Trim();  // Trade/ Legal name of the Supplier    
                                string Note_details_Note_number = dt.Rows[x][3].ToString().Trim();  // Note number  

                                if (!Note_details_Note_number.ToLower().Contains("total"))
                                {
                                    objbgstr = new GSTRExcelEList();

                                    objbgstr.GSTINofSupplier = GSTINofSupplier;
                                    objbgstr.Trade_Legal_name_of_the_Supplier = Trade_Legal_name_of_the_Supplier;
                                    objbgstr.Note_details_Note_number = Note_details_Note_number;
                                    objbgstr.Note_details_Note_type = dt.Rows[x][2].ToString().Trim();  // Note type    
                                    objbgstr.Note_details_Note_Date = Convert.ToDateTime(dt.Rows[x][14].ToString().Trim(), culture);  // Note Date
                                    objbgstr.Note_details_Note_Date_Str = dt.Rows[x][14].ToString().Trim();  // Note Date    
                                    objbgstr.Note_details_Note_Value = Convert.ToDecimal(dt.Rows[x][5].ToString().Trim());  // Note Value (₹)	
                                    objbgstr.Reason = dt.Rows[x][6].ToString().Trim();  // Reason 
                                    objbgstr.Rate_Per = Convert.ToDecimal(dt.Rows[x][7].ToString().Trim());  // Rate (%)    
                                    objbgstr.Taxable_Value = Convert.ToDecimal(dt.Rows[x][8].ToString().Trim());  // Taxable Value(₹)   
                                    objbgstr.Tax_Amount_Integrated_Tax = Convert.ToDecimal(dt.Rows[x][9].ToString().Trim());  // Integrated Tax(₹) 
                                    objbgstr.Tax_Amount_Central_Tax = Convert.ToDecimal(dt.Rows[x][10].ToString().Trim());  // Central Tax(₹) 
                                    objbgstr.Tax_Amount_State_UT_tax = Convert.ToDecimal(dt.Rows[x][11].ToString().Trim());  // State / UT tax(₹)    
                                    objbgstr.Tax_Amount_Cess = Convert.ToDecimal(dt.Rows[x][12].ToString().Trim());  // Cess(₹)   
                                    objbgstr.Counter_Party_Return_status = dt.Rows[x][13].ToString().Trim();  // Counter Party Return status

                                    objbgstr.ExistsNote_number = 0;

                                    objbgstrList.Add(objbgstr);
                                }
                            }
                        }

                        var GSTRDataList = GSTRRepository.GetGSTRCDNRDetails();
                        for (int a = 0; a <= objbgstrList.Count - 1; a++)
                        {
                            string GSTINofSupplier = objbgstrList[a].GSTINofSupplier;
                            string Note_details_Note_number = objbgstrList[a].Note_details_Note_number;
                            var exists = GSTRDataList.Where(x => x.GSTINofSupplier == GSTINofSupplier && x.Note_details_Note_number == Note_details_Note_number).FirstOrDefault();
                            objbgstrList[a].ExistsNote_number = exists == null ? 0 : 1;
                        }
                        var DataList_1 = objbgstrList.Where(x => x.ExistsNote_number == 0);
                        Session["GSTRCDNRList"] = DataList_1.ToList();
                        var DataListNotExists = objbgstrList.Where(x => x.ExistsNote_number == 1);

                        return Json(new { SuccessMessage = "Success Load", ErrorMessage = "Success", DataList = DataList_1, DataList1 = DataListNotExists }, JsonRequestBehavior.AllowGet);
                    }
                }
                return Json(new { SuccessMessage = "Error", ErrorMessage = "Error" }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { SuccessMessage = ex.Message, ErrorMessage = "Error" }, JsonRequestBehavior.AllowGet);
            }
        }
        #endregion
        #region GSTR2 CDNR Report
        public ActionResult GSTRCDNRReport(GSTRUploadModel obj)
        {
            if (!PageNotAccess())
            {
                return RedirectToAction("PageNotFound", "Common");
            }
            if (obj.SearchMonth == 0)
                obj.SearchMonth = ((DateTime.Now.Month - 1) == 0 ? 12 : (DateTime.Now.Month - 1));
            if (obj.SearchFinYear == 0)
                obj.SearchFinYear = ((DateTime.Now.Month - 1) == 0 ? (DateTime.Now.Year - 1) : DateTime.Now.Year);
            if (obj.SearchGSTRTypeId == 0)
                obj.SearchGSTRTypeId = 3;
            ViewBag.SearchFinYear = new SelectList(SharedDropDown.GetGSTRYear().ToList(), "Value", "Text", obj.SearchFinYear);
            ViewBag.SearchMonth = new SelectList(SharedDropDown.GetFinancialMonth().ToList(), "Value", "Text", obj.SearchMonth);
            ViewBag.SearchGSTRTypeId = new SelectList(GSTRRepository.GetGSTRTypeMaster(), "GSTRTypeId", "GSTRType", obj.SearchGSTRTypeId);
            if (obj.btnsearch == "Search")
            {
                obj = GSTRRepository.GetGSTR2CDNRReportDetails(obj);
            }
            return View(obj);
        }
        #endregion
        #region GSTR2 CDNR Update Claim
        public ActionResult GSTRCDNRUpdateClaim(GSTRUploadModel obj)
        {
            if (!PageNotAccess())
            {
                return RedirectToAction("PageNotFound", "Common");
            }
            if (obj.SearchMonth == 0)
                obj.SearchMonth = ((DateTime.Now.Month - 1) == 0 ? 12 : (DateTime.Now.Month - 1));
            if (obj.SearchFinYear == 0)
                obj.SearchFinYear = ((DateTime.Now.Month - 1) == 0 ? (DateTime.Now.Year - 1) : DateTime.Now.Year);
            if (obj.SearchGSTRTypeId == 0)
                obj.SearchGSTRTypeId = 3;
            ViewBag.SearchFinYear = new SelectList(SharedDropDown.GetGSTRYear().ToList(), "Value", "Text", obj.SearchFinYear);
            ViewBag.SearchMonth = new SelectList(SharedDropDown.GetFinancialMonth().ToList(), "Value", "Text", obj.SearchMonth);
            ViewBag.SearchGSTRTypeId = new SelectList(GSTRRepository.GetGSTRTypeMaster(), "GSTRTypeId", "GSTRType", obj.SearchGSTRTypeId);
            if (obj.btnsearch == "Search")
            {
                obj = GSTRRepository.GetGSTR2CDNRReportDetails(obj);
            }
            return View(obj);
        }
        public ActionResult GetGSTR2CDNRDetailforUpdateClaim(GSTRUploadModel obj)
        {
            obj = GSTRRepository.GetGSTR2CDNRForUpdate(obj);
            return PartialView("_GSTRCDNRClaim", obj);
        }
        [HttpPost]
        public ActionResult GSTRCDNRUpdateClaimPost(GSTRUploadModel obj)
        {
            int CreateBy = Convert.ToInt32(UserEntity.UserID);
            string IPAddress = OfficeEntity.IpAddress;
            TempData["Msg"] = GSTRRepository.UpdateGSTR2CDNRData(obj, obj.GSTRDetailsListForUpdate, CreateBy, IPAddress);

            string CurrentURL = Request.UrlReferrer.AbsoluteUri;
            return Redirect(CurrentURL);
        }
        #endregion
        #region GSTR2 CDNR Pending Claim
        public ActionResult GSTRCDNRPendingClaim(GSTRUploadModel obj)
        {
            if (!PageNotAccess())
            {
                return RedirectToAction("PageNotFound", "Common");
            }
            obj.SearchGSTRTypeId = 3;
            obj.SearchOrdering = 1;
            obj.SearchView = 2;
            obj = GSTRRepository.GetGSTR2CDNRReportDetails_Pending(obj);
            return View(obj);
        }
        public ActionResult GetGSTR2CDNRDetailforPendingClaim(GSTRUploadModel obj)
        {
            obj = GSTRRepository.GetGSTRCDNRForPendingUpdate(obj);
            return PartialView("_GSTRCDNRClaim", obj);
        }
        #endregion
        #region GSTR2 CDNRA Upload
        public ActionResult GSTRCDNRAUpload(GSTRUploadModel obj)
        {
            if (!PageNotAccess())
            {
                return RedirectToAction("PageNotFound", "Common");
            }
            if (obj.SearchMonth == 0)
                obj.SearchMonth = ((DateTime.Now.Month - 1) == 0 ? 12 : (DateTime.Now.Month - 1));
            if (obj.SearchFinYear == 0)
                obj.SearchFinYear = ((DateTime.Now.Month - 1) == 0 ? (DateTime.Now.Year - 1) : DateTime.Now.Year);
            if (obj.SearchGSTRTypeId == 0)
                obj.SearchGSTRTypeId = 4;
            ViewBag.SearchFinYear = new SelectList(SharedDropDown.GetGSTRYear().ToList(), "Value", "Text", obj.SearchFinYear);
            ViewBag.SearchMonth = new SelectList(SharedDropDown.GetFinancialMonth().ToList(), "Value", "Text", obj.SearchMonth);
            ViewBag.SearchGSTRTypeId = new SelectList(GSTRRepository.GetGSTRTypeMaster(), "GSTRTypeId", "GSTRType", obj.SearchGSTRTypeId);
            return View(obj);
        }
        [HttpPost]
        public ActionResult GSTRCDNRAUpload(GSTRUploadModel obj, string ab)
        {
            List<GSTRExcelEList> result_1 = new List<GSTRExcelEList>();
            result_1 = ((List<GSTRExcelEList>)Session["GSTRCDNRAList"]).ToList();

            int CreateBy = Convert.ToInt32(UserEntity.UserID);
            string IPAddress = OfficeEntity.IpAddress;

            TempData["Msg"] = GSTRRepository.UploadGSTRDataCDNRA(obj, result_1, CreateBy, IPAddress);
            string CurrentURL = Request.UrlReferrer.AbsoluteUri;
            return Redirect(CurrentURL);
        }
        public ActionResult ReadExcelDocument_CDNRA(int FinYear, int Month)
        {
            try
            {
                foreach (string files in Request.Files)
                {
                    var file = Request.Files[0];
                    if (file.ContentLength > 0)
                    {
                        HttpPostedFileBase upload = Request.Files[files] as HttpPostedFileBase;
                        DataTable dt = new DataTable();
                        Stream stream = upload.InputStream;
                        string filefullpath = Path.GetFullPath(upload.FileName);
                        IExcelDataReader reader = null;
                        if (upload.FileName.EndsWith(".xls"))
                        {
                            reader = ExcelReaderFactory.CreateBinaryReader(stream);
                            reader.IsFirstRowAsColumnNames = true;
                            reader.Read();
                            DataSet result = reader.AsDataSet();
                            reader.Close();
                            dt = result.Tables[0];
                        }
                        else if (upload.FileName.EndsWith(".xlsx"))
                        {

                            reader = ExcelReaderFactory.CreateOpenXmlReader(stream);
                            reader.IsFirstRowAsColumnNames = true;

                            DataSet result = reader.AsDataSet();
                            reader.Close();
                            dt = result.Tables[0];
                        }
                        dt.Columns.Add("Note_Date_Str");
                        dt.Columns.Add("Document_Date_Str");
                        foreach (DataRow dr in dt.Rows)
                        {
                            dr["Document_Date_Str"] = string.Format("{0:dd/MM/yyyy}", dr[2]);
                            dr["Note_Date_Str"] = string.Format("{0:dd/MM/yyyy}", dr[6]);
                        }
                        List<GSTRExcelEList> objbgstrList = new List<GSTRExcelEList>();
                        GSTRExcelEList objbgstr;
                        for (int x = 0; x <= dt.Rows.Count - 1; x++)
                        {
                            string GSTINofSupplier = dt.Rows[x][3].ToString().Trim();  // GSTIN of supplier 
                            if (GSTINofSupplier != "")
                            {
                                string Trade_Legal_name_of_the_Supplier = dt.Rows[x][4].ToString().Trim();  // Trade/ Legal name of the Supplier    
                                string Note_details_Note_number = dt.Rows[x][7].ToString().Trim();  // Note number  

                                if (!Note_details_Note_number.ToLower().Contains("total"))
                                {
                                    objbgstr = new GSTRExcelEList();

                                    objbgstr.Note_details_OR_Note_number = dt.Rows[x][1].ToString().Trim();
                                    objbgstr.Note_details_OR_Note_type = dt.Rows[x][0].ToString().Trim();  // Note type    
                                    objbgstr.Note_details_OR_Note_Date = Convert.ToDateTime(dt.Rows[x][17].ToString().Trim(), culture);  // Note Date
                                    objbgstr.Note_details_OR_Note_Date_Str = dt.Rows[x][17].ToString().Trim();  // Note Date 

                                    objbgstr.GSTINofSupplier = GSTINofSupplier;
                                    objbgstr.Trade_Legal_name_of_the_Supplier = Trade_Legal_name_of_the_Supplier;
                                    objbgstr.Note_details_Note_number = Note_details_Note_number;
                                    objbgstr.Note_details_Note_type = dt.Rows[x][5].ToString().Trim();  // Note type    
                                    objbgstr.Note_details_Note_Date = Convert.ToDateTime(dt.Rows[x][18].ToString().Trim(), culture);  // Note Date
                                    objbgstr.Note_details_Note_Date_Str = dt.Rows[x][18].ToString().Trim();  // Note Date    
                                    objbgstr.Note_details_Note_Value = Convert.ToDecimal(dt.Rows[x][8].ToString().Trim());  // Note Value (₹)	
                                    objbgstr.Reason = dt.Rows[x][9].ToString().Trim();  // Reason 
                                    objbgstr.Rate_Per = Convert.ToDecimal(dt.Rows[x][10].ToString().Trim());  // Rate (%)    
                                    objbgstr.Taxable_Value = Convert.ToDecimal(dt.Rows[x][11].ToString().Trim());  // Taxable Value(₹)   
                                    objbgstr.Tax_Amount_Integrated_Tax = Convert.ToDecimal(dt.Rows[x][12].ToString().Trim());  // Integrated Tax(₹) 
                                    objbgstr.Tax_Amount_Central_Tax = Convert.ToDecimal(dt.Rows[x][13].ToString().Trim());  // Central Tax(₹) 
                                    objbgstr.Tax_Amount_State_UT_tax = Convert.ToDecimal(dt.Rows[x][14].ToString().Trim());  // State / UT tax(₹)    
                                    objbgstr.Tax_Amount_Cess = Convert.ToDecimal(dt.Rows[x][15].ToString().Trim());  // Cess(₹)   
                                    objbgstr.Counter_Party_Return_status = dt.Rows[x][16].ToString().Trim();  // Counter Party Return status

                                    objbgstr.ExistsNote_number = 0;

                                    objbgstrList.Add(objbgstr);
                                }
                            }
                        }

                        var GSTRDataList = GSTRRepository.GetGSTRCDNRADetails();
                        for (int a = 0; a <= objbgstrList.Count - 1; a++)
                        {
                            string GSTINofSupplier = objbgstrList[a].GSTINofSupplier;
                            string Note_details_Note_number = objbgstrList[a].Note_details_Note_number;
                            var exists = GSTRDataList.Where(x => x.GSTINofSupplier == GSTINofSupplier && x.Note_details_Note_number == Note_details_Note_number).FirstOrDefault();
                            objbgstrList[a].ExistsNote_number = exists == null ? 0 : 1;
                        }
                        var DataList_1 = objbgstrList.Where(x => x.ExistsNote_number == 0);
                        Session["GSTRCDNRAList"] = DataList_1.ToList();
                        var DataListNotExists = objbgstrList.Where(x => x.ExistsNote_number == 1);

                        return Json(new { SuccessMessage = "Success Load", ErrorMessage = "Success", DataList = DataList_1, DataList1 = DataListNotExists }, JsonRequestBehavior.AllowGet);
                    }
                }
                return Json(new { SuccessMessage = "Error", ErrorMessage = "Error" }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { SuccessMessage = ex.Message, ErrorMessage = "Error" }, JsonRequestBehavior.AllowGet);
            }
        }
        #endregion
        #region GSTR2 CDNRA Report
        public ActionResult GSTRCDNRAReport(GSTRUploadModel obj)
        {
            if (!PageNotAccess())
            {
                return RedirectToAction("PageNotFound", "Common");
            }
            if (obj.SearchMonth == 0)
                obj.SearchMonth = ((DateTime.Now.Month - 1) == 0 ? 12 : (DateTime.Now.Month - 1));
            if (obj.SearchFinYear == 0)
                obj.SearchFinYear = ((DateTime.Now.Month - 1) == 0 ? (DateTime.Now.Year - 1) : DateTime.Now.Year);
            if (obj.SearchGSTRTypeId == 0)
                obj.SearchGSTRTypeId = 4;
            ViewBag.SearchFinYear = new SelectList(SharedDropDown.GetGSTRYear().ToList(), "Value", "Text", obj.SearchFinYear);
            ViewBag.SearchMonth = new SelectList(SharedDropDown.GetFinancialMonth().ToList(), "Value", "Text", obj.SearchMonth);
            ViewBag.SearchGSTRTypeId = new SelectList(GSTRRepository.GetGSTRTypeMaster(), "GSTRTypeId", "GSTRType", obj.SearchGSTRTypeId);
            if (obj.btnsearch == "Search")
            {
                obj = GSTRRepository.GetGSTR2CDNRAReportDetails(obj);
            }
            return View(obj);
        }
        #endregion
        #region GSTR2 CDNRA Update Claim
        public ActionResult GSTRCDNRAUpdateClaim(GSTRUploadModel obj)
        {
            if (!PageNotAccess())
            {
                return RedirectToAction("PageNotFound", "Common");
            }
            if (obj.SearchMonth == 0)
                obj.SearchMonth = ((DateTime.Now.Month - 1) == 0 ? 12 : (DateTime.Now.Month - 1));
            if (obj.SearchFinYear == 0)
                obj.SearchFinYear = ((DateTime.Now.Month - 1) == 0 ? (DateTime.Now.Year - 1) : DateTime.Now.Year);
            if (obj.SearchGSTRTypeId == 0)
                obj.SearchGSTRTypeId = 4;
            ViewBag.SearchFinYear = new SelectList(SharedDropDown.GetGSTRYear().ToList(), "Value", "Text", obj.SearchFinYear);
            ViewBag.SearchMonth = new SelectList(SharedDropDown.GetFinancialMonth().ToList(), "Value", "Text", obj.SearchMonth);
            ViewBag.SearchGSTRTypeId = new SelectList(GSTRRepository.GetGSTRTypeMaster(), "GSTRTypeId", "GSTRType", obj.SearchGSTRTypeId);
            if (obj.btnsearch == "Search")
            {
                obj = GSTRRepository.GetGSTR2CDNRAReportDetails(obj);
            }
            return View(obj);
        }
        public ActionResult GetGSTR2CDNRADetailforUpdateClaim(GSTRUploadModel obj)
        {
            obj = GSTRRepository.GetGSTR2CDNRAForUpdate(obj);
            return PartialView("_GSTRCDNRAClaim", obj);
        }
        [HttpPost]
        public ActionResult GSTRCDNRAUpdateClaimPost(GSTRUploadModel obj)
        {
            int CreateBy = Convert.ToInt32(UserEntity.UserID);
            string IPAddress = OfficeEntity.IpAddress;
            TempData["Msg"] = GSTRRepository.UpdateGSTR2CDNRAData(obj, obj.GSTRDetailsListForUpdate, CreateBy, IPAddress);

            string CurrentURL = Request.UrlReferrer.AbsoluteUri;
            return Redirect(CurrentURL);
        }
        #endregion
        #region GSTR2 CDNRA Pending Claim
        public ActionResult GSTRCDNRAPendingClaim(GSTRUploadModel obj)
        {
            if (!PageNotAccess())
            {
                return RedirectToAction("PageNotFound", "Common");
            }
            obj.SearchGSTRTypeId = 4;
            obj.SearchOrdering = 1;
            obj.SearchView = 2;
            obj = GSTRRepository.GetGSTR2CDNRAReportDetails_Pending(obj);
            return View(obj);
        }
        public ActionResult GetGSTR2CDNRADetailforPendingClaim(GSTRUploadModel obj)
        {
            obj = GSTRRepository.GetGSTRCDNRAForPendingUpdate(obj);
            return PartialView("_GSTRCDNRAClaim", obj);
        }
        #endregion
        #region GSTR2 TDS Upload
        public ActionResult GSTRTDSUpload(GSTRUploadModel obj)
        {
            if (!PageNotAccess())
            {
                return RedirectToAction("PageNotFound", "Common");
            }
            if (obj.SearchMonth == 0)
                obj.SearchMonth = ((DateTime.Now.Month - 1) == 0 ? 12 : (DateTime.Now.Month - 1));
            if (obj.SearchFinYear == 0)
                obj.SearchFinYear = ((DateTime.Now.Month - 1) == 0 ? (DateTime.Now.Year - 1) : DateTime.Now.Year);
            if (obj.SearchGSTRTypeId == 0)
                obj.SearchGSTRTypeId = 5;
            ViewBag.SearchFinYear = new SelectList(SharedDropDown.GetGSTRYear().ToList(), "Value", "Text", obj.SearchFinYear);
            ViewBag.SearchMonth = new SelectList(SharedDropDown.GetFinancialMonth().ToList(), "Value", "Text", obj.SearchMonth);
            ViewBag.SearchGSTRTypeId = new SelectList(GSTRRepository.GetGSTRTypeMaster(), "GSTRTypeId", "GSTRType", obj.SearchGSTRTypeId);
            return View(obj);
        }
        [HttpPost]
        public ActionResult GSTRTDSUpload(GSTRUploadModel obj, string ab)
        {
            List<GSTRExcelEList> result_1 = new List<GSTRExcelEList>();
            result_1 = ((List<GSTRExcelEList>)Session["GSTRTDSList"]).ToList();

            int CreateBy = Convert.ToInt32(UserEntity.UserID);
            string IPAddress = OfficeEntity.IpAddress;

            TempData["Msg"] = GSTRRepository.UploadGSTRDataTDS(obj, result_1, CreateBy, IPAddress);
            string CurrentURL = Request.UrlReferrer.AbsoluteUri;
            return Redirect(CurrentURL);
        }
        public ActionResult ReadExcelDocument_TDS(int FinYear, int Month)
        {
            try
            {
                foreach (string files in Request.Files)
                {
                    var file = Request.Files[0];
                    if (file.ContentLength > 0)
                    {
                        HttpPostedFileBase upload = Request.Files[files] as HttpPostedFileBase;
                        DataTable dt = new DataTable();
                        Stream stream = upload.InputStream;
                        string filefullpath = Path.GetFullPath(upload.FileName);
                        IExcelDataReader reader = null;
                        if (upload.FileName.EndsWith(".xls"))
                        {
                            reader = ExcelReaderFactory.CreateBinaryReader(stream);
                            reader.IsFirstRowAsColumnNames = true;
                            reader.Read();
                            DataSet result = reader.AsDataSet();
                            reader.Close();
                            dt = result.Tables[0];
                        }
                        else if (upload.FileName.EndsWith(".xlsx"))
                        {

                            reader = ExcelReaderFactory.CreateOpenXmlReader(stream);
                            reader.IsFirstRowAsColumnNames = true;

                            DataSet result = reader.AsDataSet();
                            reader.Close();
                            dt = result.Tables[0];
                        }
                        
                        List<GSTRExcelEList> objbgstrList = new List<GSTRExcelEList>();
                        GSTRExcelEList objbgstr;
                        for (int x = 0; x <= dt.Rows.Count - 1; x++)
                        {
                            string GSTINofDeductor = dt.Rows[x][0].ToString().Trim();  // GSTIN of supplier 
                            if (GSTINofDeductor != "")
                            {
                                objbgstr = new GSTRExcelEList();

                                objbgstr.GSTINofDeductor = GSTINofDeductor;
                                objbgstr.DeductorsName = dt.Rows[x][1].ToString().Trim();  // Trade/ Legal name of the Supplier     
                                objbgstr.TaxPeriodofGSTR7 = dt.Rows[x][2].ToString().Trim();  // Invoice type    
                               
                                objbgstr.Taxable_Value = Convert.ToDecimal(dt.Rows[x][3].ToString().Trim());  // Taxable Value(₹)   
                                objbgstr.Tax_Amount_Integrated_Tax = Convert.ToDecimal(dt.Rows[x][4].ToString().Trim());  // Integrated Tax(₹) 
                                objbgstr.Tax_Amount_Central_Tax = Convert.ToDecimal(dt.Rows[x][5].ToString().Trim());  // Central Tax(₹) 
                                objbgstr.Tax_Amount_State_UT_tax = Convert.ToDecimal(dt.Rows[x][6].ToString().Trim());  // State / UT tax(₹)    
                              

                                objbgstr.ExistsInvoice_number = 0;

                                objbgstrList.Add(objbgstr);
                            }
                        }

                        var GSTRDataList = GSTRRepository.GetGSTRTDSDetails();
                        for (int a = 0; a <= objbgstrList.Count - 1; a++)
                        {
                            string GSTINofDeductor = objbgstrList[a].GSTINofDeductor;
                            var exists = GSTRDataList.Where(x => x.GSTINofDeductor == GSTINofDeductor).FirstOrDefault();
                            objbgstrList[a].ExistsInvoice_number = exists == null ? 0 : 1;
                        }
                        var DataList_1 = objbgstrList.Where(x => x.ExistsInvoice_number == 0);
                        Session["GSTRTDSList"] = DataList_1.ToList();
                        var DataListNotExists = objbgstrList.Where(x => x.ExistsInvoice_number == 1);

                        return Json(new { SuccessMessage = "Success Load", ErrorMessage = "Success", DataList = DataList_1, DataList1 = DataListNotExists }, JsonRequestBehavior.AllowGet);
                    }
                }
                return Json(new { SuccessMessage = "Error", ErrorMessage = "Error" }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { SuccessMessage = ex.Message, ErrorMessage = "Error" }, JsonRequestBehavior.AllowGet);
            }
        }
        #endregion
        #region GSTR2 TDS Report
        public ActionResult GSTRTDSReport(GSTRUploadModel obj)
        {
            if (!PageNotAccess())
            {
                return RedirectToAction("PageNotFound", "Common");
            }
            if (obj.SearchMonth == 0)
                obj.SearchMonth = ((DateTime.Now.Month - 1) == 0 ? 12 : (DateTime.Now.Month - 1));
            if (obj.SearchFinYear == 0)
                obj.SearchFinYear = ((DateTime.Now.Month - 1) == 0 ? (DateTime.Now.Year - 1) : DateTime.Now.Year);
            if (obj.SearchGSTRTypeId == 0)
                obj.SearchGSTRTypeId = 5;
            ViewBag.SearchFinYear = new SelectList(SharedDropDown.GetGSTRYear().ToList(), "Value", "Text", obj.SearchFinYear);
            ViewBag.SearchMonth = new SelectList(SharedDropDown.GetFinancialMonth().ToList(), "Value", "Text", obj.SearchMonth);
            ViewBag.SearchGSTRTypeId = new SelectList(GSTRRepository.GetGSTRTypeMaster(), "GSTRTypeId", "GSTRType", obj.SearchGSTRTypeId);
            if (obj.btnsearch == "Search")
            {
                obj = GSTRRepository.GetGSTR2TDSReportDetails(obj);
            }
            return View(obj);
        }
        #endregion
        #region GSTR2 TDSA Upload
        public ActionResult GSTRTDSAUpload(GSTRUploadModel obj)
        {
            if (!PageNotAccess())
            {
                return RedirectToAction("PageNotFound", "Common");
            }
            if (obj.SearchMonth == 0)
                obj.SearchMonth = ((DateTime.Now.Month - 1) == 0 ? 12 : (DateTime.Now.Month - 1));
            if (obj.SearchFinYear == 0)
                obj.SearchFinYear = ((DateTime.Now.Month - 1) == 0 ? (DateTime.Now.Year - 1) : DateTime.Now.Year);
            if (obj.SearchGSTRTypeId == 0)
                obj.SearchGSTRTypeId = 6;
            ViewBag.SearchFinYear = new SelectList(SharedDropDown.GetGSTRYear().ToList(), "Value", "Text", obj.SearchFinYear);
            ViewBag.SearchMonth = new SelectList(SharedDropDown.GetFinancialMonth().ToList(), "Value", "Text", obj.SearchMonth);
            ViewBag.SearchGSTRTypeId = new SelectList(GSTRRepository.GetGSTRTypeMaster(), "GSTRTypeId", "GSTRType", obj.SearchGSTRTypeId);
            return View(obj);
        }
        [HttpPost]
        public ActionResult GSTRTDSAUpload(GSTRUploadModel obj, string ab)
        {
            List<GSTRExcelEList> result_1 = new List<GSTRExcelEList>();
            result_1 = ((List<GSTRExcelEList>)Session["GSTRTDSAList"]).ToList();

            int CreateBy = Convert.ToInt32(UserEntity.UserID);
            string IPAddress = OfficeEntity.IpAddress;

            TempData["Msg"] = GSTRRepository.UploadGSTRDataTDSA(obj, result_1, CreateBy, IPAddress);
            string CurrentURL = Request.UrlReferrer.AbsoluteUri;
            return Redirect(CurrentURL);
        }
        public ActionResult ReadExcelDocument_TDSA(int FinYear, int Month)
        {
            try
            {
                foreach (string files in Request.Files)
                {
                    var file = Request.Files[0];
                    if (file.ContentLength > 0)
                    {
                        HttpPostedFileBase upload = Request.Files[files] as HttpPostedFileBase;
                        DataTable dt = new DataTable();
                        Stream stream = upload.InputStream;
                        string filefullpath = Path.GetFullPath(upload.FileName);
                        IExcelDataReader reader = null;
                        if (upload.FileName.EndsWith(".xls"))
                        {
                            reader = ExcelReaderFactory.CreateBinaryReader(stream);
                            reader.IsFirstRowAsColumnNames = true;
                            reader.Read();
                            DataSet result = reader.AsDataSet();
                            reader.Close();
                            dt = result.Tables[0];
                        }
                        else if (upload.FileName.EndsWith(".xlsx"))
                        {

                            reader = ExcelReaderFactory.CreateOpenXmlReader(stream);
                            reader.IsFirstRowAsColumnNames = true;

                            DataSet result = reader.AsDataSet();
                            reader.Close();
                            dt = result.Tables[0];
                        }

                        List<GSTRExcelEList> objbgstrList = new List<GSTRExcelEList>();
                        GSTRExcelEList objbgstr;
                        for (int x = 0; x <= dt.Rows.Count - 1; x++)
                        {
                            string GSTINofDeductor = dt.Rows[x][0].ToString().Trim();  // GSTIN of supplier 
                            if (GSTINofDeductor != "")
                            {
                                objbgstr = new GSTRExcelEList();

                                objbgstr.GSTINofDeductor = GSTINofDeductor;
                                objbgstr.DeductorsName = dt.Rows[x][1].ToString().Trim();  // Trade/ Legal name of the Supplier     
                                objbgstr.TaxPeriodoforiginalGSTR7 = dt.Rows[x][2].ToString().Trim();  // Invoice type    
                                objbgstr.TaxPeriodofamendedGSTR7 = dt.Rows[x][3].ToString().Trim();  // Invoice type 
                                objbgstr.Taxable_Value = Convert.ToDecimal(dt.Rows[x][4].ToString().Trim());  // Taxable Value(₹)   
                                objbgstr.Tax_Amount_Integrated_Tax = Convert.ToDecimal(dt.Rows[x][5].ToString().Trim());  // Integrated Tax(₹) 
                                objbgstr.Tax_Amount_Central_Tax = Convert.ToDecimal(dt.Rows[x][6].ToString().Trim());  // Central Tax(₹) 
                                objbgstr.Tax_Amount_State_UT_tax = Convert.ToDecimal(dt.Rows[x][7].ToString().Trim());  // State / UT tax(₹)    


                                objbgstr.ExistsInvoice_number = 0;

                                objbgstrList.Add(objbgstr);
                            }
                        }

                        var GSTRDataList = GSTRRepository.GetGSTRTDSADetails();
                        for (int a = 0; a <= objbgstrList.Count - 1; a++)
                        {
                            string GSTINofDeductor = objbgstrList[a].GSTINofDeductor;
                            var exists = GSTRDataList.Where(x => x.GSTINofDeductor == GSTINofDeductor).FirstOrDefault();
                            objbgstrList[a].ExistsInvoice_number = exists == null ? 0 : 1;
                        }
                        var DataList_1 = objbgstrList.Where(x => x.ExistsInvoice_number == 0);
                        Session["GSTRTDSAList"] = DataList_1.ToList();
                        var DataListNotExists = objbgstrList.Where(x => x.ExistsInvoice_number == 1);

                        return Json(new { SuccessMessage = "Success Load", ErrorMessage = "Success", DataList = DataList_1, DataList1 = DataListNotExists }, JsonRequestBehavior.AllowGet);
                    }
                }
                return Json(new { SuccessMessage = "Error", ErrorMessage = "Error" }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { SuccessMessage = ex.Message, ErrorMessage = "Error" }, JsonRequestBehavior.AllowGet);
            }
        }
        #endregion
        #region GSTR2 TDSA Report
        public ActionResult GSTRTDSAReport(GSTRUploadModel obj)
        {
            if (!PageNotAccess())
            {
                return RedirectToAction("PageNotFound", "Common");
            }
            if (obj.SearchMonth == 0)
                obj.SearchMonth = ((DateTime.Now.Month - 1) == 0 ? 12 : (DateTime.Now.Month - 1));
            if (obj.SearchFinYear == 0)
                obj.SearchFinYear = ((DateTime.Now.Month - 1) == 0 ? (DateTime.Now.Year - 1) : DateTime.Now.Year);
            if (obj.SearchGSTRTypeId == 0)
                obj.SearchGSTRTypeId = 6;
            ViewBag.SearchFinYear = new SelectList(SharedDropDown.GetGSTRYear().ToList(), "Value", "Text", obj.SearchFinYear);
            ViewBag.SearchMonth = new SelectList(SharedDropDown.GetFinancialMonth().ToList(), "Value", "Text", obj.SearchMonth);
            ViewBag.SearchGSTRTypeId = new SelectList(GSTRRepository.GetGSTRTypeMaster(), "GSTRTypeId", "GSTRType", obj.SearchGSTRTypeId);
            if (obj.btnsearch == "Search")
            {
                obj = GSTRRepository.GetGSTR2TDSAReportDetails(obj);
            }
            return View(obj);
        }
        #endregion
        #region Claim Details
        public ActionResult ClaimDetails(ClaimDetailsModal obj)
        {

            if (obj.SearchMonth == 0)
                obj.SearchMonth = ((DateTime.Now.Month - 1) == 0 ? 12 : (DateTime.Now.Month - 1));
            if (obj.SearchFinYear == 0)
                obj.SearchFinYear = ((DateTime.Now.Month - 1) == 0 ? (DateTime.Now.Year - 1) : DateTime.Now.Year);

            if (obj.SearchGSTRTypeId == 0)
                obj.SearchGSTRTypeId = 1;
            ViewBag.SearchFinYear = new SelectList(SharedDropDown.GetGSTRYear().ToList(), "Value", "Text", obj.SearchFinYear);
            ViewBag.SearchMonth = new SelectList(SharedDropDown.GetFinancialMonth().ToList(), "Value", "Text", obj.SearchMonth);
            ViewBag.SearchGSTRTypeId = new SelectList(GSTRRepository.GetGSTRTypeMaster(), "GSTRTypeId", "GSTRType", obj.SearchGSTRTypeId);
            return View(obj);
        }
        [HttpPost]
        public ActionResult ClaimDetails(ClaimDetailsModal obj, string ab)
        {
            List<ClaimDetailListt> result_1 = new List<ClaimDetailListt>();
            result_1 = ((List<ClaimDetailListt>)Session["GSTRListClaimDetails"]).ToList();

            int UpdateBy = Convert.ToInt32(UserEntity.UserID);
            string IPAddress = OfficeEntity.IpAddress;

            using (var db = new HRDataEntities())
            {
                foreach (var item in result_1)
                {
                    var parameter = new object[] { obj.FinYear, obj.Month, item.Date, item.Type, item.Vender, item.Amount, item.Percent_CGST, item.Percent_IGST, item.Percent_SGST, item.CGST, item.IGST, item.SGST, item.Total, UserEntity.UserID, OfficeEntity.IpAddress, 1 };
                    var result = db.Database.SqlQuery<ClaimDetailListt>("Sp_UploadClaimDetails {0},{1},{2},{3},{4},{5},{6},{7},{8},{9},{10},{11},{12},{13},{14},{15}", parameter).FirstOrDefault();
                }
            }

            TempData["Msg"] = "Save successfully.";
            string CurrentURL = Request.UrlReferrer.AbsoluteUri;
            return Redirect(CurrentURL);
        }
        public ActionResult ClaimDetails_Documents(int FinYear, int Month)
        {
            try
            {
                foreach (string files in Request.Files)
                {
                    var file = Request.Files[0];
                    if (file.ContentLength > 0)
                    {
                        HttpPostedFileBase upload = Request.Files[files] as HttpPostedFileBase;
                        DataTable dt = new DataTable();
                        Stream stream = upload.InputStream;
                        string filefullpath = Path.GetFullPath(upload.FileName);
                        IExcelDataReader reader = null;
                        if (upload.FileName.EndsWith(".xls"))
                        {
                            reader = ExcelReaderFactory.CreateBinaryReader(stream);
                            reader.IsFirstRowAsColumnNames = true;
                            reader.Read();
                            DataSet result = reader.AsDataSet();
                            reader.Close();
                            dt = result.Tables[0];
                        }
                        else if (upload.FileName.EndsWith(".xlsx"))
                        {

                            reader = ExcelReaderFactory.CreateOpenXmlReader(stream);
                            reader.IsFirstRowAsColumnNames = true;

                            DataSet result = reader.AsDataSet();
                            reader.Close();
                            dt = result.Tables[0];
                        }

                        List<ClaimDetailListt> objbgstrList = new List<ClaimDetailListt>();
                        ClaimDetailListt objbgstr;
                        for (int x = 0; x <= dt.Rows.Count - 1; x++)
                        {
                            if ((dt.Rows[x][0] == System.DBNull.Value && dt.Rows[x][1] == System.DBNull.Value
                                 && dt.Rows[x][2] == System.DBNull.Value
                                  && dt.Rows[x][3] == System.DBNull.Value
                                   && dt.Rows[x][4] == System.DBNull.Value
                                    && dt.Rows[x][5] == System.DBNull.Value
                                     && dt.Rows[x][6] == System.DBNull.Value
                                      && dt.Rows[x][7] == System.DBNull.Value
                                       && dt.Rows[x][8] == System.DBNull.Value
                                        && dt.Rows[x][9] == System.DBNull.Value
                                         && dt.Rows[x][10] == System.DBNull.Value))
                                continue;
                            else
                            {
                                string Type = dt.Rows[x][1].ToString().Trim();  // Type 

                                objbgstr = new ClaimDetailListt();

                                objbgstr.Date = Convert.ToDateTime(dt.Rows[x][0].ToString().Trim(), culture);
                                objbgstr.DateNew = Convert.ToDateTime(dt.Rows[x][0].ToString().Trim(), culture).ToString("dd-MM-yyyy");
                                objbgstr.Type = Type;                                                        // Type(?)
                                objbgstr.Vender = dt.Rows[x][2].ToString().Trim();                           // Vender(?)    

                                if (!string.IsNullOrEmpty(dt.Rows[x][3].ToString().Trim()))
                                    objbgstr.Amount = Convert.ToDecimal(dt.Rows[x][3].ToString().Trim());        // Amount(?)   
                                if (!string.IsNullOrEmpty(dt.Rows[x][4].ToString().Trim()))
                                    objbgstr.Percent_CGST = Convert.ToDecimal(dt.Rows[x][4].ToString().Trim());  // Percent_CGST(?) 
                                if (!string.IsNullOrEmpty(dt.Rows[x][5].ToString().Trim()))
                                    objbgstr.Percent_IGST = Convert.ToDecimal(dt.Rows[x][5].ToString().Trim());  // Percent_IGST(?) 
                                if (!string.IsNullOrEmpty(dt.Rows[x][6].ToString().Trim()))
                                    objbgstr.Percent_SGST = Convert.ToDecimal(dt.Rows[x][6].ToString().Trim());  // Percent_SGST(?) 
                                if (!string.IsNullOrEmpty(dt.Rows[x][7].ToString().Trim()))
                                    objbgstr.CGST = Convert.ToDecimal(dt.Rows[x][7].ToString().Trim());          // CGST(?)         
                                if (!string.IsNullOrEmpty(dt.Rows[x][8].ToString().Trim()))
                                    objbgstr.IGST = Convert.ToDecimal(dt.Rows[x][8].ToString().Trim());          // IGST(?)         
                                if (!string.IsNullOrEmpty(dt.Rows[x][9].ToString().Trim()))
                                    objbgstr.SGST = Convert.ToDecimal(dt.Rows[x][9].ToString().Trim());          // SGST(?)         
                                if (!string.IsNullOrEmpty(dt.Rows[x][10].ToString().Trim()))
                                    objbgstr.Total = Convert.ToDecimal(dt.Rows[x][10].ToString().Trim());        // Total(?)        


                                objbgstr.ExistsInvoice_number_Claim = 0;

                                objbgstrList.Add(objbgstr);
                            }
                        }
                        var DataList_1 = objbgstrList;
                        Session["GSTRListClaimDetails"] = DataList_1.ToList();

                        return Json(new { SuccessMessage = "Success Load", ErrorMessage = "Success", DataList = DataList_1 }, JsonRequestBehavior.AllowGet);
                    }
                }
                return Json(new { SuccessMessage = "Error", ErrorMessage = "Error" }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { SuccessMessage = ex.Message, ErrorMessage = "Error" }, JsonRequestBehavior.AllowGet);
            }
        }
        #endregion
        #region GSTR LinK
        public ActionResult GSTR_LinK(GSTR_LinK_Modal obj)
        {
            if (obj.SearchMonth == 0)
                obj.SearchMonth = ((DateTime.Now.Month) == 0 ? 12 : (DateTime.Now.Month));
            if (obj.SearchFinYear == 0)
                obj.SearchFinYear = ((DateTime.Now.Month - 1) == 0 ? (DateTime.Now.Year - 1) : DateTime.Now.Year);


            ViewBag.SearchFinYear = new SelectList(SharedDropDown.GetGSTRYear().ToList(), "Value", "Text", obj.SearchFinYear);
            ViewBag.SearchMonth = new SelectList(SharedDropDown.GetFinancialMonth().ToList(), "Value", "Text", obj.SearchMonth);


            if (obj.btnsearch == "Search")
            {
                using (var db = new HRDataEntities())
                {
                    var parameters = new object[] { obj.SearchFinYear, obj.SearchMonth };
                    obj.GSTRLINKDetailsList = db.Database.SqlQuery<GSTRLINKList>("Sp_GetGSTRB2BReportDetail_New {0},{1}", parameters).ToList();

                    var parameter = new object[] { obj.SearchFinYear, obj.SearchMonth };
                    obj.ClaimDetailsList = db.Database.SqlQuery<ClaimsList>("Sp_SelectClaimDetails {0},{1}", parameter).ToList();

                    var parameter_1 = new object[] { obj.SearchFinYear, obj.SearchMonth };
                    obj.UploadGSTRDetailsList = db.Database.SqlQuery<UploadGSTRList>("Sp_SelectGSTRLINKDetails {0},{1}", parameter_1).ToList();
                }
            }

            return View(obj);
        }
        [HttpPost]
        public ActionResult GSTR_LinK(GSTR_LinK_Modal obj, string ab)
        {
            UploadGSTRList item = new UploadGSTRList();

            foreach (var item1 in obj.GSTRLINKDetailsList)
            {
                if (item1.GSTR2B2BId_New == obj.GSTRLINKID)
                {
                    item.GSTRLINKID = item1.GSTR2B2BId_New;
                    item.GSTINofSupplier = item1.GSTINofSupplier;
                    item.Trade_Legal_name_of_the_Supplier = item1.Trade_Legal_name_of_the_Supplier;
                    item.IInvoice_number = item1.IInvoice_number;
                    item.Invoice_Date = item1.Invoice_Date;
                    item.Invoice_Value = item1.Invoice_Value;
                    item.Taxable_Value = item1.Taxable_Value;
                    item.Integrated_Tax = item1.Integrated_Tax;
                    item.Central_Tax = item1.Central_Tax;
                    item.State_UT_tax = item1.State_UT_tax;
                    item.Claim_Cess = item1.Claim_Cess;
                }
            }
            foreach (var item1 in obj.ClaimDetailsList)
            {
                if (item1.ClaimID == obj.ClaimID)
                {
                    item.ClaimID = item1.ClaimID;
                    item.Date = item1.Date;
                    item.Type = item1.Type;
                    item.Vender = item1.Vender;
                    item.Amount = item1.Amount;
                    item.Percent_CGST = item1.Percent_CGST;
                    item.Percent_IGST = item1.Percent_IGST;
                    item.Percent_SGST = item1.Percent_SGST;
                    item.CGST = item1.CGST;
                    item.IGST = item1.IGST;
                    item.SGST = item1.SGST;
                    item.Total = item1.Total;
                }
            }

            int UpdateBy = Convert.ToInt32(UserEntity.UserID);
            string IPAddress = OfficeEntity.IpAddress;

            using (var db = new HRDataEntities())
            {
                var parameter = new object[] { obj.FinYear, obj.Month, obj.GSTRLINKID,
                    item.GSTINofSupplier, item.Trade_Legal_name_of_the_Supplier, item.IInvoice_number, item.Invoice_Date, item.Invoice_Value, item.Taxable_Value, item.Integrated_Tax, item.Central_Tax, item.State_UT_tax,item.Claim_Cess,
                    obj.ClaimID,item.Date, item.Type, item.Vender, item.Amount, item.Percent_CGST, item.Percent_IGST, item.Percent_SGST, item.CGST, item.IGST, item.SGST, item.Total, UserEntity.UserID, OfficeEntity.IpAddress, 1 };
                var result = db.Database.SqlQuery<UploadGSTRList>("Sp_UploadGSTRLINK {0},{1},{2},{3},{4},{5},{6},{7},{8},{9},{10},{11},{12},{13},{14},{15},{16},{17},{18},{19},{20},{21},{22},{23},{24},{25},{26},{27}", parameter).FirstOrDefault();
            }

            TempData["Msg"] = "GSTR LinK successfully.";
            string CurrentURL = Request.UrlReferrer.AbsoluteUri;
            return Redirect(CurrentURL);
        }

        #endregion
        #region GSTR2 B2B Report New
        public ActionResult GSTRB2BReportNew(GSTRUploadModel obj)
        {
            //if (!PageNotAccess())
            //{
            //    return RedirectToAction("PageNotFound", "Common");
            //}
            //if (obj.SearchMonth == 0)
            //    obj.SearchMonth = ((DateTime.Now.Month - 1) == 0 ? 12 : (DateTime.Now.Month - 1));
            if (obj.SearchFinYear == 0)
                obj.SearchFinYear = ((DateTime.Now.Month - 1) == 0 ? (DateTime.Now.Year - 1) : DateTime.Now.Year);
            if (obj.SearchGSTRTypeId == 0)
                obj.SearchGSTRTypeId = 1;
            ViewBag.SearchFinYear = new SelectList(SharedDropDown.GetGSTRYear().ToList(), "Value", "Text", obj.SearchFinYear);
            ViewBag.SearchMonth = new SelectList(SharedDropDown.GetFinancialMonthWithZero().ToList(), "Value", "Text", obj.SearchMonth);
            ViewBag.SearchGSTRTypeId = new SelectList(GSTRRepository.GetGSTRTypeMaster(), "GSTRTypeId", "GSTRType", obj.SearchGSTRTypeId);
            if (obj.btnsearch == "Search")
            {
                obj = GSTRRepository.GetGSTR2B2BReportDetailsNew(obj);
            }
            return View(obj);
        }
        #endregion
        #region GST Excel Report Upload
        public ActionResult GSTExcelReport_Upload(GSTRUploadModel obj)
        {
            //if (!PageNotAccess())
            //{
            //    return RedirectToAction("PageNotFound", "Common");
            //}

            if (obj.SearchMonth == 0)
                obj.SearchMonth = ((DateTime.Now.Month - 1) == 0 ? 12 : (DateTime.Now.Month - 1));
            if (obj.SearchFinYear == 0)
                obj.SearchFinYear = ((DateTime.Now.Month - 1) == 0 ? (DateTime.Now.Year - 1) : DateTime.Now.Year);

            ViewBag.SearchFinYear = new SelectList(SharedDropDown.GetGSTRYear().ToList(), "Value", "Text", obj.SearchFinYear);
            ViewBag.SearchMonth = new SelectList(SharedDropDown.GetFinancialMonth().ToList(), "Value", "Text", obj.SearchMonth);
            ViewBag.ExcelHeading = new SelectList(SharedDropDown.GetGSTExcelReport_Heading().ToList(), "Value", "Text", obj.ExcelHeading);

            return View(obj);
        }
        [HttpPost]
        public ActionResult GSTExcelReport_Upload(GSTRUploadModel obj, string ab)
        {
            List<GSTExcelReportList> result_1 = new List<GSTExcelReportList>();
            result_1 = ((List<GSTExcelReportList>)Session["GSTRList"]).ToList();

            int CreateBy = Convert.ToInt32(UserEntity.UserID);
            string IPAddress = OfficeEntity.IpAddress;

            TempData["Msg"] = GSTRRepository.UploadGSTRDataForExcel(obj, result_1, CreateBy, IPAddress);
            string CurrentURL = Request.UrlReferrer.AbsoluteUri;
            return Redirect(CurrentURL);
        }
        public ActionResult ReadExcelDocument_GST( int FinYear, int Month)
        {
            try
            {
                string ErrorMsg = "";
                if (Month == 1 || Month == 2 || Month == 3)
                {
                    DateTime UploadDate = Convert.ToDateTime("01-" + Convert.ToString(Month) + "-" + Convert.ToString(FinYear + 1), culture);
                    DateTime CurrentDate = Convert.ToDateTime("01-" + Convert.ToString(DateTime.Now.Month) + "-" + Convert.ToString(DateTime.Now.Year), culture);
                    if (UploadDate > CurrentDate)
                        ErrorMsg = "Date not Allowed";
                }
                else
                {
                    DateTime UploadDate = Convert.ToDateTime("01-" + Convert.ToString(Month) + "-" + Convert.ToString(FinYear), culture);
                    DateTime CurrentDate = Convert.ToDateTime("01-" + Convert.ToString(DateTime.Now.Month) + "-" + Convert.ToString(DateTime.Now.Year), culture);
                    if (UploadDate > CurrentDate)
                        ErrorMsg = "Date not Allowed";
                }
                if (ErrorMsg == "")
                {
                    foreach (string files in Request.Files)
                    {
                        var file = Request.Files[0];
                        if (file.ContentLength > 0)
                        {
                            HttpPostedFileBase upload = Request.Files[files] as HttpPostedFileBase;
                            DataTable dt = new DataTable();
                            Stream stream = upload.InputStream;
                            string filefullpath = Path.GetFullPath(upload.FileName);
                            IExcelDataReader reader = null;
                            if (upload.FileName.EndsWith(".xls"))
                            {
                                reader = ExcelReaderFactory.CreateBinaryReader(stream);
                                reader.IsFirstRowAsColumnNames = true;
                                reader.Read();
                                DataSet result = reader.AsDataSet();
                                reader.Close();
                                dt = result.Tables[0];
                            }
                            else if (upload.FileName.EndsWith(".xlsx"))
                            {

                                reader = ExcelReaderFactory.CreateOpenXmlReader(stream);
                                reader.IsFirstRowAsColumnNames = true;

                                DataSet result = reader.AsDataSet();
                                reader.Close();
                                dt = result.Tables[0];
                            }

                            //foreach (DataRow row in dt.Rows)
                            //{
                            //    foreach (DataColumn column in dt.Columns)
                            //    {
                            //        var Heading_Total = column.ColumnName;
                            //    }
                            //}

                            dt.Columns.Add("Invoice_Date_Str");

                            foreach (DataRow dr in dt.Rows)
                            {
                                dr["Invoice_Date_Str"] = string.Format("{0:dd/MM/yyyy}", dr["Invoice Date"]);
                            }
                           
                            List<GSTExcelReportList> objbgstrList = new List<GSTExcelReportList>();
                            GSTExcelReportList objbgstr;
                            for (int x = 0; x <= dt.Rows.Count - 1; x++)
                            {
                                string GST_Supplier_Name = dt.Rows[x]["Supplier Name"].ToString().Trim();  // GSTIN of supplier 

                                if (GST_Supplier_Name != "")
                                {
                                    objbgstr = new GSTExcelReportList();
                                    objbgstr.GST_details_Supplier_Name = GST_Supplier_Name;
                                    objbgstr.GST_details_GSTIN = dt.Rows[x]["GSTIN"].ToString().Trim(); 
                                    objbgstr.GST_details_Get_in_period = dt.Rows[x]["Get in period"].ToString().Trim(); 
                                    objbgstr.GST_details_Reconcile_in_period = dt.Rows[x]["Reconcile in period"].ToString().Trim();
                                    objbgstr.GST_details_Invoice_No = dt.Rows[x]["Invoice No"].ToString().Trim(); 
                                    objbgstr.GST_details_State = dt.Rows[x]["State"].ToString().Trim(); 
                                    objbgstr.GST_details_POS = dt.Rows[x]["POS"].ToString().Trim(); 
                                    objbgstr.GST_details_Invoice_Date = Convert.ToDateTime(dt.Rows[x]["Invoice Date"].ToString().Trim(), culture); 
                                    objbgstr.GST_details_Invoice_Date_Str = dt.Rows[x]["Invoice_Date_Str"].ToString().Trim();  
                                    objbgstr.GST_details_Invoice_Value = Convert.ToDecimal(dt.Rows[x]["Invoice Value"].ToString().Trim()); 
                                    objbgstr.GST_details_Taxable_Value = Convert.ToDecimal(dt.Rows[x]["Taxable Value"].ToString().Trim()); 
                                    objbgstr.GST_details_IGST = Convert.ToDecimal(dt.Rows[x]["IGST"].ToString().Trim());  
                                    objbgstr.GST_details_CGST = Convert.ToDecimal(dt.Rows[x]["CGST"].ToString().Trim()); 
                                    objbgstr.GST_details_SGST = Convert.ToDecimal(dt.Rows[x]["SGST"].ToString().Trim()); 
                                    objbgstr.GST_details_CESS = Convert.ToDecimal(dt.Rows[x]["CESS"].ToString().Trim()); 
                                    objbgstr.GST_details_CFS = dt.Rows[x]["CFS"].ToString().Trim();  
                                    objbgstr.GST_details_RC = dt.Rows[x]["RC"].ToString().Trim();  
                                    objbgstr.GST_details_Remark_Matching_Criteria = dt.Rows[x]["Remark/Matching Criteria"].ToString().Trim();  

                                    objbgstrList.Add(objbgstr);
                                }
                            }

                            var GSTRDataList = GSTRRepository.GetGSTExcelReportDetails(FinYear);
                            for (int a = 0; a <= objbgstrList.Count - 1; a++)
                            {
                                string GSTINofSupplier = objbgstrList[a].GST_details_Supplier_Name;
                                string Invoice_details_Invoice_number = objbgstrList[a].GST_details_Invoice_No;
                                var exists = GSTRDataList.Where(x => x.SupplierName == GSTINofSupplier && x.Invoice_No == Invoice_details_Invoice_number).FirstOrDefault();
                                objbgstrList[a].ExistsInvoice_number = exists == null ? 0 : 1;
                            }
                            var DataList_1 = objbgstrList.Where(x => x.ExistsInvoice_number == 0);
                            Session["GSTRList"] = DataList_1.ToList();
                            var DataListNotExists = objbgstrList.Where(x => x.ExistsInvoice_number == 1);

                            return Json(new { SuccessMessage = "Success Load", ErrorMessage = "Success", DataList = DataList_1, DataList1 = DataListNotExists }, JsonRequestBehavior.AllowGet);
                        }
                    }
                }
                else
                {
                    return Json(new { SuccessMessage = "Error1", ErrorMessage = ErrorMsg }, JsonRequestBehavior.AllowGet);
                }

                return Json(new { SuccessMessage = "Error", ErrorMessage = "Error" }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { SuccessMessage = ex.Message, ErrorMessage = "Error" }, JsonRequestBehavior.AllowGet);
            }
        }
        #endregion
        #region GST Excel Report 
        public ActionResult GSTExcelReport(GSTRUploadModel obj)
        {
            //if (!PageNotAccess())
            //{
            //    return RedirectToAction("PageNotFound", "Common");
            //}
            //if (obj.SearchMonth == 0)
            //    obj.SearchMonth = ((DateTime.Now.Month - 1) == 0 ? 12 : (DateTime.Now.Month - 1));
            if (obj.SearchFinYear == 0)
                obj.SearchFinYear = ((DateTime.Now.Month - 1) == 0 ? (DateTime.Now.Year - 1) : DateTime.Now.Year);
            
            ViewBag.SearchFinYear = new SelectList(SharedDropDown.GetGSTRYear().ToList(), "Value", "Text", obj.SearchFinYear);
            ViewBag.SearchMonth = new SelectList(SharedDropDown.GetFinancialMonthWithZero().ToList(), "Value", "Text", obj.SearchMonth);

            if (obj.btnsearch == "Search")
            {
                obj = GSTRRepository.GetGSTExcelReportDetails(obj);
            }
            return View(obj);
        }
        #endregion
        #region GST Telly Report Upload
        public ActionResult GSTTellyReport_Upload(GSTRUploadModel obj)
        {
            //if (!PageNotAccess())
            //{
            //    return RedirectToAction("PageNotFound", "Common");
            //}

            if (obj.SearchMonth == 0)
                obj.SearchMonth = ((DateTime.Now.Month - 1) == 0 ? 12 : (DateTime.Now.Month - 1));
            if (obj.SearchFinYear == 0)
                obj.SearchFinYear = ((DateTime.Now.Month - 1) == 0 ? (DateTime.Now.Year - 1) : DateTime.Now.Year);

            ViewBag.SearchFinYear = new SelectList(SharedDropDown.GetGSTRYear().ToList(), "Value", "Text", obj.SearchFinYear);
            ViewBag.SearchMonth = new SelectList(SharedDropDown.GetFinancialMonth().ToList(), "Value", "Text", obj.SearchMonth);

            return View(obj);
        }
        [HttpPost]
        public ActionResult GSTTellyReport_Upload(GSTRUploadModel obj, string ab)
        {
            List<GSTTellyReportList> result_1 = new List<GSTTellyReportList>();
            result_1 = ((List<GSTTellyReportList>)Session["GSTRList"]).ToList();

            int CreateBy = Convert.ToInt32(UserEntity.UserID);
            string IPAddress = OfficeEntity.IpAddress;

            TempData["Msg"] = GSTRRepository.UploadGSTRDataForTelly(obj, result_1, CreateBy, IPAddress);
            string CurrentURL = Request.UrlReferrer.AbsoluteUri;
            return Redirect(CurrentURL);
        }
        public ActionResult ReadTellyDocument_GST(int FinYear, int Month)
        {
            try
            {
                string ErrorMsg = "";
                if (Month == 1 || Month == 2 || Month == 3)
                {
                    DateTime UploadDate = Convert.ToDateTime("01-" + Convert.ToString(Month) + "-" + Convert.ToString(FinYear + 1), culture);
                    DateTime CurrentDate = Convert.ToDateTime("01-" + Convert.ToString(DateTime.Now.Month) + "-" + Convert.ToString(DateTime.Now.Year), culture);
                    if (UploadDate > CurrentDate)
                        ErrorMsg = "Date not Allowed";
                }
                else
                {
                    DateTime UploadDate = Convert.ToDateTime("01-" + Convert.ToString(Month) + "-" + Convert.ToString(FinYear), culture);
                    DateTime CurrentDate = Convert.ToDateTime("01-" + Convert.ToString(DateTime.Now.Month) + "-" + Convert.ToString(DateTime.Now.Year), culture);
                    if (UploadDate > CurrentDate)
                        ErrorMsg = "Date not Allowed";
                }

                if (ErrorMsg == "")
                {
                    foreach (string files in Request.Files)
                    {
                        var file = Request.Files[0];
                        if (file.ContentLength > 0)
                        {
                            HttpPostedFileBase upload = Request.Files[files] as HttpPostedFileBase;
                            DataTable dt = new DataTable();
                            Stream stream = upload.InputStream;
                            string filefullpath = Path.GetFullPath(upload.FileName);
                            IExcelDataReader reader = null;
                            if (upload.FileName.EndsWith(".xls"))
                            {
                                reader = ExcelReaderFactory.CreateBinaryReader(stream);
                                reader.IsFirstRowAsColumnNames = true;
                                reader.Read();
                                DataSet result = reader.AsDataSet();
                                reader.Close();
                                dt = result.Tables[0];
                            }
                            else if (upload.FileName.EndsWith(".xlsx"))
                            {

                                reader = ExcelReaderFactory.CreateOpenXmlReader(stream);
                                reader.IsFirstRowAsColumnNames = true;

                                DataSet result = reader.AsDataSet();
                                reader.Close();
                                dt = result.Tables[0];
                            }

                            dt.Columns.Add("Invoice_Date_Str");

                            foreach (DataRow dr in dt.Rows)
                            {
                                dr["Invoice_Date_Str"] = string.Format("{0:dd/MM/yyyy}", dr["Date"]);
                            }

                            List<GSTTellyReportList> objbgstrList = new List<GSTTellyReportList>();
                            GSTTellyReportList objbgstr;
                            for (int x = 0; x <= dt.Rows.Count - 1; x++)
                            {
                                string GST_details_Particulars = dt.Rows[x]["Particulars"].ToString().Trim();  // GSTIN of supplier 

                                if (GST_details_Particulars != "")
                                {
                                    objbgstr = new GSTTellyReportList();
                                    objbgstr.GST_details_Invoice_Date = Convert.ToDateTime(dt.Rows[x]["Date"].ToString().Trim(), culture);
                                    objbgstr.GST_details_Invoice_Date_Str = dt.Rows[x]["Invoice_Date_Str"].ToString().Trim();
                                    objbgstr.GST_details_Particulars = GST_details_Particulars;
                                    objbgstr.GST_details_Voucher_Type = dt.Rows[x]["Voucher Type"].ToString().Trim();
                                    objbgstr.GST_details_Vouher_Number = Convert.ToInt32(dt.Rows[x]["Vch No."].ToString().Trim());
                                    objbgstr.GST_details_Voucher_Reffrence = dt.Rows[x]["Voucher Ref."].ToString().Trim();
                                    objbgstr.GST_details_Sales_Tax_Number = dt.Rows[x]["Sales Tax No."].ToString().Trim();
                                    if (dt.Rows[x]["Gross Total"].ToString().Trim() != "")
                                        objbgstr.GST_details_Gross_Total = Convert.ToDecimal(dt.Rows[x]["Gross Total"].ToString().Trim());
                                    if (dt.Rows[x]["Purchase - IT Products"].ToString().Trim() != "")
                                        objbgstr.GST_details_Purchase_IT_Products = Convert.ToDecimal(dt.Rows[x]["Purchase - IT Products"].ToString().Trim());
                                    if (dt.Rows[x]["SGST - Input"].ToString().Trim() != "")
                                        objbgstr.GST_details_SGST_Input = Convert.ToDecimal(dt.Rows[x]["SGST - Input"].ToString().Trim());
                                    if (dt.Rows[x]["CGST - Input"].ToString().Trim() != "")
                                        objbgstr.GST_details_CGST_Input = Convert.ToDecimal(dt.Rows[x]["CGST - Input"].ToString().Trim());
                                    if (dt.Rows[x]["Round Off"].ToString().Trim() != "")
                                        objbgstr.GST_details_Round_Off = Convert.ToDecimal(dt.Rows[x]["Round Off"].ToString().Trim());
                                    if (dt.Rows[x]["Purchase - Domain"].ToString().Trim() != "")
                                        objbgstr.GST_details_Purchase_Domain = Convert.ToDecimal(dt.Rows[x]["Purchase - Domain"].ToString().Trim());
                                    if (dt.Rows[x]["IGST - Input"].ToString().Trim() != "")
                                        objbgstr.GST_details_IGST_Input = Convert.ToDecimal(dt.Rows[x]["IGST - Input"].ToString().Trim());
                                    if (dt.Rows[x]["Purchase - Technical Services"].ToString().Trim() != "")
                                        objbgstr.GST_details_Purchase_Technical_Services = Convert.ToDecimal(dt.Rows[x]["Purchase - Technical Services"].ToString().Trim());

                                    objbgstrList.Add(objbgstr);
                                }
                            }

                            var GSTRDataList = GSTRRepository.GetGSTExcelReportDetails(FinYear);
                            for (int a = 0; a <= objbgstrList.Count - 1; a++)
                            {
                                string GSTINofSupplier = objbgstrList[a].GST_details_Particulars;
                                string Invoice_details_Invoice_number = objbgstrList[a].GST_details_Voucher_Reffrence;
                                var exists = GSTRDataList.Where(x => x.SupplierName == GSTINofSupplier && x.Invoice_No == Invoice_details_Invoice_number).FirstOrDefault();
                                objbgstrList[a].ExistsInvoice_number = exists == null ? 0 : 1;
                            }
                            var DataList_1 = objbgstrList.Where(x => x.ExistsInvoice_number == 0);
                            Session["GSTRList"] = DataList_1.ToList();
                            var DataListNotExists = objbgstrList.Where(x => x.ExistsInvoice_number == 1);

                            return Json(new { SuccessMessage = "Success Load", ErrorMessage = "Success", DataList = DataList_1, DataList1 = DataListNotExists }, JsonRequestBehavior.AllowGet);
                        }
                    }
                }
                else
                {
                    return Json(new { SuccessMessage = "Error1", ErrorMessage = ErrorMsg }, JsonRequestBehavior.AllowGet);
                }
                return Json(new { SuccessMessage = "Error", ErrorMessage = "Error" }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { SuccessMessage = ex.Message, ErrorMessage = "Error" }, JsonRequestBehavior.AllowGet);
            }
        }
        #endregion
        #region GST Telly Report 
        public ActionResult GSTTellytReport(GSTRUploadModel obj)
        {
            //if (!PageNotAccess())
            //{
            //    return RedirectToAction("PageNotFound", "Common");
            //}
            //if (obj.SearchMonth == 0)
            //    obj.SearchMonth = ((DateTime.Now.Month - 1) == 0 ? 12 : (DateTime.Now.Month - 1));
            if (obj.SearchFinYear == 0)
                obj.SearchFinYear = ((DateTime.Now.Month - 1) == 0 ? (DateTime.Now.Year - 1) : DateTime.Now.Year);

            ViewBag.SearchFinYear = new SelectList(SharedDropDown.GetGSTRYear().ToList(), "Value", "Text", obj.SearchFinYear);
            ViewBag.SearchMonth = new SelectList(SharedDropDown.GetFinancialMonthWithZero().ToList(), "Value", "Text", obj.SearchMonth);

            if (obj.btnsearch == "Search")
            {
                obj = GSTRRepository.GetGSTTellyReportDetails(obj);
            }
            return View(obj);
        }
        #endregion

    }
}