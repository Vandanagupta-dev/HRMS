using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRModel.Admin
{
    public class ExtraPaymentModal
    {
        public int EmpId { get; set; }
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
        public int EmpBankId { get; set; }
        public List<ExtraPaymentModalList> ExtraPaymentModalDetails { get; set; }
    }
    public class ExtraPaymentModalList
    {
        public int? Id { get; set; }
        public string EmpName { get; set; }
        public string Payment_Date { get; set; }
        public int? ModeofPayment { get; set; }
        public string MODE_Name { get; set; }
        public string RefNo { get; set; }
        public decimal Amount { get; set; }

        public string ToBank { get; set; }
        public string FromBank { get; set; }

    }
}
