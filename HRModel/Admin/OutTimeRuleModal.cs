using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRModel.Admin
{
  public class OutTimeRuleModal
    {
        public int? ID { get; set; }
        public int? EmpId { get; set; }
        public int? EmpId_2 { get; set; }
        public string EmpName { get; set; }
        public int EmpStatus { get; set; }
        public Nullable<int> TaskCreation { get; set; }
        public Nullable<int> Missing_Attendance { get; set; }
        public Nullable<int> Monthly_Report { get; set; }
        public Nullable<int> Live_Acceptance { get; set; }
        public Nullable<int> Fail_Live_Acceptance { get; set; }
        public Nullable<int> Pending_Repository { get; set; }
        public Nullable<int> Fail_Repository { get; set; }
        public Nullable<int> Task_Fail { get; set; }

        [Range(1, 29, ErrorMessage = "Enter number between 1 to 29")]
        public Nullable<int> YetToStart { get; set; }
        [Range(1, 3, ErrorMessage = "Enter number between 1 to 3")]
        public Nullable<int> PendingForTesting { get; set; }
        [Range(1, 29, ErrorMessage = "Enter number between 1 to 29")]
        public Nullable<int> InProgress { get; set; }
        [Range(1, 99, ErrorMessage = "Enter number between 1 to 99")]
        public Nullable<int> Per_Required { get; set; }
        [Range(1, 3, ErrorMessage = "Enter number between 1 to 3")]
        public Nullable<int> PendingForLive { get; set; }
        public int? CreateBy { get; set; }
        public DateTime CreateDate { get; set; }
        public string IPAddress { get; set; }
        public string btnsearch { get; set; }
        public List<OutTimeRuleModalList> OutTimeRuleModalDetails { get; set; }
    }
    public class OutTimeRuleModalList
    {
        public int? ID { get; set; }
        public int? EmpId { get; set; }
        public string EmpName { get; set; }
        public int? TaskCreation { get; set; }
        public int? YetToStart { get; set; }
        public int? PendingForTesting { get; set; }
        public int? InProgress { get; set; }
        public int? Per_Required { get; set; }
        public int? PendingForLive { get; set; }
        public int? Missing_Attendance { get; set; }
        public int? Monthly_Report { get; set; }
        public int? Live_Acceptance { get; set; }
        public int? Fail_Live_Acceptance { get; set; }
        public int? Pending_Repository { get; set; }
        public int? Fail_Repository { get; set; }
        public int? Task_Fail { get; set; }
    }
}
