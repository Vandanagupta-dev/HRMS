using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
namespace HRModel
{
    public class AttReportModel
    {
        //Intime

        public int MoreCheck { get; set; }
        public string InTimeCurrentLocation { get; set; }
        public string OutTimeCurrentLocation { get; set; }
        public string gUILocation { get; set; }
        public string gUILatitude { get; set; }
        public string gUILongitude { get; set; }
        public string TodayDateTime { get; set; }
        public string SelectedStatusByRM { get; set; }
        public int fromLanding { get; set; }
        public int TaskCompleteCount { get; set; }
        public int PendingStatusUpdation { get; set; }
        public int PendingForTesting { get; set; }
        public int EmpIdOnDailyWork { get; set; }
        public int PendingForLive { get; set; }
        public int PendingForRepository { get; set; }
        public int OuttimeCount { get; set; }
        public int RMOuttimeCount { get; set; }
        public int ID { get; set; }
        [Required(ErrorMessage = "Please select location.")]
        public int LocationId { get; set; }
        public int InTimeLocationId { get; set; }
        [Required(ErrorMessage = "Please select location.")]
        public int OutTimeLocationId { get; set; }
        [Required(ErrorMessage = "Please select time over or not.")]
        public int TimeOver { get; set; }
        [Required(ErrorMessage = "Please enter your in time.")]
        public string InTime { get; set; }
        [Required(ErrorMessage = "Please select type of out time.")]
        public int OuttimeSystem { get; set; }
        [Required(ErrorMessage = "Please enter your out time.")]
        public string OutTime { get; set; }
        [Required(ErrorMessage = "Please enter previous location out time.")]
        public string PreOutTime { get; set; }
        [Required(ErrorMessage = "Please enter current location in time.")]
        public string LaterInTime { get; set; }
        [RegularExpression(@"^(?:(?:31(\/|-|\.)(?:0?[13578]|1[02]))\1|(?:(?:29|30)(\/|-|\.)(?:0?[1,3-9]|1[0-2])\2))(?:(?:1[6-9]|[2-9]\d)?\d{2})$|^(?:29(\/|-|\.)0?2\3(?:(?:(?:1[6-9]|[2-9]\d)?(?:0[48]|[2468][048]|[13579][26])|(?:(?:16|[2468][048]|[3579][26])00))))$|^(?:0?[1-9]|1\d|2[0-8])(\/|-|\.)(?:(?:0?[1-9])|(?:1[0-2]))\4(?:(?:1[6-9]|[2-9]\d)?\d{2})$", ErrorMessage = "Date should be in dd/mm/yyyy format.")]
        public string WrkDate { get; set; }
        [RegularExpression(@"^(?:(?:31(\/|-|\.)(?:0?[13578]|1[02]))\1|(?:(?:29|30)(\/|-|\.)(?:0?[1,3-9]|1[0-2])\2))(?:(?:1[6-9]|[2-9]\d)?\d{2})$|^(?:29(\/|-|\.)0?2\3(?:(?:(?:1[6-9]|[2-9]\d)?(?:0[48]|[2468][048]|[13579][26])|(?:(?:16|[2468][048]|[3579][26])00))))$|^(?:0?[1-9]|1\d|2[0-8])(\/|-|\.)(?:(?:0?[1-9])|(?:1[0-2]))\4(?:(?:1[6-9]|[2-9]\d)?\d{2})$", ErrorMessage = "Date should be in dd/mm/yyyy format.")]
        public string WrkDate1 { get; set; }
        [Required(ErrorMessage = "Please enter reason of change location.")]
        public string RemarksDiffrentlocation { get; set; }
        public string TimeSpent { get; set; }

        public int EmpId1 { get; set; }
        public int EmpId { get; set; }
        public int ReportingManagerEmpId { get; set; }
        public String EmpName { get; set; }
        public string LocationName { get; set; }
        public string Day { get; set; }
        public string InTimeNew { get; set; }
        public string OutTimeNew { get; set; }
        public string Status1 { get; set; }
        public string SearchRecord { get; set; }

        public string OfficeHours { get; set; }
        public string TotalHours { get; set; }
        public int Usertype { get; set; }
        [Required(ErrorMessage = "Please enter From Date")]
        [RegularExpression(@"^(?:(?:31(\/|-|\.)(?:0?[13578]|1[02]))\1|(?:(?:29|30)(\/|-|\.)(?:0?[1,3-9]|1[0-2])\2))(?:(?:1[6-9]|[2-9]\d)?\d{2})$|^(?:29(\/|-|\.)0?2\3(?:(?:(?:1[6-9]|[2-9]\d)?(?:0[48]|[2468][048]|[13579][26])|(?:(?:16|[2468][048]|[3579][26])00))))$|^(?:0?[1-9]|1\d|2[0-8])(\/|-|\.)(?:(?:0?[1-9])|(?:1[0-2]))\4(?:(?:1[6-9]|[2-9]\d)?\d{2})$", ErrorMessage = "Date should be in dd/mm/yyyy format.")]
        public string FromDate { get; set; }
        [Required(ErrorMessage = "Please enter To Date")]
        [RegularExpression(@"^(?:(?:31(\/|-|\.)(?:0?[13578]|1[02]))\1|(?:(?:29|30)(\/|-|\.)(?:0?[1,3-9]|1[0-2])\2))(?:(?:1[6-9]|[2-9]\d)?\d{2})$|^(?:29(\/|-|\.)0?2\3(?:(?:(?:1[6-9]|[2-9]\d)?(?:0[48]|[2468][048]|[13579][26])|(?:(?:16|[2468][048]|[3579][26])00))))$|^(?:0?[1-9]|1\d|2[0-8])(\/|-|\.)(?:(?:0?[1-9])|(?:1[0-2]))\4(?:(?:1[6-9]|[2-9]\d)?\d{2})$", ErrorMessage = "Date should be in dd/mm/yyyy format.")]
        public string ToDate { get; set; }
        public string InTimeIpAddress { get; set; }
        public string OutTimeIpAddress { get; set; }
        public int employeeStatus { get; set; }
        public int TaskCount { get; set; }
        public int TaskPendingForReview { get; set; }
        public int IsAdmin { get; set; }
        public List<AttReportReport> AttendanceReportList { get; set; }
        public List<AttReportReport> AttendanceReportList1 { get; set; }
        public List<Activity> ActivityList { get; set; }
        public List<ActivityD> UserActivityList { get; set; }
        public int IsSentWeeklyReportId { get; set; }
        public int PendencyId { get; set; }
        public string PendencyReason { get; set; }
        public string ActionReason { get; set; }
        public int OutTimePendencyId { get; set; }
        public string OutTimePendencyReason { get; set; }
    }
    public partial class RMGetdataforUpdate_Result
    {
        public Nullable<System.DateTime> Dates { get; set; }
        public int EmpId { get; set; }
        public string EmpName { get; set; }
        public Nullable<System.DateTime> InTime { get; set; }
        public Nullable<System.DateTime> OutTime { get; set; }
        public string WorkLocation { get; set; }
        public string TotalHour { get; set; }
        public string AttendanceStatus { get; set; }
        public string Status { get; set; }
        public string RMStatus { get; set; }
        public Nullable<int> TotalOfficeTime { get; set; }
        public Nullable<int> WorkTimeSpent { get; set; }
        public Nullable<decimal> Efficiency { get; set; }
        public string SystemStatus { get; set; }
        public Nullable<int> ReportingManagerEmpId { get; set; }
        public string ReportingManagerEmpName { get; set; }
    }
    public class AttReportReport
    {
        public int EmpId { get; set; }
        public String EmpName { get; set; }
        public string ShiftTiming { get; set; }
        public String EmpCode { get; set; }
        public string LocationName { get; set; }
        public string WrkDate { get; set; }
        public string Day { get; set; }
        public string InTimeNew { get; set; }
        public string OutTimeNew { get; set; }
        public string Status1 { get; set; }
        public string RMStatus { get; set; }
        public string AttStatus { get; set; }
        public string Status2 { get; set; }
        public string OfficeHours { get; set; }
        public string TotalHours { get; set; }
        public string InTimeIpAddress { get; set; }
        public string OutTimeIpAddress { get; set; }
        public bool UserStatus { get; set; }
        public DateTime WorkDate { get; set; }
        public string WorkDay { get; set; }
        public int TotalInTimeCount { get; set; }
        public string Remark { get; set; }

        public Nullable<int> TotalOfficeTime { get; set; }
        public Nullable<int> WorkTimeSpent { get; set; }
        public Nullable<decimal> Efficiency { get; set; }
        public string SystemStatus { get; set; }

        public Nullable<int> ReportingManagerEmpId { get; set; }
        public string ReportingManagerEmpName { get; set; }
    }
    public class Activity
    {
        public int ActivityId { get; set; }
        public string ActivityName { get; set; }
    }
    public class ActivityD
    {
        public int ActivityId { get; set; }
        public int ActivityDone { get; set; }
        public int ActivityTime { get; set; }
        public string NoActivityReason { get; set; }
    }
    public partial class WorkLocationE
    {
        public int LocationId { get; set; }
        public string LocationName { get; set; }
    }
}
