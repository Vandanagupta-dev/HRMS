using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRModel.Common
{
    public class LeaveModel
    {
        public int LeaveFor { get; set; }
        public int LeaveType { get; set; }
        public string LeaveFrom { get; set; }
        public string LeaveTo { get; set; }
        public string TotalDays { get; set; }
        public string LeaveRemerk { get; set; }
        public List<LeaveData> LeaveDataList { get; set; }
    }
    public class EmpIdLists
    {
       public int EmpId { get; set; }
    }
    public class LeaveData
    {
        public int LeaveId { get; set; }
        public string LeaveFor { get; set; }
        public string LeaveType { get; set; }
        public string AppliedDate { get; set; }
        public string LeaveDate { get; set; }
        public string LeaveComment { get; set; }
        public string LeaveRemark { get; set; }
        public string Status { get; set; }
        public int? StatusId { get; set; }
        public string ActionDate { get; set; }
    }
    public partial class Qualification_E
    {
        public int QId { get; set; }
        public string Qualification { get; set; }
    }
}
