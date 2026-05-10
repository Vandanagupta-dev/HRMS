using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
namespace HRModel
{
    public class OuttimeModel
    {
        public int? IsHaveActivity { get; set; }
        public int? IsTaskRequired { get; set; }
        public int ID { get; set; }
        [Required(ErrorMessage = "Please select Name.")]
        public int EmpId { get; set; }
        public int InTimeLocationId { get; set; }
        [Required(ErrorMessage = "Please select Time Over or Not.")]
        public int TimeOver { get; set; }
        public Nullable<System.DateTime> ExpectedOutTime { get; set; }
        [Required(ErrorMessage = "Please select location")]
        public int OutTimeLocationId { get; set; }
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:hh:mm tt}")]
        public string OutTime { get; set; }
        [Required(ErrorMessage = "Please enter Date.")]
        [RegularExpression(@"^(?:(?:31(\/|-|\.)(?:0?[13578]|1[02]))\1|(?:(?:29|30)(\/|-|\.)(?:0?[1,3-9]|1[0-2])\2))(?:(?:1[6-9]|[2-9]\d)?\d{2})$|^(?:29(\/|-|\.)0?2\3(?:(?:(?:1[6-9]|[2-9]\d)?(?:0[48]|[2468][048]|[13579][26])|(?:(?:16|[2468][048]|[3579][26])00))))$|^(?:0?[1-9]|1\d|2[0-8])(\/|-|\.)(?:(?:0?[1-9])|(?:1[0-2]))\4(?:(?:1[6-9]|[2-9]\d)?\d{2})$", ErrorMessage = "Date should be in dd/mm/yyyy format.")]
        public string WrkDate { get; set; }
        public string Status1 { get; set; }
        public string InTimeIPAddress { get; set; }
        public string OutTimeIPAddress { get; set; }
        public string OutTimeRemarks { get; set; }
        public int Usertype { get; set; }
        public List<OutTimependinglist> OutTimePendingList { get; set; }
        public List<Activity> ActivityList { get; set; }
        public List<ActivityD> UserActivityList { get; set; }
        public string ActivityDate { get; set; }
        public string gUILocation { get; set; }
        public string gUILatitude { get; set; }
        public string gUILongitude { get; set; }
        //RestrictionRegion
        public int ResRegionId { get; set; }
        public string Region_1 { get; set; }
        public string Region_2 { get; set; }
        public Nullable<int> CreateBy { get; set; }
        public Nullable<System.DateTime> CreateDate { get; set; }
        public string IpAddress { get; set; }
    }
    public class OutTimependinglist
    {
        public int ID { get; set; }
        public int EmpId { get; set; }
        public string EmpName { get; set; }
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:hh:mm tt}")]
        [Required(ErrorMessage = "Please enter OutTime.")]
        public string OutTime { get; set; }

        public string OutTime_HH { get; set; }
        public string OutTime_MM { get; set; }
        public string OutTime_TT { get; set; }
        public string OutTimeIPAddress { get; set; }
        [RegularExpression(@"^(?:(?:31(\/|-|\.)(?:0?[13578]|1[02]))\1|(?:(?:29|30)(\/|-|\.)(?:0?[1,3-9]|1[0-2])\2))(?:(?:1[6-9]|[2-9]\d)?\d{2})$|^(?:29(\/|-|\.)0?2\3(?:(?:(?:1[6-9]|[2-9]\d)?(?:0[48]|[2468][048]|[13579][26])|(?:(?:16|[2468][048]|[3579][26])00))))$|^(?:0?[1-9]|1\d|2[0-8])(\/|-|\.)(?:(?:0?[1-9])|(?:1[0-2]))\4(?:(?:1[6-9]|[2-9]\d)?\d{2})$", ErrorMessage = "Date should be in dd/mm/yyyy format.")]
        public string WrkDate { get; set; }
        public string TimeSpent { get; set; }
        public string InTime { get; set; }
        public int InTimeLocationId { get; set; }
        [Required(ErrorMessage = "Please select Time Over or Not")]
        public int TimeOver { get; set; }
        public Nullable<System.DateTime> ExpectedOutTime { get; set; }
        [Required(ErrorMessage = "Please select OutTime Location.")]
        public int OutTimeLocationId { get; set; }
        public string InTimeLocation { get; set; }
        public string OutTimeLocation { get; set; }
        public string Status1 { get; set; }
        public string Status2 { get; set; }
        public string InTimeAddress { get; set; }
        public string OutTimeAddress { get; set; }
        [Required(ErrorMessage = "Please select location.")]
        public int LocationId { get; set; }
        public string LocationName { get; set; }
        public int UpdateBy { get; set; }
        public int OutTimeCount { get; set; }
        public string ActivityDone { get; set; }
        public int TaskCompletion { get; set; }


    }
    //public  class RestrictionRegionModel
    //{
    //    public int ResRegionId { get; set; }
    //    public Nullable<int> EmpId { get; set; }
    //    public string Region { get; set; }
    //    public Nullable<int> CreateBy { get; set; }
    //    public Nullable<System.DateTime> CreateDate { get; set; }
    //    public string IpAddress { get; set; }
    //}
}
