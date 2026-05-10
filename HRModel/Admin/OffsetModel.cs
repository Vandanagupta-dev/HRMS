using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRModel.Admin
{
    public class OffsetModel
    {
        public int? EmpId { get; set; }
        public int WRIdRedio { get; set; }
        public int IdRedioExtra { get; set; }
        public Nullable<int> FinYear { get; set; }
        public Nullable<int> MonthSrNo { get; set; }
        public string YearMonthYear { get; set; }
        public string EmpName { get; set; }
        public string EmpCode { get; set; }
        public int SearchEmployee { get; set; }
        public string BtnSearch { get; set; }
        public int SearchFinYear { get; set; }
        public int SearchMonthSrNo { get; set; }
        public bool IsSelected { get; set; }
        public List<SalaryModelNw> SalarytListNew { get; set; }
        public List<ExtraModelNw> ExtratListNew { get; set; }
        public int OffsetId { get; set; }
        public Nullable<int> EtraId { get; set; }
        public Nullable<decimal> ExtraPayment { get; set; }
        public Nullable<decimal> WROffset { get; set; }
        public Nullable<int> CreateBy { get; set; }
        public Nullable<System.DateTime> CreateDate { get; set; }
        public string IpAddress { get; set; }
    }
    public class ExtraModelNw
    {
        public int Id { get; set; }
        public Nullable<int> EmpId { get; set; }
        public string Payment_Date { get; set; }
        public string ModeofPayment { get; set; }
        public string RefNo { get; set; }
        public Nullable<int> ModePayment { get; set; }
        public Nullable<decimal> ExtraAmount { get; set; }
        public Nullable<decimal> ExtraPayment { get; set; }
        public bool IsSelected1 { get; set; }
    }
    public class SalaryModelNw
    {
        public int WRId { get; set; }
        public Nullable<int> FinYear { get; set; }
        public string MonthSrNo { get; set; }
        public Nullable<int> EmpId { get; set; }
        public Nullable<decimal> ActuaAmount { get; set; }
        public Nullable<decimal> WROffset { get; set; }
        public bool IsSelected2 { get; set; }
    }
}
