using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
namespace HRModel.Login
{
    public class LandingModel
    {
        public int ReportCount { get; set; }
        public int ReportCountForAdmin { get; set; }
        public int AttendanceReportCount { get; set; }
        public int WorkReportCount { get; set; }
        public int AttendanceReportCountForAdmin { get; set; }
        public int WorkReportCountForAdmin { get; set; }
        public string AadhaarNo { get; set; }
        public int IsLavel1Review { get; set; }
        public int IsLavel2Review { get; set; }
        public int InrogressTask { get; set; }
        public int UnAssignedTask { get; set; }
        public string OtherLocation { get; set; }
        public UpdatePassword UpdatePassword { get; set; }
        public UpdateProfile UpdateProfile { get; set; }
        public int? RollType { get; set; }
        //Intime
        public int ID { get; set; }
        public int EmpId { get; set; }
        [Required(ErrorMessage = "Please select location.")]
        public int LocationId { get; set; }
        public int InTimeLocationId { get; set; }
        [Required(ErrorMessage = "Please select location.")]
        public int OutTimeLocationId { get; set; }
        [Required(ErrorMessage = "Please select time over or not.")]
        public int TimeOver { get; set; }
        public string InTime { get; set; }
        [Required(ErrorMessage = "Please select type of out time.")]
        public int OuttimeSystem { get; set; }
        [Required(ErrorMessage = "Please enter your out time.")]
        public string OutTime { get; set; }
        [RegularExpression(@"^(?:(?:31(\/|-|\.)(?:0?[13578]|1[02]))\1|(?:(?:29|30)(\/|-|\.)(?:0?[1,3-9]|1[0-2])\2))(?:(?:1[6-9]|[2-9]\d)?\d{2})$|^(?:29(\/|-|\.)0?2\3(?:(?:(?:1[6-9]|[2-9]\d)?(?:0[48]|[2468][048]|[13579][26])|(?:(?:16|[2468][048]|[3579][26])00))))$|^(?:0?[1-9]|1\d|2[0-8])(\/|-|\.)(?:(?:0?[1-9])|(?:1[0-2]))\4(?:(?:1[6-9]|[2-9]\d)?\d{2})$", ErrorMessage = "Date should be in dd/mm/yyyy format.")]
        public string WrkDate { get; set; }
        public string RemarksDiffrentlocation { get; set; }
        public string TimeSpent { get; set; }
        public string Status1 { get; set; }
        public int DualRoleId { get; set; }
        public int RoleId { get; set; }
        public List<DualRoleList> DualRoleListE { get; set; }
        public List<LeaveList> LeaveLists { get; set; }
        public List<ListofHomePageCount> HomePageCountList { get; set; }
        public List<CalenderLocation> CalenderLocList { get; set; }
        public List<ListOfLocation> ListOfLocationList { get; set; }
        public List<AdminCalendar> AdminCalendarList { get; set; }
        public List<PendencyTaskData> AdminPendencyTaskList { get; set; }
        public List<BirthDay> BirthDayList { get; set; }
        public int YetToStart { get; set; }
        public int PendingForTesting { get; set; }
        public int PendingforLive { get; set; }
        public int PendingforRepository { get; set; }
        public int RepositoryFail { get; set; }
        public int EmpIdOnDailyWork { get; set; }
    }
    public class PendencyTaskData
    {
        public int YetToStart { get; set; }
        public int InProgress { get; set; }
        public int PendingForTesting { get; set; }
        public int PendingOfLive { get; set; }
        public int PendingForLiveAcceptance { get; set; }
        public int PendingForRepository { get; set; }
        public int PendingForAcceptance { get; set; }
    }
    public class UpdatePassword
    {
        [Required(ErrorMessage = "Please Enter Current Password")]

        public string CurrentPassword { get; set; }
        [Required(ErrorMessage = "Please Enter New Password")]
        public string NewPassword { get; set; }
        [Required(ErrorMessage = "Please Enter Confirm Password")]
        [CompareAttribute("NewPassword", ErrorMessage = "Password Not Match")]
        public string C_NewPassword { get; set; }
    }
    public class UpdateProfile
    {
        public string AadhaarNo { get; set; }
        public string DateOfBirth { get; set; }
        public int? Title { get; set; }
        public string EmpName { get; set; }
        public int? Gender { get; set; }
        public int? MaritalStatus { get; set; }
        public string MobileNo { get; set; }
        public string AlternateMobileNo { get; set; }
        [RegularExpression(@"^([a-zA-Z0-9_\.\-])+\@(([a-zA-Z0-9\-])+\.)+([a-zA-Z0-9]{2,4})+$",
        ErrorMessage = "Please Enter Correct Email Id")]
        public string OfficeMailId { get; set; }
        [RegularExpression(@"^([a-zA-Z0-9_\.\-])+\@(([a-zA-Z0-9\-])+\.)+([a-zA-Z0-9]{2,4})+$",
        ErrorMessage = "Please Enter Correct Email Id")]
        public string ParMailId { get; set; }
        public int? Department { get; set; }
        public int? Designation { get; set; }
        public string DOJ { get; set; }
        public string AsPerLatterJoiningDate { get; set; }
        public int? ReportingManager { get; set; }
        public int? Experience { get; set; }
        public string CurrentAddress { get; set; }
        public string PermanentAddress { get; set; }
        public string EffectiveDesignationDate { get; set; }
        public string UserImage { get; set; }
        public string ESIC_No { get; set; }
        public string UAN_NO { get; set; }
        public string PanNo { get; set; }
        public string BankName { get; set; }
        public string AccountNo { get; set; }
        public string BankAddress { get; set; }
        public string IFSCcode { get; set; }
        public string MemberId { get; set; }

    }
    public class DualRoleList
    {
        public int DualRoleId { get; set; }
        public int RoleID { get; set; }
        public string RoleName { get; set; }
        public int UserId { get; set; }
        public string UserName { get; set; }
    }
    public class LeaveList
    {
        public int LeaveId { get; set; }
        public string LeaveFor { get; set; }
        public string LeaveType { get; set; }
        public string LeaveOnDate { get; set; }
        public string LeaveAppliedDate { get; set; }
        public string LeaveAppliedBy { get; set; }
        public string Remark { get; set; }
        public int Action { get; set; }
        public string RejectReason { get; set; }
        public int AppliedById { get; set; }
    }

    public class CalenderLocation
    {
        public string Date { get; set; }
        public string WorkLocation { get; set; }
        public int? EmpId { get; set; }
    }
    public class ListofHomePageCount
    {
        public int EmpId { get; set; }
        public string EmpName { get; set; }
        public int NewTaskCount { get; set; }
        public int InProgressCount { get; set; }
        public int UnassignCount { get; set; }
        public int TotalCount { get; set; }
    }
    public class ListOfLocation
    {
        public int id { get; set; }
        public string Workdate { get; set; }
        public int PWD_Pcount { get; set; }
        public int PWD_fcount { get; set; }
        public int PWD_Hcount { get; set; }
        public int Dev_Pcount { get; set; }
        public int Dev_fcount { get; set; }
        public int Dev_Hcount { get; set; }
    }
    public class AdminCalendar
    {
        public int LocationId { get; set; }
        public string Location { get; set; }
        public string Date1 { get; set; }
        public string Date2 { get; set; }
        public string Date3 { get; set; }
        public string Date4 { get; set; }
        public string Date5 { get; set; }
        public string Date6 { get; set; }
        public string Date7 { get; set; }

    }
    public class UpdateLoction
    {
        public int EmpId { get; set; }
        public int LocationId { get; set; }
        public string Date { get; set; }

    }
    public class BirthDay
    {
        public string EmpName { get; set; }
        public string BirthDate { get; set; }
    }
}
