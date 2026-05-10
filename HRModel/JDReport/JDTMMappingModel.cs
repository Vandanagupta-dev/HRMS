using HRModel.JDReport;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRModel.JDReport
{
    public class JDTMMappingModel
    {

        public int JDTMMappingId_Pk { get; set; }
        [Required(ErrorMessage = "Please select Team Member")]
        public int TeamMemberId_Fk { get; set; }
        [Required(ErrorMessage = "Please Select Description")]
        public int JobDescId_fk { get; set; }
        public string JDDetailed { get; set; }
        public string JDHeading { get; set; }
        public string EmpName { get; set; }
        public int? EmpId { get; set; }
        public int EmpStatus { get; set; }
        public List<JDTMMappingModel> JDTMMappingLists { get; set; }
    }
}
