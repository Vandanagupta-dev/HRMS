using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRModel
{
    public class AdditionalTimeModel
    {
        public int EmpId { get; set; }
        public int DDYear { get; set; }
        public int DDMonth { get; set; }
        public string Search { get; set; }

        [Required(ErrorMessage = "Please enter From Date")]
        [RegularExpression(@"^(?:(?:31(\/|-|\.)(?:0?[13578]|1[02]))\1|(?:(?:29|30)(\/|-|\.)(?:0?[1,3-9]|1[0-2])\2))(?:(?:1[6-9]|[2-9]\d)?\d{2})$|^(?:29(\/|-|\.)0?2\3(?:(?:(?:1[6-9]|[2-9]\d)?(?:0[48]|[2468][048]|[13579][26])|(?:(?:16|[2468][048]|[3579][26])00))))$|^(?:0?[1-9]|1\d|2[0-8])(\/|-|\.)(?:(?:0?[1-9])|(?:1[0-2]))\4(?:(?:1[6-9]|[2-9]\d)?\d{2})$", ErrorMessage = "Date should be in dd/mm/yyyy format.")]
        public string FromDate { get; set; }
        [Required(ErrorMessage = "Please enter To Date")]
        [RegularExpression(@"^(?:(?:31(\/|-|\.)(?:0?[13578]|1[02]))\1|(?:(?:29|30)(\/|-|\.)(?:0?[1,3-9]|1[0-2])\2))(?:(?:1[6-9]|[2-9]\d)?\d{2})$|^(?:29(\/|-|\.)0?2\3(?:(?:(?:1[6-9]|[2-9]\d)?(?:0[48]|[2468][048]|[13579][26])|(?:(?:16|[2468][048]|[3579][26])00))))$|^(?:0?[1-9]|1\d|2[0-8])(\/|-|\.)(?:(?:0?[1-9])|(?:1[0-2]))\4(?:(?:1[6-9]|[2-9]\d)?\d{2})$", ErrorMessage = "Date should be in dd/mm/yyyy format.")]
        public string ToDate { get; set; }

        public List<AttendanceTimeList> AttendanceTimeLists { get; set; }
    }
    public class AttendanceTimeList
    {
        public int Id { get; set; }
        public int ATID { get; set; }
        public int Empid { get; set; }
        public string EmpName { get; set; }
        public string EmpCode { get; set; }
        public string WorkDate { get; set; }
        public DateTime WorkDateS { get; set; }
        public string InTimeAM { get; set; }
        public DateTime? IntIme { get; set; }
        public string IntImeS { get; set; }
        public DateTime? OutTime { get; set; }
        public string OutTimeS { get; set; }
        public string OutTimePM { get; set; }
        public string SystemTime { get; set; }
        public string Timespent { get; set; }
        public string AdditionalTime { get; set; }
        public int TimespentM { get; set; }
        public int AdditionalTimeM { get; set; }
        public string TotalTimeSpent { get; set; }
        public int TotalTimeSpentM { get; set; }
        public int Flag { get; set; }
        public string DaysName { get; set; }
        public string Holiday { get; set; }
    }
}
