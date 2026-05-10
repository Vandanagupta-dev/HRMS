using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRModel.Common
{
    public class MonthEndAttendanceReportModel
    {
        public int EmpId { get; set; }
        public int Month { get; set; }
        public int Year { get; set; }
        public int FullDay { get; set; }
        public int HalfDay { get; set; }
        public int Holiday { get; set; }
        public int Leave { get; set; }
        public int Sunday { get; set; }
        public int Absent { get; set; }
        public int TotalDay { get; set; }
        public int MoreCheck { get; set; }
        public int IsSentToRM { get; set; }
        public string Comment { get; set; }
        public List<MonthEndAttendanceReportData> MonthEndAttendanceReportDataList { get; set; }
        public List<CommentData> CommentDataList { get; set; }
    }
    public class MonthEndAttendanceReportData
    {
        public int ReportId { get; set; }
        public int? EmpId { get; set; }
        public string EmpName { get; set; }
        public string Location { get; set; }
        public string FirstInTime { get; set; }
        public string LastOutTime { get; set; }
        public string InTimeGPSLocation { get; set; }
        public string OutTimeGPSLocation { get; set; }
        public string TimeSpent { get; set; }
        public string SystemStatus { get; set; }
        public string StatusByRM { get; set; }
        public string StatusByAdmin { get; set; }
        public string StatusByEmp { get; set; }
        public string CommentByEmployee { get; set; }
        public int? LocationId { get; set; }
        public int? IsMultipleInTime { get; set; }
        public string WorkDate { get; set; }
        public int IsHalfDay { get; set; }
        public int OutTimeLocationId { get; set; }
        public string OutTimeLocation { get; set; }
    }
    
    public class CommentData
    {
        public string Comment { get; set; }
        public string CommentDate { get; set; }
        public string CommnetBy { get; set; }
        public string CommnetByPerson { get; set; }
    }
}
