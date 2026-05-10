using System;
using System.Collections.Generic;

namespace HRModel.JDReportVM
{
    public class DailyReportPageViewModel
    {
        public int? SelectedJobDescId { get; set; }
        public List<JobDescModel> JobDescList { get; set; }
        public List<DailyReportCheckViewModel> CheckList { get; set; }
    }

    public class JobDescModel
    {
        public int JobDescId_Pk { get; set; }
        public string JDHeading { get; set; }  // Will hold "Heading - Description"
    }

    public class DailyReportCheckViewModel
    {
        public int DailyRepChListId_Pk { get; set; }
        public int JobDescId_fk { get; set; }
        public string JobDescHeading { get; set; }
        public string Activity { get; set; }
        public string Status { get; set; }
        public string Number { get; set; }
        public string AnyOther { get; set; }
        public string TimeSpent { get; set; }
        public bool IsActive { get; set; }
        public string UpdateBy { get; set; }
        public DateTime? UpdateOn { get; set; }
        public string IPAddress { get; set; }
    }
}
