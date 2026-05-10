using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRModel.Common
{
    public class TaskPendingForAcceptanceModel
    {

        public string VersionNo { get; set; }
        public int EmpId { get; set; }
        public int ModuleId { get; set; }
        public int ViewTaskInDetail { get; set; }
        public List<RepositoryData> RepositoryDataList { get; set; }
    }

    public class TaskInDetail
    {
        public int TaskId { get; set; }
        public string Description { get; set; }
        public string TestingDate { get; set; }
        public string LiveDate { get; set; }
    }
    public class RepositoryData
    {
        public int EmpId { get; set; }
        public String EmpName { get; set; }
        public int ModuleId { get; set; }
        public string ModuleName { get; set; }
        public string VersionNo { get; set; }
        public string MultipleWorkId { get; set; }
        public string LiveDate { get; set; }
        public string RepositoryDate { get; set; }
        public string RejectReason { get; set; }
        public string RejectDate { get; set; }
        public Boolean SelectRow { get; set; }
    }
}
