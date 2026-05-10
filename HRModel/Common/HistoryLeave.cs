using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRModel.Common
{
    public class HistoryLeave
    {
        public int EmpId { get; set; }
        public string SearchDate { get; set; }
        public string SearchDate1 { get; set; }
        public string searchLeave { get; set; }
        public List<HistoryLeaveData> HistoryLeaveDataList { get; set; }
    }
    public class HistoryLeaveData
    {
        public int? StatusId { get; set; }
        public int LeaveId { get; set; }
        public string LeaveFor { get; set; }
        public string LeaveType { get; set; }
        public string LeaveDate { get; set; }
        public string LeaveRemark { get; set; }
      
    }
}
