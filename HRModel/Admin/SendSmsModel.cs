using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.ComponentModel.DataAnnotations;
using System.Threading.Tasks;

namespace HRModel.Admin
{
  public  class SendSmsModel
    {
        public int Id { get; set; }
        public String EmpSearch { get; set; }
        public Nullable<int> EmpId { get; set; }
        public string MobileNo { get; set; }
         public Nullable<System.DateTime> SmsDate { get; set; }
        [Required]
        public string Content { get; set; }
        public string DateFrom { get; set; }
        public string To { get; set; }
        public string Type { get; set; }
        public Nullable<int> UpdateBy { get; set; }
        public string IpAddress { get; set; }
        public string EmpCode { get; set; }
        public string EmpName { get; set; }
        public List<SendSmsModel> employeelist { get; set; }
        public List<SMSListE> UserDetlList { get; set; }

        public string Document { get; set; }
        public List<BitthdayIMGListE> BitthdayIMG { get; set; }
        public int B_Id { get; set; }
    }
    public partial class SMSListE
    {
        public int EmpId { get; set; }
        public int InJob { get; set; }
        public string EmpCode { get; set; }
        public string EmpName { get; set; }
        public Nullable<long> MobileNo { get; set; }
        public bool IsSelected { get; set; }
    }
    public partial class BitthdayIMGListE
    {
        public int B_Id { get; set; }
        public Nullable<System.DateTime> CreateDate { get; set; }
        public String FileName { get; set; }

    }
}
