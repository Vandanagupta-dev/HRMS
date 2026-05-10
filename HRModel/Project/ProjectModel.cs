using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRModel.Project
{
    public class ProjectModel
    {
        public int AdminUserId { get; set; }
        public int? SearchEmpId { get; set; }
        public string SearchClientName { get; set; }
        public string SearchProjectName { get; set; }
        public string SearchProjectStatus { get; set; }
        public string btnsearch { get; set; }

        public int? ClientId { get; set; }
        public string ClientDetail { get; set; }
        public int ProjectId { get; set; }
        public string ProjectName { get; set; }
        public string ProjectDescription { get; set; }

        public int EmpId { get; set; }

        public List<ProjectEList> ProjectDetailsList { get; set; }
        public List<GetActiveEmployee> ActiveEmployeeList { get; set; }

        public string Subject { get; set; }
        public string Matters { get; set; }
        public string Attachment { get; set; }
        public string SendTo { get; set; }
        public string CommentsType { get; set; }        

        public List<ProjectEList1> ProjectDetailForUpdateList { get; set; }
        public List<ProjectEList2> ProjectCommentsDetailList { get; set; }
    }
    public class ProjectEList1
    {
        public string ProjectName { get; set; }
        public string ClientName { get; set; }
        public string ProjectDescription { get; set; }
        public string AssignEmpName { get; set; }
    }
    public class ProjectEList2
    {
        public string Subject { get; set; }
        public string Matters { get; set; }
        public string Attachment { get; set; }
        public string SendTo { get; set; }
        public string CommentsType { get; set; }
        public string CommentBy { get; set; }
        public string CommentOn { get; set; }
    }
    public class ProjectEList
    {
        public int ProjectId { get; set; }
        public string ProjectName { get; set; }
        public string ClientName { get; set; }
        public string ProjectDescription { get; set; }
        public string AssignEmpName { get; set; }
        public string LastUpdateWithBy { get; set; }
        public string ProjectStatus { get; set; }
    }
    public partial class GetActiveEmployee
    {
        public int EmpId { get; set; }
        public bool CheckEmpId { get; set; }
        public string EmpName { get; set; }
        public int AssignEmpId { get; set; }
    }           
    public partial class SP_Get_ProjectCommentsDetail
    {
        public string Matters { get; set; }
        public string Attachment { get; set; }
        public string SendTo { get; set; }
        public string CommentsType { get; set; }
        public string CommentBy { get; set; }
        public string CommentOn { get; set; }
    }
}
