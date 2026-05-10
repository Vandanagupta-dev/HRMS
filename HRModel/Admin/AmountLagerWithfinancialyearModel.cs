using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.ComponentModel.DataAnnotations;
using System.Threading.Tasks;

namespace HRModel.Admin
{
    public class AmountLagerWithfinancialyearModel
    {
        public int? EmpId { get; set; }
        public int? IsAdmin { get; set; }
        public Nullable<int> FinYear { get; set; }
        public int SearchEmployee { get; set; }
        public string BtnSearch { get; set; }
        public int SearchFinYear { get; set; }
        public List<AmountLagerWithfinancialyearReport> AmountLagerWithfinancialyearList { get; set; }
              
    }
    public class AmountLagerWithfinancialyearReport
    {
        public int tempId { get; set; }
        public string dates { get; set; }
        public string details { get; set; }
        public Nullable<decimal> debit { get; set; }
        public Nullable<decimal> credit { get; set; }
        public Nullable<decimal> balances { get; set; }
        public string Type { get; set; }
        public string FileName { get; set; }
    }
}
