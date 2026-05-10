using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRModel.Common
{
    public class RepositoryAcceptModel
    {
        public string VersionNo { get; set; }
        public int EmpId { get; set; }
        public int EmpName { get; set; }
        public int ModuleId { get; set; }
        public int ViewTaskInDetail { get; set; }
        public List<RepositoryData> RepositoryAcceptDataList { get; set; }
    }
    public class VersionPendingForRepositoryModel
    {
        public string RejectReason { get; set; }
        
        public int EMpId { get; set; }
        public string Action { get; set; }
        public string Version { get; set; }
        public int ModuleId { get; set; }
        public List<VersionPendingForRepositoryData> VersionPendingForRepositoryList { get; set; }
    }
    public class VersionPendingForRepositoryData
    {
        public int EmpId { get; set; }
        public string EmpName { get; set; }
        public int ModuleId { get; set; }
        public string ModuleName { get; set; }
        public string Version { get; set; }
        public string LiveDate { get; set; }
        public Boolean SelectRow { get; set; }
    }
}
