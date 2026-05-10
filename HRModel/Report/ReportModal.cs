using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRModel
{
    public class ReportModal
    {
        public int EmpId { get; set; }
        public int Status { get; set; }
        public int ModuleId { get; set; }
        public int SubModuleId { get; set; }
        public int Status1 { get; set; }
        public string ToDate { get; set; }
        public string WorkDate { get; set; }
        public string FromDate { get; set; }
        public string Search { get; set; }
        public string SearchRecord { get; set; }

        public int FullDay { get; set; }
        public int HalfDay { get; set; }
        public int Holiday { get; set; }
        public int Leave { get; set; }
        public int Sunday { get; set; }
        public int Absent { get; set; }
        public int TotalDay { get; set; }
        public List<WorkReportOfUser> WorkReportOfUserList { get; set; }
        public List<AttendanceReportofUser> AttendanceReportofUserList { get; set; }
        public List<CombinedTaskData> CombinedTaskDataList { get; set; }
    }
    public class AttendanceReportofUser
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
    }
    public class WorkReportOfUser
    {
        public string Module { get; set; }
        public string Sub_Module { get; set; }
        public string Page { get; set; }
        public string Date { get; set; }
        public string Name { get; set; }
        public string Task_Description { get; set; }
        public string Date_and_Time_of_Start { get; set; }
        public string Date_and_Time_of_Completion { get; set; }
        public string Actual_Date_and_Time_of_Completion { get; set; }
        public string Time_Spent { get; set; }
        public string Testing_Level_1_Date { get; set; }
        public string Testing_Level_1_By { get; set; }
        public string Testing_Level_2_Date { get; set; }
        public string Testing_Level_2_By { get; set; }
        public string Status { get; set; }
    }
    public class CombinedTaskData
    {
        public string RevisedCompletionDate { get; set; }
        public int EmpId { get; set; }
        public string EmpName { get; set; }
        public int ModuleId { get; set; }
        public string ModuleName { get; set; }
        public int SubModuleId { get; set; }
        public string SubModuleName { get; set; }
        public string Description { get; set; }
        public int TaskId { get; set; }
        public string CompetionDate { get; set; }
        public string ActualCompletionDate { get; set; }
        public string TestingDate { get; set; }
        public string Level1ReviewDate { get; set; }
        public string ExpectedTime { get; set; }
        public string ActulaTime { get; set; }
        public int IsTesting { get; set; }
        public string LatestComment { get; set; }
        public int IsLive { get; set; }
        public string DateOfStart { get; set; }
        public int PageNameId { get; set; }
        public string PageName { get; set; }
        public int IsLavel1Review { get; set; }
        public int IsLavel2Review { get; set; }
        public string PageFile { get; set; }
        public List<DocumentList_1> DocumentLists { get; set; }
    }
    public class DocumentList_1
    {
        public int DocId { get; set; }
        public string DocName { get; set; }
    }
}
