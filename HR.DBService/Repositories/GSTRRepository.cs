using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.IO;
using System.Configuration;
using System.Collections;
using System.Security.Cryptography;
using System.Globalization;
using HRModel;
using HR.DataBase;
using HR.SharedService;
using HRModel.ProfileInfo;
using System.Data.Entity;
using HRModel.Admin;
using System.Web.Mvc;
using HRModel.GSTR;

namespace HR.DBService.Repositories
{
    public class GSTRRepository
    {
        IFormatProvider culture = new CultureInfo("en-GB", true);
        HRDataEntities db = new HRDataEntities();
        string result = string.Empty;
        #region GSTRType
        public GSTRTypeModel GetGSTRType(string GSTRType)
        {
            GSTRTypeModel obj = new GSTRTypeModel();
            var D1 = db.SP_GetGSTRType(GSTRType).ToList();
            obj.GSTRTypeList = (from s in D1
                                    select new GSTRTypeDetail
                                    {
                                        GSTRTypeId = s.GSTRTypeId,
                                        GSTRType = s.GSTRType,
                                        CreateBy = s.CreateBy,
                                        CreateOn = (DateTime)s.CreateDate,
                                        CreateByName = s.CreateByName
                                    }).ToList();
            obj.GSTRTypeS = GSTRType;
            return obj;
        }
        public string CreateGSTRType(string GSTRType, int? CreateBy, string IpAddress)
        {
            var Check = db.tbl_GSTRTypeMaster.Where(x => x.GSTRType == GSTRType).FirstOrDefault();
            if (Check != null)
                result = "GSTR Type already exist";
            else
            {
                tbl_GSTRTypeMaster obj = new tbl_GSTRTypeMaster();
                obj.GSTRType = GSTRType;
                obj.CreateBy = CreateBy;
                obj.CreateDate = DateTime.Now;
                obj.IPAddress = IpAddress;
                db.tbl_GSTRTypeMaster.Add(obj);
                db.SaveChanges();
                result = CommonMessage.Save;
                result = "GSTR Type Save Successfully";
            }
            return result;
        }
        public string UpdateGSTRType(int GSTRTypeId, string GSTRType, int? CreateBy, string IpAddress)
        {
            var Check = db.tbl_GSTRTypeMaster.Where(x => x.GSTRType == GSTRType && x.GSTRTypeId != GSTRTypeId).FirstOrDefault();
            if (Check != null)
                result = "GSTR Type Name already exist";
            if (Check == null)
            {
                var Update = db.tbl_GSTRTypeMaster.Where(x => x.GSTRTypeId == GSTRTypeId).FirstOrDefault();
                Update.GSTRType = GSTRType;
                db.Entry(Update).State = EntityState.Modified;
                db.SaveChanges();
                result = "GSTR Type Updated Successfully";
            }
            return result;
        }
        public GSTRTypeModel GetGSTRTypeById(int GSTRTypeId)
        {
            GSTRTypeModel obj = new GSTRTypeModel();
            obj = db.tbl_GSTRTypeMaster.Where(x => x.GSTRTypeId == GSTRTypeId).Select(y => new GSTRTypeModel { GSTRTypeId = y.GSTRTypeId, GSTRType = y.GSTRType }).FirstOrDefault();
            return obj;
        }       
        #endregion
        #region GSTR B2B Upload
        public List<GSTRType_E> GetGSTRTypeMaster()
        {
            var result = db.Database.SqlQuery<GSTRType_E>("Sp_GetGSTRTypeMaster").ToList();
            return result;
        }
        public List<GSTRD_E> GetGSTRB2BDetails(int FinYear)
        {
            var result = db.Database.SqlQuery<GSTRD_E>("select GSTR2B2BId,GSTINofSupplier,Invoice_details_Invoice_number from tbl_GSTR2B2B where FinYear="+ FinYear).ToList();
            return result;
        }
        public List<GSTRD_E> GetGSTExcelReportDetails(int FinYear)
        {
            var result = db.Database.SqlQuery<GSTRD_E>("select GST_Id,SupplierName,Invoice_No from tbl_GST_EXCEL_REPORT where FinYear=" + FinYear).ToList();
            return result;
        }
        public List<GSTRD_E> GetGSTTellyReportDetails(int FinYear)
        {
            var result = db.Database.SqlQuery<GSTRD_E>("select GST_Id,Particulars,Voucher_Reffrence from tbl_GST_TALLY_REPORT where FinYear=" + FinYear).ToList();
            return result;
        }
        public string UploadGSTRDataB2B(GSTRUploadModel obj, List<GSTRExcelEList> result_1,int CreateBy,string IPAddress)
        {
            foreach (var item in result_1)
            {
                int FinYear = obj.FinYear;
                int Month = obj.Month;
                int GSTRTypeId = obj.GSTRTypeId;
                string GSTINofSupplier = item.GSTINofSupplier;
                string Trade_Legal_name_of_the_Supplier = item.Trade_Legal_name_of_the_Supplier;
                string Invoice_details_Invoice_number = item.Invoice_details_Invoice_number;
                string Invoice_details_Invoice_type = item.Invoice_details_Invoice_type;
                DateTime? Invoice_details_Invoice_Date = item.Invoice_details_Invoice_Date;
                decimal? Invoice_details_Invoice_Value = item.Invoice_details_Invoice_Value;
                string Place_of_supply = item.Place_of_supply;
                string Supply_Attract_Reverse_Charge = item.Supply_Attract_Reverse_Charge;
                decimal? Rate_Per = item.Rate_Per;
                decimal? Taxable_Value = item.Taxable_Value;
                decimal? Tax_Amount_Integrated_Tax = item.Tax_Amount_Integrated_Tax;
                decimal? Tax_Amount_Central_Tax = item.Tax_Amount_Central_Tax;
                decimal? Tax_Amount_State_UT_tax = item.Tax_Amount_State_UT_tax;
                decimal? Tax_Amount_Cess = item.Tax_Amount_Cess;
                string Counter_Party_Return_status = item.Counter_Party_Return_status;              
                int Flag = 1;

                var parameters = new object[] { FinYear,Month,GSTRTypeId,GSTINofSupplier,Trade_Legal_name_of_the_Supplier,Invoice_details_Invoice_number,
                    Invoice_details_Invoice_type,Invoice_details_Invoice_Date,Invoice_details_Invoice_Value,Place_of_supply,Supply_Attract_Reverse_Charge,
                    Rate_Per,Taxable_Value,Tax_Amount_Integrated_Tax,Tax_Amount_Central_Tax,Tax_Amount_State_UT_tax,Tax_Amount_Cess,
                    Counter_Party_Return_status,CreateBy,IPAddress,Flag};
                var GSTRDataList = db.Database.SqlQuery<GSTRD_E>("Sp_UploadGSTR2B2B {0},{1},{2},{3},{4},{5},{6},{7},{8},{9},{10},{11},{12},{13},{14},{15},{16},{17},{18},{19},{20}", parameters).FirstOrDefault();
            }
            result = "Upload Successfully";
            return result;
        }
        public string UploadGSTRDataForExcel(GSTRUploadModel obj, List<GSTExcelReportList> result_1, int CreateBy, string IPAddress)
        {
            foreach (var item in result_1)
            {
                int FinYear = obj.FinYear;
                int Month = obj.Month;
                string GST_details_Supplier_Name = item.GST_details_Supplier_Name;
                string GST_details_GSTIN = item.GST_details_GSTIN;
                string GST_details_Get_in_period = item.GST_details_Get_in_period;
                string GST_details_Reconcile_in_period = item.GST_details_Reconcile_in_period;
                string GST_details_Invoice_No = item.GST_details_Invoice_No;
                string GST_details_State = item.GST_details_State;
                string GST_details_POS = item.GST_details_POS;
                DateTime? GST_details_Invoice_Date = item.GST_details_Invoice_Date;
                decimal? GST_details_Invoice_Value = item.GST_details_Invoice_Value;
                decimal? GST_details_Taxable_Value = item.GST_details_Taxable_Value;
                decimal? GST_details_IGST = item.GST_details_IGST;
                decimal? GST_details_CGST = item.GST_details_CGST;
                decimal? GST_details_SGST = item.GST_details_SGST;
                decimal? GST_details_CESS = item.GST_details_CESS;
                string GST_details_CFS = item.GST_details_CFS;
                string GST_details_RC = item.GST_details_RC;
                string GST_details_Remark_Matching_Criteria = item.GST_details_Remark_Matching_Criteria;

                int Flag = 1;

                var parameters = new object[] { FinYear,Month,GST_details_Supplier_Name,GST_details_GSTIN,GST_details_Get_in_period,GST_details_Reconcile_in_period,GST_details_Invoice_No,GST_details_State,GST_details_POS,
                    GST_details_Invoice_Date,GST_details_Invoice_Value,GST_details_Taxable_Value,GST_details_IGST,GST_details_CGST,GST_details_SGST,GST_details_CESS,GST_details_CFS,GST_details_RC,GST_details_Remark_Matching_Criteria,CreateBy,IPAddress,Flag};
                var GSTRDataList = db.Database.SqlQuery<GSTRD_E>("Sp_UploadGSTDataForExcel {0},{1},{2},{3},{4},{5},{6},{7},{8},{9},{10},{11},{12},{13},{14},{15},{16},{17},{18},{19},{20},{21}}", parameters).FirstOrDefault();
            }
            result = "Upload Successfully";
            return result;
        }
        public string UploadGSTRDataForTelly(GSTRUploadModel obj, List<GSTTellyReportList> result_1, int CreateBy, string IPAddress)
        {
            foreach (var item in result_1)
            {
                int FinYear = obj.FinYear;
                int Month = obj.Month;
                DateTime? GST_details_Invoice_Date = item.GST_details_Invoice_Date;
                string GST_details_Particulars = item.GST_details_Particulars;
                string GST_details_Voucher_Type = item.GST_details_Voucher_Type;
                int GST_details_Vouher_Number = item.GST_details_Vouher_Number;
                string GST_details_Voucher_Reffrence = item.GST_details_Voucher_Reffrence;
                string GST_details_Sales_Tax_Number = item.GST_details_Sales_Tax_Number;
                decimal? GST_details_Gross_Total = item.GST_details_Gross_Total;
                decimal? GST_details_Purchase_IT_Products = item.GST_details_Purchase_IT_Products;
                decimal? GST_details_SGST_Input = item.GST_details_SGST_Input;
                decimal? GST_details_CGST_Input = item.GST_details_CGST_Input;
                decimal? GST_details_Round_Off = item.GST_details_Round_Off;
                decimal? GST_details_Purchase_Domain = item.GST_details_Purchase_Domain;
                decimal? GST_details_IGST_Input = item.GST_details_IGST_Input;
                decimal? GST_details_Purchase_Technical_Services = item.GST_details_Purchase_Technical_Services;
               
                int Flag = 1;

                var parameters = new object[] { FinYear,Month,GST_details_Invoice_Date,GST_details_Particulars,GST_details_Voucher_Type,GST_details_Vouher_Number,GST_details_Voucher_Reffrence,GST_details_Sales_Tax_Number,
                    GST_details_Gross_Total,GST_details_Purchase_IT_Products,GST_details_SGST_Input,GST_details_CGST_Input,GST_details_Round_Off,GST_details_Purchase_Domain,GST_details_IGST_Input,
                    GST_details_Purchase_Technical_Services,CreateBy,IPAddress,Flag};
                var GSTRDataList = db.Database.SqlQuery<GSTRD_E>("Sp_UploadGSTDataForTelly {0},{1},{2},{3},{4},{5},{6},{7},{8},{9},{10},{11},{12},{13},{14},{15},{16},{17},{18}", parameters).FirstOrDefault();
            }
            result = "Upload Successfully";
            return result;
        }
        public GSTRUploadModel GetGSTR2B2BReportDetails(GSTRUploadModel obj)
        {
            var parameters = new object[] { obj.SearchFinYear, obj.SearchMonth, obj.SearchGSTRTypeId, null, obj.SearchOrdering, obj.SearchView };
            obj.GSTRDetailsList = db.Database.SqlQuery<GSTRExcelEList>("Sp_GetGSTRB2BReportDetail {0},{1},{2},{3},{4},{5}", parameters).ToList();
            return obj;
        }
        public GSTRUploadModel GetGSTR2B2BReportDetailsNew(GSTRUploadModel obj)
        {
            var parameters = new object[] { obj.SearchFinYear, obj.SearchMonth, obj.SearchGSTRTypeId, null, obj.SearchOrdering, obj.SearchView };
            obj.GSTRDetailsList = db.Database.SqlQuery<GSTRExcelEList>("Sp_GetGSTRB2BReportDetail_REPORT_NEW {0},{1},{2},{3},{4},{5}", parameters).ToList();
            return obj;
        }
        public GSTRUploadModel GetGSTExcelReportDetails(GSTRUploadModel obj)
        {
            var parameters = new object[] { obj.SearchFinYear, obj.SearchMonth, obj.SearchType };
            obj.GSTExcelReportList = db.Database.SqlQuery<GSTExcelReportList>("Sp_GetGSTExcelReportDetail {0},{1},{2}", parameters).ToList();
            return obj;
        }
        public GSTRUploadModel GetGSTTellyReportDetails(GSTRUploadModel obj)
        {
            var parameters = new object[] { obj.SearchFinYear, obj.SearchMonth, obj.SearchType };
            obj.GSTExcelReportList = db.Database.SqlQuery<GSTExcelReportList>("Sp_GetGSTTellyReportDetail {0},{1},{2}", parameters).ToList();
            return obj;
        }
        public GSTRUploadModel GetGSTRB2BForUpdate(GSTRUploadModel obj)
        {
            var parameters = new object[] { obj.SearchFinYear, obj.SearchMonth, obj.GSTINofSupplier, obj.Invoice_details_Invoice_number };
            obj.GSTRDetailsListForUpdate = db.Database.SqlQuery<GSTRExcelEList>("Sp_GetGSTR2B2BForUpdateClaim {0},{1},{2},{3}", parameters).ToList();
            return obj;
        }
        public GSTRUploadModel GetGSTR2B2BReportDetails_Pending(GSTRUploadModel obj)
        {
            var parameters = new object[] { obj.SearchGSTRTypeId, null, obj.SearchOrdering, obj.SearchView };
            obj.GSTRDetailsList = db.Database.SqlQuery<GSTRExcelEList>("Sp_GetGSTRB2BReportDetail_Pending {0},{1},{2},{3}", parameters).ToList();
            return obj;
        }
        public GSTRUploadModel GetGSTRB2BForPendingUpdate(GSTRUploadModel obj)
        {
            var parameters = new object[] { obj.GSTINofSupplier, obj.Invoice_details_Invoice_number };
            obj.GSTRDetailsListForUpdate = db.Database.SqlQuery<GSTRExcelEList>("Sp_GetGSTR2B2BForPendingClaim {0},{1}", parameters).ToList();
            return obj;
        }
        public string UpdateGSTR2B2BData(GSTRUploadModel obj, List<GSTRExcelEList> result_1, int CreateBy, string IPAddress)
        {
            foreach (var item in result_1)
            {
                int GSTR2B2BId = item.GSTR2B2BId;
                DateTime? Claim_Invoice_Date = Convert.ToDateTime(obj.Claim_Invoice_Date_Str, culture);
                decimal? Claim_Invoice_Value = item.Claim_Invoice_Value;
                decimal? Claim_Rate_Per = item.Claim_Rate_Per;
                decimal? Claim_Taxable_Value = item.Claim_Taxable_Value;
                decimal? Claim_Integrated_Tax = item.Claim_Integrated_Tax;
                decimal? Claim_Central_Tax = item.Claim_Central_Tax;
                decimal? Claim_State_UT_tax = item.Claim_State_UT_tax;
                decimal? Claim_Cess = item.Claim_Cess;
                int Flag = 1;

                var parameters = new object[] { GSTR2B2BId,Claim_Invoice_Date,Claim_Invoice_Value,Claim_Rate_Per,Claim_Taxable_Value,Claim_Integrated_Tax,Claim_Central_Tax,Claim_State_UT_tax,Claim_Cess,
                    CreateBy,IPAddress,Flag};
                var GSTRDataList = db.Database.SqlQuery<GSTRD_E>("Sp_UpdateGSTR2B2B {0},{1},{2},{3},{4},{5},{6},{7},{8},{9},{10}", parameters).FirstOrDefault();

                var param = new object[] { GSTR2B2BId, 1, item.LinkGSTRId };
                var data = db.Database.SqlQuery<int>("Sp_UpdateExpenseLinkGST {0},{1},{2}", param).FirstOrDefault();

            }
            result = "Update Successfully";
            return result;
        }
        #endregion

        #region GSTR B2BA Upload
        public List<GSTRD_E> GetGSTRB2BADetails()
        {
            var result = db.Database.SqlQuery<GSTRD_E>("select GSTR2B2BAId,GSTINofSupplier,Invoice_details_Invoice_number from tbl_GSTR2B2BA").ToList();
            return result;
        }
        public string UploadGSTRDataB2BA(GSTRUploadModel obj, List<GSTRExcelEList> result_1, int CreateBy, string IPAddress)
        {
            foreach (var item in result_1)
            {
                int FinYear = obj.FinYear;
                int Month = obj.Month;
                int GSTRTypeId = obj.GSTRTypeId;
                string Invoice_details_OR_Invoice_number = item.Invoice_details_OR_Invoice_number;
                DateTime? Invoice_details_OR_Invoice_Date = item.Invoice_details_OR_Invoice_Date;
                string GSTINofSupplier = item.GSTINofSupplier;
                string Trade_Legal_name_of_the_Supplier = item.Trade_Legal_name_of_the_Supplier;
                string Invoice_details_Invoice_number = item.Invoice_details_Invoice_number;
                string Invoice_details_Invoice_type = item.Invoice_details_Invoice_type;
                DateTime? Invoice_details_Invoice_Date = item.Invoice_details_Invoice_Date;
                decimal? Invoice_details_Invoice_Value = item.Invoice_details_Invoice_Value;
                string Place_of_supply = item.Place_of_supply;
                string Supply_Attract_Reverse_Charge = item.Supply_Attract_Reverse_Charge;
                decimal? Rate_Per = item.Rate_Per;
                decimal? Taxable_Value = item.Taxable_Value;
                decimal? Tax_Amount_Integrated_Tax = item.Tax_Amount_Integrated_Tax;
                decimal? Tax_Amount_Central_Tax = item.Tax_Amount_Central_Tax;
                decimal? Tax_Amount_State_UT_tax = item.Tax_Amount_State_UT_tax;
                decimal? Tax_Amount_Cess = item.Tax_Amount_Cess;
                string Counter_Party_Return_status = item.Counter_Party_Return_status;
                int Flag = 1;

                var parameters = new object[] { FinYear,Month,GSTRTypeId,Invoice_details_OR_Invoice_number,Invoice_details_OR_Invoice_Date,GSTINofSupplier,Trade_Legal_name_of_the_Supplier,Invoice_details_Invoice_number,
                    Invoice_details_Invoice_type,Invoice_details_Invoice_Date,Invoice_details_Invoice_Value,Place_of_supply,Supply_Attract_Reverse_Charge,
                    Rate_Per,Taxable_Value,Tax_Amount_Integrated_Tax,Tax_Amount_Central_Tax,Tax_Amount_State_UT_tax,Tax_Amount_Cess,
                    Counter_Party_Return_status,CreateBy,IPAddress,Flag};
                var GSTRDataList = db.Database.SqlQuery<GSTRD_E>("Sp_UploadGSTR2B2BA {0},{1},{2},{3},{4},{5},{6},{7},{8},{9},{10},{11},{12},{13},{14},{15},{16},{17},{18},{19},{20},{21},{22}", parameters).FirstOrDefault();
            }
            result = "Upload Successfully";
            return result;
        }
        public GSTRUploadModel GetGSTR2B2BAReportDetails(GSTRUploadModel obj)
        {
            var parameters = new object[] { obj.SearchFinYear, obj.SearchMonth, obj.SearchGSTRTypeId, null, obj.SearchOrdering, obj.SearchView };
            obj.GSTRDetailsList = db.Database.SqlQuery<GSTRExcelEList>("Sp_GetGSTRB2BAReportDetail {0},{1},{2},{3},{4},{5}", parameters).ToList();
            return obj;
        }
        public GSTRUploadModel GetGSTRB2BAForUpdate(GSTRUploadModel obj)
        {
            var parameters = new object[] { obj.SearchFinYear, obj.SearchMonth, obj.GSTINofSupplier, obj.Invoice_details_Invoice_number };
            obj.GSTRDetailsListForUpdate = db.Database.SqlQuery<GSTRExcelEList>("Sp_GetGSTR2B2BAForUpdateClaim {0},{1},{2},{3}", parameters).ToList();
            return obj;
        }
        public GSTRUploadModel GetGSTR2B2BAReportDetails_Pending(GSTRUploadModel obj)
        {
            var parameters = new object[] { obj.SearchGSTRTypeId, null, obj.SearchOrdering, obj.SearchView };
            obj.GSTRDetailsList = db.Database.SqlQuery<GSTRExcelEList>("Sp_GetGSTRB2BAReportDetail_Pending {0},{1},{2},{3}", parameters).ToList();
            return obj;
        }
        public GSTRUploadModel GetGSTRB2BAForPendingUpdate(GSTRUploadModel obj)
        {
            var parameters = new object[] { obj.GSTINofSupplier, obj.Invoice_details_Invoice_number };
            obj.GSTRDetailsListForUpdate = db.Database.SqlQuery<GSTRExcelEList>("Sp_GetGSTR2B2BAForPendingClaim {0},{1}", parameters).ToList();
            return obj;
        }
        public string UpdateGSTR2B2BAData(GSTRUploadModel obj, List<GSTRExcelEList> result_1, int CreateBy, string IPAddress)
        {
            foreach (var item in result_1)
            {
                int GSTR2B2BAId = item.GSTR2B2BAId;
                DateTime? Claim_Invoice_Date = Convert.ToDateTime(obj.Claim_Invoice_Date_Str, culture);
                decimal? Claim_Invoice_Value = item.Claim_Invoice_Value;
                decimal? Claim_Rate_Per = item.Claim_Rate_Per;
                decimal? Claim_Taxable_Value = item.Claim_Taxable_Value;
                decimal? Claim_Integrated_Tax = item.Claim_Integrated_Tax;
                decimal? Claim_Central_Tax = item.Claim_Central_Tax;
                decimal? Claim_State_UT_tax = item.Claim_State_UT_tax;
                decimal? Claim_Cess = item.Claim_Cess;
                int Flag = 1;

                var parameters = new object[] { GSTR2B2BAId,Claim_Invoice_Date,Claim_Invoice_Value,Claim_Rate_Per,Claim_Taxable_Value,Claim_Integrated_Tax,Claim_Central_Tax,Claim_State_UT_tax,Claim_Cess,
                    CreateBy,IPAddress,Flag};
                var GSTRDataList = db.Database.SqlQuery<GSTRD_E>("Sp_UpdateGSTR2B2BA {0},{1},{2},{3},{4},{5},{6},{7},{8},{9},{10}", parameters).FirstOrDefault();

                var param = new object[] { GSTR2B2BAId, 2, item.LinkGSTRId };
                var data = db.Database.SqlQuery<int>("Sp_UpdateExpenseLinkGST {0},{1},{2}", param).FirstOrDefault();
            }
            result = "Update Successfully";
            return result;
        }
        #endregion

        #region GSTR CDNR Upload        
        public List<GSTRD_E> GetGSTRCDNRDetails()
        {
            var result = db.Database.SqlQuery<GSTRD_E>("select GSTR2CDNRId,GSTINofSupplier,Note_details_Note_number from tbl_GSTR2CDNR").ToList();
            return result;
        }
        public string UploadGSTRDataCDNR(GSTRUploadModel obj, List<GSTRExcelEList> result_1, int CreateBy, string IPAddress)
        {
            foreach (var item in result_1)
            {
                int FinYear = obj.FinYear;
                int Month = obj.Month;
                int GSTRTypeId = obj.GSTRTypeId;
                string GSTINofSupplier = item.GSTINofSupplier;
                string Trade_Legal_name_of_the_Supplier = item.Trade_Legal_name_of_the_Supplier;
                string Note_details_Note_number = item.Note_details_Note_number;
                string Note_details_Note_type = item.Note_details_Note_type;
                DateTime? Note_details_Note_Date = item.Note_details_Note_Date;
                decimal? Note_details_Note_Value = item.Note_details_Note_Value;
                string Reason = item.Reason;
                decimal? Rate_Per = item.Rate_Per;
                decimal? Taxable_Value = item.Taxable_Value;
                decimal? Tax_Amount_Integrated_Tax = item.Tax_Amount_Integrated_Tax;
                decimal? Tax_Amount_Central_Tax = item.Tax_Amount_Central_Tax;
                decimal? Tax_Amount_State_UT_tax = item.Tax_Amount_State_UT_tax;
                decimal? Tax_Amount_Cess = item.Tax_Amount_Cess;
                string Counter_Party_Return_status = item.Counter_Party_Return_status;
                int Flag = 1;

                var parameters = new object[] { FinYear,Month,GSTRTypeId,GSTINofSupplier,Trade_Legal_name_of_the_Supplier,Note_details_Note_number,
                    Note_details_Note_type,Note_details_Note_Date,Note_details_Note_Value,Reason,
                    Rate_Per,Taxable_Value,Tax_Amount_Integrated_Tax,Tax_Amount_Central_Tax,Tax_Amount_State_UT_tax,Tax_Amount_Cess,
                    Counter_Party_Return_status,CreateBy,IPAddress,Flag};
                var GSTRDataList = db.Database.SqlQuery<GSTRD_E>("Sp_UploadGSTR2CDNR {0},{1},{2},{3},{4},{5},{6},{7},{8},{9},{10},{11},{12},{13},{14},{15},{16},{17},{18},{19}", parameters).FirstOrDefault();
            }
            result = "Upload Successfully";
            return result;
        }
        public GSTRUploadModel GetGSTR2CDNRReportDetails(GSTRUploadModel obj)
        {
            var parameters = new object[] { obj.SearchFinYear, obj.SearchMonth, obj.SearchGSTRTypeId, null, obj.SearchOrdering, obj.SearchView };
            obj.GSTRDetailsList = db.Database.SqlQuery<GSTRExcelEList>("Sp_GetGSTRCDNRReportDetail {0},{1},{2},{3},{4},{5}", parameters).ToList();
            return obj;
        }
        public GSTRUploadModel GetGSTR2CDNRForUpdate(GSTRUploadModel obj)
        {
            var parameters = new object[] { obj.SearchFinYear, obj.SearchMonth, obj.GSTINofSupplier, obj.Note_details_Note_number };
            obj.GSTRDetailsListForUpdate = db.Database.SqlQuery<GSTRExcelEList>("Sp_GetGSTR2CDNRForUpdateClaim {0},{1},{2},{3}", parameters).ToList();
            return obj;
        }
        public GSTRUploadModel GetGSTR2CDNRReportDetails_Pending(GSTRUploadModel obj)
        {
            var parameters = new object[] { obj.SearchGSTRTypeId, null, obj.SearchOrdering, obj.SearchView };
            obj.GSTRDetailsList = db.Database.SqlQuery<GSTRExcelEList>("Sp_GetGSTRCDNRReportDetail_Pending {0},{1},{2},{3}", parameters).ToList();
            return obj;
        }
        public GSTRUploadModel GetGSTRCDNRForPendingUpdate(GSTRUploadModel obj)
        {
            var parameters = new object[] { obj.GSTINofSupplier, obj.Note_details_Note_number };
            obj.GSTRDetailsListForUpdate = db.Database.SqlQuery<GSTRExcelEList>("Sp_GetGSTR2CDNRForPendingClaim {0},{1}", parameters).ToList();
            return obj;
        }
        public string UpdateGSTR2CDNRData(GSTRUploadModel obj, List<GSTRExcelEList> result_1, int CreateBy, string IPAddress)
        {
            foreach (var item in result_1)
            {
                int GSTR2CDNRId = item.GSTR2CDNRId;
                DateTime? Claim_Note_Date = Convert.ToDateTime(obj.Claim_Note_Date_Str, culture);
                decimal? Claim_Note_Value = item.Claim_Note_Value;
                decimal? Claim_Rate_Per = item.Claim_Rate_Per;
                decimal? Claim_Taxable_Value = item.Claim_Taxable_Value;
                decimal? Claim_Integrated_Tax = item.Claim_Integrated_Tax;
                decimal? Claim_Central_Tax = item.Claim_Central_Tax;
                decimal? Claim_State_UT_tax = item.Claim_State_UT_tax;
                decimal? Claim_Cess = item.Claim_Cess;
                int Flag = 1;

                var parameters = new object[] { GSTR2CDNRId,Claim_Note_Date,Claim_Note_Value,Claim_Rate_Per,Claim_Taxable_Value,Claim_Integrated_Tax,Claim_Central_Tax,Claim_State_UT_tax,Claim_Cess,
                    CreateBy,IPAddress,Flag};
                var GSTRDataList = db.Database.SqlQuery<GSTRD_E>("Sp_UpdateGSTR2CDNR {0},{1},{2},{3},{4},{5},{6},{7},{8},{9},{10}", parameters).FirstOrDefault();

                var param = new object[] { GSTR2CDNRId, 3, item.LinkGSTRId };
                var data = db.Database.SqlQuery<int>("Sp_UpdateExpenseLinkGST {0},{1},{2}", param).FirstOrDefault();
            }
            result = "Update Successfully";
            return result;
        }
        #endregion

        #region GSTR CDNRA Upload        
        public List<GSTRD_E> GetGSTRCDNRADetails()
        {
            var result = db.Database.SqlQuery<GSTRD_E>("select GSTR2CDNRAId,GSTINofSupplier,Note_details_Note_number from tbl_GSTR2CDNRA").ToList();
            return result;
        }
        public string UploadGSTRDataCDNRA(GSTRUploadModel obj, List<GSTRExcelEList> result_1, int CreateBy, string IPAddress)
        {
            foreach (var item in result_1)
            {
                int FinYear = obj.FinYear;
                int Month = obj.Month;
                int GSTRTypeId = obj.GSTRTypeId;
                string Note_details_OR_Note_number = item.Note_details_OR_Note_number;
                string Note_details_OR_Note_type = item.Note_details_OR_Note_type;
                DateTime? Note_details_OR_Note_Date = item.Note_details_OR_Note_Date;
                string GSTINofSupplier = item.GSTINofSupplier;
                string Trade_Legal_name_of_the_Supplier = item.Trade_Legal_name_of_the_Supplier;
                string Note_details_Note_number = item.Note_details_Note_number;
                string Note_details_Note_type = item.Note_details_Note_type;
                DateTime? Note_details_Note_Date = item.Note_details_Note_Date;
                decimal? Note_details_Note_Value = item.Note_details_Note_Value;
                string Reason = item.Reason;
                decimal? Rate_Per = item.Rate_Per;
                decimal? Taxable_Value = item.Taxable_Value;
                decimal? Tax_Amount_Integrated_Tax = item.Tax_Amount_Integrated_Tax;
                decimal? Tax_Amount_Central_Tax = item.Tax_Amount_Central_Tax;
                decimal? Tax_Amount_State_UT_tax = item.Tax_Amount_State_UT_tax;
                decimal? Tax_Amount_Cess = item.Tax_Amount_Cess;
                string Counter_Party_Return_status = item.Counter_Party_Return_status;
                int Flag = 1;

                var parameters = new object[] { FinYear,Month,GSTRTypeId,
                    Note_details_OR_Note_type,Note_details_OR_Note_number,Note_details_OR_Note_Date,
                    GSTINofSupplier,Trade_Legal_name_of_the_Supplier,Note_details_Note_number,
                    Note_details_Note_type,Note_details_Note_Date,Note_details_Note_Value,Reason,
                    Rate_Per,Taxable_Value,Tax_Amount_Integrated_Tax,Tax_Amount_Central_Tax,Tax_Amount_State_UT_tax,Tax_Amount_Cess,
                    Counter_Party_Return_status,CreateBy,IPAddress,Flag};
                var GSTRDataList = db.Database.SqlQuery<GSTRD_E>("Sp_UploadGSTR2CDNRA {0},{1},{2},{3},{4},{5},{6},{7},{8},{9},{10},{11},{12},{13},{14},{15},{16},{17},{18},{19},{20},{21},{22}", parameters).FirstOrDefault();
            }
            result = "Upload Successfully";
            return result;
        }
        public GSTRUploadModel GetGSTR2CDNRAReportDetails(GSTRUploadModel obj)
        {
            var parameters = new object[] { obj.SearchFinYear, obj.SearchMonth, obj.SearchGSTRTypeId, null, obj.SearchOrdering, obj.SearchView };
            obj.GSTRDetailsList = db.Database.SqlQuery<GSTRExcelEList>("Sp_GetGSTRCDNRAReportDetail {0},{1},{2},{3},{4},{5}", parameters).ToList();
            return obj;
        }
        public GSTRUploadModel GetGSTR2CDNRAForUpdate(GSTRUploadModel obj)
        {
            var parameters = new object[] { obj.SearchFinYear, obj.SearchMonth, obj.GSTINofSupplier, obj.Note_details_Note_number };
            obj.GSTRDetailsListForUpdate = db.Database.SqlQuery<GSTRExcelEList>("Sp_GetGSTR2CDNRAForUpdateClaim {0},{1},{2},{3}", parameters).ToList();
            return obj;
        }
        public GSTRUploadModel GetGSTR2CDNRAReportDetails_Pending(GSTRUploadModel obj)
        {
            var parameters = new object[] { obj.SearchGSTRTypeId, null, obj.SearchOrdering, obj.SearchView };
            obj.GSTRDetailsList = db.Database.SqlQuery<GSTRExcelEList>("Sp_GetGSTRCDNRAReportDetail_Pending {0},{1},{2},{3}", parameters).ToList();
            return obj;
        }
        public GSTRUploadModel GetGSTRCDNRAForPendingUpdate(GSTRUploadModel obj)
        {
            var parameters = new object[] { obj.GSTINofSupplier, obj.Note_details_Note_number };
            obj.GSTRDetailsListForUpdate = db.Database.SqlQuery<GSTRExcelEList>("Sp_GetGSTR2CDNRAForPendingClaim {0},{1}", parameters).ToList();
            return obj;
        }
        public string UpdateGSTR2CDNRAData(GSTRUploadModel obj, List<GSTRExcelEList> result_1, int CreateBy, string IPAddress)
        {
            foreach (var item in result_1)
            {
                int GSTR2CDNRAId = item.GSTR2CDNRAId;
                DateTime? Claim_Note_Date = Convert.ToDateTime(obj.Claim_Note_Date_Str, culture);
                decimal? Claim_Note_Value = item.Claim_Note_Value;
                decimal? Claim_Rate_Per = item.Claim_Rate_Per;
                decimal? Claim_Taxable_Value = item.Claim_Taxable_Value;
                decimal? Claim_Integrated_Tax = item.Claim_Integrated_Tax;
                decimal? Claim_Central_Tax = item.Claim_Central_Tax;
                decimal? Claim_State_UT_tax = item.Claim_State_UT_tax;
                decimal? Claim_Cess = item.Claim_Cess;
                int Flag = 1;

                var parameters = new object[] { GSTR2CDNRAId,Claim_Note_Date,Claim_Note_Value,Claim_Rate_Per,Claim_Taxable_Value,Claim_Integrated_Tax,Claim_Central_Tax,Claim_State_UT_tax,Claim_Cess,
                    CreateBy,IPAddress,Flag};
                var GSTRDataList = db.Database.SqlQuery<GSTRD_E>("Sp_UpdateGSTR2CDNRA {0},{1},{2},{3},{4},{5},{6},{7},{8},{9},{10}", parameters).FirstOrDefault();

                var param = new object[] { GSTR2CDNRAId, 4, item.LinkGSTRId };
                var data = db.Database.SqlQuery<int>("Sp_UpdateExpenseLinkGST {0},{1},{2}", param).FirstOrDefault();
            }
            result = "Update Successfully";
            return result;
        }
        #endregion

        #region GSTR TDS Upload  
        public List<GSTRD_E> GetGSTRTDSDetails()
        {
            var result = db.Database.SqlQuery<GSTRD_E>("select GSTR2TDSId,GSTINofDeductor from tbl_GSTR2TDS").ToList();
            return result;
        }
        public string UploadGSTRDataTDS(GSTRUploadModel obj, List<GSTRExcelEList> result_1, int CreateBy, string IPAddress)
        {
            foreach (var item in result_1)
            {
                int FinYear = obj.FinYear;
                int Month = obj.Month;
                int GSTRTypeId = obj.GSTRTypeId;
                string GSTINofDeductor = item.GSTINofDeductor;
                string DeductorsName = item.DeductorsName;
                string TaxPeriodofGSTR7 = item.TaxPeriodofGSTR7;
                decimal? Taxable_Value = item.Taxable_Value;
                decimal? Tax_Amount_Integrated_Tax = item.Tax_Amount_Integrated_Tax;
                decimal? Tax_Amount_Central_Tax = item.Tax_Amount_Central_Tax;
                decimal? Tax_Amount_State_tax = item.Tax_Amount_State_UT_tax;                
                int Flag = 1;

                var parameters = new object[] { FinYear,Month,GSTRTypeId,GSTINofDeductor,DeductorsName,TaxPeriodofGSTR7,
                    Taxable_Value,Tax_Amount_Integrated_Tax,Tax_Amount_Central_Tax,Tax_Amount_State_tax,CreateBy,IPAddress,Flag};
                var GSTRDataList = db.Database.SqlQuery<GSTRD_E>("Sp_UploadGSTR2TDS {0},{1},{2},{3},{4},{5},{6},{7},{8},{9},{10},{11},{12}", parameters).FirstOrDefault();
            }
            result = "Upload Successfully";
            return result;
        }
        public GSTRUploadModel GetGSTR2TDSReportDetails(GSTRUploadModel obj)
        {
            var parameters = new object[] { obj.SearchFinYear, obj.SearchMonth, obj.SearchGSTRTypeId, null, obj.SearchView };
            obj.GSTRDetailsList = db.Database.SqlQuery<GSTRExcelEList>("Sp_GetGSTRTDSReportDetail {0},{1},{2},{3},{4}", parameters).ToList();
            return obj;
        }
        #endregion

        #region GSTR TDSA Upload  
        public List<GSTRD_E> GetGSTRTDSADetails()
        {
            var result = db.Database.SqlQuery<GSTRD_E>("select GSTR2TDSAId,GSTINofDeductor from tbl_GSTR2TDSA").ToList();
            return result;
        }
        public string UploadGSTRDataTDSA(GSTRUploadModel obj, List<GSTRExcelEList> result_1, int CreateBy, string IPAddress)
        {
            foreach (var item in result_1)
            {
                int FinYear = obj.FinYear;
                int Month = obj.Month;
                int GSTRTypeId = obj.GSTRTypeId;
                string GSTINofDeductor = item.GSTINofDeductor;
                string DeductorsName = item.DeductorsName;
                string TaxPeriodoforiginalGSTR7 = item.TaxPeriodoforiginalGSTR7;
                string TaxPeriodofamendedGSTR7 = item.TaxPeriodofamendedGSTR7;
                decimal? Taxable_Value = item.Taxable_Value;
                decimal? Tax_Amount_Integrated_Tax = item.Tax_Amount_Integrated_Tax;
                decimal? Tax_Amount_Central_Tax = item.Tax_Amount_Central_Tax;
                decimal? Tax_Amount_State_tax = item.Tax_Amount_State_UT_tax;
                int Flag = 1;

                var parameters = new object[] { FinYear,Month,GSTRTypeId,GSTINofDeductor,DeductorsName,TaxPeriodoforiginalGSTR7,TaxPeriodofamendedGSTR7,
                    Taxable_Value,Tax_Amount_Integrated_Tax,Tax_Amount_Central_Tax,Tax_Amount_State_tax,CreateBy,IPAddress,Flag};
                var GSTRDataList = db.Database.SqlQuery<GSTRD_E>("Sp_UploadGSTR2TDSA {0},{1},{2},{3},{4},{5},{6},{7},{8},{9},{10},{11},{12},{13}", parameters).FirstOrDefault();
            }
            result = "Upload Successfully";
            return result;
        }
        public GSTRUploadModel GetGSTR2TDSAReportDetails(GSTRUploadModel obj)
        {
            var parameters = new object[] { obj.SearchFinYear, obj.SearchMonth, obj.SearchGSTRTypeId, null, obj.SearchView };
            obj.GSTRDetailsList = db.Database.SqlQuery<GSTRExcelEList>("Sp_GetGSTRTDSAReportDetail {0},{1},{2},{3},{4}", parameters).ToList();
            return obj;
        }
        #endregion


    }
}
