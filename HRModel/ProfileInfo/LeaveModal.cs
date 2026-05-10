using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRModel.Admin
{
   public class LeaveModal
    {
        public string FromDate { get; set; }
        public string btnSubmit { get; set; }
        public List<LeaveModalList> LeaveModalDetails { get; set; }
        public List<LeaveModalList> LeaveModalDetails1 { get; set; }

        public int EmpId { get; set; }
        public string LeaveDate { get; set; }
    }
    public class LeaveModalList
    {
        public int? EmpId { get; set; }
        public Boolean SelectEmpId { get; set; }
        public string EmpName { get; set; }
        public int? LocationId { get; set; }
        public string LocationName { get; set; }
        public string LeaveDate { get; set; }
        public string InTime { get; set; }
        public string OutTime { get; set; }
    }
}
