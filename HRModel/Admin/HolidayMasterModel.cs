using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRModel.Admin
{
    public class HolidayMasterModel
    {
        public int HolidayId { get; set; }
        public string HoliDayName { get; set; }
        public string HolidayDate { get; set; }
        public string HolidayType { get; set; }
        public string TypeHolidayId { get; set; }
        public int? Month { get; set; }
        public int Year { get; set; }
        public int? Pertainto { get; set; }
        public List<HoliDayData> HoliDayList { get; set; }
        public List<TypeData> TypeData { get; set; }

    }
    public class HoliDayData
    {
        public int HolidayId { get; set; }
        public DateTime HoliDayDate { get; set; }
        public string Holiday { get; set; }
        public int HolidayTypeId { get; set; }
        public string HolidayTypeName { get; set; }

        public string TypeHolidayId { get; set; }       // GH / RH
        public string HolidayType { get; set; }       // GH / RH
        public string HolidayTypeNames { get; set; }   // Gazetted / Restricted
    }
    public class TypeData
    {
        public bool IsCheked { get; set; }
        public int TypeId { get; set; }
 
    }
}
