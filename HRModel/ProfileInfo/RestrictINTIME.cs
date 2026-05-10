using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRModel.ProfileInfo
{
    public class RestrictINTIME
    {
        public int ID { get; set; }
        public int EmpIdAdd { get; set; }
        public int? EmpId { get; set; }
        public string FromDate { get; set; }
        public string ToDate { get; set; }
        public string Search { get; set; }
        
        [Required(ErrorMessage = "Please enter From Date")]

        public DateTime DateIN { get; set; }
        [Required(ErrorMessage = "Please enter To Date")]

        public DateTime TODate1 { get; set; }
        public string Reason { get; set; }
        public string RestrictionDate { get; set; }
        public string RestrictionToDate { get; set; }
        public int Status { get; set; }
        public string CreateBy { get; set; }
        public DateTime CreateDate { get; set; }
        public string IpAddress { get; set; }
        public List<RestrictINTIMEList> RestrictINTIMEListsDetails { get; set; }
    }

    public class RestrictINTIMEList
    {
        public int ID { get; set; }
        public string EmpName { get; set; }
        public string RestrictionDate { get; set; }
        public string RestrictionToDate { get; set; }
        public string Reason { get; set; }
        public int RestrictionStatus { get; set; }      
    }
}
