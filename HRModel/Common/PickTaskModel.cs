using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRModel.Common
{
    public class PickTaskModel
    {
        public int UnAssignTaskId { get; set; }
        public int? ModuleId { get; set; }
        public int SubModuleId { get; set; }
        public int PageNameId { get; set; }
        public string ExpectedTime { get; set; }
        public string ExpectedTimeInHR { get; set; }
        public string Description { get; set; }
        public List<PickTaskData> PickTaskDataList { get; set; }
    }
    public class PickTaskData
    {
        public int UnAssignTaskId { get; set; }
        public int ModuleId { get; set; }
        public string ModuleName { get; set; }
        public int SubModuleId { get; set; }
        public string SubModuleName { get; set; }
        public string TaskDescription  { get; set; }
        public string CreateDate { get; set; }
        public int PageNameId { get; set; }
        public string ExpectedTime { get; set; }
    }
}
