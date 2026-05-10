using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRModel
{
    public class UserOtherDetailModel
    {
        public string Search { get; set; }
        public int UpdateId { get; set; }
        public int DetailTypeId { get; set; }
        public string DetailType { get; set; }
        public int ApprovedId { get; set; }
        public string PanNo { get; set; }
        public string UAN_NO { get; set; }
        public string ESIC_No { get; set; }
        public string AadhaarNo { get; set; }
        public string GSTNo { get; set; }
        public string TAN { get; set; }
        public string TIN { get; set; }
        public string ContactName { get; set; }
        public string ContactNO { get; set; }
        public string RefDocument { get; set; }
        public int EmpId { get; set; }
        public string EduFile { get; set; }
        public string EduFile1 { get; set; }
        public List<UserOtherDetailList> UserOtherDetailLists { get; set; }
    }
    public class UserOtherDetailList
    {
        public int UpdateId { get; set; }
        public string DetailTypeName { get; set; }
        public string DetailType { get; set; }
        public int DetailTypeId { get; set; }
        public string ContactName { get; set; }
        public string RefDocument { get; set; }
        public int EmpId { get; set; }
        public string ApprovedBy { get; set; }
        public string ApprovedDate { get; set; }
        public string EmpName { get; set; }
        public string checkbox { get; set; }
        public string Status { get; set; }
        public bool ApprovedId { get; set; }
    }
}
