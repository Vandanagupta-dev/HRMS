using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
namespace HRModel.ProfileInfo
{
    public class UserAddressModel
    {
        public string Search { get; set; }
        public int UpdateId { get; set; }
        public string AddressType { get; set; }
        public string Address { get; set; }
        public string RefDocument { get; set; }
        
        public string EduFile { get; set; }
        public string EduFile1 { get; set; }
        public int ApprovedId { get; set; }
        public int EmpId { get; set; }
        public List<AddressList> AddressLists { get; set; }
    }
    public class AddressList
    {
        public int UpdateId { get; set; }
        public string AddressType { get; set; }
        public string Address { get; set; }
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
