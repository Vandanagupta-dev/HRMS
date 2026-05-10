using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRModel.GSTR
{
    public class ClaimDetailsModal
    {
        public int SearchFinYear { get; set; }
        public int SearchMonth { get; set; }
        public int SearchGSTRTypeId { get; set; }
        public int FinYear { get; set; }
        public int Month { get; set; }
        public int GSTRTypeId { get; set; }

        public DateTime Date { get; set; }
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

        public List<ClaimDetailListt> ClaimDetailListForUpdate { get; set; }
    }
    public class ClaimDetailListt
    {
        public int SearchFinYear { get; set; }
        public int SearchMonth { get; set; }
        public int FinYear { get; set; }
        public int MonthNo { get; set; }
        public int GSTRTypeId { get; set; }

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
        public string UpdateBy { get; set; }
        public string IPAddress { get; set; }
        public int ExistsInvoice_number_Claim { get; set; }

    }
}
