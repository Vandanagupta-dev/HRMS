using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRModel.Report
{
    public class TMDailyReportModel
    {
        public int Admin { get; set; }
        public int TMDRId_Pk { get; set; }
        public int TeamMemberId_fk { get; set; }
        public int ActivityId_fk { get; set; }
        public string Activity { get; set; }
        public string Number { get; set; }
        public string TimeSpent { get; set; }
        public string Status { get; set; }
        public string Numberlist { get; set; }
        public string TimeSpentlist { get; set; }
        public string Statuslist { get; set; }
        public string Remarks { get; set; }
        public string AnyOther { get; set; }
        public int? ModuleId { get; set; }
        public string ModuleName { get; set; }
        public string PageName { get; set; }
      
       
        public string Date { get; set; }

        public string CheckDate2 { get; set; }
        public DateTime? CheckDate { get; set; }

        public int? EmpId { get; set; }  
        public List<TMDailyReportModel> TMDailyReports { get; set; }
        public List<TMDailyReportModel> TMDailyReports2 { get; set; }
        public List<TMDailyReportModel> TMDailyProgressReport { get; set; }

    }
}
