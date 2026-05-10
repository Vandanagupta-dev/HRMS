using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
namespace HRModel.ProfileInfo
{
    public class EducationModel
    {
        public int EmpId { get; set; }
        public int UEmpId { get; set; }
        public string Search { get; set; }
        public int UpdateEduId { get; set; }
        public int EducationType { get; set; }
        public int Qualification { get; set; }
        public string Stream { get; set; }
        public decimal Marks { get; set; }
        public string FullMarks { get; set; }
        [Required(ErrorMessage = "Please enter Passing Year")]
        public int PassingYear { get; set; }
        public string Document { get; set; }
        public string InstituteName { get; set; }
        public int EduId { get; set; }
        public List<EducationData> EducationList { get; set; }
    }
    public class EducationData
    {
        public int EDId { get; set; }
        public int EmPid { get; set; }
        public string EducationType { get; set; }
        public string Qualification { get; set; }
        public string Stream { get; set; }
        public string Marks { get; set; }
        public int PassingYear { get; set; }
        public string Document { get; set; }
        public string InstituteName { get; set; }
        public string FullMarks { get; set; }
        public string DocumentLoc { get; set; }
        public int EducationTypeId { get; set; }
        public int QualificationId { get; set; }
    }
}
