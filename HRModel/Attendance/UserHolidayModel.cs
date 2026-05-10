using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRModel
{
    public class UserHolidayModel
    {
       public int EmpId { get; set; }
        public int DDYear { get; set; }
        public int DDMonth { get; set; }
        public int SearchHolidayType { get; set; }
        public string Search { get; set; }
        public string OtherHolidayDate { get; set; }
        public string Remarks { get; set; }
        public int Pertainto { get; set; }
        public int HolidayId { get; set; }
        public List<UserHolidayList> UserHolidayLists { get; set; }
        public List<ListOfEmpHoliday> ListOfEmpHolidays { get; set; }
    }
    public class ListOfEmpHoliday
    {
        public int EmpId { get; set; }
        public string EmpCode { get; set; }
        public string EmpName { get; set; }
        public bool SelectedEmpId { get; set; }
    }
    public class HolidayCateList
    {
        public int HolidayId { get; set; }
        public string Holiday { get; set; }
    }
    public class UserHolidayList
    {
        public int Id { get; set; }
        public int Flag { get; set; }
        public int HolidayId { get; set; }
        public string EmpName { get; set; }
        public int EmpId { get; set; }
        public DateTime HolidayDate { get; set; }
        public string HolidayDates { get; set; }
        public int HolidayMonth { get; set; }
        public string HolidayMonths { get; set; }
        public int HolidayYear { get; set; }
        public string HolidayDay { get; set; }
        public string Holiday { get; set; }
        public int CreateBy { get; set; }
        public string CreateByName { get; set; }
        public DateTime CreateDate { get; set; }
        public string IpAddress { get; set; }
        public bool SelectedId { get; set; }
    }
}
