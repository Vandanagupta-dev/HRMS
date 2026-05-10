using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRModel
{
    public class AppIssueCorrectionReport
    {
        public string SearchingDate { get; set; }
        public int IssuId { get; set; }
        public string Status { get; set; }
        public string UpdateRemark { get; set; }
        public List<AppIssueCorrectionData> AppIssueCorrectionList { get; set; }
    }
    public class AppIssueCorrectionData
    {
        public int IssueId { get; set; }
        public string IssueDescription { get; set; }
        public string DeviceId { get; set; }
        public string MobileNo { get; set; }
        public string AppName { get; set; }
        public string VersionNo { get; set; }
        public string PageName { get; set; }
        public string CreateDate { get; set; }
        public string Status { get; set; }
        public string Remark { get; set; }
        public string UpdateDate { get; set; }
        public string UpdateBy { get; set; }
    }
    public class GetAppIssueCorrectionReport_Result
    {
        public int Id { get; set; }
        public string IssueDescription { get; set; }
        public string DeviceID { get; set; }
        public string PhoneNo { get; set; }
        public string AppName { get; set; }
        public string AppVersionNo { get; set; }
        public string PageName { get; set; }
        public Nullable<System.DateTime> CreateDate { get; set; }
        public string Status { get; set; }
        public string UpdateRemark { get; set; }
        public Nullable<System.DateTime> UpdateOn { get; set; }
        public string UpdateByName { get; set; }
    }
}
