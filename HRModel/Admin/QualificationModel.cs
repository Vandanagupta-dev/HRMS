using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
namespace HRModel
{
    public class QualificationModel
    {
        [Required(ErrorMessage = "Please select Education Type")]
        public int EducationType { get; set; }
        [Required(ErrorMessage = "Please Enter Qualification")]
        public string Qualification { get; set; }
        public int QId { get; set; }
        public string QualificationSearch { get; set; }
        public List<Qualification> QualificationList { get; set; }
    }
    public class Qualification
    {
        public int QId { get; set; }
        public int EducationTypeId { get; set; }
        public string EducationTypeName { get; set; }
        public string QualificationName { get; set; }
        public int CreateBy { get; set; }
        public string CreateByName { get; set; }
        public Nullable<System.DateTime> CreateDate { get; set; }
        public int Status { get; set; }
    }
}
