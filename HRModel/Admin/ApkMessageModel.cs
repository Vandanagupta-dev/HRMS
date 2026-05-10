using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
namespace HRModel
{


    public class ApkMessageModel
    {
        public int? Id { get; set; }
        public int AppIdName { get; set; }
        public string AppMessage { get; set; }
        [RegularExpression(@"^(?:(?:31(\/|-|\.)(?:0?[13578]|1[02]))\1|(?:(?:29|30)(\/|-|\.)(?:0?[1,3-9]|1[0-2])\2))(?:(?:1[6-9]|[2-9]\d)?\d{2})$|^(?:29(\/|-|\.)0?2\3(?:(?:(?:1[6-9]|[2-9]\d)?(?:0[48]|[2468][048]|[13579][26])|(?:(?:16|[2468][048]|[3579][26])00))))$|^(?:0?[1-9]|1\d|2[0-8])(\/|-|\.)(?:(?:0?[1-9])|(?:1[0-2]))\4(?:(?:1[6-9]|[2-9]\d)?\d{2})$", ErrorMessage = "Date should be in dd/mm/yyyy format.")]
        public string FillDate { get; set; }
        public string ApkVersion { get; set; }
        public int IsRestriction { get; set; }
        public int IsVersionNo { get; set; }
        public Nullable<int>  CreateBy { get; set; }
        public string IpAddress { get; set; }
        public List<ApkMessageListData> ApkMessageList { get; set; }
    }

    public class ApkMessageListData
    {
        public Nullable<int> Id { get; set; }
        public Nullable<int> AppId { get; set; }
        public string AppMessage { get; set; }
        public string EmpName { get; set; }
        public string AppName { get; set; }
        public string CreateDate { get; set; }
        public string CreateBy { get; set; }
        public string IpAddress { get; set; }
        public Nullable<int> MessageType { get; set; }
        public string ValidityDate { get; set; }
        public string VersionNo { get; set; }
        public int IsRestriction { get; set; }
        public int IsVersionNo { get; set; }
        public int DisableStatus { get; set; }

    }
}
