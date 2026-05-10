using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRModel.Common
{
    public class PendingForRepositoryModel
    {
        public string VersionNo { get; set; }
        public int ModuleId { get; set; }
        public string RepositoryDate { get; set; }
        public List<RepositoryData> RepositoryDataList { get; set; }
    }
    public class PendingForRepositoryData
    {
        public int EmpId { get; set; }
        public string EmpName { get; set; }
        public int ModuleId { get; set; }
        public string ModuleName { get; set; }
        public string Version { get; set; }
        public string LiveDate { get; set; }
    }
}
