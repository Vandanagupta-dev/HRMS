using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRModel.Common
{
    public class WorkRewportModel
    {
        public int EmpId { get; set; }
        public string EmpName { get; set; }
        public string ModuleName { get; set; }
        public string SearchDataFrom { get; set; }
        public string SearchDateTo { get; set; }
        public string BtnSearch { get; set; }
        public int ModuleId { get; set; }
        public int SubModuleId { get; set; }
        public string SubModuleName { get; set; }
        public int PageNameId { get; set; }
        public string PageName { get; set; }
        public int TaskId { get; set; }
        public List<WorkReportOfUserNew> WorkReportOfUserLIst { get; set; }
        public List<WorkReoprListEmpData> WorkReportLIstOfEmp { get; set; }
    }
    public class WorkReportOfUserNew
    {
        public Nullable<int> ModuleId { get; set; }
        public Nullable<int> SubModuleId { get; set; }
        public Nullable<int> ExpectedTimeInMinute { get; set; }
        public Nullable<int> ActulaTime { get; set; }
        public Nullable<int> PageNameId { get; set; }
        public string ModuleName { get; set; }
        public string SubModuleName { get; set; }
        public string PageName { get; set; }
        public Nullable<int> TaskCount { get; set; }

    }
    public class WorkReoprListEmpData
    {
        public int TaskId { get; set; }
        public int EmpId { get; set; }
        public string EmpName { get; set; }
        public string ModuleName { get; set; }
        public string SubModuleName { get; set; }
        public string Description { get; set; }
        public string DateOfStart { get; set; }
        public string CompetionDate { get; set; }
        public string ExpectedTime { get; set; }
        public string ActulaTime { get; set; }
        public int IsTesting { get; set; }
        public int IsLive { get; set; }
        public string LatestCommnet { get; set; }
        public int IsLavel1Review { get; set; }
        public int IsLavel2Review { get; set; }
        public string TestingDate { get; set; }
        public string Lavel1ReviewDate { get; set; }
        public string RevisedCompletionDate { get; set; }
        public int PageNameId { get; set; }
        public string PageName { get; set; }
        public string PageFile { get; set; }
        public List<DocumentList> DocumentLists { get; set; }
    }
  
}
