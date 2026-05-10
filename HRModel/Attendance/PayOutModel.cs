using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRModel
{
    public class PayOutModel
    {
        public List<MonthlyPayOutList> MonthlyPayOutLists { get; set; }
        public List<AttendanceDataPay> AttendanceDataPayList { get; set; }
        public List<TaskDataPay> TaskDataPayList { get; set; }
        public string EmpComments { get; set; }
        public string ApproverComments { get; set; }
        public int EmpId { get; set; }
        public int DDYear { get; set; }
        public int DDMonth { get; set; }
        public int IsAdmin { get; set; }
        public int UpdateId { get; set; }
        public string Search { get; set; }
        public string Approve { get; set; }
        public string btn2 { get; set; }
    }
    public class DocumentListPay
    {
        public int DocId { get; set; }
        public string DocName { get; set; }
    }
    public class CommentPay
    {
        public string CommentBy { get; set; }
        public string CommentDate { get; set; }
        public string Comments { get; set; }

    }
    public class TaskDataPay
    {
        public string WorkDate { get; set; }
        public string ModuleName { get; set; }
        public int ModuleId { get; set; }
        public int SubModuleId { get; set; }
        public string SubModuleName { get; set; }
        public int PageNameId { get; set; }
        public string PageName { get; set; }
        public string PageNameDes { get; set; }
        public int TaskId { get; set; }
        public string StartDate { get; set; }
        public string Status { get; set; }
        public string ExpectedTime { get; set; }
        public string LastComment { get; set; }
        public string Document { get; set; }
        public string CompletionDate { get; set; }
        public string ActualCompletionDate { get; set; }
        public string EmpName { get; set; }
        public string Description { get; set; }
        public int StatusId { get; set; }
        public int EmpId { get; set; }
        public int IsLive { get; set; }
        public int IsTested { get; set; }
        public string DateOfTesting { get; set; }
        public string DateOfLive { get; set; }
        public string ActualTimeSpent { get; set; }
        public int IsItWillbeLive { get; set; }
        public string LastVersion { get; set; }
        public string VersionUploadOn { get; set; }
        public string TaskRejectDate { get; set; }
        public string RevisedCompletionDate { get; set; }
        public string ShiftTiming { get; set; }
        public string PageFile { get; set; }
        public List<DocumentListPay> DocumentLists { get; set; }
        public bool IsSelected { get; set; }
        public int IsMonthlyReportTask { get; set; }
    }
    public class AttendanceDataPay
    {
        public string Date_of_Work { get; set; }
        public int ID { get; set; }
        public string Name { get; set; }
        public string In_Time_Location { get; set; }
        public string InTime { get; set; }
        public string In_Time_Updation_Date { get; set; }
        public string Out_Time_Location { get; set; }
        public string OutTime { get; set; }
        public string Out_Time_Updation_Date { get; set; }
        public string Time_Spent { get; set; }
        public string ShiftTiming { get; set; }
        public string ActualTime_Spent { get; set; }
        public string Status2 { get; set; }
        public int ShortTime { get; set; }
        public int AddtionalTime { get; set; }
    }
    public class MonthlyPayOutList
    {
        public int Id { get; set; }
        public int EmpId { get; set; }
        public int PayMonth { get; set; }
        public int PayYear { get; set; }
        public string EmpName { get; set; }
        public string CreateDate { get; set; }
        public string UpdateDate { get; set; }
        public int DayinMonth { get; set; }
        public decimal WorkingDay { get; set; }
        public int ApprovedHoliday { get; set; }
        public decimal PayableDays { get; set; }
        public decimal Leave { get; set; }
        public decimal TimeRequired { get; set; }
        public decimal OfficeTimeSpent { get; set; }
        public decimal WorkTimeSpent { get; set; }
        public decimal SortExeessTime { get; set; }
        public decimal AdditionalTime { get; set; }
        public decimal LWP { get; set; }
        public decimal RequiredWorkTimeSpent { get; set; }
        public string EmpComments { get; set; }
        public string ApproverComments { get; set; }
        public string PayMonthName { get; set; }
    }
}
