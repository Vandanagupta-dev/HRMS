using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRModel.GSTR
{
    public class GSTR_LinK_Modal
    {
        public int SearchFinYear { get; set; }
        public int SearchMonth { get; set; }
        public int FinYear { get; set; }
        public int Month { get; set; }
     
        public string btnsearch { get; set; }
        public string GSTRLINKID { get; set; }
        public int ClaimID { get; set; }

        public List<GSTRLINKList> GSTRLINKDetailsList { get; set; }
        public List<ClaimsList> ClaimDetailsList { get; set; }
        public List<UploadGSTRList> UploadGSTRDetailsList { get; set; }
    }
    public class GSTRLINKList
    {
        public int FinYear { get; set; }
        public int MonthNo { get; set; }
        public bool GSTR2B2BId_Check { get; set; }
        public string GSTR2B2BId_New { get; set; }
        public string GSTINofSupplier { get; set; }
        public string Trade_Legal_name_of_the_Supplier { get; set; }
        public string IInvoice_number { get; set; }
        public DateTime? Invoice_Date { get; set; }
        public decimal? Invoice_Value { get; set; }
        public decimal? Taxable_Value { get; set; }
        public decimal? Integrated_Tax { get; set; }
        public decimal? Central_Tax { get; set; }
        public decimal? State_UT_tax { get; set; }
        public decimal? Claim_Cess { get; set; }

    }
    public class ClaimsList
    {
        public int FinYear { get; set; }
        public int MonthNo { get; set; }
        public bool ClaimID_Check { get; set; }
        public int? ClaimID { get; set; }
        public DateTime Date { get; set; }
        public string DateNew { get; set; }
        public string Type { get; set; }
        public string Vender { get; set; }
        public decimal? Amount { get; set; }
        public decimal? Percent_CGST { get; set; }
        public decimal? Percent_IGST { get; set; }
        public decimal? Percent_SGST { get; set; }
        public decimal? CGST { get; set; }
        public decimal? IGST { get; set; }
        public decimal? SGST { get; set; }
        public decimal? Total { get; set; }

    }
    public class UploadGSTRList
    {
        public string GSTRLINKID { get; set; }
        public string GSTINofSupplier { get; set; }
        public string Trade_Legal_name_of_the_Supplier { get; set; }
        public string IInvoice_number { get; set; }
        public DateTime? Invoice_Date { get; set; }
        public decimal? Invoice_Value { get; set; }
        public decimal? Taxable_Value { get; set; }
        public decimal? Integrated_Tax { get; set; }
        public decimal? Central_Tax { get; set; }
        public decimal? State_UT_tax { get; set; }
        public decimal? Claim_Cess { get; set; }

        public int? ClaimID { get; set; }
        public DateTime Date { get; set; }
        public string DateNew { get; set; }
        public string Type { get; set; }
        public string Vender { get; set; }
        public decimal? Amount { get; set; }
        public decimal? Percent_CGST { get; set; }
        public decimal? Percent_IGST { get; set; }
        public decimal? Percent_SGST { get; set; }
        public decimal? CGST { get; set; }
        public decimal? IGST { get; set; }
        public decimal? SGST { get; set; }
        public decimal? Total { get; set; }

    }
}
