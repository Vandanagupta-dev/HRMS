using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
namespace HRModel.Admin
{
    public class StateModel
    {
        public string StateName { get; set; }
        [Required(ErrorMessage = "Please Enter State")]
        public string StateName1 { get; set; }
        public int DptId { get; set; }
        public List<StateData> StateList { get; set; }
    }
    public class StateData
    {
        public int Did { get; set; }
        public string StateName { get; set; }
        public int CreateBy { get; set; }
        public string CreateByName { get; set; }
        public DateTime CreateDate { get; set; }
        public int IsActive { get; set; }
        public string Status { get; set; }
    }
}
