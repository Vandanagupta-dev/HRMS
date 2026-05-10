using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.ComponentModel.DataAnnotations;
using System.Threading.Tasks;

namespace HRModel.Admin
{
    public class WagesRegisterModel
    {
        public int? MonthSrNo { get; set; }
        public string BtnSearch { get; set; }
        public string DateofPayment { get; set; }
        public string Date_Txt { get; set; }
        public int SearchEmployee { get; set; }
        public int PickEmpId { get; set; }
        public int SearchFinYear { get; set; }
        public int SearchMonthSrNo { get; set; }
        public int FinYear { get; set; }
        public Nullable<int> ModeOfPayment { get; set; }
        public Nullable<int> ReportType { get; set; }
        public Nullable<int> EmpId { get; set; }
        public string EmpCode { get; set; }
        public string EmpName { get; set; }
        public List<JoinAndRelievinglist> EmpJoinRelievingList { get; set; }
        public List<JoinAndRelievinglist> Prev_EmpJoinRelievingList { get; set; }
        public List<JoinAndRelievinglist> Prev_UpdatePendingPaymentList { get; set; }
        public List<JoinAndRelievinglist> PendingForPayment { get; set; }
        public List<JoinAndRelievinglist> WagesRegisterYearlyReportList { get; set; }
        public int WRId { get; set; }
        public Nullable<int> PaymentCount { get; set; }
        public int WRPaymentId { get; set; }
        public string IpAddress { get; set; }
        public Nullable<int> CreateBy { get; set; }
        public Nullable<System.DateTime> CreateDate { get; set; }

        public string OnAccountOff { get; set; }
        public int? ClientId { get; set; }
        public string ClientDetail { get; set; }
        public int? ClientId_Search { get; set; }
        public string ClientDetail_Search { get; set; }
        public int? SateOfSupplyId { get; set; }
        public string Type { get; set; }
        public int EmpId1 { get; set; }
        public string Search { get; set; }
        public string FromDate { get; set; }
        public string ToDate { get; set; }
        public int ModeId { get; set; }
        public int ModeIdSearch { get; set; }
        public string Amount_Txt { get; set; }
        public string Amount_Txt1 { get; set; }
        public string Description { get; set; }
        public string Pay_Amount { get; set; }
        public string RefrenceNo { get; set; }
        public string OtherBank { get; set; }
        public int EmpBankId { get; set; }
        public int FromBankId { get; set; }
    }
    public class JoinAndRelievinglist
    {
        public int NewRow { get; set; }
        public int WRId { get; set; }
        public int? EmpId { get; set; }
        public string EmpName { get; set; }
        public string EmpCode { get; set; }
        public string BankName { get; set; }
        public string IFSCcode { get; set; }
        public string AccountNo { get; set; }
        public string PanNo { get; set; }
        public string UAN_NO { get; set; }
        public string ESIC_No { get; set; }

        public int HistoryCount { get; set; }

        public string RequiredDays { get; set; }
        public string PersentDay { get; set; }
        public string PayableDays { get; set; }
        public string MonthDays { get; set; }
        public Nullable<decimal> Basic { get; set; }
        public Nullable<decimal> HRA { get; set; }
        public Nullable<decimal> DA { get; set; }
        public Nullable<decimal> Conveyance { get; set; }
        public Nullable<decimal> Medical { get; set; }
        public Nullable<decimal> FoodAllowance { get; set; }
        public Nullable<decimal> AdditionalAllowance { get; set; }
        public Nullable<decimal> MonthlyIncentive { get; set; }
        public Nullable<decimal> NightShiftAllowance { get; set; }
        public Nullable<decimal> Bonus { get; set; }
        public Nullable<decimal> Total { get; set; }

        public Nullable<decimal> EmpPF { get; set; }
        public Nullable<decimal> EmpESIC { get; set; }
        public Nullable<decimal> Advance { get; set; }
        public Nullable<decimal> TDS { get; set; }
        public Nullable<decimal> Other { get; set; }
        public Nullable<decimal> DeductionsTotal { get; set; }
        public Nullable<decimal> NetPayment { get; set; }
        public Nullable<int> ModeofPayment { get; set; }
        public string RefNo { get; set; }
        public string DateofPayment { get; set; }
        public Nullable<int> FinYear { get; set; }
        public Nullable<int> MonthSrNo { get; set; }
        public string YearMonthYear { get; set; }
        public Nullable<int> PaymentCount { get; set; }
        public Nullable<decimal> PaidPayment { get; set; }
        public Nullable<int> Count { get; set; }
        public Nullable<decimal> ActualPaidPayment { get; set; }
        public Nullable<decimal> BalancePayment { get; set; }

        public int EmpBankId { get; set; }
        public int FromBankId { get; set; }
        public string WageDate { get; set; }
    }
}
