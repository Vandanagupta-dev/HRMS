using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRModel.Common
{
    public class SalesBookModel
    {
        public int SaleBookId { get; set; }
        public int SearchReportType { get; set; }
        public int SearchFinYear { get; set; }
        public int? SearchMonth { get; set; }
        public string SearchClientDetail { get; set; }
        public string SearchHSN_Code { get; set; }
        public int SearchView { get; set; }
        public string CurrentDate { get; set; }

        public int? ClientId { get; set; }
        public string ClientDetail { get; set; }
        public DateTime? SalesDate { get; set; }
        public string SalesDate_Txt { get; set; }
        public string BillNo { get; set; }
        public int? ConsolidateBillNo { get; set; }
        public int? ForTheYearBillNo { get; set; }
        public string ReportingBillNo { get; set; }
        public string HSN_Code { get; set; }
        public decimal? BaseAmount { get; set; }
        public decimal? IGST_Tax { get; set; }
        public decimal? CGST_Tax { get; set; }
        public decimal? SGST_Tax { get; set; }
        public decimal? IGST_Amount { get; set; }
        public decimal? CGST_Amount { get; set; }
        public decimal? SGST_Amount { get; set; }
        public decimal? TotalAmount { get; set; }
        public string OrderNo { get; set; }
        public DateTime? OrderDate { get; set; }
        public string OrderDate_Txt { get; set; }
        public int? SateOfSupplyId { get; set; }
        public int? QuantityTypeId { get; set; }
        public string Quantity { get; set; }
        public string btnsearch { get; set; }
        public List<SalesBookEList> SalesBookDetailsList { get; set; }
        public int OrderBookId { get; set; }       
    }
    public class SalesBookEList
    {
        public int SaleBookId { get; set; }
        public int ClientId { get; set; }
        public string ClientDetail { get; set; }
        public string SalesDate_Txt { get; set; }
        public string BillNo { get; set; }
        public int ConsolidateBillNo { get; set; }
        public int ForTheYearBillNo { get; set; }
        public string ReportingBillNo { get; set; }
        public string HSN_Code { get; set; }
        public decimal? BaseAmount { get; set; }
        public decimal? IGST_Tax { get; set; }
        public decimal? CGST_Tax { get; set; }
        public decimal? SGST_Tax { get; set; }
        public decimal? TotalPer { get; set; }
        public decimal? IGST_Amount { get; set; }
        public decimal? CGST_Amount { get; set; }
        public decimal? SGST_Amount { get; set; }
        public decimal? TotalAmount { get; set; }
        public string OrderNo { get; set; }
        public string OrderDate_Txt { get; set; }
        public string GSTNo { get; set; }
        public int SateOfSupplyId { get; set; }
        public string SateOfSupply { get; set; }
        public int QuantityTypeId { get; set; }
        public string QuantityType { get; set; }
        public decimal? Quantity { get; set; }
    }
    public class SateOfSupplyE
    {
        public int SateOfSupplyId { get; set; }
        public string SateOfSupply { get; set; }
    }
    public class QuantityTypeE
    {
        public int QuantityTypeId { get; set; }
        public string QuantityType { get; set; }
    }
    public class HSN_CodeE
    {
        public string HSN_Code { get; set; }
    }

    public class DocumentTypeIdList
    {
        public int DocumentTypeId { get; set; }
        public string DocumentType { get; set; }
    }
}
