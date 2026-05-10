using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRModel.ProfileInfo
{
    public class UpdateAutoEmployee
    {
        public int EmpId { get; set; }
        public int Status { get; set; }
        public string Search { get; set; }
        public string SearchRecord { get; set; }
        public string AttendanceType { get; set; }
        public List<UpdateAutoEmployeeUser> UpdateAutoEmployeeList { get; set; }
    }

    public class UpdateAutoEmployeeUser
    {
        public int? EmpId { get; set; }
        public string EmpCode { get; set; }
        public string EmpName { get; set; }
        public string AttendanceType { get; set; }
       
    }

}
