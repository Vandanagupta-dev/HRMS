using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRModel.Common
{
    public class TaskModel
    {
        public string Date { get; set; }
        public string VersionNoTotal { get; set; }
        public string VersionNo { get; set; }
        public int IsLive { get; set; }
        public int TaskId { get; set; }
        public string SearchDate { get; set; }
        public string SearchDate1 { get; set; }
        public int StatusId { get; set; }
        public int IsPendingOutTime { get; set; }
        public string DateofStart { get; set; }
        public string TaskDocument { get; set; }
        public string TaskComment { get; set; }
        public string ActualTimeSpent { get; set; }
        public int IsInTesting { get; set; }
        public int IsItWillLive { get; set; }
        public string ActualTimeSpentInHR { get; set; }
        public int EmpId { get; set; }
        public int ModuleId { get; set; }
        public int SubModuleId { get; set; }
        public string WorkDate { get; set; }
        public int PageNameId { get; set; }
        public string PageNameDes { get; set; }
        public int Status { get; set; }
        public string ExpectedTime { get; set; }
        public string ExpectedTimeInHR { get; set; }
        public string Description { get; set; }
        public int DeveloperId { get; set; }
        public List<TaskData> TaskDataList { get; set; }
        public List<TaskStatusCount> TaskStatusCountList { get; set; }
    }
    public class TaskStatusCount
    {
        public int EmpId { get; set; }
        public string EmpName { get; set; }
        public int Status { get; set; }
        public int StatusCount { get; set; }       
    }
    public class TaskData
    {
        public Boolean SelectRow { get; set; }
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
        public int IsMonthlyReport { get; set; }
        public string PageFile { get; set; }
        public List<DocumentList> DocumentLists { get; set; }

    }
    public class DocumentList
    {
        public int DocId { get; set; }
        public string DocName { get; set; }
    }
    public class Comment
    {
        public string CommentBy { get; set; }
        public string CommentDate { get; set; }
        public string Comments { get; set; }

    }
    public class EmailIdList
    {
        public string OfficialEmailId { get; set; }
    }
}
