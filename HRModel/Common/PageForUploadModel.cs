using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRModel.Common
{
    public class PageForUploadModel
    {
        public int ID { get; set; }
        public string TaskId { get; set; }
        public int ModuleId { get; set; }
        public string FileName { get; set; }
        public string Remarks { get; set; }
        public string ReplyRemarks { get; set; }
        public string Status { get; set; }
        public List<PageForUploadingData> PageForUploadingDataList { get; set; }
    }
    public class PageForUploadingData
    {
        public int? ID { get; set; }
        public string TaskId { get; set; }
        public int? ModuleId { get; set; }
        public string ModuleName { get; set; }
        public string FileName { get; set; }
        public string Remarks { get; set; }
        public string ReplyRemarks { get; set; }
        public string Status { get; set; }
        public string UpdateBy { get; set; }
        public string ReplyBy { get; set; }
        public int? EmpView { get; set; }
    }

    public class CustomTaskResult
    {
        public int WorkId { get; set; }
        public string WorkDate { get; set; }
        public string EmpName { get; set; }
        public string ModuleName { get; set; }
        public string SubModuleName { get; set; }
        public string DescriptionOfWork { get; set; }
        public string DateofStart { get; set; }
        public string ExpectedTime { get; set; }
        public string LatestComment { get; set; }
        public int Status { get; set; }
        public int EmpId { get; set; }
        public string ActualTimeSpent { get; set; }
        public string CompletionDate { get; set; }
        public string RevisedCompletionDate { get; set; }
        public string VersionUploadDate { get; set; }
        public string VersionNoe { get; set; }
        public string TaskRejectDate { get; set; }
        public int PageNameId { get; set; }
        public string PageName { get; set; }
    }
}
