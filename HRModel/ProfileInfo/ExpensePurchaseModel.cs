using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRModel.Admin
{
    public class ExpensePurchaseModel
    {
        public string FromDate { get; set; }
        public string ToDate { get; set; }
        public string dateofPurchase { get; set; }
        public string RefrenceNo { get; set; }
        public int? AccountHeadId { get; set; }
        public string AccountHead { get; set; }
        public int? Taxcgst { get; set; }
        public int? Taxsgst { get; set; }
        public int? ClientId { get; set; }
        public string ClientDetail { get; set; }
        public decimal? cgstAmount { get; set; }
        public decimal? sgstAmount { get; set; }
        public int? taxCess  { get; set; }
        public decimal? taxCessAmount { get; set; }
        public decimal GrossAmount { get; set; }
        public decimal roundoff { get; set; }
        public decimal? Amount { get; set; }
        public string IpAddress { get; set; }
        public string HSNCODE { get; set; }
        public int Quantity { get; set; }
        public decimal Rate { get; set; }
        public decimal? IGSTAmount { get; set; }
        public decimal? IGSTTax { get; set; }
        public string Description { get; set; }
        public int headid { get; set; }



        public List<ExpenseData> ExpenseList { get; set; }
 
    }
    public class ExpenseData
    {
        public int id { get; set; }

        public string HSNCODE { get; set; }
        public int Quantity { get; set; }
        public decimal  Rate { get; set; }
        public decimal IGSTTax { get; set; }
        public decimal IGSTAmount { get; set; }
        public string Description { get; set; }
        public string  Date { get; set; }
        public string BillNo { get; set; }
        public int? AccountHeadId { get; set; }
        public string AccountHead { get; set; }
        public decimal Taxcgst { get; set; }
        public int PartyId { get; set; }
        public string  CompanyName { get; set; }
        public decimal Taxsgst { get; set; }
        public decimal cgstAmount { get; set; }
        public decimal sgstAmount { get; set; }
        public decimal taxCess { get; set; }
        public decimal taxCessAmount { get; set; }
        public decimal GrossAmount { get; set; }
        public decimal RoundOff { get; set; }
        public string IpAddress { get; set; }
        public int? ExpanceId { get; set; }
        public decimal? Amount { get; set; }
        public int headid { get; set; }
    }
}
