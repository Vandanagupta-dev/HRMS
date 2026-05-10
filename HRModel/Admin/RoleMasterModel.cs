using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
namespace HRModel
{
    public class RoleMasterModel
    {
        public int RoleID { get; set; }
        [Required(ErrorMessage = "Please enter role name.")]
        public string RoleName { get; set; }
        [Required(ErrorMessage = "Please enter role description.")]
        public string RoleDescription { get; set; }
        public string DisplayNameS { get; set; }
        public string IsActive { get; set; }
        public Nullable<int> CreateBy { get; set; }
        public string CreateName { get; set; }
        public string Status { get; set; }
        public Nullable<System.DateTime> CreateDate { get; set; }
        public string IpAddress { get; set; }
        public List<RoleMasterList> RoleMasterModelList { get; set; }
    }
    public class RoleMasterList
    {
        public int RoleID { get; set; }
        public string RoleName { get; set; }
        public string RoleDescription { get; set; }
        public string IsActive { get; set; }
        public Nullable<int> CreateBy { get; set; }
        public string CreateName { get; set; }
        public string Status { get; set; }
        public Nullable<System.DateTime> CreateDate { get; set; }
        public string IpAddress { get; set; }
        
    }

}
