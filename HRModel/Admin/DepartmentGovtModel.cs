using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRModel.Admin
{
    public class DepartmentGovtModel
    {
        public string DeptName { get; set; }
        public string DeptNameAdd { get; set; }

        public int TypeId { get; set; }
        public List<HolidayTypeData> HolidayTypeDataList { get; set; }
    }
    public class HolidayTypeData
    {
        public string DeptName { get; set; }
        public int TypeId { get; set; }
    }
}
