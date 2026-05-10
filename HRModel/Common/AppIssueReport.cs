using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRModel
{
    public class AppIssueReport
    {
        public int Id { get; set; }
        public string IssueDescription { get; set; }
        public string DeviceID { get; set; }
        public string PhoneNo { get; set; }
        public string AppName { get; set; }
        public string CreateBy { get; set; }
        public string CreateDate { get; set; }
        public string SearchDate { get; set; }
        public string Status { get; set; }
        public string UpdateBy { get; set; }
        public Nullable<System.DateTime> UpdateOn { get; set; }
        public string UpdateRemark { get; set; }

        public string UpdateDate { get; set; }
        public string AppVersionNo { get; set; }
        public string PageName { get; set; }
        public List<AppIssueReport> AppIssueReportList { get; set; }
        public List<IssueComment> IssueCommentList { get; set; }
    }
    public partial class GetCrashReportRemark_Result
    {
        public string Comment { get; set; }
        public string CommnetBy { get; set; }
        public string CommnetDate { get; set; }
    }
    public class AppIssuereport_Result
    {
        public int Id { get; set; }
        public string IssueDescription { get; set; }
        public string DeviceID { get; set; }
        public string PhoneNo { get; set; }
        public string AppName { get; set; }
        public string CreateDate { get; set; }
        public string Status { get; set; }
        public string UpdateRemark { get; set; }
        public string UpdateDate { get; set; }
        public string UpdateBy { get; set; }
        public string AppVersionNo { get; set; }
        public string PageName { get; set; }
    }
    public class IssueComment
    {
        public string Comment { get; set; }
        public string CommentBy { get; set; }
        public string CommentDate { get; set; }
    }
}
