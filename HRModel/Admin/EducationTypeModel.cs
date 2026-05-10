using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
namespace HRModel
{
    public class EducationTypeModel
    {
        [Required(ErrorMessage = "Please Enter Education Type")]
        public string EducationType { get; set; }
        public int ETId { get; set; }
        public string EducationTypeSearch { get; set; }

        public List<EducationType> EducationTypeList { get; set; }
    }
    public class EducationType
    {
        public int ETId { get; set; }
        public string EducationTypeName { get; set; }
        public DateTime CreateDate { get; set; }
        public int CreateBy { get; set; }
        public string CreateByName { get; set; }
        public int Status { get; set; }
    }
    public class EmpDetail
    {
        public int EmpId { get; set; }
        public string EmpName { get; set; }
        public string EmailId { get; set; }
        public string TokenId { get; set; }
        public string EmpCode { get; set; }
        public int? ReportingManagerId { get; set; }
        public string ReportingManagerName { get; set; }
        public string ReportingManagerMailId { get; set; }
        public string ReportingManagerTokenId { get; set; }
        public int AdminId { get; set; }
        public string AdminName { get; set; }
        public string AdminMailId { get; set; }
        public string AdminTokenId { get; set; }
        public string TodayDateTime { get; set; }
    }
}
