using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRModel.Admin
{
    public class SalaryMasterModel
    {
        public int EmpId { get; set; }
        public int FinYear { get; set; }
        public int EmpStatus { get; set; }
        public int MonthSrNo { get; set; }
        public string BtnSearch { get; set; }
        public List<SalaryMasterEmpList> SalaryMasterEmpDetails { get; set; }
    }
    public class SalaryMasterEmpList
    {
        public int SMId { get; set; }
        public int EmpId { get; set; }
        public string EmpName { get; set; }
        public string EmpCode { get; set; }
        public Nullable<int> FinYear { get; set; }
        public Nullable<int> MonthSrNo { get; set; }
        public Nullable<decimal> Basic { get; set; }
        public Nullable<decimal> HRA { get; set; }
        public Nullable<decimal> DA { get; set; }
        public Nullable<decimal> Conveyance { get; set; }
        public Nullable<decimal> Medical { get; set; }
        public Nullable<decimal> FoodAllowance { get; set; }
        public Nullable<decimal> AdditionalAllowance { get; set; }
        public Nullable<decimal> MonthlyIncentive { get; set; }
        public Nullable<decimal> NightShiftAllowance { get; set; }
        public Nullable<decimal> Annual_Bonus { get; set; }
        public Nullable<decimal> Total { get; set; }
    }
  
}
