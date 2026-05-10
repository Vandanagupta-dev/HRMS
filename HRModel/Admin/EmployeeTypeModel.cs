using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
namespace HRModel
{
   public  class EmployeeTypeModel
    {
        [Required(ErrorMessage = "Please Enter User Type")]
        public string UserType { get; set; }
        public int LTId { get; set; }
        public int EmpId { get; set; }
        public string UserTypeSearch { get; set; }

        public int DrpUsertype { get; set; }
        public List<EmployeeType> EmployeeTypeList { get; set; }
        public List<EmployeeUpdateList> EmployeeUpdateLists { get; set; }
    }
    public class EmployeeType
    {
        public int LTId { get; set; }
        public string UserTypeName { get; set; }
        public DateTime CreateDate { get; set; }
        public int CreateBy { get; set; }
        public string CreateByName { get; set; }
        public int IsActive { get; set; }
        public string Status { get; set; }
    }
    public class EmployeeUpdateList
    {
        public int EmpId { get; set; }
        public string EmpCode { get; set; }
        public string EmpName { get; set; }
        public string EmpStatus { get; set; }
        public int LTId { get; set; }
        public string UserTypeName { get; set; }
        
    }
    public class GetAttendanceForTheMonthListResult
    {
        public DateTime? AsOnDate { get; set; }
        public int? YrMth { get; set; }
        public int? Yr { get; set; }
        public int? EmpId { get; set; }
        public string EmpName { get; set; }
        public int? NoOfDay { get; set; }
        public int? Sunday { get; set; }
        public int? SS { get; set; }
        public int? Holiday { get; set; }
        public int? DS { get; set; }
        public int? Present { get; set; }
        public string PresentTxt { get; set; }
        public int? Leave { get; set; }
        public string LeaveTxt { get; set; }
        public int? YetToUpdate { get; set; }
        public int? TotalTimeRequired { get; set; }
        public int? AdditionalTime { get; set; }
        public int? TotalTimePresense { get; set; }
        public int? YetToUpdateTime { get; set; }
        public int? AdditionalTimeRequired { get; set; }

        public DateTime? FromDate  { get; set; }
        public string WorkingDay { get; set; }
        public string WorkingTime { get; set; }
        public string WorkTimeSpent { get; set; }
        public string Efficiency { get; set; }
    }
    public class PeriodDetailE
    {
        public DateTime? PeriodFrom { get; set; }
        public DateTime? PeriodTo { get; set; }
        public string MonthYear { get; set; }

    }
}
