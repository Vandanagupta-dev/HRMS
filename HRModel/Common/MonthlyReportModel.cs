using HRModel.Report;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace HRModel.Common
{
    public class MonthlyReportModel
    {
        public int ID { get; set; }
        public int Admin { get; set; }
        public int EmpId { get; set; }
        public string MonthYear { get; set; }
        public int ApprovalStatus { get; set; }
        public string ForUpdation { get; set; }

        public string EmpName { get; set; }
        public string PeriodFrom { get; set; }
        public string PeriodTo { get; set; }
        public string TotalDaysInMonth { get; set; }
        public string SundayHoliday { get; set; }
        public string PresentDay { get; set; }
        public string Leave { get; set; }
        public string NotUpdated { get; set; }
        public string TotalTimeRequired { get; set; }
        public string TimePresense { get; set; }
        public string YetToUpdate { get; set; }
        public string AdditionalTime { get; set; }
        public string AdditionalLeave { get; set; }
        public string NoOfTask { get; set; }
        public string TimeEstimated { get; set; }
        public string ActualTimeSpent { get; set; }
        public string Performance { get; set; }
        public string Old_SignificantAchievement { get; set; }
        public string SignificantAchievement { get; set; }
        public string Old_PerformanceMeasure1_Goal { get; set; }
        public string PerformanceMeasure1_Goal { get; set; }
        public string Old_PerformanceMeasure2_Goal { get; set; }
        public string PerformanceMeasure2_Goal { get; set; }
        public string Old_PerformanceMeasure3_Goal { get; set; }
        public string PerformanceMeasure3_Goal { get; set; }
        public string Old_Comments_Goal { get; set; }
        public string Comments_Goal { get; set; }
        public string Old_PerformanceMeasure1_AgainstGoal { get; set; }
        public string PerformanceMeasure1_AgainstGoal { get; set; }
        public string Old_PerformanceMeasure2_AgainstGoal { get; set; }
        public string PerformanceMeasure2_AgainstGoal { get; set; }
        public string Old_PerformanceMeasure3_AgainstGoal { get; set; }
        public string PerformanceMeasure3_AgainstGoal { get; set; }
        public string Old_Comments_AgainstGoal { get; set; }
        public string Comments_AgainstGoal { get; set; }
        public string Old_PerformanceMeasure1_Manager { get; set; }
        public string PerformanceMeasure1_Manager { get; set; }
        public string Old_PerformanceMeasure2_Manager { get; set; }
        public string PerformanceMeasure2_Manager { get; set; }
        public string Old_PerformanceMeasure3_Manager { get; set; }
        public string PerformanceMeasure3_Manager { get; set; }
        public string Old_Comments_Manager { get; set; }
        public string Comments_Manager { get; set; }
        public string Old_DeveloperComments { get; set; }
        public string DeveloperComments { get; set; }
        public string DeveloperCommentnew { get; set; }
        public string Old_ManagerComments { get; set; }
        public string ManagerComments { get; set; }
        public string ManagerCommentsNew { get; set; }
        public string OverAllRatting { get; set; }

        public string OpeningBalance { get; set; }
        public string LeaveTaken { get; set; }
        public string LeaveTakenDuringMonth { get; set; }
        public string AdditionalDay { get; set; }
        public string LeaveEarn { get; set; }
        public string LWP { get; set; }
        public string ClosingBalance { get; set; }

        public string Salary { get; set; }
        public string Reimbursement { get; set; }
        public string Deduction { get; set; }
        public string LWPAmount { get; set; }
        public string PF { get; set; }
        public string ESIC { get; set; }
        public string TDS { get; set; }
        public string NetPayable { get; set; }
        public string Old_SalaryComment { get; set; }
        public string SalaryComment { get; set; }
        public string Pre_Performance { get; set; }
        public string ExtraLeave { get; set; }
        public int HistoryCount { get; set; }
        public string HoliDayPresentDay { get; set; }
        public string Sunday { get; set; }
        public string Company_Holiday { get; set; }
        public int Holiday_Allowed { get; set; }
        public string PresentDayForTask { get; set; }
        public string PresentDayForTask_Time { get; set; }
        public int WorkingDayNew { get; set; }
        public int FulldayNew { get; set; }

        public int HalfdayNew { get; set; }
        public int TotalTimereqiredNew { get; set; }
        public int ShortTimeNew { get; set; }
        public int SSAllowed { get; set; }
        public int ASSAllowed { get; set; }
        public int SundayAllowed { get; set; }
        public int AllHolidayAllowed { get; set; }

          public string LeaveNew { get; set; }
        public string DuringLeavenew { get; set; }
        public string PayabledayNew { get; set; }
         public string ShortAttendancedays { get; set; }
        public string ActualPersentday { get; set; }

        public int MonthlyLeaveAllowed { get; set; }
        public int CompanyHolidayAllowed { get; set; }
        public int AdditionalLeaveAllowed { get; set; }

        public string WorkdayPersent { get; set; }

        public string UpdatebyName { get; set; }
          public string TotalTimePresense { get; set; }
        public List<MonthlYearList> MonthlYearList_E { get; set; }

        public List<MonthlyReportModel> MonthlyReportHistory { get; set; }

        public int WorkCount { get; set; }
        public List<TaskDataPay> TaskDataPayList { get; set; }
        public List<AttendanceDataPay> AttendanceDataPayList { get; set; }
        public List<ReviewList_E> ReviewList { get; set; }
        public List<TMDailyReportModellist> TMDailyReports22 { get; set; }
        public int NewSystem { get; set; }
    }
    public class ReviewList_E
    {
        public string EmpRemarks { get; set; }
        public string EmpUpdateOn { get; set; }
        public string EmpUpdateBy { get; set; }
        public string AdminRemarks { get; set; }
        public string AdminUpdateOn { get; set; }
        public string AdminUpdateBy { get; set; }
    }
    public class MonthlYearList
    {
        public string MonthYear { get; set; }
        public string MonthYearText { get; set; }
        public DateTime? PeriodTo { get; set; }
    }

    public class TMDailyReportModellist
    {
        public string Activity { get; set; }
        public string Number { get; set; }
        public string TimeSpent { get; set; }
        public string Status { get; set; }
        public string Numberlist { get; set; }
        public string TimeSpentlist { get; set; }
        public string Statuslist { get; set; }
        public string Remarks { get; set; }
        public string AnyOther { get; set; }
        public string Date { get; set; }

    }
}