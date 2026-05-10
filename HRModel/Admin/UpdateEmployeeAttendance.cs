using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRModel.Admin
{
    public class UpdateEmployeeAttendance
    {
        public int? EmpId { get; set; }

        public int UEmpId { get; set; }
        public int DDYear { get; set; }
        public int DDMonth { get; set; }
        public int? Status { get; set; }
        public int? Active { get; set; }
        public string UpdateStatus { get; set; }
        public int IsAdmin { get; set; }
        public string Search { get; set; }
        public List<UpdateEmployeeAttendanceData> UpdateEmployeeAttendanceDataList { get; set; }
        public List<UpdateEmployeeAttendanceData> UpdatedEmployeeAttendanceDataList { get; set; }
        public List<CheckBoxData> AttendanceReportList { get; set; }
    }
    public class UpdateEmployeeAttendanceData
    {
        public int EmpId { get; set; }
        public string EmpName { get; set; }
        public string WorkDate { get; set; }
        public string InTime { get; set; }
        public string InTimeLocation { get; set; }
        public string InTimeCurrentLocation { get; set; }
        public string OutTime { get; set; }
        public string OutTimeLocation { get; set; }
        public string OutTimeCurrentLocation { get; set; }
        public string SpentTime { get; set; }
        public string UpdatedStatus { get; set; }
        public string UpdatedBy { get; set; }
        public int UpdatedById { get; set; }
        public int CheckStatus { get; set; }
        public string DaysName { get; set; }
        public string ShiftTiming { get; set; }
        public string ActualSpentTime { get; set; }
    }
    public class CheckBoxData
    {
        public bool IsSelected { get; set; }
        public int EmpId { get; set; }
        public string WorkDate { get; set; }
    }
}
