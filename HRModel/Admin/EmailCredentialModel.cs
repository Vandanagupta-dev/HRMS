using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace HRModel.Admin
{
    public class EmailCredentialModel
    {
        public int ID { get; set; }
        public string SearchFromAddress { get; set; }
        public string SearchBCCAddress { get; set; }
        public string SearchSmtpServer { get; set; }
        public string FromAddress { get; set; }
        public string BCCAddress { get; set; }
        public string SmtpServer { get; set; }
        public int Port { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public int IsActive { get; set; }
        public int MailType { get; set; }
        public string MailTypeTxt { get; set; }
        public int CreateBy { get; set; }
        public string IPAddress { get; set; }
        public List<EmailCredentialEDetails> EmailCredentialList { get; set; }
    }
    public class EmailCredentialEDetails
    {
        public int ID { get; set; }
        public string FromAddress { get; set; }
        public string BCCAddress { get; set; }
        public string SmtpServer { get; set; }
        public int Port { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public int IsActive { get; set; }
        public int MailType { get; set; }
        public string MailTypeTxt { get; set; }
    }
}