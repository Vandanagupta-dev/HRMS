using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRModel.Admin
{
    public class UpdateTaskModel
    {
        public int? EmpId { get; set; }
        public string WorkDate { get; set; }
        public string ExpectedTime { get; set; }
        public string ExpectedTimeInHR { get; set; }
        public int TaskId { get; set; }
        public string Remark { get; set; }
        public List<UpdateTaskData> UpdateTaskDataList { get; set; }
    }
    public class UpdateTaskData
    {
        public int TaskId { get; set; }
        public int EmpId { get; set; }
        public string EmpName { get; set; }
        public string ModuleName { get; set; }
        public string SubModuleName { get; set; }
        public string TaskDescription { get; set; }
        public string ExpectedTime { get; set; }
        public string ActualTime { get; set; }
        public string StartDate { get; set; }
        public string CompletionDate { get; set; }
    }
}
