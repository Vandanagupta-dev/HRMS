using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
namespace HRModel
{
    public class LocationMappingModel
    {
        public int EditType { get; set; }
        public string Type { get; set; }
        public string Date1 { get; set; }
        public int DDMonth { get; set; }
        public int DDYear { get; set; }
        public int Id { get; set; }
        public int? EmpId { get; set; }
        public int? popEmpId { get; set; }
        [Required(ErrorMessage = "Please select Employee Name.")]
        public int DDEmpName { get; set; }
        [Required(ErrorMessage = "Please select Employee Name.")]
        public int? PopupEmpID { get; set; }
        [Required(ErrorMessage = "Please select Employee Name.")]
        public int? XEmpID { get; set; }
        public string EmpName { get; set; }
        [Required(ErrorMessage = "Please select Location.")]
        public int DefaultWorkLocId { get; set; }
        [Required(ErrorMessage = "Please select Location.")]
        public int DefaultWorkLocId1 { get; set; }
        [Required(ErrorMessage = "Please enter From date.")]
        [RegularExpression(@"^(?:(?:31(\/|-|\.)(?:0?[13578]|1[02]))\1|(?:(?:29|30)(\/|-|\.)(?:0?[1,3-9]|1[0-2])\2))(?:(?:1[6-9]|[2-9]\d)?\d{2})$|^(?:29(\/|-|\.)0?2\3(?:(?:(?:1[6-9]|[2-9]\d)?(?:0[48]|[2468][048]|[13579][26])|(?:(?:16|[2468][048]|[3579][26])00))))$|^(?:0?[1-9]|1\d|2[0-8])(\/|-|\.)(?:(?:0?[1-9])|(?:1[0-2]))\4(?:(?:1[6-9]|[2-9]\d)?\d{2})$", ErrorMessage = "Invalid Date")]
        public string FromDate { get; set; }
        [Required(ErrorMessage = "Please enter From date.")]
        [RegularExpression(@"^(?:(?:31(\/|-|\.)(?:0?[13578]|1[02]))\1|(?:(?:29|30)(\/|-|\.)(?:0?[1,3-9]|1[0-2])\2))(?:(?:1[6-9]|[2-9]\d)?\d{2})$|^(?:29(\/|-|\.)0?2\3(?:(?:(?:1[6-9]|[2-9]\d)?(?:0[48]|[2468][048]|[13579][26])|(?:(?:16|[2468][048]|[3579][26])00))))$|^(?:0?[1-9]|1\d|2[0-8])(\/|-|\.)(?:(?:0?[1-9])|(?:1[0-2]))\4(?:(?:1[6-9]|[2-9]\d)?\d{2})$", ErrorMessage = "Invalid Date")]
        public string FromDate1 { get; set; }
        [RegularExpression(@"^(?:(?:31(\/|-|\.)(?:0?[13578]|1[02]))\1|(?:(?:29|30)(\/|-|\.)(?:0?[1,3-9]|1[0-2])\2))(?:(?:1[6-9]|[2-9]\d)?\d{2})$|^(?:29(\/|-|\.)0?2\3(?:(?:(?:1[6-9]|[2-9]\d)?(?:0[48]|[2468][048]|[13579][26])|(?:(?:16|[2468][048]|[3579][26])00))))$|^(?:0?[1-9]|1\d|2[0-8])(\/|-|\.)(?:(?:0?[1-9])|(?:1[0-2]))\4(?:(?:1[6-9]|[2-9]\d)?\d{2})$", ErrorMessage = "Invalid Date")]
        public string FromDateNew { get; set; }
        [RegularExpression(@"^(?:(?:31(\/|-|\.)(?:0?[13578]|1[02]))\1|(?:(?:29|30)(\/|-|\.)(?:0?[1,3-9]|1[0-2])\2))(?:(?:1[6-9]|[2-9]\d)?\d{2})$|^(?:29(\/|-|\.)0?2\3(?:(?:(?:1[6-9]|[2-9]\d)?(?:0[48]|[2468][048]|[13579][26])|(?:(?:16|[2468][048]|[3579][26])00))))$|^(?:0?[1-9]|1\d|2[0-8])(\/|-|\.)(?:(?:0?[1-9])|(?:1[0-2]))\4(?:(?:1[6-9]|[2-9]\d)?\d{2})$", ErrorMessage = "Invalid Date")]
        public string ToDate { get; set; }
        public int EmpStatus { get; set; }
        public int Createby { get; set; }
        public string IpAddressIMEI { get; set; }
        public List<LocationMappingDetail> LocationMappingDetailList { get; set; }
    }
    public class LocationMappingDetail
    {
        public int Id { get; set; }
        public int EmpId { get; set; }
        public string EmpName { get; set; }
        public int DefaultWorkLocId { get; set; }
        public string Location { get; set; }
        public string FromDate { get; set; }
        public string ToDate { get; set; }
        public DateTime? Date { get; set; }
        public int EditType { get; set; }
        public string Type { get; set; }
    }
    public class LocationListData
    {
        public int LocationId { get; set; }
        public string LocationName { get; set; }
        public int EmpId { get; set; }
        public string EmpName { get; set; }
    }
    public  class GetLocationReport_Result
    {
        public int EmpId { get; set; }
        public string EmpName { get; set; }
        public string ActualDate { get; set; }
        public string LocationName { get; set; }
    }
}
