using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
namespace HRModel.ProfileInfo
{
    public class BankModel
    {
        public int IsActive { get; set; }
        public DateTime ActiveFrom1 { get; set; }
        public DateTime ActiveTo2 { get; set; }
        public string Activefromdata { get; set; }
        public string Activetodata { get; set; }
        public string Search { get; set; }
        public int UpdateId { get; set; }
        public string BankName { get; set; }
        public string BankAddress { get; set; }
        public string AccountNo { get; set; }
        public string IFSCCode { get; set; }
        public string RefDocument { get; set; }
        public int EmpId { get; set; }
        public int ApprovedId { get; set; }
        public string EduFile { get; set; }
        public string EduFile1 { get; set; }
        public string ActiveFrom { get; set; }
        public string ActiveFrom_New { get; set; }
        public string ActiveTo { get; set; }
        public List<BankList> bankLists { get; set; }
        public List<BankApprovalList> BankApprovalLists { get; set; }
    }
    public class BankList
    {
        public int UpdateId { get; set; }
        public string BankName { get; set; }
        public string BankAddress { get; set; }
        public string AccountNo { get; set; }
        public string IFSCCode { get; set; }
        public string RefDocument { get; set; }
        public string ApprovedBy { get; set; }
        public bool ApprovedId { get; set; }
        public string Status { get; set; }
        public string ApprovedDate { get; set; }
        public int EmpId { get; set; }
        public string EmpName { get; set; }
        public string checkbox { get; set; }
        public string IsActive { get; set; }
        public string ActiveFrom { get; set; }
        public string ActiveTo { get; set; }
    }
    public class BankEmpList
    {
        public int EmpId { get; set; }
        public string EmpName { get; set; }
    }
    public class BankApprovalList
    {
        public string EmpName { get; set; }
        public int EmpId { get; set; }
        public List<BankList> BankDatalist { get; set; }
    }
}
