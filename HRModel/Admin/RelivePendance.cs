using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRModel.Admin
{
    public class RelivePendance
    {
        public int? ID { get; set; }
        public int? EmpId { get; set; }
        public int? EmpId_2 { get; set; }
        public string EmpName { get; set; }

        public Nullable<int> Missing_Attendance { get; set; }
        public Nullable<int> Monthly_Report { get; set; }
        public Nullable<int> Live_Acceptance { get; set; }
        public Nullable<int> Fail_Live_Acceptance { get; set; }
        public Nullable<int> Pending_Repository { get; set; }
        public Nullable<int> Fail_Repository { get; set; }
        public Nullable<int> Task_Fail { get; set; }


        public int? CreateBy { get; set; }
        public DateTime CreateDate { get; set; }
        public string IPAddress { get; set; }
        public string btnsearch { get; set; }
        public List<RelivePendanceModalList> RelivePendanceModalDetails { get; set; }
    }
    public class RelivePendanceModalList
    {
        public int? ID { get; set; }
        public int? EmpId { get; set; }
        public string EmpName { get; set; }
        public int? Missing_Attendance { get; set; }
        public int? Monthly_Report { get; set; }
        public int? Live_Acceptance { get; set; }
        public int? Fail_Live_Acceptance { get; set; }
        public int? Pending_Repository { get; set; }
        public int? Fail_Repository { get; set; }
        public int? Task_Fail { get; set; }
    }
}
