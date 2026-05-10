using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
namespace HRModel
{
    public class DepartmentModel
    {
        public string DepartmentName { get; set; }
        [Required(ErrorMessage = "Please Enter Deparment")]
        public string Department { get; set; }
        public int DptId { get; set; }
        public List<DepartmentData> DepartmentList { get; set; }
        
    }

    public class DepartmentData
    {
        public int Did { get; set; }
        public string Department { get; set; }
        public int CreateBy { get; set; }
        public string CreateByName { get; set; }
        public DateTime CreateDate { get; set; }
        public int IsActive { get; set; }
        public string Status { get; set; }
    }
}
