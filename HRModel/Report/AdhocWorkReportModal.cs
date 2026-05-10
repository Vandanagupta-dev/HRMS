using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRModel
{
    public class AdhocWorkReportModal
    {
        public int TeamListCount { get; set; }
        public int AdhocDropdown { get; set; }
        public int SelectedEmpId { get; set; }
        public string DateFrom { get; set; }
        public string DateTo { get; set; }
        public string Heading1 { get; set; }
        public string Heading2 { get; set; }
        public List<GetAttendanceForTheMonthListResult> AdhocEmpList { get; set; }
        public List<TaskDataPay> AdhocWorkList { get; set; }
    }
}
