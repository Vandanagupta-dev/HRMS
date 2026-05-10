using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRModel.Admin
{
    public class ExpensiveModal
    {
        public DateTime SalesDate { get; set; }
        public int ID_A { get; set; }
        public int ID { get; set; }
        public string Date_Txt { get; set; }
        public string Date_Txt2 { get; set; }
        public string RefrenceNo { get; set; }
        public int? AccountHeadId { get; set; }
        public string AccountHead { get; set; }
        public string Rate_Per { get; set; }
        public string Taxable_Value { get; set; }
        public string Integrated_Tax { get; set; }
        public string Central_Tax { get; set; }
        public string State_UT_tax { get; set; }
        public string Cess { get; set; }
        public string ModeId { get; set; }
        public string ClientId { get; set; }
        public string ClientDetail { get; set; }
        public string CreateBy { get; set; }
        public DateTime CreateDate { get; set; }
        public string IpAddress { get; set; }

        public string Date_From { get; set; }
        public string Date_To { get; set; }
        public List<ExpenseEList> ExpenseDetailsList { get; set; }
        public int ForLinked { get; set; }
    }
    public class ExpenseEList
    {
        public int? ID { get; set; }
        public string Date { get; set; }
        public string RefrenceNo { get; set; }
        public string AccountHead { get; set; }
        public string MODE { get; set; }
        public string CompanyName { get; set; }

        public int? AccountHeadId { get; set; }

        public decimal? Rate_Per { get; set; }
        public decimal? Taxable_Value { get; set; }
        public decimal? Integrated_Tax { get; set; }
        public decimal? Central_Tax { get; set; }
        public decimal? State_UT_tax { get; set; }
        public decimal? Cess { get; set; }

        public int? ModeId { get; set; }
        public int? ClientId { get; set; }

        public int LinkGSTRId { get; set; }
    }
    public class GetAccountHeadA
    {
        public int AccountHeadId { get; set; }
        public string AccountHead { get; set; }
    }
}
