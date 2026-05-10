using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRModel.JDReport
{
    public class JobDescriptionModel
    {

        public int JobDescId_Pk { get; set; }
        [Required(ErrorMessage = "Please enter Heading")]
        public string JDHeading { get; set; }
        [Required(ErrorMessage = "Please enter Description")]
        public string JDDetailed { get; set; }
        public List<JobDescriptionModel> JobDescriptionLists { get; set; }
    }
}
