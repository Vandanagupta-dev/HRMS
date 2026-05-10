using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
namespace HRModel
{
    public class TaskTypeModel
    {
        public int TaskTypeId { get; set; }
        [Required(ErrorMessage = "Please Enter Task Type")]
        public string TaskType { get; set; }
        public string DisplayTaskType { get; set; }
        public string IsActive { get; set; }
        public int CreateBy { get; set; }
        public string CreateName { get; set; }
        public System.DateTime CreateOn { get; set; }
        public string IpAddressIMEI { get; set; }
        public List<TaskTypeModel> TaskTypeModelList { get; set; }

    }
}
