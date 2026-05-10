using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRModel.Common
{
    public class TaskReportForAdminModel
    {
        public string AcceptRejectReason { get; set; }
        public int EmpId { get; set; }
        public int SearchType { get; set; }
        public List<TaskReportForAdmin> TaskReportForAdminList { get; set; }
    }
    public class TaskReportForAdmin
    {
        public string Module { get; set; }
        public string SubModule { get; set; }
        public string WorkDescription { get; set; }
        public string StartDate { get; set; }
        public string CompetionDate { get; set; }
        public string TestingDate { get; set; }
        public string LiveDate { get; set; }
        public string ExpectedTime { get; set; }
        public string ActualTime { get; set; }
        public string LatestComment { get; set; }
        public int EmpId { get; set; }
        public string EmpName { get; set; }
        public int TaskId { get; set; }
        public string PageName { get; set; }
        public string PageFile { get; set; }
        public int? PageNameId { get; set; }
        public string PageNameDes { get; set; } 
    }
}
