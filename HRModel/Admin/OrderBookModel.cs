using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRModel.Admin
{
    public class OrderBookModel
    {
        public int SearchFinYear { get; set; }
        public int? SearchMonth { get; set; }
        public string SearchClientDetail { get; set; }
        public string btnsearch { get; set; }
        public int? ID { get; set; }
        public int? OrderBookId { get; set; }
        public String Filename { get; set; }
        public int ClientId { get; set; }
        public string ClientDetail { get; set; }
        public string ClientName { get; set; }
        public string OrderDate { get; set; }
        public string OrderNo { get; set; }
        public string Amount { get; set; }
        public int? TaxTypeId { get; set; }
        public string TaxType { get; set; }
        public string Tax { get; set; }
        public string Tax_Amount { get; set; }
        public string Total_Amount { get; set; }
        public int? BillTypeId { get; set; }
        public string BillType { get; set; }
        public string Status { get; set; }
        public string StatusS1 { get; set; }
        public string DescriptionOfWork { get; set; }
        public string Description { get; set; }
        public string Multi_Amount { get; set; }
        public string Multi_Tax { get; set; }
        public string Multi_Tax_Amount { get; set; }
        public string Multi_Total_Amount { get; set; }

        [RegularExpression(@"^(?:(?:31(\/|-|\.)(?:0?[13578]|1[02]))\1|(?:(?:29|30)(\/|-|\.)(?:0?[1,3-9]|1[0-2])\2))(?:(?:1[6-9]|[2-9]\d)?\d{2})$|^(?:29(\/|-|\.)0?2\3(?:(?:(?:1[6-9]|[2-9]\d)?(?:0[48]|[2468][048]|[13579][26])|(?:(?:16|[2468][048]|[3579][26])00))))$|^(?:0?[1-9]|1\d|2[0-8])(\/|-|\.)(?:(?:0?[1-9])|(?:1[0-2]))\4(?:(?:1[6-9]|[2-9]\d)?\d{2})$", ErrorMessage = "Date should be in dd/mm/yyyy format.")]
        public string StartDate { get; set; }
        public string CompletionDate { get; set; }
        public string ExpCompletionDate { get; set; }
        public string ActualCompletionDate { get; set; }
        public int CreateBy { get; set; }
        public DateTime CreateDate { get; set; }
        public int? UpdateBy { get; set; }
        public DateTime UpdateOn { get; set; }
        public string IPAddress { get; set; }
        public string Quantity { get; set; }
        public string Rate { get; set; }
        public int? QuantityTypeId { get; set; }
        public string Comment { get; set; }
        public string File_Description { get; set; }
        public int? Document_TypeID { get; set; }
        public List<OrderBookModelList> OrderBookModelDetails { get; set; }
    }
    public class OrderBookModelList
    {
        public int? ID { get; set; }
        public int? OrderBookId { get; set; }
        public int? ClientId { get; set; }
        public string ClientDetail { get; set; }
        public string ClientName { get; set; }
        public string OrderDate_1 { get; set; }
        public string OrderNo { get; set; }
        public decimal? Amount { get; set; }
        public int? TaxTypeId { get; set; }
        public string TaxType { get; set; }
        public decimal? Tax { get; set; }
        public decimal? Tax_Amount { get; set; }
        public decimal? Total_Amount { get; set; }
        public int? BillTypeId { get; set; }
        public string BillType { get; set; }
        public string DescriptionOfWork { get; set; }
        public string StartDate_1 { get; set; }
        public string CompletionDate_1 { get; set; }
        public string ExpCompletionDate_1 { get; set; }
        public string ActualCompletionDate_1 { get; set; }
        public int DocumentExists { get; set; }
        public string Quantity { get; set; }
        public int? QuantityTypeId { get; set; }
        public string QuantityType { get; set; }
        public string Comment { get; set; }
        public string Status { get; set; }
        public string File_Description { get; set; }
    }
    public class OrderBookDocumentList
    {
        public int OrderBookId_DocumentId { get; set; }
        public string Document { get; set; }
        public string File_Description { get; set; }
        public int? Document_TypeID { get; set; }
        public string DocumentType { get; set; }
    }
    public class OBMultipleEntry
    {
        public int RowId { get; set; }
        public string Description { get; set; }
        public string Multi_Amount { get; set; }
        public string Multi_Tax { get; set; }
        public string Multi_Tax_Amount { get; set; }
        public string Multi_Total_Amount { get; set; }
        public string Quantity { get; set; }
        public int QuantityTypeId { get; set; }
        public string QuantityType { get; set; }
        public string Multi_Rate { get; set; }
    }
}

