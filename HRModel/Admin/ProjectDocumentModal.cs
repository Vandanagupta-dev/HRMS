using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRModel.Admin
{
    public class ProjectDocumentModal
    {
        public int? ProjectId { get; set; }
        public int? SearchProjectId { get; set; }
        public int? ID { get; set; }
        public int? PDId { get; set; }
        public String Commant { get; set; }
        public String btnsearch { get; set; }
        public String ApkVersion { get; set; }
        [RegularExpression(@"^(?:(?:31(\/|-|\.)(?:0?[13578]|1[02]))\1|(?:(?:29|30)(\/|-|\.)(?:0?[1,3-9]|1[0-2])\2))(?:(?:1[6-9]|[2-9]\d)?\d{2})$|^(?:29(\/|-|\.)0?2\3(?:(?:(?:1[6-9]|[2-9]\d)?(?:0[48]|[2468][048]|[13579][26])|(?:(?:16|[2468][048]|[3579][26])00))))$|^(?:0?[1-9]|1\d|2[0-8])(\/|-|\.)(?:(?:0?[1-9])|(?:1[0-2]))\4(?:(?:1[6-9]|[2-9]\d)?\d{2})$", ErrorMessage = "Date should be in dd/mm/yyyy format.")]
        public string FillDate { get; set; }
        public String Filename { get; set; }
        public int CreateBy { get; set; }
        public DateTime CreateDate { get; set; }
        public string IPAddress { get; set; }
        public List<ProjectDocumentModallList> ProjectDocumentModalDetails { get; set; }
    }
    public class ProjectDocumentModallList
    {
        public int? ID { get; set; }
        public int? ProjectId { get; set; }
        public String ProjectName { get; set; }
        public string VersionNo { get; set; }
        public string VersionDate_1 { get; set; }
        public string Comment { get; set; }
        public int? DocumentExists { get; set; }
        public int? CountDocument { get; set; }
    }
    public class ProjectDocumentList
    {
        public int Project_DocumentID { get; set; }
        public string Document { get; set; }
    }

    public class ProjectDocumentListHistory
    {
        public int? ID { get; set; }
        public int? Project_IDH { get; set; }
        public String ProjectName_H { get; set; }
        public string VersionDate_H { get; set; }
        public string VersionNo_H { get; set; }
        public string Comment_H { get; set; }
        public int? DocumentExists_H { get; set; }
    }
}
