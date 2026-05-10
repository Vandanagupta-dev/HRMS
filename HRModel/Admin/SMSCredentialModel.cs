using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRModel.Admin
{
    public class SMSCredentialModel
    {
        public int ID { get; set; }
        public string SMSUrl { get; set; }
        public string SearchSMSUrl { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }
        public string SenderId { get; set; }
        public string SMSType { get; set; }
        public int IsActive { get; set; }
        public int CreateBy { get; set; }
        public string IPAddress { get; set; }
        public List<SMSCredentialEDetails> SMSCredentialList { get; set; }
    }
    public class SMSCredentialEDetails
    {
        public int ID { get; set; }
        public string SMSUrl { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }
        public string SenderId { get; set; }
        public string SMSType { get; set; }
        public int IsActive { get; set; }
    }
    public class SMSCredentialE
    {
        public string SMSUrl { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }
        public string SenderId { get; set; }
    }
    public class MailListForEmp
    {
        public string OfficialEmailId { get; set; }
        public string FileName { get; set; }
    }
}
