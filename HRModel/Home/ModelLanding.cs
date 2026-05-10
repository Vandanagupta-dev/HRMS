using HRModel.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRModel.Home
{

    public class ModelLanding
    {
        public int EmpId_U { get; set; }
        public int EmpId_AttendanceU { get; set; }
        public int TodayWList { get; set; }
        public int EmpId_MonthlyPayOut { get; set; }
        public int RoleId { get; set; }
        public int UserType { get; set; }
        public int EmpId { get; set; }
        public int AdminUserId { get; set; }
        public int SubAdminUserId { get; set; }
        public int LocationId { get; set; }
        public int DocumentApprovalcount { get; set; }
        public string FromDate { get; set; }
        public string Status1 { get; set; }
        public List<GetPendingUserApprovalList> GetPendingUserApprovalLists { get; set; }
        public List<AdminCalendar> AdminCalendarList { get; set; }
        public string DateType { get; set; }
        public List<LeaveList> LeaveLists { get; set; }
        public List<BirthDay> BirthDayList { get; set; }
        public int YetToStart { get; set; }
        public int PendingForTesting { get; set; }
        public int PendingforLive { get; set; }
        public int PendingforRepository { get; set; }
        public int InrogressTask { get; set; }
        public int UnAssignedTask { get; set; }
        public int IsLavel1Review { get; set; }
        public int IsLavel2Review { get; set; }
        public int RepositoryFail { get; set; }
        public int IsSupport { get; set; }
        public int EmpIdOnDailyWork { get; set; }
        public int IsL1ReviewPermision { get; set; }
        public int IsL2ReviewPermision { get; set; }
        public int IsReportingManager { get; set; }
        public List<PendencyTaskData> AdminPendencyTaskList { get; set; }

        public List<TeamWorkModelData> TeamWorkList { get; set; }

        public List<GetPendingTicketCountList_Result> GetPendingTicketCountList { get; set; }
        public List<GetPendingTicketCountList_Result> GetPendingTicketCountList_Admin { get; set; }
    }
    public class GetPendingTicketCountList_Result
    {
        public int ProjectId { get; set; }
        public string ProjectName { get; set; }
        public string Status { get; set; }
        public int PendingCount { get; set; }
        public int AssignId { get; set; }
        public string AssignEmployee { get; set; }
    }
    public class Hr_RestrictInTime_Result
    {
        public int Id { get; set; }
        public string RestrictReason { get; set; }
    }
    public class GetPendingUserApprovalList
    {
        public int PendingUserDetail { get; set; }
        public int PendingBankDetail { get; set; }
        public int PendingOtherDetail { get; set; }
        public int PendingAddressDetail { get; set; }
        public int PendingEmpCode { get; set; }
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
    public class BirthDay
    {
        public string EmpName { get; set; }
        public string BirthDate { get; set; }
    }
    public class PeriodMasterE
    {
        public DateTime? PeriodFrom { get; set; }
        public DateTime? PeriodTo { get; set; }
        public string MonthYear { get; set; }
    }
    public class NotificationDataE
    {
        public string title { get; set; }
        public string desc { get; set; }
        public string url { get; set; }
    }
    public class MonthlyReportPendencyE
    {
        public int CountData { get; set; }
        public string MonthYear { get; set; }
    }
}
