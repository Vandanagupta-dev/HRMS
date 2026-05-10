using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRModel.GSTR
{
    public class GSTRUploadModel
    {
        public int SearchFinYear { get; set; }
        public int SearchMonth { get; set; }
        public int ExcelHeading { get; set; }
        public int SearchGSTRTypeId { get; set; }
        public int SearchOrdering { get; set; }
        public int SearchType { get; set; }
        public int SearchView { get; set; }
        public int FinYear { get; set; }
        public int Month { get; set; }
        public int GSTRTypeId { get; set; }
        public string btnsearch { get; set; }
        public string GSTINofSupplier { get; set; }
        public string Invoice_details_Invoice_number { get; set; }
        public string Note_details_Note_number { get; set; }
        public string Claim_Invoice_Date_Str { get; set; }
        public string Claim_Note_Date_Str { get; set; }
        public List<GSTRExcelEList> GSTRDetailsList { get; set; }
        public List<GSTRExcelEList> GSTRDetailsListForUpdate { get; set; }
        public List<GSTRExcelEListForB2BA> GSTRDetailsListForB2BA { get; set; }
        public List<GSTRExcelEListForB2BA> GSTRDetailsListForUpdateForB2BA { get; set; }
        public List<GSTRExcelEListForCDNR> GSTRDetailsListForCDNR { get; set; }
        public List<GSTRExcelEListForCDNR> GSTRDetailsListForUpdateForCDNR { get; set; }
        public List<GSTRExcelEListForTDS> GSTRDetailsListForTDS { get; set; }
        public List<GSTRExcelEListForTDS> GSTRDetailsListForUpdateForTDS { get; set; }
        public List<GSTRExcelEListForCDNRA> GSTRDetailsListForCDNRA { get; set; }
        public List<GSTRExcelEListForCDNRA> GSTRDetailsListForUpdateForCDNRA { get; set; }
        public List<GSTExcelReportList> GSTExcelReportListForUpdate { get; set; }
        public List<GSTExcelReportList> GSTExcelReportList { get; set; }
        public List<GSTTellyReportList> GSTRellyReportListForUpdate { get; set; }
        public bool SupplierName { get; set; }
        public bool GSTIN { get; set; }
        public bool Getinperiod { get; set; }
        public bool Reconcileinperiod { get; set; }
        public bool InvoiceNo { get; set; }
        public bool State { get; set; }
        public bool POS { get; set; }
        public bool InvoiceDate { get; set; }
        public bool InvoiceValue { get; set; }
        public bool TaxableValue { get; set; }
        public bool IGST { get; set; }
        public bool CGST { get; set; }
        public bool SGST { get; set; }
        public bool CESS { get; set; }
        public bool CFS { get; set; }
        public bool RC { get; set; }
        public bool RemarkMatchingCriteria { get; set; }

    }
    public class GSTRType_E
    {
        public int GSTRTypeId { get; set; }
        public string GSTRType { get; set; }
    }
    public class GSTRD_E
    {
        public int GSTRDetailId { get; set; }
        public string GSTINofSupplier { get; set; }
        public string GSTINofDeductor { get; set; }
        public string Invoice_details_Invoice_number { get; set; }
        public string Note_details_Note_number { get; set; }
        public int GST_Id { get; set; }
        public string SupplierName { get; set; }
        public string Invoice_No { get; set; }
        public string Particulars { get; set; }
        public string Voucher_Reffrence { get; set; }
    }
    public class GSTRExcelEList
    {
        public int FinYear { get; set; }
        public int MonthNo { get; set; }
        public int GSTRTypeId { get; set; }
        public string GSTINofSupplier { get; set; }
        public string GSTRType { get; set; }
        public string Invoice_details_OR_Invoice_number { get; set; }
        public DateTime? Invoice_details_OR_Invoice_Date { get; set; }
        public string Invoice_details_OR_Invoice_Date_Str { get; set; }
        public string Trade_Legal_name_of_the_Supplier { get; set; }
        public string Invoice_details_Invoice_number { get; set; }
        public string Invoice_details_Invoice_type { get; set; }
        public DateTime? Invoice_details_Invoice_Date { get; set; }
        public string Invoice_details_Invoice_Date_Str { get; set; }
        public decimal? Invoice_details_Invoice_Value { get; set; }

        public string Note_details_Note_number { get; set; }
        public string Note_details_Note_type { get; set; }
        public DateTime? Note_details_Note_Date { get; set; }
        public string Note_details_Note_Date_Str { get; set; }
        public decimal? Note_details_Note_Value { get; set; }

        public string Note_details_OR_Note_number { get; set; }
        public string Note_details_OR_Note_type { get; set; }
        public DateTime? Note_details_OR_Note_Date { get; set; }
        public string Note_details_OR_Note_Date_Str { get; set; }

        public string Place_of_supply { get; set; }
        public string Supply_Attract_Reverse_Charge { get; set; }
        public string GSTINofDeductor { get; set; }
        public string DeductorsName { get; set; }
        public string TaxPeriodofGSTR7 { get; set; }
        public string TaxPeriodoforiginalGSTR7 { get; set; }
        public string TaxPeriodofamendedGSTR7 { get; set; }
        public string Reason { get; set; }
        public decimal? Rate_Per { get; set; }
        public decimal? Taxable_Value { get; set; }
        public decimal? Tax_Amount_Integrated_Tax { get; set; }
        public decimal? Tax_Amount_Central_Tax { get; set; }
        public decimal? Tax_Amount_State_UT_tax { get; set; }
        public decimal? Tax_Amount_State_tax { get; set; }
        public decimal? Tax_Amount_Cess { get; set; }
        public string Counter_Party_Return_status { get; set; }
        public string Claim_Invoice_Date_Str { get; set; }
        public string Claim_Note_Date_Str { get; set; }

        public int GSTR2B2BId { get; set; }
        public int GSTR2B2BAId { get; set; }
        public int GSTR2CDNRId { get; set; }
        public int GSTR2CDNRAId { get; set; }
        public int GSTR2TDSId { get; set; }
        public int GSTR2TDSAId { get; set; }
        public decimal? Claim_Note_Value { get; set; }
        public decimal? Claim_Invoice_Value { get; set; }
        public decimal? Claim_Rate_Per { get; set; }
        public decimal? Claim_Taxable_Value { get; set; }
        public decimal? Claim_Integrated_Tax { get; set; }
        public decimal? Claim_Central_Tax { get; set; }
        public decimal? Claim_State_UT_tax { get; set; }
        public decimal? Claim_Cess { get; set; }

        public int ExistsInvoice_number { get; set; }
        public int ExistsNote_number { get; set; }
        public int LinkGSTRId { get; set; }
    }
    public class GSTRDB2BA_E
    {
        public int GSTRDetailId { get; set; }
        public string GSTINofSupplier { get; set; }
        public string Invoice_details_Invoice_number { get; set; }
    }
    public class GSTRDCDNR_E
    {
        public int GSTRDetailId { get; set; }
        public string GSTINofSupplier { get; set; }
        public string Note_details_Note_number { get; set; }
    }
    public class GSTRDCDNRA_E
    {
        public int GSTRDetailId { get; set; }
        public string GSTINofSupplier { get; set; }
        public string Note_details_Note_number { get; set; }
    }
    public class GSTRDTDS_E
    {
        public int GSTRDetailId { get; set; }
        public string GSTINofDeductor { get; set; }
       
    }
    public class GSTRExcelEListForB2BA
    {
        public int FinYear { get; set; }
        public int MonthNo { get; set; }
        public int GSTRTypeId { get; set; }
        public string GSTINofSupplier { get; set; }
        public string GSTRType { get; set; }
        public string Trade_Legal_name_of_the_Supplier { get; set; }
        public string Invoice_details_Invoice_number { get; set; }
        public string Invoice_details_Invoice_type { get; set; }
        public DateTime? Invoice_details_Invoice_Date { get; set; }
        public string Invoice_details_Invoice_Date_Str { get; set; }
        public decimal? Invoice_details_Invoice_Value { get; set; }
        public string Place_of_supply { get; set; }
        public string Supply_Attract_Reverse_Charge { get; set; }
        public decimal? Rate_Per { get; set; }
        public decimal? Taxable_Value { get; set; }
        public decimal? Tax_Amount_Integrated_Tax { get; set; }
        public decimal? Tax_Amount_Central_Tax { get; set; }
        public decimal? Tax_Amount_State_UT_tax { get; set; }
        public decimal? Tax_Amount_Cess { get; set; }
        public string Counter_Party_Return_status { get; set; }
        public string Claim_Invoice_Date_Str { get; set; }

        public int GSTR2B2BId { get; set; }
        public decimal? Claim_Invoice_Value { get; set; }
        public decimal? Claim_Rate_Per { get; set; }
        public decimal? Claim_Taxable_Value { get; set; }
        public decimal? Claim_Integrated_Tax { get; set; }
        public decimal? Claim_Central_Tax { get; set; }
        public decimal? Claim_State_UT_tax { get; set; }
        public decimal? Claim_Cess { get; set; }

        public int ExistsInvoice_number { get; set; }

    }
    public class GSTRExcelEListForCDNR
    {
        public int FinYear { get; set; }
        public int MonthNo { get; set; }
        public int GSTRTypeId { get; set; }
        public string GSTINofSupplier { get; set; }
        public string GSTRType { get; set; }
        public string Trade_Legal_name_of_the_Supplier { get; set; }
        public string Note_details_Note_number { get; set; }
        public string Note_details_Note_type { get; set; }
        public DateTime? Note_details_Note_Date { get; set; }
        public string Note_details_Note_Date_Str { get; set; }
        public decimal? Note_details_Note_Value { get; set; }
        //public string Place_of_supply { get; set; }
        //public string Supply_Attract_Reverse_Charge { get; set; }
        public decimal? Rate_Per { get; set; }
        public decimal? Taxable_Value { get; set; }
        public decimal? Tax_Amount_Integrated_Tax { get; set; }
        public decimal? Tax_Amount_Central_Tax { get; set; }
        public decimal? Tax_Amount_State_tax { get; set; }
        public decimal? Tax_Amount_Cess { get; set; }
        public string Counter_Party_Return_status { get; set; }
        public string Claim_Note_Date_Str { get; set; }

        public int GSTR2CDNRId { get; set; }
        public decimal? Claim_Note_Value { get; set; }
        public decimal? Claim_Rate_Per { get; set; }
        public decimal? Claim_Taxable_Value { get; set; }
        public decimal? Claim_Integrated_Tax { get; set; }
        public decimal? Claim_Central_Tax { get; set; }
        public decimal? Claim_State_tax { get; set; }
        public decimal? Claim_Cess { get; set; }

        public int ExistsNote_number { get; set; }

    }
    public class GSTRExcelEListForTDS
    {
        public int FinYear { get; set; }
        public int MonthNo { get; set; }
        public int GSTRTypeId { get; set; }
        public string GSTINofDeductor { get; set; }
        public string Deductors_Name { get; set; }     
        public string Tax_period_of_GSTR7 { get; set; }     
        public decimal? Taxable_Value { get; set; }
        public decimal? Tax_Amount_Integrated_Tax { get; set; }
        public decimal? Tax_Amount_Central_Tax { get; set; }
        public decimal? Tax_Amount_State_UT_tax { get; set; }
      
        public string Claim_Note_Date_Str { get; set; }

        public int GSTR2TDSId { get; set; }
       
       
        public decimal? Claim_Taxable_Value { get; set; }
        public decimal? Claim_Integrated_Tax { get; set; }
        public decimal? Claim_Central_Tax { get; set; }
        public decimal? Claim_State_tax { get; set; }
       
        public int ExistsNote_number { get; set; }

    }
    public class GSTRExcelEListForCDNRA
    {
        public int FinYear { get; set; }
        public int MonthNo { get; set; }
        public int GSTRTypeId { get; set; }
        public string DocumentType { get; set; }
        public string DocumentNumber { get; set; }
        public DateTime? DocumentDate { get; set; }
        public string GSTINofSupplier { get; set; }
        public string GSTRType { get; set; }
        public string Trade_Legal_name_of_the_Supplier { get; set; }
        public string Note_details_Note_type { get; set; }
        public DateTime? Note_details_Note_Date { get; set; }
        public string Note_details_Note_number { get; set; }
       
        public string Note_details_Note_Date_Str { get; set; }
        public decimal? Note_details_Note_Value { get; set; }
        public string Place_of_supply { get; set; }
        //public string Supply_Attract_Reverse_Charge { get; set; }
        public decimal? Rate_Per { get; set; }
        public decimal? Taxable_Value { get; set; }
        public decimal? Tax_Amount_Integrated_Tax { get; set; }
        public decimal? Tax_Amount_Central_Tax { get; set; }
        public decimal? Tax_Amount_State_tax { get; set; }
        public decimal? Tax_Amount_Cess { get; set; }
        public string Counter_Party_Return_status { get; set; }
        public string Claim_Note_Date_Str { get; set; }

        public int GSTR2CDNRAId { get; set; }
        public decimal? Claim_Note_Value { get; set; }
        public decimal? Claim_Rate_Per { get; set; }
        public decimal? Claim_Taxable_Value { get; set; }
        public decimal? Claim_Integrated_Tax { get; set; }
        public decimal? Claim_Central_Tax { get; set; }
        public decimal? Claim_State_tax { get; set; }
        public decimal? Claim_Cess { get; set; }

        public int ExistsNote_number { get; set; }

    }
    public class GSTExcelReportList
    {
        public int FinYear { get; set; }
        public int MonthNo { get; set; }
        public string GST_details_Supplier_Name { get; set; }
        public string GST_details_GSTIN { get; set; }
        public string GST_details_Get_in_period { get; set; }
        public string GST_details_Reconcile_in_period { get; set; }
        public string GST_details_Invoice_No { get; set; }
        public string GST_details_State { get; set; }
        public string GST_details_POS { get; set; }
        public DateTime? GST_details_Invoice_Date { get; set; }
        public string GST_details_Invoice_Date_Str { get; set; }
        public decimal? GST_details_Invoice_Value { get; set; }
        public decimal? GST_details_Taxable_Value { get; set; }
        public decimal? GST_details_IGST { get; set; }
        public decimal? GST_details_CGST { get; set; }
        public decimal? GST_details_SGST { get; set; }
        public decimal? GST_details_CESS { get; set; }
        public string GST_details_CFS { get; set; }
        public string GST_details_RC { get; set; }
        public string GST_details_Remark_Matching_Criteria { get; set; }

        public int ExistsInvoice_number { get; set; }

    }
    public class GSTTellyReportList
    {
        public int FinYear { get; set; }
        public int MonthNo { get; set; }
        public DateTime? GST_details_Invoice_Date { get; set; }
        public string GST_details_Invoice_Date_Str { get; set; }
        public string GST_details_Particulars { get; set; }
        public string GST_details_Voucher_Type { get; set; }
        public int GST_details_Vouher_Number { get; set; }
        public string GST_details_Voucher_Reffrence { get; set; }
        public string GST_details_Sales_Tax_Number { get; set; }
        public decimal? GST_details_Gross_Total { get; set; }
        public decimal? GST_details_Purchase_IT_Products { get; set; }
        public decimal? GST_details_SGST_Input { get; set; }
        public decimal? GST_details_CGST_Input { get; set; }
        public decimal? GST_details_Round_Off { get; set; }
        public decimal? GST_details_Purchase_Domain { get; set; }
        public decimal? GST_details_IGST_Input { get; set; }
        public decimal? GST_details_Purchase_Technical_Services { get; set; }

        public int ExistsInvoice_number { get; set; }

    }
}
