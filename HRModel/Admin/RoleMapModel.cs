using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRModel
{
    public class RoleMapModel
    {
        public int MapId { get; set; }
        public Nullable<int> UserId { get; set; }

        public string EmpName { get; set; }
        public Nullable<int> RoleId { get; set; }
        public string RoleName { get; set; }
        public Nullable<int> RollType { get; set; }
        public Nullable<int> CreateBy { get; set; }
        public Nullable<System.DateTime> CreateDate { get; set; }
        public string IpAddress { get; set; }
        public List<RoleMapList> RoleMaplist { get; set; }
    }
    public class RoleMapList
    {
        public int MapId { get; set; }
        public Nullable<int> UserId { get; set; }

        public string EmpName { get; set; }
        public Nullable<int> RoleId { get; set; }
        public string RoleName { get; set; }
        
    }
}
