using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
namespace HRModel.Common
{
    public class DeleteTaskModel
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "Please Enter Task Id")]
        public int? TaskId { get; set; }
        [Required(ErrorMessage = "Please Enter Reason")]
        public string Reason { get; set; }
        public string Status { get; set; }
        public Nullable<int> CreateBy { get; set; }
        public Nullable<System.DateTime> CreateOn { get; set; }
        public string IpAddressIMEI { get; set; }

        public string Flag { get; set; }

        public List<DeleteTaskModelList> DeleteList { get; set; }
    }
    public class DeleteTaskModelList
    {
        public int Priority { get; set; }
        public int TaskId { get; set; }
        public int ClientId { get; set; }
        public int ProjectId { get; set; }
        public int TaskTypeId { get; set; }
        public string AssignTo { get; set; }
        public string Task { get; set; }
        public string ClientName { get; set; }
        public string ProjectName { get; set; }
        public string TaskType { get; set; }
        public string TaskStatus { get; set; }
        public string AssignEmp { get; set; }
        public string CreateEmp { get; set; }
        public string docFile { get; set; }
        public int Status { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public DateTime? SendForTestingDate { get; set; }
        public DateTime? TestingLevel1Date { get; set; }
        public DateTime? TestingLevel2Date { get; set; }
        public DateTime? ReviewDate { get; set; }
        public DateTime? CompletedDate { get; set; }
        public string CreatedBy { get; set; }
        public string CreateOn { get; set; }
        public String UpdatedBy { get; set; }
        public string UpdateOn { get; set; }
        public string IpAddressIMEI { get; set; }
        public string History { get; set; }
        public string ActualDate { get; set; }
        public string ExpectedDate { get; set; }
        public string ReviseDate { get; set; }
        public string EmpName { get; set; }
        public string EmployeeName { get; set; }
        public string Comment { get; set; }
        public string CommentBy { get; set; }
        public DateTime? CommentDate { get; set; }
        public string CommentDate1 { get; set; }
        public string DocFile { get; set; }
        public int? Totalcount { get; set; }
        public string VersionNo { get; set; }
        public string CommentDoc { get; set; }
        public DateTime? FileUploading { get; set; }
        public int Module { get; set; }
        public int SubModule { get; set; }
    }
}
