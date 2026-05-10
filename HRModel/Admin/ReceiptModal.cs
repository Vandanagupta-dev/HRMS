using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRModel.Admin
{
    public class ReceiptModal
    {
        public int? OnAccountOff { get; set; }
        public int? ClientId { get; set; }
        public string ClientDetail { get; set; }
        public int? ClientId_Search { get; set; }
        public string ClientDetail_Search { get; set; }
        public string Type { get; set; }
        public int EmpId { get; set; }
        public int EmpId1 { get; set; }
        public string Search { get; set; }
        public string FromDate { get; set; }
        public string ToDate { get; set; }
        public string Date_Txt { get; set; }
        public int ModeId { get; set; }
        public string Amount_Txt { get; set; }
        public string RefrenceNo { get; set; }
        public string CreateBy { get; set; }
        public DateTime CreateDate { get; set; }
        public string IpAddress { get; set; }
        public int FromBankId { get; set; }
        public int ToBankId { get; set; }
        public int To_From_Bank { get; set; }
        public List<ReceiptModalList> ReceiptModalDetails { get; set; }
    }
    public class ReceiptModalList
    {
        public int? Id { get; set; }
        public string EmpName { get; set; }
        public string Receipt_Date { get; set; }
        public int? ModeofReceipt { get; set; }
        public string MODE_Name { get; set; }
        public string RefNo { get; set; }
        public decimal Amount { get; set; }
        public string ToBank { get; set; }
        public string FromBank { get; set; }
        public string To_From_Bank { get; set; }
    }
}
