using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRModel.Common
{
    public class ReviewTaskModel
    {
        public int? EmpId_Admin { get; set; }
        public int TaskId { get; set; }
        public int? EmpId { get; set; }
        public string Comment { get; set; }
        public string TaskDocument { get; set; }
        public string ActualTimeSpent { get; set; }
        public string ActualTimeSpentInHR { get; set; }
        public string PageNameDes { get; set; }
        public List<ReviewTaskData> ReviewTaskDataList { get; set; }
    }
    public class ReviewTaskData
    {
        public string RevisedCompletionDate { get; set; }
        public int EmpId { get; set; }
        public string EmpName { get; set; }
        public string ModuleName { get; set; }
        public string SubModuleName { get; set; }
        public string Description { get; set; }
        public int TaskId { get; set; }
        public string CompetionDate { get; set; }
        public string TestingDate { get; set; }
        public string Level1ReviewDate { get; set; }
        public string ExpectedTime { get; set; }
        public string ActulaTime { get; set; }
        public int IsTesting { get; set; }
        public string LatestComment { get; set; }
        public int IsLive { get; set; }
        public string DateOfStart { get; set; }
        public int PageNameId { get; set; }
        public int IsMonthlyReport { get; set; }
        public string PageName { get; set; }
        public string PageNameDes { get; set; }
        public int IsLavel1Review { get; set; }
        public int IsLavel2Review { get; set; }
        public string PageFile { get; set; }
        public List<DocumentList> DocumentLists { get; set; }
    }
}
