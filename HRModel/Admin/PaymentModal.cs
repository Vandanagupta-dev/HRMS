using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRModel.Admin
{
    public class PaymentModal
    {
        public string OnAccountOff { get; set; }
        public int? ClientId { get; set; }
        public string ClientDetail { get; set; }
        public int? ClientId_Search { get; set; }
        public string ClientDetail_Search { get; set; }
        public int? SateOfSupplyId { get; set; }
        public string Type { get; set; }
        public int EmpId { get; set; }
        public int EmpId1 { get; set; }
        public string Search { get; set; }
        public string FromDate { get; set; }
        public string ToDate { get; set; }
        public string Date_Txt { get; set; }
        public int ModeId { get; set; }
        public int ModeIdSearch { get; set; }
        public string Amount_Txt { get; set; }
        public string Amount_Txt1 { get; set; }
        public string Description { get; set; }
        public string Pay_Amount { get; set; }
        public string RefrenceNo { get; set; }
        public string OtherBank { get; set; }
        public int? CreateBy { get; set; }
        public DateTime CreateDate { get; set; }
        public string IpAddress { get; set; }
        public int FromBankId { get; set; }
        public int EmpBankId { get; set; }
        public int BifurcationAmount { get; set; }
        public List<PaymentModalList> PaymentModalDetails { get; set; }
        public List<Bifurcation_E> AmountList { get; set; }
        public int PaymentId { get; set; }
    }
    public class PaymentModalList
    {
        public int? Id { get; set; }
        public int? PaymentId { get; set; }
        public string EmpName { get; set; }
        public string Payment_Date { get; set; }
        public int? ModeofPayment { get; set; }
        public string MODE_Name { get; set; }
        public string RefNo { get; set; }
        public decimal Amount { get; set; }
        public string To_From_Bank { get; set; }
        public string FromBank { get; set; }
        public string Other_Bank { get; set; }
        public string AccountOF { get; set; }

    }
    public class WRDetail_E
    {
        public int WRId { get; set; }
        public decimal BalancePayment { get; set; }
    }

    public partial class Sp_GetSelectPayment_Outstanding_E
    {
        public int PaymentOutstanding_ID { get; set; }
        public Nullable<int> Emp_Vendor_Id { get; set; }
        public string EmpName { get; set; }
        public Nullable<decimal> Amount { get; set; }
        public string Payment_Date { get; set; }
        public int WRId { get; set; }
    }
    public class Bifurcation_E
    {
        public int? WRId { get; set; }
        public string Amount { get; set; }
    }
}
